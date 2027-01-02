# Binding Testing

Date: 2027-01-02

Keep generator correctness, compilation, native features, package layout, runtime ABI and friendly
behavior separate. Each needs evidence at its own boundary. Curate tests for binding/package risks;
do not import an upstream test suite wholesale. [ABI policy](../architecture/binding-abi-policy.md)
owns the intended surface; [quality gates](quality-gates.md) owns repository completion commands.

## Validation boundaries

| Boundary | Proof | Main home |
|---|---|---|
| Build-host units | Header/config/stamp contracts, output safeguards, validator integrity, LF and dynapi policies without native runtime | [Build.Tests](../../build/_build.Tests/) |
| Generated compilation | Syntax, files, duplicates, conditional backend shape and library TFMs | [Library projects](../../src/) |
| API review | One reviewed baseline per generated family. The asset of every library framework is rendered as metadata and must give that text, apart from the attributes that only modern .NET knows. The text ends with the function-pointer signatures read from metadata, which the renderer prints as `method`. Import attributes are not rendered. A type-based policy gate checks each asset: no public C long type, imports only in the family class, no frozen alias constant, no function-pointer instance field, explicit layout only on a union | [ApiSnapshot](../../tests/api-snapshot/) |
| Package validation | Every pack of a generated family compares the public API of its framework assets in both directions | [Packaging and release](../architecture/packaging-and-release.md#generated-project-package-validation) |
| ABI runtime | Widths, layouts, pointers, ownership, strings and callbacks against real natives. The release run executes it on every platform in its consumer smoke stage, and `ci-sim` on the local one; win-x86 leaves out .NET 11 ([#229](https://github.com/janset2d/sdl2-cs-bindings/issues/229)) | [AbiTests](../../tests/abi-tests/) |
| Mechanical breadth | Names/exports, enum/flag/macro values, layouts and callback signatures | ABI suite and generator self-tests |
| Native build and smoke | Harvest checks dependency closure; the C harness exercises the installed libraries without C# interop | [Stage responsibilities](../architecture/packaging-and-release.md#stage-routing), [native harness](../../tests/smoke-tests/native-smoke/) |
| Native layout | Compiler sizes, alignments, offsets and enum values from the installed C headers | [Native layout receipt](../../tests/smoke-tests/native-smoke/README.md#native-layout-receipt) |
| Managed layout | Physical storage, union byte images and the results of the translated macros from the six compiled binding assets compared with a native compiler receipt | [LayoutProof](../../tests/layout-proof/) |
| Package consumer smoke | PackageReference restore, native files in the output, P/Invoke and friendly calls | [Package consumer](../../tests/smoke-tests/package-smoke/PackageConsumer.Smoke/) |
| Native AOT | The same stage publishes a small program for .NET 10 and .NET 11 and runs it. The compiler reads every member of the six packages, and a trim or AOT warning fails the publish. win-x86 leaves out .NET 11 for the reason in the ABI row | [Native AOT program](../../tests/smoke-tests/package-smoke/Publish.NativeAot/) |
| .NET Framework publish | On Windows the same stage publishes a program that names `PlatformTarget` or nothing, and starts it from the build output and from the publish folder. win-arm64 takes both forms when the packages hold x64 | [.NET Framework program](../../tests/smoke-tests/package-smoke/Publish.NetFramework/) |
| Linux desktop | Pictures on an X11 and a Wayland screen, OpenGL, Vulkan, every sample out of ALSA and PulseAudio, and text from ibus, with the native packages of the release run | [DesktopDriverTests](../../tests/abi-tests/DesktopDriverTests.cs) run by [LinuxDesktopSmoke](../../build/_build/Targets/LinuxDesktopSmoke/) |
| Manual diagnostics | Visible display/audio/input/backend behavior | Explicit non-CI apps with documented observations |

Compilation does not prove ABI, package landing or lifetime. Export existence does not prove wire
shape. Test totals come from the run, not a copied baseline count. Record all actual skips.
[Developing](developing.md) owns feed preparation and cross-OS rehearsal.

## Coverage and consumer behavior

Prove each binding change; [testing style](testing-style.md#1-a-test-protects-the-product) says which proof stays. Use fast unit tests for translation rules, integration
tests for real tool and library boundaries, and headless functional tests for what callers observe.
A check that could pass without checking needs its own negative control: a missing declaration, a wrong
offset or a bad input must fail for the expected reason. Derive expected values independently of the generator under test.

Report coverage against the question it answers:

- **Maintained logic:** aim for high line and branch coverage of the generator, validators and
  managed helpers. Review missed error paths and cleanup. Identify the assemblies, suites and
  generated code included. Combine hits only for matching binaries and coverage points.
- **API and ABI:** compare the expected declarations, exports, values and layouts with the
  observed inventory. Account for exclusions and missing entries. A managed line count cannot
  tell which native imports were called or whether their signatures were correct.
- **Runtime behavior:** record the RID, process architecture, loaded asset, executed cases and
  skips. A skipped or unrun case leaves a gap even if the suite passes. For release evidence,
  pair the native measurements and managed results from the same revision and run.

For friendly overloads, compile representative consumer calls against the built assets. Check
which overload wins, including mixed string and UTF-8 arguments, and why invalid calls fail.
Verify exact bytes, null versus empty, termination and lifetime at runtime. Track a call without
`unsafe` for each public function against the [release requirement](../architecture/binding-abi-policy.md#binding-tier-and-friendly-tier).
Measure managed allocations on warmed calls with prepared inputs. Report copies, native allocations
and throughput separately when measured.

## Unit and snapshot discipline

Use [testing style](testing-style.md) for build-host fixtures and filesystem boundaries. Ordinary
unit/refactor feedback stays native-free: no mandatory Docker, libclang or vcpkg. Retained host
contracts have direct tests; their dormant state is not proof that production consumes them.

Commit reviewed .verified baselines, never .received output. Normalize generated snapshots to LF.
Keep API snapshots independent of runtime ABI runs. The snapshot runner targets the tooling framework
and reads each family asset from the path its build reports. A fidelity fixture proves that a changed
callback convention or signature changes the function-pointer list while the rendered API stays equal. A topology refactor needs a red safety gate
for the deterministic file set (relative path, ordinal order, content) and orchestration effects
(logs, emitted names and ordering), using substitute expensive boundaries where possible.
Small header fixtures drive parser/model policy: C long signed/unsigned inputs and returns,
boolean storage, wchar pointers, typedef/tag canonicalization, callbacks, fixed arrays/anonymous
unions, macro taxonomy/staleness, required umbrella declarations and platform subtraction.
Real generated-tree inventory hashes supplement these fixtures; they do not make the default
unit run require native setup. Add an opt-in lane only through an explicitly designed contract.

## ABI-suite boundary

One project holds the ABI runtime tests; do not split it by subsystem or by framework. .NET Framework marshals function pointers on its
own path, so the suite also runs on `net472`, in a 64-bit and in a 32-bit process. It references the
Core, Image, Mixer, Ttf, Gfx and Net projects in the tree and restores their matching native packages from the local feed.
It provides evidence about the generated code alongside the package-first consumer checks. Upstream clones are
reference-only and never runtime test dependencies. Copy selected assets with provenance and license.

Default tests are deterministic and headless. Pure scalar/struct/string cases, tiny files, isolated
temp files and capability-probed dummy video/audio/software rendering can qualify. Real display,
speakers, hardware input/haptics/sensors, external network and real graphics backends do not. A default run
may try a graphics backend in a child process; its success never depends on one.
Clipboard/focus/backend-sensitive tests need an explicitly proven capability lane, not a default
failure on a host without the feature. On Linux the [`linux-desktop` job](quality-gates.md#ci) is that lane: its own tests are `[Explicit]`,
so a run without a filter leaves them out, and there a missing server fails the run. Reusable skip attributes make absence visible; early return
does not count as passing evidence.

The real-native OpenGL context, Metal view and Vulkan surface cases each run on the main thread
of a child process started from the ABI test executable. macOS AppKit requires that thread for
video initialization. A module initializer selects the child case from its sole
`graphics-case:<name>` argument before SDL initialization. Ordinary invocations discover and run
tests regardless of the inherited environment. The test runner checks the reported values and
records specific capability absences, including an unsupported OS, an unavailable loader, driver or
device, a Vulkan installation without the window system's surface extension, a display without a
matching GLX visual, and a video driver that lacks the requested graphics backend. SDL setup skips
are classified from SDL's message. An EGL or Vulkan portability library may be missing or unusable
when SDL reports that it could not load it. Skips due to SDL setup errors or an incompatible Vulkan
driver include the configured `SDL_VIDEODRIVER` value when it is nonempty. Unexpected SDL setup
errors fail with SDL's diagnostic. A crash, timeout or invalid report fails the test. A skipped graphics case never counts as evidence.
A lane claiming graphics coverage records which named cases executed successfully.

Use native create/free and open/close pairs; verify out/ref data, UTF-8 paths, event unions, scalar
widths, flags and Modern/Compat calls. Callback tests prove calling convention, parameter shape,
rooting/registration lifetime and cleanup. Use deterministic state assertions rather than timing
as the oracle. A randomized race does not replace a controlled case. Record the exported prologues
of the preformatted functions when natives change; on SysV x86-64 `al` may only be compared with zero.

### Infrastructure, categories and parallelism

Read exact category names from
[AbiCategories](../../tests/abi-tests/Infrastructure/Classification/AbiCategories.cs)
and scheduling keys from
[AbiParallelKeys](../../tests/abi-tests/Infrastructure/Classification/AbiParallelKeys.cs).
Category describes behavior;
validation boundary describes where the proof runs. Subsystem tags are a separate dimension.

Pure tests may run in parallel. Tests mutating shared SDL process state use the applicable shared
key; related hint/subsystem state must not be split into falsely independent groups. Do not serialize
the assembly to hide ordering bugs. Use the existing first-use/runtime/scopes helpers and deterministic
cleanup. Parameterized matrices suit math, rects, pixels, strings and constants; ownership, callbacks
and multi-call workflows often need bespoke tests.

Before broad ports, use the shared
[infrastructure](../../tests/abi-tests/Infrastructure/): assertions,
UTF-8/error helpers, asset catalog/temp directories, runtime probes, scopes, callback bridge and
driver skip attributes. Header/subsystem workers may run independently only when they need no shared
infrastructure edits. Their brief names exact upstream/generated inputs, destination, category/key
policy and verify command; the coordinator integrates and runs the full affected suite.

### Upstream traceability and actual layout

The native layout receipt ties the compiler measurements to the RID, the commit of the measured
sources and the installed headers. Before it is written, the target checks that the installation holds
the harvested library bytes and, where vcpkg supplies SPDX records, that the measured headers and those
libraries match them. The byte comparison cannot identify the harvest run that
copied those files. The compiler command describes the measurement unit. The pinned ClangSharp reader compares row kinds,
member and enumerator names in both directions, including union arms that share an offset.
`ABSENT` names a member that the header has on another system only, and the comparison leaves out nothing else.
Its inventory test follows canonical record types through aliases and arrays. It rejects
`SDL_GUID` and `SDL_JoystickGUID` embedded by value because their standalone alignment
exception cannot establish the layout of a containing record.

`LayoutProof` runs without native packages. It uses CLR storage addresses for fields, fixed-array
elements, adjacent records and each arm of an explicit union. It checks the declared type of
every message-box color slot. Equal size and stride alone cannot prove element type.

For [audio conversion](../architecture/binding-abi-policy.md#audio-conversion-records),
compare the view's declared native extent, stride and alignment with the C receipt, not the
owner's capacity or the pointer marker's CLR layout. The [shared byte probe](../../tests/abi-tests/Infrastructure/Sdl/AudioCvtProbe.cs)
locates actual writes, checks reads in the next record and measures all ten typed slots.
The ABI tests exercise invalid and partially initialized builds, a missing buffer, resampling
and alias visibility through a native filter followed by two managed callbacks.

The assembly scan also checks nested value types, including those unreachable from the
measured fields. It accounts for
compiler-generated fixed buffers and static data separately. Fixed-buffer probes address the
actual `FixedElementField` on the owner, verify its type and start, and check the element count
against the backing extent. `System.Guid` is a byte projection, not a fixed buffer.
The scan decodes method and field signatures in all six assemblies. It rejects by-value
`SDL_iconv_t` and `SDL_AudioCVTNative` uses, including private imports and callbacks accessed through pointer slots.

The test compares keyed measurements in both directions, including enum widths and enumerator
bit patterns. It classifies the raw `SDL_JoystickGUID` alignment difference as the `System.Guid`
substitution, the only accepted difference. It requires producer inputs that match the receipt commit.

After `NativeSmoke`, one command compares every asset the RID can run:

```pwsh
dotnet run --file tools.cs -- build --target ValidateBindingLayouts --rid win-x64
```

One build gives each asset its own runner, references and intermediate files. The target provisions
the x86 runtimes for win-x86 and runs each runner without rebuilding. A failed comparison, a missing
result or a result for a different asset fails the target. Pull requests run `LayoutComparisonTests`
without a native receipt. The target runs every framework before
reporting. The [release workflow](../../.github/workflows/release.yml) runs it in a job of its own, with the receipt that
`NativeSmoke` uploaded in the same run, so the measurements and the managed assets come from one commit and
run. The run keeps the receipt as `binding-layout-<rid>`, and the results with it as `binding-layout-results-<rid>`. A local run compares
whatever receipt is on disk; read the commit in the result before citing it.

To compare one asset directly, pass an absolute native receipt path and the process architecture. Select
the asset with `LayoutAssetFramework`. The runner targets the selected executable framework and hosts
`netstandard2.0` on `net11.0`.

```pwsh
$receipt = (Resolve-Path artifacts/binding-layout/win-x64/native.json).Path
dotnet test --project tests/layout-proof/LayoutProof.csproj -c Release -p:LayoutAssetFramework=net11.0 --test-parameter "native-receipt=$receipt" --test-parameter expected-architecture=x64
```

The runner removes the previous `<asset-framework>.json` beside the receipt before reading input.
It rejects duplicate member paths and publishes a complete result by renaming a temporary file.
Save the result before another run for the same asset and directory. The result records
the receipt commit, producer match flag, receipt and loaded-asset SHA-256 digests, runtime identity,
observed differences and named case outcomes. A producer match refers to the receipt's own
commit. It does not prove the managed build came from the same commit or run.

Restore the selected asset before cleaning and rebuilding when switching asset or process
architecture. For .NET Framework x86 build
with `-p:Platform=x86`. For .NET x86 invoke the
built test DLL with the matching x86 dotnet host.

A case that may end the process, such as the guarded buffers, runs in a child process. Its error output names each function
before the call. An access violation behind the last name says that this function left its buffer; a managed exception is a fault of
the case itself. The case takes the functions from `friendly_forms` in the manifest, so a new one needs no entry, unless it
wants an argument that the case cannot make or takes pixels.

The ABI suite exercises both directions of the GUID substitution through the joystick API using
independent fixed inputs. The animation case loads, visits and frees a two-frame Image GIF and
checks both native frame pointers, pixels and delays in order.

Every upstream-derived test records its source file and case using UpstreamSdlTest metadata;
the C# name describes behavior idiomatically. Port headless-safe behavior only when it maps to a
managed risk and its fixture/license story is clean. Add header-owned coverage where upstream
automation does not exercise generated names, widths, layouts, callback shapes or macro helpers.

The Core dummy-video test passes a named window flag and checks it in the typed return.
[TypedEnumAbiTests.cs](../../tests/abi-tests/TypedEnumAbiTests.cs)
passes a pixel-format enum to Core and reads the renderer flags written by SDL into a struct field.
It passes named codec flags to Image and Mixer and verifies their enum returns and zero-mask queries.
The cases use headless software rendering and local codec libraries, the shared SDL state key, and
the native destroy/free or init/quit pairs for cleanup.

The [ABI suite](../../tests/abi-tests/) keeps binding-specific
tests at its root, [upstream cases](../../tests/abi-tests/Upstream/)
and [fixtures](../../tests/abi-tests/TestAssets/) in the same
project. Read actual TFMs and references from
[AbiTests.csproj](../../tests/abi-tests/AbiTests.csproj).
Run the MTP project form:

```pwsh
dotnet test --project tests/abi-tests/AbiTests.csproj -c Release
```

Focused runs use verified TUnit `--treenode-filter` expressions, not VSTest `--filter`.
[Maintenance](binding-generator-maintenance.md) owns self-tests, generation and baked-image runtime
commands. [Quality gates](quality-gates.md) owns the static checks.

## Native and package smoke

Keep both checks headless. Use the [C harness](../../tests/smoke-tests/native-smoke/README.md#what-it-tests)
to isolate native build failures. To claim that a particular payload ran, identify the libraries
the process loaded. Matching files on disk alone cannot establish that. Exercise the shipping path
through package restore, build or publish, and calls from a consumer.

Reuse small, licensed fixtures across these checks where they exercise the same behavior.
Assert observable results: decoder registration does not prove decoding, and a successful
draw can leave the entire target unchanged. For example, check distinct foreground and background
pixels, then draw off-screen on a cleared target and verify it stays clear.

| Family | Representative proof |
|---|---|
| Core | Init/quit, version/error, UTF-8 RWops path, BMP/WAV load, surface create/free |
| Image | Intended decoder/init bits and tiny PNG/JPEG/WebP/TIFF/AVIF loads; dimensions and appropriate pixel checks |
| Mixer | Decoder/init behavior, dummy audio open/close, known WAV samples and agreed codec loads; no audible playback requirement |
| Ttf | Clean-license tiny font open, render to nonempty surface, close/free |
| Gfx | Primitive call plus actual software-target pixel mutation |
| Net | TCP and UDP over the loopback address; no external network dependency |

These are test-design targets, not a claim that every case is implemented. A missing
case belongs in an [issue](workflow.md#where-work-stands). Package scope is governed by
[packaging canon](../architecture/packaging-and-release.md#release-scope-requirements),
not by creating private smoke arrangements for individual changes.

## Asset policy and manual diagnostics

Keep fixtures tiny, deterministic and test-owned. Prefer generated files with reproducible commands,
but commit outputs so CI does not need media tools. Imported fixtures retain source ref, license
and provenance. Root branding assets are not smoke fixtures. Use per-test temp directories with
cleanup for writes. Lossless formats can use exact pixels; lossy formats need dimensions/metadata
or justified tolerance. Codec/MIDI-specific hard gates require a settled native runtime contract.
`red-green.gif` is a locally constructed 66-byte GIF89a with a two-color global palette and two
single-pixel image blocks with delays of 10 and 20 centiseconds.

Manual apps are small, direct and nonblocking for CI. Document expected observations for window,
renderer, image/font viewing, audio/mixer playback, sprite/FPS stress, input/haptic inspection and
optional graphics or local-network experiments. Use packages when validating released shape.
Samples teach consumers; manual diagnostics gather human evidence. Do not confuse either with
automated integrity gates.

## Promotion/refactor evidence

Use the lightest gate that answers the risk, without dropping another boundary's protection:
generator/self-test and header fixtures for translation; compile/API snapshots for binding shape;
pattern tests plus string/path/resource smoke for friendly APIs; project build/stamp tests and
package-first smoke for production promotion; platform layout, duplicate Core-type and symbol proof
for satellites/SysWM; native/package smoke plus provenance for fixture expansion; independent SDL3
policy and runtime proof for that family.

[Generation](../architecture/binding-generation.md#promotion-evidence-gates) owns the complete promotion
gate list. [Output review](binding-output-review.md) owns upstream/peer reconciliation. Do not block a
native-free refactor on unrelated deep-smoke expansion, or declare a public release proven by compile
success alone.
