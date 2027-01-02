# Build Host Architecture

Date: 2027-01-02

The [Cake host](../../build/_build/) is target-centric with a contract-centric data layer.
[The target-centric decision](../adr/0002-target-centric-build-host.md) and
[the data-layer decision](../adr/0003-build-host-data-layer.md) record its rationale.

## Cake host and local orchestration

Everything that runs in the pipeline is a Cake target, and can be called locally as well. [`tools.cs`](../../tools.cs) is for local
development: it calls Cake, and may do itself what only local work needs. Local work that enters the pipeline moves to Cake first.
Still outside are the steps in the baseline of the gate below.

A workflow, an action or a script prepares a machine, moves artifacts, passes values to GitHub and calls a command: a Cake target, also
through `tools.cs` where that only forwards it, or a finished tool as it is. A script file is for the place where .NET
cannot run yet. [A gate](../engineering/quality-gates.md#ci) refuses the rest: there it is untyped, untested and runs only on a runner.
`PackForHost` is one chain of targets, because `setup` and the [check of a pull request](../engineering/quality-gates.md#ci) both need the packages of one system.
Day-to-day orchestration lives in `tools.cs`: setup, `ci-sim`, `harvest-linux` and Cake passthrough.
Its code that needs a test stands in [build/tools](../../build/tools/): `tools.cs` includes the file, and the build-host tests compile the same one.
Direct Cake calls are for CI debugging and target discovery. [Quality gates](../engineering/quality-gates.md)
owns commands; [workflow](../engineering/workflow.md#isolated-checkouts) owns checkout restrictions.

## Layout

| Concept | Rule |
|---|---|
| [Targets](../../build/_build/Targets/) | Primary navigation unit; folders use the PascalCase task name with hyphens removed (`Dumpbin-Dependents` → [`DumpbinDependents/`](../../build/_build/Targets/DumpbinDependents/)) |
| Task class | Owns orchestration, input validation, request construction, expected-error reporting and `CakeException` translation |
| Request DTO | Immutable collaborator input when useful; never replaces `RunAsync(BuildContext context)` |
| Target collaborators | Extract named behaviour when complexity, reuse, testing, dependencies or change reasons justify it |
| [Data](../../build/_build/Data/) | Shared contract-owned repositories and adapters |
| [Validation](../../build/_build/Validation/), [Results](../../build/_build/Results/) | Shared validation and typed outcomes |
| [Host](../../build/_build/Host/) | Narrow runtime and host concerns |
| [Tools](../../build/_build/Tools/) | Cake `Tool<TSettings>` wrappers, the sealed `VcpkgBootstrapTool` and `GitCheckout`, which asks Cake.Git for local and committed changes; CMake uses the `Cake.CMake` addin |

New code starts target-local or in one of these named root concepts. There is no catch-all shared
layer, integration layer or host-configuration layer.
[`GenerateBindings/`](../../build/_build/Targets/GenerateBindings/) provides read-only planning, staged generation
and optional non-mutating evidence. Its task resolves typed family profiles, invokes ClangSharp through
the Cake wrapper, runs postprocess in-process and validates before transactional family publication.
[Binding generation](binding-generation.md) owns its ordering and output contract.

## Rules

- Tasks are not pass-through shells. Simple targets keep behaviour inline; larger targets use named collaborators.
- Non-trivial executable targets use a target-named request when collaborators need stable input.
  Trivial, no-op, default and fully inline targets need no request DTO.
- Cake targets model user-visible lifecycle. Do not create pseudo-target chains merely to reduce line counts.
- Use named collaborators rather than default `Pipeline`, `Runner`, `Operation` or `Processor` wrappers.
- `BuildContext` exposes named readonly CLI properties. File-backed state flows through contract-owned
  adapters such as `ManifestRepository` and `VersionFileRepository`.
- Code leaves a target only for a named shared concept with a second real consumer in the same change.
- Keep interfaces for multiple implementations, independent change axes, expensive seams or important
  task contracts. Avoid ceremonial single-implementation interface/class pairs.
- At build boundaries use Cake aliases and addins first, then `Tool<TSettings>`, then named API adapters.
  Check existing Cake aliases, addins and abstractions before wrapping an external tool; state why they do not fit.
  Raw BCL IO or raw process invocation requires a stated review justification.
- Pure policies, algorithms and value objects stay Cake-free when domain values suffice.
- Guardrail IDs belong in reports, logs, test data and documentation mappings. Code names describe behaviour.
- `FrostingLifetime` handles true host setup and teardown, not hidden target manifest or version state.
- [tools.cs](../../tools.cs) stays standalone. It may parse the [manifest](../../build/manifest.json)
  itself but references no build-host internals.
- Prefer immutable records, value objects and pattern matching when they clarify the domain.
- Warning suppressions follow [slop review](../engineering/slop-review.md#suppression-policy).
- Expected failures use `Result<T, TError>`. Multi-check validation uses `ValidationReport` and `ValidationCheck`.
  Avoid OneOf-style result hierarchies.
- Review design against current canon. Do not use [architecture dependency tests](../adr/0002-target-centric-build-host.md#28-retired-abstractions)
  to enforce design preferences. A [guard](../engineering/slop-review.md#gardening) must catch a concrete mistake.

[Coding style](../engineering/coding-style.md) owns private-method, collaborator and
interface decisions. [Testing style](../engineering/testing-style.md) owns fixture data,
filesystem rules and test taxonomy. `ResolveVersionsFromManifestTask` and `ResolveVersionsFromExplicitTask`
show task-owned orchestration without generic pipelines.

## Configuration files

[vcpkg.json](../../vcpkg.json) defines native dependencies and features. The [manifest](../../build/manifest.json)
owns packaging configuration, runtime/triplet/runner mappings, package families, system exclusions and
library metadata. Read its schema version from the file. `PreFlightCheck` validates the cross-file contract.
Runtime entries have no strategy field; triplet names encode the hybrid-static model.

## Native packaging pipeline

The [release workflow](../../.github/workflows/release.yml) expands the runtime matrix from the manifest.

1. **Harvest**, per RID: `BinaryClosureWalker` resolves primary binaries and transitive dependencies
   through dumpbin, ldd or otool, applies manifest system exclusions and checks hybrid-static leak-freeness.
   `LibraryExportPolicy` compares the functions that a library shows with those that the bindings import.
   A library that the tool cannot read and a dependency that does not exist fail the harvest.
   `ArtifactPlanner` plans copies and forwarding libraries for packages under the
   [Unix naming rule](native-build.md#unix-identity-and-visibility). Harvest selects plain files and records each installed source
   name beside its output name, with the forwarder separate. Dependency inspection reads the real file.
   On every platform it requires a successful harvest receipt for the selected library, RID and triplet.
   **NativeSmoke** runs the C harness against the
   vcpkg installation that the payload came from; a full run also compares the installed files with the
   harvested ones, checks vcpkg SPDX hashes where present and verifies the forwarder separately. **ValidateBindingLayouts** compares the generated
   bindings with the native layout that this run measured.
2. **ConsolidateHarvest** merges runtime outputs into the harvest manifest, summary and consolidated licenses
   using stage-replace.
3. **Package** packs each family at its resolved version and validates nuspec shape, payload, licenses and
   cross-family resolvability. **NativeArchives** then writes their libraries into archives with the original names and links.
4. **PackageConsumerSmoke** restores the local packages. It builds and publishes a portable program first,
   then runs a runtime-specific build and publish and a single-file program. It also runs the ABI suite,
   Native AOT and .NET Framework where supported. Executable TFMs come from `$(ExecutableTargetFrameworks)`
   in [build properties](../../Directory.Build.props). [Packaging](packaging-and-release.md#consumer-checks)
   describes what those runs prove.
   [LinuxRuntimeSmoke](../../build/_build/Targets/LinuxRuntimeSmoke/) and [PublishCrossPlatformConsumer](../../build/_build/Targets/PublishCrossPlatformConsumer/)
   publish that project with separate build and restore folders. [DockerRunTool](../../build/_build/Tools/Docker/) mounts the program and packages read-only.
   [RunPublishedConsumer](../../build/_build/Targets/RunPublishedConsumer/) starts Windows outputs with `dotnet` on [each destination](../engineering/quality-gates.md#ci).
   [LinuxDesktopSmoke](../../build/_build/Targets/LinuxDesktopSmoke/) runs the ABI tests that need a real screen and real sound.
5. **PublishStaging** pushes managed/native pairs to GitHub Packages with NuGet.Protocol.
6. **PublishPublic** checks the versions against nuget.org and uploads the packages and their symbols into one private
   staging group there. [Publishing to nuget.org](packaging-and-release.md#publishing-to-nugetorg) owns the steps around it.

`PreFlightCheck` runs before the matrix.
Discover current targets with `--tree`; do not maintain a second target list.
[Packaging and release](packaging-and-release.md) owns the stage validation map and guardrail registry.
