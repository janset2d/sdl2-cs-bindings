# Binding Generator Maintenance

Date: 2026-12-28

[Generation](../architecture/binding-generation.md) owns inputs, determinism, config boundaries and
postprocess order. [ABI policy](../architecture/binding-abi-policy.md) owns translation.
This guide owns runnable maintenance procedures. Run commands from the repository root.
Use a provisioned checkout for native/header work under [workflow](workflow.md#isolated-checkouts).

## Sources and invocation

| Input | Owner |
|---|---|
| Native dependency baseline, features and overlays | [Native maintenance](native-dependency-maintenance.md) |
| ClangSharp tool and its transitive native runtime | [Tool manifest](../../dotnet-tools.json), then the tool's resolved dependencies |
| Postprocess and oracle Roslyn package | [Build host reference](../../build/_build/Build.csproj), versioned in [central packages](../../Directory.Packages.props) |
| Family identities, header order, handles, flags, enum typing and C-long function lists | [Manifest](../../build/manifest.json) generation settings and library profiles |
| Parser directives | [RSP files](../../build/binding-generation/rsp/) |
| Single ClangSharp invocation | [Cake wrapper](../../build/_build/Tools/ClangSharp/) |
| SDK and build settings | [global.json](../../global.json), [shared properties](../../Directory.Build.props), [central packages](../../Directory.Packages.props) |

Read versions from these owners, not a copied toolchain table. Revalidate the coherent toolchain
when any component changes. The parser loads the tool's transitive native runtime, not an unrelated
top-level package pin. Postprocess and oracle both use the host's central Roslyn version. Compare
their output against the same corpus when changing that version. Do not add a CPM bypass or a warning
suppression to update a pin.

Restore and inspect the actual manifest before generating:

```pwsh
dotnet tool restore
dotnet tool list --local
```

The ClangSharp tool ships RID-specific packages for linux-x64, linux-arm64, osx-arm64,
win-x64 and win-arm64. It has neither an osx-x64 package nor an architecture-neutral fallback,
so `dotnet tool restore` cannot restore the generator on an Intel Mac. Keep it the last entry in
[dotnet-tools.json](../../dotnet-tools.json). On an empty tool resolver cache (a fresh CI runner or
CLI home), restore can report one tool's commands for another and fail
([dotnet/sdk#53783](https://github.com/dotnet/sdk/issues/53783)). With SDK 11.0.100 and this manifest
it fails when ClangSharp comes first and succeeds when it comes last
([#202](https://github.com/janset2d/sdl2-cs-bindings/issues/202)). CI's Lint job restores on a fresh
runner and catches a wrong order.

ClangSharp 23.1.5 separates mode families under `--config` from features under `--generate`.
The host selects `codegen=compatible` (.NET Standard 2.0) for Compat and `codegen=latest`
(.NET 11 / C# 15) for Modern; `codegen=default` would target .NET 10 / C# 14 in this version.
Both backends select `types=windows` and the `macro-bindings` generation feature. Modern output
also compiles against the repository's older modern library TFM; that build guards against use
of APIs available only at the generator's latest target level. Read the exact argv order from the
[wrapper](../../build/_build/Tools/ClangSharp/ClangSharpTool.cs) and its
[ordered test](../../build/_build.Tests/Unit/Tools/ClangSharp/ClangSharpToolTests.cs).

Generation runs on every system that has a ClangSharp tool package and gives the same bytes on each. CI generates on
Linux and compares. The host needs the SDL headers that vcpkg installs for it (`setup` or `ci-sim` does that), and
nothing else from its system: [generation canon](../architecture/binding-generation.md#generation-determinism-contract)
says why.

The local `generate-bindings` command forwards arguments unchanged to the `GenerateBindings` Cake
target, which owns the options. Use `dotnet run --file tools.cs -- generate-bindings --help` for the
option summary:

```pwsh
# Full generation:
dotnet run --file tools.cs -- generate-bindings --execute
# One complete family; other generated roots stay byte-untouched:
dotnet run --file tools.cs -- generate-bindings --execute --scope sdl2-image
# Read-only plan, including on a checkout without installed headers:
dotnet run --file tools.cs -- generate-bindings
```

The RID selects the manifest runtime's triplet and defaults to the host RID. `--vcpkg-installed-dir`
overrides the installed-tree root. Unknown or disabled scopes and unknown enabled validator IDs fail
before any tool or write; execute also requires every selected installed header, including Core's SDL.h.
Generation stages both backends, postprocesses and validates before publishing complete selected-family
snapshots. A failed or cancelled run does not publish a partial family set. Execute writes the untracked
`artifacts/binding-generation/generation-run.md`; a dry run writes nothing, including diagnostics.
ClangSharp failures return 2, postprocess failures 3, and unexpected empty outputs 4, in that priority
after the run finishes. Accepted warning-only exits and exit-zero zero-byte no-ops are reported, not rejected.

An unresolved object-like macro diagnostic fails generation. Translate a real public constant
(for example with ClangSharp's `--with-constant-folded-value`), or explicitly exclude a name with
no public value and record why in its RSP group. Do not broaden diagnostic acceptance to hide it.
Function-like macro warnings are accepted diagnostics; [the ABI policy](../architecture/binding-abi-policy.md#enums-constants-and-macros) says
where such a macro goes.

Postprocess and oracle run in-process in the build host. `--evidence` alone does not regenerate or start
external processes; it writes `artifacts/binding-generation/oracle-evidence.md`. Combine it with `--execute`
to collect evidence from newly published output. Strict, ownership and required-surface audits are
nonfatal evidence; Stage1 dynapi errors reject generation. The former tracked reports are archived
byte-identically in the private companion repository.

A config entry alone does not activate a family. When a new SDL header asks for a system header that
[the shims](../../build/binding-generation/shims/platform-headers/) do not have, the run fails and names it. Add a file with
only the declarations that SDL uses.

## Check and repair generation stamps

Check committed output without regenerating, restoring tools or installing vcpkg:

```pwsh
dotnet run --file tools.cs -- generate-bindings --check
# Provisioned checkout: require the installed SDL headers as well.
dotnet run --file tools.cs -- generate-bindings --check --require-headers
# Optional exact family selection:
dotnet run --file tools.cs -- generate-bindings --check --scope sdl2-image
```

`--rid` selects the triplet whose installed headers the check reads; the stamp is the same for all of them.
Without that include tree it reports `header content not checked`; all other checks still run.
Do not combine `--check` with `--execute` or `--evidence`. A fresh stamp does not establish ABI or
native-platform correctness; [generation canon](../architecture/binding-generation.md#generation-stamp-contract)
owns the field and evidence contract.

For legitimate input changes, run `dotnet run --file tools.cs -- setup --source=local` on the provisioned
main checkout. PreFlight and EnsureVcpkgDependencies can run with stale stamps; Package refuses them.
Regenerate the complete affected family with the execute command above, then run the required-header check. Review the complete generated-source and stamp diff, repeat generation
to prove byte identity, and commit both together. Never hand-edit a stamp to make a check pass. Release and
pack only validate; they never regenerate. Re-run setup after repair if the local package feed is needed.

## Configuration audit

Read the schema and field inventory from the [manifest](../../build/manifest.json) and its
[typed generation contracts](../../build/_build/Data/BindingGeneration/Models/).
The [repository](../../build/_build/Data/BindingGeneration/BindingGenerationConfigRepository.cs) resolves
package-family names through library references; postprocess consumes its typed profiles. Keep aggregate
order explicit in the global generation settings. Config facts belong in the manifest, not mirrored in code.
Run PreFlight through the documented [local build procedure](developing.md) after editing configuration;
its shape checks do not require installed headers, but the other checks require provisioned native metadata.

- **Platforms:** `platform_views` selects name, OS attribution and defines. `all_platform_macros`
  owns the complete cross-contamination undefine set. Read its length from config rather than
  assuming one macro per platform.
- **Identity:** existing managed namespace, primary class and library metadata; generation project,
  include directory, family RSP and owner mode. The generated root is derived, not a new knob.
  Owner families may also consume Core handles. An empty local ownership roster emits no handle file,
  even when inherited Core names are used for rewriting. Update versions only in existing library entries.
- **Headers:** dependency-ordered entries, the headers that are left out by their reason, and platform-sensitive header selection. Required surface
  covers intentionally unreachable umbrella declarations; it is not the ordinary header inventory.
- **Handles:** audited discovered names, force-opaque exceptions and excluded candidates. Record
  typedef/tag evidence, header, wiki evidence, rationale and audit date. Triangulate release headers,
  wiki and generated empty-struct output. Wiki absence is explicit, not invented evidence.
- **Flags:** allow-list entries need bitmask rationale when the case-sensitive Flags suffix is absent.
- **Enum typing:** the generation stops at a plain integer whose comment names an enum, where the
  [check can see that comment](../architecture/binding-generation.md#nothing-of-sdl-goes-unnoticed). Where the comment names only enumerators or nothing, as for
  the category of a log function, a reader of the header has to see it. Check the C declaration and what it allows, then add the number to the line of its enum in the
  [family roster](../architecture/binding-generation.md#configuration-owns-scope-code-owns-mechanism). Use a `*` only where every name that fits means the same.
- **C long:** list affected functions, not ABI type rules. Inspect signed and unsigned input/return
  declarations semantically; avoid grep patterns that confuse long long, double or identifier names.
- **Friendly forms:** a new function with a text, a data pointer or a `void *` with a number beside it stops the generation until it stands in `friendly_forms` or in
  `raw_forms`. Read its header and its source first: who frees the memory, whether SDL keeps the pointer, whether it reads,
  fills or changes the value, what NULL means, what holds the length, and which encoding a text has. Any doubt means `raw_forms` with the reason.
  The header is not enough for a span: look at every backend, because one that goes past the length damages foreign memory without
  an error. The [guarded buffers](../../tests/abi-tests/GuardedBuffersAbiTests.cs) call each function whose parameter has a `Span` or `ReadOnlySpan` kind, with memory
  between two forbidden pages; where the dummy drivers never reach the memory, the test names the lines of SDL that keep to the length.
  A function with pixels gets its cases in [`GuardedPixels`](../../tests/abi-tests/GuardedPixels.cs). A reviewer from another model family compares
  every changed entry with SDL's source.
- **Callbacks:** a new callback stops the generation until it stands in `callback_forms` or `raw_callbacks`. Read in SDL's source how long it keeps
  the callback, on which thread it calls, whether a removal waits, and what the removal compares: one that compares the function alone
  cannot tell two delegates apart.
- **Macros:** a new function-like macro stops the generation. Wrap it in the `macro_header` of its family with one line that gives the types, and
  look at the C# that comes out: a cast in C is needed where the result mixes `int` and `Uint32` or where an enum is shifted. Then add a
  few calls to [`binding_macros.inc`](../../tests/smoke-tests/native-smoke/binding_macros.inc), so that the layout proof compares it with C. When the
  C# does not compile because of a text, a comma or a variable argument, write it by hand.
- **Documentation:** the generation stops at a sentence of SDL that can be wrong for a friendly form and prints it. Read the form, then add the sentence to
  `friendly_sentences` with what is true for it, with an empty text to drop it, or with `null` when it is right. The key is the function, or the signature of
  one form when the sentence differs only there. Two entries that say the same are a rule. Read the lines with an
  arrow in the run report too: they are what the rules changed. Put a parameter that SDL forgets into `added_parameters`; nothing compares that text
  with a new version of SDL, so read it again then. Put a mistake in a comment into
  `mistakes`. A new kind of friendly form needs its rule first. When a header changes its copyright, copy it into
  [the notices](../../THIRD-PARTY-NOTICES.txt).
- **Variadics:** `preformatted_functions` lists the variadics that get the preformatted contract;
  exclude every other variadic in RSP with its reason, or generation fails.

On every changed family's upstream release, recheck header inventory, opaque roster, flags, enum typing
and C-long functions; update only that family's library version and audit dates. No tool compares the following with the new source,
so read it again there, and then write the version into the
[gate](../../build/_build.Tests/Integration/RepositoryGates/HandWrittenBindingsGateTests.cs) that turned red:

- the formulas of [`PixelBuffer`](../../src/SDL2.Core/PixelBuffer.cs), in every renderer and in the conversions between YUV formats;
- the entries of `friendly_forms`, `raw_forms` and `records`: whether SDL keeps to a length, what it keeps after the call, who frees, how long
  a returned text or span stays valid, its encoding, and what NULL means;
- each callback: how long SDL keeps it, on which thread it calls, and what a removal waits for and compares;
- every line of SDL that code, a test or a page cites: `git grep` for the old version number finds them.

Untouched satellites retain their independent versions and dates. Use `rg --no-ignore` for installed headers so ignore
rules do not silently hide input evidence. Review stale/unused config findings from postprocess and
oracle; classify them, never declare an unavailable input to be a clean result.

For a platform audit, inspect SDL_platform/config/stdinc/system/main/syswm headers. Compare SDL2
conditionals with the config undefine catalog. Add a parse view only when public declarations or
attribution change, not merely because a driver-internal macro exists. SDL3's SDL_PLATFORM_* catalog
is separate and must be audited from its own pinned headers.

Run the separate native-reader suite with the pinned headers installed. Restore the
tool first and pass the absolute tool directory of this machine's RID from the manifest-selected package. The generation
run report records library hashes, architecture, compiler version, effective arguments, target
triple and resource mode.

The reader checks the managed interop pin and tool settings, then checks the generator executable
and both native libraries against the restored package archive. It runs the verified executable to check
its version before checking the launcher used for generation. With stale launcher resolution, the
launcher runs the other restored tool's version command once before generation refuses it.

The reader omits function prototypes produced by macro expansion and declarations inside C++
namespaces. The scheduled headers contain neither form.

```pwsh
dotnet tool restore
$pin = (Get-Content -Raw dotnet-tools.json | ConvertFrom-Json).tools.clangsharppinvokegenerator.version
$packages = (dotnet nuget locals global-packages --list) -split ': ', 2
$rid = 'win-x64'  # or linux-x64, linux-arm64, osx-arm64, …
$toolRoot = Join-Path $packages[1] "clangsharppinvokegenerator.$rid/$pin/tools/any/$rid"
dotnet test --project build/_build.ClangSharp.Tests/Build.ClangSharp.Tests.csproj -c Release --test-parameter "binding-tool-root=$toolRoot"
```

## RSP maintenance

Use base for cross-family directives, family for family scope, and per-header for the narrow case.
They compose additively: a lower tier cannot override a duplicate key. Restructure the owning entry
instead. One unquoted remap goes on each line; spaces are part of the libclang token. For example,
`wchar_t *=nint` differs from `wchar_t*=nint`. Verify the parser's actual type spelling and generated
uses before adding a qualifier-specific remap; a second entry may be redundant.

Add only a proven type remap, justified exclusion, needed macro definition or parser typed-enum
override. Keep SDL_PixelFormatEnum distinct from SDL_PixelFormat. Exclusions distinguish inline
helpers, variadic deferrals, BCL replacements and compiler magic. Build-revision macros are excluded
there too: SDL_GetRevision reports the loaded library's revision at runtime. Preserve foreign type provenance
and exclude duplicate tags. A missing SDLCALL annotation does not automatically need an override:
regenerate and inspect Compat Cdecl and Modern UnmanagedCallConv first.

At every parser/tool bump and SDL minor update, reread each rationale and test removal one entry
at a time. Retire an entry only when regeneration proves its original failure is gone. Compare peer
RSPs as evidence, not as options to copy blindly. Bare parser flags without rationale are unacceptable.

[base.rsp](../../build/binding-generation/rsp/base.rsp) owns the exact option list. It defines
`__PRFCHWINTRIN_H` to keep SDL's MSVC-mode `_m_prefetch` helper out of the parse because clang
already provides `_m_prefetch` as a builtin. `__has_feature(x)=0` avoids unsupported compiler-attribute
branches. Its remaps retain `void*=nint`, `char=byte` and the literal-space `wchar_t *=nint` mapping.
Overflow builtin wrappers are excluded locally in the
[Core RSP](../../build/binding-generation/rsp/sdl2-core.rsp), rather than by globally disabling builtin
detection. Recheck all affected conditionals so a parser aid does not silently remove public declarations.
After individual removal probes, validate all retirements together: directives can mask each other's
effects. Require unchanged generated sources and classify every new diagnostic before committing.

## Regenerate-and-classify loop

Use this procedure for SDL/port/header, ClangSharp/native runtime, Roslyn, triplet or generator changes.
Treat output as public API until the complete diff proves otherwise.

1. Record the reason, old pins and expected source change. Follow the single
   [native baseline procedure](native-dependency-maintenance.md#baseline-and-version-update) for vcpkg.
   A port patch can change declarations even when upstream version is unchanged.
2. Update only the affected pin sources and family facts. Postprocess and oracle Roslyn are centrally
   managed. Restore the tool manifest and projects.
3. Run the build-host suite, which contains the postprocess and oracle tests:

   ```pwsh
   dotnet test --project build/_build.Tests/Build.Tests.csproj -c Release
   ```

4. Regenerate the complete affected families with `--execute --scope`, then the active set without scope,
    using the generation commands above. Inspect the output diff:

   ```pwsh
   git diff --ignore-cr-at-eol -- src
   ```

   Include the generated stamps in review and run the required-header check before committing.
5. Review new/removed functions, signatures, layouts, attributes, constants, macro and callback
   shapes. Run the four determinism checks from generation canon: repeated complete-family output,
   isolation, aggregate/individual equivalence and cross-family handle substitution.
6. Produce oracle evidence without regeneration:

   ```pwsh
   dotnet run --file tools.cs -- generate-bindings --evidence
   # Optional exact, case-sensitive family selection; repeat --scope for additional families:
   dotnet run --file tools.cs -- generate-bindings --evidence --scope sdl2-core
   ```

   Empty scope selects enabled families in manifest generation order. Explicit scope is deduplicated
   in that order; unknown or disabled families are refused before collection. Presentation remains
   sorted by family ID. Compare the untracked artifact with a saved prior run collected from the same
   inputs; do not treat an archived report as newly collected evidence. Without `--execute`, `--check` or
   `--evidence`, the target prints a read-only generation plan.

7. Classify each delta using [output review](binding-output-review.md). New opaque candidates need
   triangulation; C-long symbols need public-API versus BCL-exclusion classification and input/return
   tests; flags need header evidence; escaped wchar pointers need a fixture at the actual remap route;
   foreign types need justified per-header mappings. Repeat regeneration after each approved correction.
   A reduced finding count is not automatically success: confirm the missing evidence did not disappear.
8. Build affected generated family projects across their library TFMs. Run ABI tests against matching
   packaged natives on the affected targets:

   ```pwsh
   dotnet test --project tests/abi-tests/AbiTests.csproj -c Release
   ```

9. Compare test names, counts, skips and deferrals with the prior run. Investigate lost coverage;
   additions need an explicit reason. Check exported symbols after visibility/feature changes, and
   run the package-first matrix before a release. A dormant host symbol validator is not evidence
   that a pack-stage check already ran.
10. Run [quality gates](quality-gates.md), including its config-owned slopwatch command for authored
    code changes. Keep same-change documentation and record commands, exits, pins and deltas in the
    work-branch checkpoint/review. Major toolchain-policy changes require the applicable ADR review.

Dynapi is Core-only and name-only. Compare emitted ∩ manifest, emitted minus manifest and manifest
minus emitted, with explicit exclusions. Read current counts from the report rather than copied
percentages. Satellite names need header/export evidence; wire correctness needs runtime calls.
Binary-cache hits may not extract vcpkg source. The image and setup action preserve or provision
the manifest-pinned dynapi source; an empty buildtree is missing evidence, not zero expected exports.

## Add a satellite

[Adding a library](adding-a-library.md) has the whole order with a proof for each step. This is the part of the generator. Follow [native maintenance](native-dependency-maintenance.md#add-a-satellite-family) for package,
manifest, triplet and solution work. Then:

1. Add the real manifest family profile, its explicit family-order entry, dependency-ordered headers and required surface. Add family RSP;
   per-header RSP is needed only for a proved exception.
2. Use an existing [library project](../../src/) as
   the backend-include template. Preserve the Core reference and per-assembly modern marshalling
   attribute. Read conditions from the project rather than copying obsolete framework names.
3. Audit opacity, force-opaque cases, flags, C-long inputs/returns, exports and macros. Classify
   value-like, computed, function-like and runtime-dependent macros separately. Preserve Core ownership.
4. Confirm oracle support and the explicit activation selector. A disabled family must remain
   side-effect-free; enabling config without tests is not activation evidence.
5. Run self-tests including empty-family and satellite-only fixtures, complete generation, API
   snapshots, multi-TFM compilation, representative init/create/free ABI calls and Linux/platform
   evidence. Review the complete diff, not only the newly added header.

## Linux baked-image evidence

[tools.cs](../../tools.cs) `build-binding-generator-image` builds the Linux x64 ABI-test image with
manifest-pinned vcpkg state. It does not generate bindings or start a container.
The [Dockerfile](../../docker/binding-generator.Dockerfile) copies source into the image and preserves
native/header/dynapi inputs. Rebuild it after a source edit. Do not bind-mount a Windows checkout
into a Linux C/C++ or vcpkg operation; use COPY-into-image and isolated cache volumes.

For ABI tests, provision the linux-x64 assets from `Janset.SDL2.Core.Native`, `Janset.SDL2.Image.Native`,
`Janset.SDL2.Mixer.Native`, `Janset.SDL2.Ttf.Native`, `Janset.SDL2.Gfx.Native` and `Janset.SDL2.Net.Native` in the local feed first. Read the feed and
versions from the generated local override. Copy the feed into a disposable container.

```pwsh
dotnet run --file tools.cs -- build-binding-generator-image
if ($LASTEXITCODE -ne 0) { throw 'Image build failed.' }
[xml]$local = Get-Content build/msbuild/Janset.Local.props -Raw
$feed = [string]$local.Project.PropertyGroup.LocalPackageFeed
$coreVersion = [string]$local.Project.PropertyGroup.JansetSdl2CorePackageVersion
$imageVersion = [string]$local.Project.PropertyGroup.JansetSdl2ImagePackageVersion
$mixerVersion = [string]$local.Project.PropertyGroup.JansetSdl2MixerPackageVersion
$ttfVersion = [string]$local.Project.PropertyGroup.JansetSdl2TtfPackageVersion
$gfxVersion = [string]$local.Project.PropertyGroup.JansetSdl2GfxPackageVersion
$netVersion = [string]$local.Project.PropertyGroup.JansetSdl2NetPackageVersion
if ([string]::IsNullOrWhiteSpace($coreVersion) -or [string]::IsNullOrWhiteSpace($imageVersion) -or
    [string]::IsNullOrWhiteSpace($mixerVersion) -or [string]::IsNullOrWhiteSpace($ttfVersion) -or
    [string]::IsNullOrWhiteSpace($gfxVersion) -or [string]::IsNullOrWhiteSpace($netVersion) -or
    -not (Test-Path -LiteralPath $feed -PathType Container)) {
    throw 'Provision the local feed and all six native package versions first.'
}
$testCommand = @(
    'cd /workspace && dotnet test --project tests/abi-tests/AbiTests.csproj -c Release --framework net10.0 -p:LocalPackageFeed=/feed'
    "-p:JansetSdl2CorePackageVersion=$coreVersion"
    "-p:JansetSdl2ImagePackageVersion=$imageVersion"
    "-p:JansetSdl2MixerPackageVersion=$mixerVersion"
    "-p:JansetSdl2TtfPackageVersion=$ttfVersion"
    "-p:JansetSdl2GfxPackageVersion=$gfxVersion"
    "-p:JansetSdl2NetPackageVersion=$netVersion"
) -join ' '
$container = docker create --entrypoint sh janset-binding-generator:latest -c $testCommand
if ($LASTEXITCODE -ne 0) { throw 'Could not create ABI test container.' }
try {
    docker cp "$feed/." "${container}:/feed"
    if ($LASTEXITCODE -ne 0) { throw 'Could not copy package feed.' }
    docker start --attach $container
    $testExit = docker inspect --format '{{.State.ExitCode}}' $container
    if ($LASTEXITCODE -ne 0 -or $testExit -ne '0') { throw 'ABI test container failed.' }
}
finally {
    docker rm $container
}
```

The explicit entrypoint avoids inherited image-command assumptions. Native-platform validation
does not become cross-OS evidence merely because a synthetic view compiled. SDL3 needs its own
catalog, bool/IO/identity/TFM decisions and real native packaging before activation.
