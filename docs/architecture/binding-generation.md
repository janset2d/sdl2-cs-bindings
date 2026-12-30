# Binding Generation

Date: 2026-12-29

[ABI policy](binding-abi-policy.md) owns translation and public shape. This document owns generator
inputs, isolation, configuration, mechanism and promotion evidence.
[ADR-0005](../adr/0005-clangsharp-generator-in-csharp-tooling.md) records the toolchain direction.
Use [maintenance](../engineering/binding-generator-maintenance.md) for runnable procedures.

## Authority and generator boundary

Pinned public headers define declarations and native signatures. Built package exports prove shipped
function names. Current implementation and tests establish actual behavior, not permission to ignore
policy. Dynapi proves Core function-name coverage only. Peer bindings and historical reports are
evidence, not policy. If code and canon disagree, follow [Deviation](../engineering/workflow.md#deviation).

The generator is build infrastructure. Generation must produce committed `.g.cs` files plus a
deterministic per-family stamp. It never runs in a consumer build or release pack; release validates
the stamp and never regenerates. The local `generate-bindings` command in [tools.cs](../../tools.cs)
forwards to the `GenerateBindings` Cake target without owning a second option schema. Keep contracts
in the host data layer, and expose cross-cutting validation to release preflight and pack.

Separate ABI mechanics from named SDL family policy without creating a general generator product.
Keep concepts target-local until another real consumer exists. Use actual installed satellite headers
to establish export macros, ownership and naming; gfx's scope macros must not become generic AST
special cases. A family routing key selects code-owned policy; it does not turn JSON into an ABI language.

## Generation determinism contract

The [stamp contract](#generation-stamp-contract) defines the deterministic input and output inventories.
Its declared tool pins identify the toolchain; they do not measure the loaded native runtime.
Read library pins from [the manifest](../../build/manifest.json), vcpkg state from
[vcpkg.json](../../vcpkg.json) and [the submodule](../../external/vcpkg/), and the actual ClangSharp
tool version from [the root tool manifest](../../dotnet-tools.json).
Do not infer the parser's native runtime from unrelated central package pins.

The determinism unit is the **complete family artifact**, including every backend and postprocess
output. Do not write bootstrap/header subsets into a committed Generated root. Committed source
and stamps have no clocks, usernames, machine paths, build IDs or other ambient values. No network
access occurs during generation. Use stable ordering and LF output; ignore checkout CRLF only when comparing
semantic regeneration drift.

**The host has no part in the output.** Clang takes two things from the machine it runs on: the system that it
acts for, and the system headers. [The base response file](../../build/binding-generation/rsp/base.rsp) fixes the first to one
Windows x64 compiler and switches the second off. SDL needs little from a C library, so a few small files of our own
stand in for it ([shims](../../build/binding-generation/shims/platform-headers/)). One of them is `SDL_config.h`: vcpkg writes it
for each system, and it is the only SDL header that differs, so the run parses a copy of the installed headers with ours
in its place. A variable such as `CPATH` would add folders of the host again, so the run refuses to start with one.
Differences between systems are explicit parse views, and the
[layout comparison](../engineering/binding-testing.md) checks the result with each system's own C compiler.

The generator must provide all of these guarantees:

- Targeted regeneration cleans and writes only that family's generated root. Other families stay
  byte-untouched. A path-prefix guard bounds cleanup before deletion.
- The full active-family run equals the union of individual runs. Dormant families stay dormant.
- Postprocess reads only the selected family's generated tree. Cross-family handle names come from
  shared **configuration data**, never another family's generated C#.
- Satellite-to-Core ProjectReference is a compilation dependency, not a generation-order dependency.
  Core can regenerate independently; its public support must exist before satellite API activation.
- Parse includes resolve the entire header tree, but emit scope includes owned declarations only.
  Every public C type has one owner; satellites reference Core rather than duplicating its types.
- Unknown enabled validator IDs fail closed and name the ID. Disabled-family audit resolution has
  no parse, emit, cleanup, validation, compile or smoke side effects.
- Empty family work sets complete without dead-code injection. Prove the mechanisms with satellite
  fixtures before enabling the satellite.

Every generation/postprocess change supplies four checks: regenerate a complete family twice;
prove untouched-family isolation; compare aggregate and individual family artifacts; prove satellites
retain Core handle substitutions. A change to an input or isolation rule updates this contract and
its verification in the same change.

## Generation stamp contract

Each complete generated family has one committed `Generated/.generated-stamp`. The schema and field
names are owned by [GeneratedStamp](../../build/_build/Data/BindingGeneration/Models/GeneratedStamp.cs);
[input capture](../../build/_build/Data/BindingGeneration/GeneratedStampInputs.cs) owns their sources.
Schema 3 records these groups:

| Fields | Source and meaning |
|---|---|
| `schema_version`, `family`, `library_name`, `library_version`, `library_port_version` | Format and resolved manifest family/library identity |
| `generator_inputs`, `generator_source_fingerprint` | LF-normalized source inventory for generation, ClangSharp, generation/manifest data, Host and build inputs. Includes the family generation project and shared build props that supply Release framework and symbol settings. The combined fingerprint also covers effective config, RSPs, enabled shims and declared toolchain. |
| `toolchain` | Declared SDK policy, ClangSharp tool and interop pins, native frontend profile, and central Roslyn version. Run receipts hold measured library identities and paths. |
| `config_inputs`, `config_fingerprint` | Canonical global and family generation facts, library identity and Core's opaque-handle roster, including when only a satellite is selected |
| `rsp_inputs`, `shim_inputs` | Base/family/applicable per-header RSP content and membership; recursive shim inventory |
| `vcpkg_manifest_hash`, `vcpkg_baseline`, `vcpkg_inputs` | Root manifest content, baseline and family overlay recipe/patch files; no triplet, because the headers are the same for each, and no installed ABI metadata or Git subprocess |
| `codegen_passes`, `parse_views` | Backend/postprocess order and neutral/platform view definitions; not native-platform evidence |
| `selected_headers`, `header_count` | Ordered direct parse inventory; excludes supplemental SDL.h and shims |
| `header_inputs`, `header_fingerprint`, `header_input_count` | Conservative recursive inventory of every file in the family's installed include directory, including SDL.h/transitive files, without `SDL_config.h`, plus the shims; the count includes supplemental inputs |
| `generated_files`, `generated_file_count` | Complete relative inventory of `*.g.cs`, including empty files and both backends, and of the `*.xml` with the [documentation](#documentation-from-the-headers), with a hash of each file |

Every hash is labelled `sha256:` and covers LF-normalized UTF-8 content. JSON object keys and path
inventories sort ordinally; semantic arrays retain their order. Serialization is UTF-8 without BOM,
LF, with exactly one final newline. There are no execution timestamps, user names, commit IDs or
machine paths.

Generation captures stamps from validated staged complete-family snapshots. Source replacement and
stamp writing share one transaction: failure or cancellation, including while writing a later stamp,
restores every original selected source and stamp. Planning, failed generation and evidence-only runs
do not write stamps.

`GenerateBindings --check` only reads. After target entry it starts no process and writes no file;
it cannot be combined with `--execute` or `--evidence`. It recomputes every field. Missing stamps,
unsupported schemas, stale fields, and edited/missing/extra generated files are distinct failures.
Every failure names the family, field and regeneration/commit remediation.

If the include tree of the runtime's triplet is absent, the check reports **header content not checked** for the
header content fields and still checks all other fields. `--require-headers` makes that absence fatal;
a missing selected header is a failure, not successful header validation. Another host's triplet is
never substituted. Release preflight runs the default check as a separate workflow step; every
harvest leg requires headers after provisioning and host download. Package independently checks before
pack side effects. The local PreFlightCheck target has no freshness gate, so setup can provision stale
generation inputs before Package refuses. [Maintenance](../engineering/binding-generator-maintenance.md#check-and-repair-generation-stamps)
owns the repair commands. A fresh stamp proves only that the recorded inputs are the current ones, not that a layout
is right on a platform.

## Configuration owns scope; code owns mechanism

The [manifest](../../build/manifest.json) is the single configuration owner. Its top-level
`binding_generation` owns aggregate family order, platform views, macro tokens and shared input paths;
each library's `binding_generation` owns its typed family profile. Package families resolve to libraries
through `library_ref`. The [configuration repository](../../build/_build/Data/BindingGeneration/BindingGenerationConfigRepository.cs)
returns canonical package-family identities and enabled families in the explicit generation order.
Postprocess uses a thin typed view of those profiles, not an independent JSON reader.

Each library's `binding_generation` object also declares:

| Field | Contract |
|---|---|
| `required_surface_header` | Optional header name, absent when no supplemental surface is rendered. When present, it must match a `source_header` in the family's `required_functions` or `required_constants`. Header evidence requires the file; the host renders declarations from it using the library's import name into `<header basename>_required.g.cs` for both backends. |
| `peer_evidence` | Required object with non-empty `display_name` and `sdl2_cs_file` strings. The oracle uses the display name and resolves the peer file under the path service's SDL2-CS source directory. |

The resolved profile's Core identity comes from `library_manifests[].core_lib`, not its package-family
name. Shared opaque-handle pulls use that identity; supplemental header rendering uses its own
profile fields instead. The path service owns the binding-generation artifact
directory, its generation and oracle report files, and the SDL2-CS source directory.

Existing library versions, managed namespaces, public class names and required declarations are reused,
not copied into parallel generator fields. The family class is the primary class name, emitted public
by the generator; the generated root derives from the generation project's parent plus `Generated`.
Generation projects remain distinct from package projects. Response-file contents remain owned by the RSP files.
Manifest loading refuses unsupported schemas and unknown keys in generation objects. PreFlight's
[shape validator](../../build/_build/Validation/BindingGeneration/BindingGenerationManifestValidator.cs)
checks identities, ordered inventories, view/macro uniqueness, bounded input paths and enabled validator
IDs against production registrations. It never resolves installed headers or runs postprocess.

| Concern | Config facts | Code mechanism |
|---|---|---|
| Identity | Families, namespace, public class, import library, project path and owner mode | Identity resolution and validated convention derivation |
| Headers | Ordered inventory, `left_out` headers by the reason, family/header RSP selection, required/excluded declarations | Parse, ownership and required-surface validation; [nothing of SDL goes unnoticed](#nothing-of-sdl-goes-unnoticed) |
| Handles | Audited names, force-opaque exceptions, excluded candidates | Structural discovery, handle template, pointer rewrite and cross-family pull |
| Flags | Family allow-list and audit provenance | Suffix match plus allow-list lookup |
| Records | `records`: a record that SDL owns, then its fields that are not simply read, as `hidden`, `set`, `text` or a span with its length | Every public field is read or needs an entry; a function that returns the address of any other record stops at the friendly forms |
| Friendly forms | `friendly_forms`: function, then parameter or `return`, then its kind; `raw_forms`: functions by the reason why they only have a pointer form | Every public function with a text or a data pointer needs an entry in one of the two; the header decides which kinds fit |
| Callbacks | `callback_forms`: function, then how long SDL keeps the callback; `callback_types`: the delegate for each callback type of C; `raw_callbacks`: functions and fields by the reason why they only have the function pointer | Every public function and every field with a function pointer needs an entry, or one in `raw_forms`; the header decides whether the delegate and the lifetime fit |
| Documentation | `documentation`: `mistakes` in a comment of SDL, `added_parameters` that SDL does not describe, `friendly_sentences` for what no rule can adapt | Comment translation, rules for the friendly forms, a stop at what they leave |
| Named groups | `named_groups` gives the SDL3 name and version, base, flags, pattern, members and exclusions by reason | Compare definitions in the headers, then check the SDL2 expressions against the base on both backends |
| Enum typing | `enum_typing`: an enum, then the numbers that have it in C | Staged declaration lookup, ABI width validation and type substitution, or a property over a smaller number |
| C long | Affected functions | Native-type discriminator, exact-width dispatch and input range checking |
| Platforms | Views, defines, complete undefine inventory and OS attribution tokens | View merge, neutral subtraction and incompatible-signature refusal |
| Macros | `macro_header`: our C header that wraps the function-like macros of the family; `left_out_macros`: macros by the reason | The parser translates the inline functions and takes the prefix `Macro_` off; a comparison with an enumerator gets the casts that C# asks for |

The kinds of `friendly_forms` are `utf8`, `latin1` and `utf16` for a text, `freed` for a text that SDL allocates for the caller, `in`, `ref` and `out` for one value, `Span(count)` and
`ReadOnlySpan(count)` for many, and `pointer` for a slot that keeps its pointer. The brackets name the parameter that holds
the length, or the number of elements. In `Span(maxnum*size)` the second one is the size of an element, and the form passes 1 for it. `value` returns a copy of what the result points to. A `?` as in `utf8?`, `in?` or `Span?(count)` says that NULL has a meaning in C.
`out(version,SDL_VERSION)` fills the field `version` of the record with that function before the call, because SDL reads it.
`in` and `ReadOnlySpan` need a `const` in the header, `ref`, `out` and `Span` its absence.
`bytes(datasize)` is memory that SDL allocates for the caller, as a returned `void *` or behind a `Uint8 **`, and the brackets name the output with its length. The form frees it
with `SDL_free`, or with the function that the header names, as in `bytes(audio_len,SDL_FreeWAV)`; that one has to belong to the family, return nothing and take only the memory. Behind an output, the function has to say whether it
failed, with NULL or with an `SDL_bool`.
`Pixels(src_format,width,height,src_pitch)` is a span of pixels whose length follows from the arguments in the brackets, and the header says whether SDL
reads or writes it. The form hands them to the method of that name in [`PixelBuffer`](../../src/SDL2.Core/PixelBuffer.cs), which holds the
formulas; `LumaPlane`, `ChromaPlane` and `ChromaPairs` are those for one plane of YUV. The compiler picks the overload, so a texture or a
renderer in the brackets stands for the format and the size. A `void *` keeps its form with the address beside it.

Each line of `enum_typing` names an enum and then the numbers that have it in C: `SDL_Keysym.mod` for a field, `SDL_CreateWindow.flags` for a
parameter, `SDL_GetWindowFlags.return` for a result. A `*` stands for any part of a name, so `SDL_*Event.type` also covers the event that
a later SDL brings, and `SDL_Log*.category` every log function. Names match with their case.
The entry finds imports, methods over them and public fields, also a parameter that points to one `int` or `Uint32` for C to fill. A number of the same
width takes the enum itself. A field with a smaller number keeps it, and a property with the name of C gives the enum; an array of numbers gets an
indexer. A parameter or a result of another width is refused, and so is a C `long`, whatever its sign and qualifiers.
The pass runs on generator output only. It refuses an entry that fits nothing, a number that two entries name, and an entry whose numbers all have
the enum already, which happens when a header adopts it. Every error is reported before anything is written.

Scalar widths, boolean wire shape, pointer/array/callback classification, UTF-8 behavior, variadics
and layout remain code-owned policies. A JSON exception names declaration, category, evidence and
rationale; no silent knob redefines a universal ABI rule. Derive identity from existing facts first.
If derivation cannot prove a real family case, return a typed family/profile/derivation error rather
than adding a convenient new field. One fact is read from one file, not mirrored in consumer dictionaries.

### Nothing of SDL goes unnoticed

SDL adds headers, functions, types and macros. Each one is generated or stands in a list with the reason, otherwise the generation stops and names it:

| What SDL brings | Where the decision stands |
|---|---|
| A header below the include folder | `header_set.headers`, or `header_set.left_out` with the reason, which leaves out everything in it. All families share the folder, so the lists of all count |
| A function that a header declares, or that Core exports | Generated, or excluded in a response file with the reason above it |
| A struct, union, enum or callback type | Generated, or `left_out_types` with the reason |
| A function-like macro | Wrapped in `macro_header`, written in C# beside the generated code, or `left_out_macros` with the reason |
| A pointer to a struct without fields | `opaque_handles` |
| A text, a pointer or a `void *` with a number beside it in a function, a field of a record | `friendly_forms`, `raw_forms` and `records` |
| A text that the program frees, a `char *` in a record of the caller | SDL's own comment behind the field, which has to name `SDL_free`. Otherwise `records` when SDL owns the record, or a change of the rule in code |
| A callback in a function or a field | `callback_forms` with `callback_types`, or `raw_callbacks` with the reason |
| A plain integer whose comment names an enum, as in `Uint8 event; /**< SDL_WindowEventID */`, and an entry that gives it another enum | `enum_typing` |
| A command in a comment, a parameter without a description, a sentence that is wrong for a friendly form | The translation in code, or `documentation` |

A decision about something that SDL no longer has stops the generation as well. Header names and the object-like macros matching `named_groups` are checked before the parse, the rest after it.
The check reads the text of the headers, so it also sees what stands behind the condition of another platform. It does not see a new
constant outside these patterns, a new inline function or an integer whose comment only names enumerators: those are in the parser's output, and a review finds them.
For an integer it reads the comment behind a field of a struct, on the same line, and the comment above a function that is declared with `DECLSPEC`.
It does not see a comment before the field or on the next line, a field of a union, or a function behind another macro, such as the `SDL_DECLSPEC` of SDL3.
A text is asked for from the other side: each generated method that frees one needs its comment, so a declaration that the check cannot read stops the run.
A `char *` behind a condition that no platform view opens gets no method and no question.

## Parser and backend mechanism

The `GenerateBindings` Cake target owns generation, reached locally through `tools.cs generate-bindings`.
Without `--execute`, `--check` or `--evidence` it prints a
read-only plan from the manifest inventory, without requiring installed headers or writing diagnostics.
`--execute` resolves the installed headers for the selected RID's manifest triplet and generates both
Compat and Modern projections. Empty scope selects enabled families in manifest generation order;
repeated `--scope` values select exact package-family IDs, deduplicated in that order. Unknown or disabled
families and unknown enabled validator IDs are refused before tools or writes.
The [ClangSharp wrapper](../../build/_build/Tools/ClangSharp/) runs each invocation from the repository
root, using the root tool manifest. Each invocation starts its exclusion list with the family's
manifest exclusions in ordinal order. Platform passes follow neutral passes and append the
declarations retained in the raw neutral output, in declaration order with duplicates removed.
Core's required SDL.h declarations are parsed separately in manifest order. Generation refuses a
selected manifest profile that lists a function as both required and excluded before parsing.
Both backends belong to the same family run.

Generation reads native declarations from the ordered neutral and platform inputs
before either duplicate-removal step. Generation verifies the restored tool once before parsing.
The reader uses the verified native libraries and the same C++ frontend inputs as the generator.
It compares declarations across headers within each family by native entry point and managed collision
name. Differences report both origins and the first differing signature component, naming both
components when their kinds differ. A read or reconciliation failure prevents publication.
An empty successful view records zero declarations and imports in the run report.
The reader ignores recognized emission-only directives and refuses unsupported response-file
options, configuration modes and generation features.

ClangSharp mode families and generation features are separate settings. The host renders modes
under `--config`, then features under `--generate`, then response files and invocation-specific
options. [Maintenance](../engineering/binding-generator-maintenance.md#sources-and-invocation)
owns the pinned tool's target levels and host-package limits.

On a non-zero invocation exit, diagnostic classification accepts only known framing and the exact
supported warning shapes. A warning about a function-like macro is accepted, because the wrapped macros come from `macro_header`.
Unresolved object-like macros, deprecated options, fatal errors and skipped inputs are failures,
even beside an accepted warning. An invocation that exits 0 passes only when every output line is
framing or one of those accepted shapes: ClangSharp prints a deprecated-option warning without a
non-zero exit. Fix the input or translate/exclude the macro with a rationale; never widen the
classifier to make an unknown diagnostic pass.

Generation and all postprocess passes run in a temporary staging tree retaining each generation
project's directory name and `Generated/Compat` and `Generated/Modern` segments. Staged validation
uses the generation project's Release preprocessor symbols for every target framework of each
backend. It refuses an import with an excluded managed name or native entry point, including private
imports, and public forwarders with excluded names. An explicit `EntryPoint` must be a string literal.
The refusal names the staged file, managed method and unreadable expression. A method without a
body that is `extern`, or a `partial` declaration, must be recognized as a native import; one that is
not is refused with its file and method, because no check could see its entry point. Stage1
dynapi coherence is fatal on errors and reports warnings. Only after every selected family succeeds
does publication replace the complete snapshots, including empty files. Paths are checked before
cleanup; publication keeps byte-preserving backups and rolls every replaced root back on failure or
cancellation. Output is UTF-8 without BOM with LF. Execute diagnostics, actual process argv JSON lines, accepted warnings,
emitted/skipped macros, output states and validator results go to `artifacts/binding-generation/generation-run.md`.
`--evidence` retains its nonfatal audits and can run after successful publication with `--execute --evidence`.

RSP composition is base, family, then per-header. ClangSharp keys are additive, not overrides: a
duplicate key is an error. Literal spaces in remap tokens matter. The
[RSP directory](../../build/binding-generation/rsp/) owns exact parser options and rationale.

The [postprocessors](../../build/_build/Targets/GenerateBindings/PostProcess/) run inside the build host
with no command-line entry point. [BindingPostProcess](../../build/_build/Targets/GenerateBindings/BindingPostProcess.cs)
runs them in this order:

| Mode | Effect |
|---|---|
| platform-delta | Subtract neutral/earlier declarations and add guarded platform attribution |
| fixed-buffer | Modern only. Replace InlineArray buffers with C# fixed buffers for primitive elements and explicit element wrappers otherwise |
| strip-varargs | Map each variadic in the family's preformatted roster to a public preformatted UTF-8 method over a private fixed-prefix import; refuse any other variadic |
| enum-comparison | In translated macros, cast both operands of `==` to `int` when the right operand is an identifier other than a parameter or local variable |
| libraryimport | Modern-only DllImport to LibraryImport plus Cdecl call-convention attributes |
| flags-detect | Apply the ABI policy's name/allow-list rule, not value heuristics |
| guid-substitute | Replace SDL_GUID declarations/references with the proven Guid representation |
| bool-struct | Replace the native SDL_bool enum with the ABI-exact boolean struct; refuse any other shape of that enum |
| clong-dispatch | Emit a public long/ulong method over private exact-width imports: Compat dispatches Windows and Unix imports, Modern uses CLong/CULong; refuse a Windows input outside 32 bits |
| uniform-opaque | Emit handle structs and rewrite single-pointer parameters, returns and fields |
| callback-typing | Compat only. Type each callback slot from the Modern declaration and remove the Compat delegates. Refuse a slot without a typed counterpart, a slot with two different Modern signatures and a buffer field whose Modern counterpart is missing or differs |
| callback-field | Replace function-pointer fields with pointer-backed callback structs. A C name that `callback_types` gives to a delegate leaves the struct with `<Struct>_<field>`. Refuse a callback struct name with two signatures |
| audio-cvt | Core with `SDL_audio.h` only. Validate the ordered record and all ten typed slots, emit [storage and a borrowed view](binding-abi-policy.md#audio-conversion-records), and retarget imports and callbacks to the same native pointer marker |
| element-indexer | Make the indexer of a struct array wrapper check its bounds and copy the element instead of returning a reference |
| pointer-aligned | Turn each public `long` or `ulong` field of a record into a property over private pointer-aligned storage |
| struct-layout | Add sequential layout only when layout is absent; preserve explicit unions and handles |
| constant-filter | Remove host-frozen byte-order aliases and platform-control constants from the family class |
| enum-typing | Give the numbers of the family roster their enum: in place of the type, in a property over a smaller number, or in the indexer of an array. Refuse platform-dependent native widths and entries that change nothing |
| explicit-enum-bases | Spell the implicit C# enum base as `int` and preserve existing explicit bases and enum members |
| record-types | First give every other record its [texts and indexers](binding-abi-policy.md#texts-and-arrays-in-records-of-the-caller) by the C type of each field. Then emit `<Record>Ptr` behind each record of the roster and put it in the place of the pointer in the functions, for a satellite also with the records of Core. Refuse a field that it cannot read without an entry |
| friendly-forms | Add the forms without text and data pointers over the pointer form, and rename that to `<CName>Ptr` where a `null` would fit both. Refuse a text or a pointer without an entry, an entry that matches nothing, a kind that the header rules out and a pointer form with the name of a function. Write string keys as UTF-8 literals on every backend. Then add the [forms that take a delegate](binding-abi-policy.md#callbacks-that-take-a-delegate): refuse a callback without an entry, and one that differs from the header |

On both backends, `audio-cvt` consumes the normalized filter array and rejects missing or changed
record shapes and by-value uses before publication. `struct-layout` gives boolean and callback structs
sequential layout. After `constant-filter`, `enum-typing` first moves each named group's expressions into its enum
and leaves typed aliases in the family class. The explicit flags decision applies because suffix detection has already run.
The pass then looks up slots across the staged family. A named group requires an exact width and sign match, even for a field.
A translated macro casts its return expression to the new type. `explicit-enum-bases` runs even with an empty typing roster. `friendly-forms` uses the final types.

Give each transform one purpose. Document its position and dependencies. Rewrite Roslyn nodes to preserve
attributes, trivia and parameter shapes. In the build host, test the cases each transform can encounter:
empty input, matching and nonmatching shapes, trivia and configuration wiring.

The passes run once, on raw generator output; some cannot be repeated. A pass whose roster names slots
refuses a slot that is already converted, because that means a header has changed and the roster is stale.
The handle pass would take a second pointer off an output slot.

Postprocess is not a Roslyn source generator: it must mutate existing
files and commit reproducible output before consumer compilation. A source generator can add
compiler inputs, not rewrite those files into a reviewed repository artifact.

### Handles and cross-assembly imports

[OpaqueHandleEmitRewriter](../../build/_build/Targets/GenerateBindings/PostProcess/OpaqueHandleEmitRewriter.cs)
combines syntactic empty-struct/pointer discovery with force-opaque config. Discovery is not gated
on SDL_ prefixes or NativeTypeName presence. Owner mode emits `Handles.g.cs` only when the family
owns at least one handle. The config loader merges satellite-owned names with Core's audited and
force-opaque names for pointer rewriting. Successful publication removes a stale handle file when
the staged family produces none. The handle already is the pointer, so a parameter `X**` becomes `X*`:
one slot that holds a handle.

Each owned pointer typedef can list `typedef_positions` under its source header in the family
configuration. The emitter matches annotated parameter and return slots on imports in the family's
binding class and checks the `<header basename>.g.cs` filename. It rewrites `nint` at those slots
and preserves their `NativeTypeName` annotations. Generation refuses unowned, duplicate, missing, extra and
misplaced positions. The [ABI policy](binding-abi-policy.md#foreign-types) owns graphics
handle ownership and the Metal layer return type.

Audits triangulate pinned release headers, wiki opacity evidence and Modern empty-struct output.
Record library version, source and last-audited date; wiki evidence may be absent when headers and
output agree. A handle that no roster names, and an entry that no handle matches, stop the generation.

Each importing assembly has its own guarded support-file attribute:

```csharp
#if NET7_0_OR_GREATER
[assembly: System.Runtime.CompilerServices.DisableRuntimeMarshalling]
#endif
```

This declares the blittable-only interop model and resolves the cross-assembly source-generator
limitation reported as SYSLIB1051 for otherwise proven unmanaged handle structs. It is not a warning
suppression. It is assembly-scoped and does not propagate from Core to satellites. The Compat
DllImport backend remains independently tested. See the
[Microsoft disabled-marshalling contract](https://learn.microsoft.com/en-us/dotnet/standard/native-interop/disabled-marshalling).

### C long backend detail

[ClongDualDispatchRewriter](../../build/_build/Targets/GenerateBindings/PostProcess/ClongDualDispatchRewriter.cs)
reads affected function names from config and signedness from NativeTypeName. Modern uses
CLong/CULong; Compat selects Windows int/uint versus Unix LP64 native width at runtime.
Families without affected functions are no-ops. The
[library project files](../../src/) choose backend files;
read their conditions instead of copying a TFM list into prose. ABI policy owns the normalized
public shape and Windows input checks, not these backend spellings.

### wchar_t and foreign types

The literal-space entry `wchar_t *=nint` in
[base.rsp](../../build/binding-generation/rsp/base.rsp) covers shared wide pointers.
There is no WcharStarToNintRewriter fallback. If a new case escapes remapping, reproduce and fix
the actual translation route with a fixture rather than documenting a nonexistent defense.
Per-header foreign remaps likewise match libclang spelling and exclude duplicate tag declarations.
Use the [per-header inventory](../../build/binding-generation/rsp/per-header/) for exact
Vulkan, Direct3D, GDK and other mappings. Do not turn a missing platform layout into a guessed one.

### Documentation from the headers

[The documentation step](../../build/_build/Targets/GenerateBindings/Documentation/) runs after every pass, because the text of a member
follows from its final form. The text stands once, in `Generated/Documentation/<header>.xml`, and one `<include>` line above the
member of each backend names it. The compiler puts it into the XML file of the package and checks every link and parameter name.

- **Source.** The native reader gives the comments of functions, types, fields and enum members, in every platform view. Clang keeps none for a macro,
  so the text of the header gives those, also above the `#ifndef` of the same macro. An opaque type takes the comment of its tag, and a field with
  a comment above and one behind it takes both. A comment about a file or a group belongs to no member. When two comments describe one name,
  the first one stands and the run report names the other. A member that SDL does not describe has no text.
- **Shape.** The first paragraph is the summary, the rest are the remarks, and `\since`, `\threadsafety` and `\deprecated` end them, because an
  editor shows no tag for them. `\sa` becomes `<seealso>`. A name of the same family becomes a link; every other name stays text, because a
  family is generated without the code of the others. An exception comes from a `throw` in the code of the member; one that a called
  method throws needs a rule of its own, as the checks of `PixelBuffer` have. `SDL_GUID` is `Guid` in the texts too.
- **Friendly forms.** The pointer form says what SDL says. A friendly form drops the parameters that it does not have, and
  [rules](../../build/_build/Targets/GenerateBindings/Documentation/FriendlySentenceRules.cs) take away what is not true for it: that a value is a pointer, that an `out` can be NULL, who
  frees a text or bytes that the form has copied, how their length comes back, which encoding a `string` had. A form with a delegate, and the delegate itself, has no user data and no function pointer, and it says `true` and
  `false` where a `bool` callback of C returns 1 and 0. `friendly_sentences` gives the words for a sentence that no rule can adapt; an empty text drops
  it, and `null` says that it is right as it stands. The run report lists every sentence that changed.
- **Own sentences.** What an earlier pass says about its form, as the lifetime of a callback or the exception that must not leave it, becomes the first paragraph of the remarks. The sentence
  stays with that pass. Without a text of SDL the member keeps it as it is.
- **Build.** The compiler reads the files through the `<include>` lines, so [the build](../../src/Directory.Build.props) names them as its inputs; otherwise a change in a text alone
  would leave the old one in the package.
- **Stops.** An unknown command, also in a comment that no member takes, a parameter without a text beside others that have one, an entry that matches nothing, a kind of form without
  a rule, a form without a summary and a suspicious sentence without an entry stop the generation and name the function.

The texts are an altered version of SDL's comments. [The notices](../../THIRD-PARTY-NOTICES.txt) say so, and every managed package carries them.

## Oracle evidence labels

The host's [raw ABI checks](../../build/_build/Targets/GenerateBindings/Oracle/RawAbiChecks.cs) own mechanical
check IDs; the [renderer](../../build/_build/Targets/GenerateBindings/Oracle/MarkdownReportRenderer.cs) owns
report text. Read IDs from code instead of duplicating a check roster here. These are internal
collaborators consumed by the `GenerateBindings --evidence` target. The
[review procedure](../engineering/binding-output-review.md#tools-and-commands) gives the local command.

The oracle reads required declarations, identities and generated roots from the typed generation
profiles, and Core exports from the host dynapi repository. Dynapi discovery checks both vcpkg source
layouts: identical file contents count as one source; different contents are ambiguous and refused.
Missing dynapi evidence remains explicit rather than becoming a clean empty comparison.

Additional report sections compare Stage1 and Stage2Strict dynapi severities, audit emitted native
imports and top-level types against owned prefixes, and compare Core's required declarations per
backend. Managed function types are whitespace-normalized; NativeTypeName annotations remain evidence.
Constant values compare decimal/hex integer literals without integer suffixes, otherwise normalized
expression text. Literal kind means a numeric literal with optional parentheses and unary signs;
other expressions are Computed. Missing source or initializer evidence is not a mismatch.
An uncovered ownership symbol indicates a prefix-roster gap, not proof of foreign ownership.
These sections are evidence, not fatal generation gates. The retired CppAst preview is not a comparison source.

| Mechanical label | Meaning |
|---|---|
| Hard Bug | Contradicts authoritative input or the check's policy |
| Likely Bug | Strong signal with incomplete evidence |
| Accepted Deferral | Explicit policy deferral, corresponding to a review Accepted Delta |
| Compatibility Risk | SDL2-CS difference, not proof that the target is wrong |
| Evidence Missing | Required input is unavailable or not wired |
| Out Of Scope | The evidence source is not applicable to the family/category |

The human review taxonomy also has Design Signal and Follow-up; those are not mechanical
extraction outcomes. The report is local-generator provenance, not an independent upstream oracle.
[Output review](../engineering/binding-output-review.md) owns interpretation and reconciliation.

## Promotion evidence gates

Before a new family or a new SDL version ships, prove or explicitly classify each applicable gate:

- Compile every library TFM and review the API snapshots. Public C-named imports form the
  binding tier; private imports appear only for per-member ABI demotion.
- Match header/dynapi/export function names after justified exclusions; fixture-test C long,
  wchar_t, boolean storage, size_t, pointers, callbacks, fixed arrays and platform-conditioned layouts.
- Report macro emissions, skips, unsupported candidates, overrides and stale exceptions.
  Review oracle deltas and all remaining blockers.
- Test every friendly pattern red/green, including strings, buffers, out/ref and fmt-only calls;
  package smoke covers string/path/resource pairs and makes allocation/formatting semantics visible.
- Production project build must fully replace any retired compile harness's value. Commit the
    complete generated family and its [stamp](#generation-stamp-contract). Same-input regeneration
    must be diff-clean; freshness alone does not prove ABI correctness or promotion readiness.
- Prove package-first init/quit, error retrieval, an environment-permitting create/destroy path and
  a deterministic callback.
- Satellite promotion proves consume-not-redeclare Core types, explicit duplicate-type diagnostics
  (family/type/header/expected owner), actual symbol existence and the full supported runtime matrix.
- Fixtures stay tiny, committed, deterministic and licensed; CI stays headless. SDL3 proves its own
  boolean, IOStream, macro, namespace/import and TFM contracts before any public preview.

The [testing guide](../engineering/binding-testing.md) owns test topology and the
[maintenance guide](../engineering/binding-generator-maintenance.md) owns commands.
