# Packaging and Release

Date: 2027-01-02

## Package and version contract

[ADR-0001](../adr/0001-d3seg-and-package-first.md) owns D-3seg, family-lock, dependency ranges and
the package-first consumer contract. One family is a managed package and a `.Native` package at
the same version. Consumers reference the managed package; native assets arrive transitively.
The managed package also carries the XML file with SDL's documentation for each framework, and `THIRD-PARTY-NOTICES.txt`.
Use the [manifest](../../build/manifest.json) for concrete families, library metadata and runtime mappings.
Read TFMs and package metadata from [build properties](../../Directory.Build.props).

Native payloads come from [the native pipeline](native-build.md), not source-tree fallback files.
Every platform uses plain files under `runtimes/<rid>/native/`. Pack stamps the files at pack
time so an update can replace older files even when vcpkg reused cached builds. The package
validator checks the ZIP entries against the pack interval, allowing for ZIP's two-second precision.
The [shared targets](../../src/native/_shared/Janset.SDL2.Native.Common.targets) select DLLs for
.NET Framework on Windows, refuse a mix with preview.1 on every platform and warn on a framework that we do not support.
That warning repeats the lowest versions of the framework list in the build properties; change both together.
Both the package wrapper and shared targets must ship. Build assets must remain visible through
the managed-to-native dependency, including for .NET Framework consumers.

## Guardrail principles

Fail early and explicitly. Run cross-cutting input checks before the matrix, package checks at pack,
and consumer checks against actual packages. A critical invariant gets a second check at another boundary
only where that one detects a different failure; name it. Report the offending input and value; never silently skip a failed check.

### Stage routing

| Stage | Responsibility | Implementation |
|---|---|---|
| PreFlight | Manifest/project/overlay coherence and version reachability | [PreFlightCheckTask](../../build/_build/Targets/PreFlightCheck/PreFlightCheckTask.cs) |
| Harvest | Binary closure, static-dependency leaks, exports, primary output | [HarvestTask](../../build/_build/Targets/Harvest/HarvestTask.cs) |
| NativeSmoke | OS-level native loading and initialization | [NativeSmoke](../../build/_build/Targets/NativeSmoke/) |
| Glibc floor | On Linux, refuse a harvested library that needs a newer glibc than .NET itself | [VerifyGlibcFloorTask](../../build/_build/Targets/VerifyGlibcFloor/VerifyGlibcFloorTask.cs) |
| Binding layouts | Compare the generated bindings with the native layout measured in the same run | [ValidateBindingLayoutsTask](../../build/_build/Targets/ValidateBindingLayouts/ValidateBindingLayoutsTask.cs) |
| Consolidation | Replace each receipt and the license tree separately. Restore the previous result if the move fails, or keep the backup if restoration fails. | [ConsolidateHarvestTask](../../build/_build/Targets/ConsolidateHarvest/ConsolidateHarvestTask.cs) |
| Pack | Prepare metadata, pack both family members, validate output | [PackageTask](../../build/_build/Targets/Package/PackageTask.cs) |
| Native archives | Offer the libraries of the packages to programs outside of .NET | [NativeArchivesTask](../../build/_build/Targets/NativeArchives/NativeArchivesTask.cs) |
| ConsumerSmoke | Restore and run packaged interop for executable TFMs, then the ABI suite with the packed native libraries and programs published with native AOT and for .NET Framework | [PackageConsumerSmoke](../../build/_build/Targets/PackageConsumerSmoke/) |
| Published consumers | Test Windows outputs on Linux and macOS and one self-contained publish on old and new glibc | [Build targets](build-host.md#native-packaging-pipeline) |
| Linux desktop | Run the ABI tests that need a real screen and real sound; informs, and holds no publish back | [LinuxDesktopSmoke](../../build/_build/Targets/LinuxDesktopSmoke/) |
| Staging | Push coherent family pairs; refuse local-suffix packages | [PublishStagingTask](../../build/_build/Targets/PublishStaging/PublishStagingTask.cs) |
| Public | Refuse a version that may not go to nuget.org, then fill one private staging group there | [PublishPublicTask](../../build/_build/Targets/PublishPublic/PublishPublicTask.cs) |

### Preflight registry

Each row names the current enforcement owner, not a proposed class.
New IDs continue after the highest ID ever assigned; IDs are never reused.

| ID | Invariant | Owner |
|---|---|---|
| G6 | Canonical managed/native package IDs | [CsprojPackContractValidator](../../build/_build/Validation/Manifest/CsprojPackContractValidator.cs) |
| G7 | Native project reference resolves to the manifest project | [CsprojPackContractValidator](../../build/_build/Validation/Manifest/CsprojPackContractValidator.cs) |
| G14 | Root override and library upstream version agree | [VersionConsistencyValidator](../../build/_build/Validation/Manifest/VersionConsistencyValidator.cs) |
| G15 | Root override and library port-version agree | [VersionConsistencyValidator](../../build/_build/Validation/Manifest/VersionConsistencyValidator.cs) |
| G16 | Runtime uses an existing hybrid overlay triplet | [HybridStaticOverlayValidator](../../build/_build/Validation/Packaging/HybridStaticOverlayValidator.cs) |
| G17 | Family dependencies reference existing family identifiers | [CsprojPackContractValidator](../../build/_build/Validation/Manifest/CsprojPackContractValidator.cs) |
| G18 | Family library reference exists | [CsprojPackContractValidator](../../build/_build/Validation/Manifest/CsprojPackContractValidator.cs) |
| G49 | Exactly one core library matches packaging core identity | [CoreLibraryIdentityValidator](../../build/_build/Validation/Manifest/CoreLibraryIdentityValidator.cs) |
| G54 | Resolved family major/minor matches its upstream major/minor, and the version has no fourth part | [UpstreamVersionAlignmentValidator](../../build/_build/Validation/Versioning/UpstreamVersionAlignmentValidator.cs) |
| G58 | Every cross-family dependency is in the resolved invocation | [CrossFamilyDependencyResolvabilityValidator](../../build/_build/Validation/Versioning/CrossFamilyDependencyResolvabilityValidator.cs), repeated by PackageTask |
| G59 | Family names match lowercase `sdl<major>-<role>` conventions | [ManifestFamilyNameInvariantValidator](../../build/_build/Validation/Manifest/ManifestFamilyNameInvariantValidator.cs) |
| G60 | Every overlay version and port-version matches upstream at the pinned submodule commit | [OverlayPortVersionCoherenceValidator](../../build/_build/Validation/Vcpkg/OverlayPortVersionCoherenceValidator.cs) |
| G61 | Generation families and order are unique and complete; identities, headers, sensitive inventory, views/macros and required declaration names are coherent; RSP/shim/project paths stay inside the repository and exist; enabled validator IDs match production registrations | [BindingGenerationManifestValidator](../../build/_build/Validation/BindingGeneration/BindingGenerationManifestValidator.cs), using [ValidatorIdIntegrityCheck](../../build/_build/Validation/BindingGeneration/ValidatorIdIntegrityCheck.cs) |
| G62 | Committed generation stamps and generated inventories are fresh before the release matrix; unavailable header content is reported, not treated as matched | Separate PreFlight workflow step in [release.yml](../../.github/workflows/release.yml), using [GeneratedStampValidator](../../build/_build/Validation/BindingGeneration/GeneratedStampValidator.cs) |

### Harvest, consolidation and package registry

| ID | Invariant | Owner |
|---|---|---|
| G12 | Each central PackageReference has a matching central version | NuGet restore |
| G13 | Manifest parses into the required typed configuration, with a supported schema and no unknown generation-object keys | [ManifestRepository](../../build/_build/Data/Manifest/ManifestRepository.cs) |
| G19 | No non-system transitive shared-library leaks | [HybridStaticLeakValidator](../../build/_build/Validation/Harvesting/HybridStaticLeakValidator.cs) |
| G21 | Within-family bare minimum range; cross-family lower bound at the other family's own version of this run; visible build assets | [PackageOutputValidator](../../build/_build/Validation/Packaging/PackageOutputValidator.cs) |
| G22 | Dependency groups agree across all TFMs resolved from the project; only .NET Standard and .NET Framework may add the packages that carry `Span<T>` | [PackageOutputValidator](../../build/_build/Validation/Packaging/PackageOutputValidator.cs) |
| G23 | Managed/native versions match byte-for-byte | [PackageOutputValidator](../../build/_build/Validation/Packaging/PackageOutputValidator.cs) |
| G25 | The symbol package contains a nuspec. Each evaluated framework has exactly one managed DLL and one external portable PDB under its package name, with matching GUID and stamp. Extra DLLs or PDBs fail. | [PackageOutputValidator](../../build/_build/Validation/Packaging/PackageOutputValidator.cs) |
| G26 | Both packages record the expected commit and carry the local changes notice exactly once at the end of their descriptions when needed, otherwise omit it | [PackageOutputValidator](../../build/_build/Validation/Packaging/PackageOutputValidator.cs) |
| G27 | ID, version, authors, license and icon match project metadata | [PackageOutputValidator](../../build/_build/Validation/Packaging/PackageOutputValidator.cs) |
| G46 | Native pack requires an external payload source | `_GuardAgainstEmptyNativePayload` in [source targets](../../src/Directory.Build.targets) |
| G47 | Native package contains its wrapper and common consumer targets | [PackageOutputValidator](../../build/_build/Validation/Packaging/PackageOutputValidator.cs) |
| G48 | Releases require successful receipts for exactly the manifest RIDs. Every pack contains exactly the successful receipts' plain files, including forwarders, with matching SHA-512 hashes and pack timestamps. | [PackageOutputValidator](../../build/_build/Validation/Packaging/PackageOutputValidator.cs) |
| G50 | Harvest produces at least one primary binary for each selected library/RID | [HarvestTask](../../build/_build/Targets/Harvest/HarvestTask.cs) |
| G51 | Native package contains every license that the harvest consolidated, the library's own among them | [PackageOutputValidator](../../build/_build/Validation/Packaging/PackageOutputValidator.cs) |
| G52 | Pre-pack checks actual runtimes and consolidated licenses, not the parent license directory | [PackageFamilyPacker](../../build/_build/Targets/Package/Services/PackageFamilyPacker.cs) and [HarvestReadinessValidator](../../build/_build/Validation/Packaging/HarvestReadinessValidator.cs) |
| G53 | Each receipt and license tree has its own backup during replacement. Malformed, duplicate or conflicting receipts and per-library failures stop consolidation. Failure to delete a backup after a successful move only warns. The next harvest removes leftover backups for that library. | [ConsolidateHarvestTask](../../build/_build/Targets/ConsolidateHarvest/ConsolidateHarvestTask.cs), [StagedArtifactSwapper](../../build/_build/Targets/ConsolidateHarvest/Services/StagedArtifactSwapper.cs), [HarvestStatusRepository](../../build/_build/Data/Harvest/HarvestStatusRepository.cs), [HarvestTask](../../build/_build/Targets/Harvest/HarvestTask.cs) |
| G55 | Exactly one root metadata entry, ignoring case. Its JSON has no unknown fields or duplicate keys and matches the family, upstream version, build commit, source state, triplets and runtime fingerprints. Triplet order is immaterial; blank or repeated entries fail. | [NativePackageMetadataValidator](../../build/_build/Validation/Packaging/NativePackageMetadataValidator.cs) |
| G56 | Satellite dependency has the explicit next-upstream-major exclusive upper bound | [SatelliteUpperBoundValidator](../../build/_build/Validation/Packaging/SatelliteUpperBoundValidator.cs) |
| G57 | README marker block matches manifest-driven generation | [ReadmeMappingTableValidator](../../build/_build/Validation/Packaging/ReadmeMappingTableValidator.cs) |
| G63 | Every harvest leg checks stamps against the installed header tree of its RID and refuses unavailable header evidence | Required-header check after vcpkg setup and Cake host download in [release.yml](../../.github/workflows/release.yml), using [GeneratedStampValidator](../../build/_build/Validation/BindingGeneration/GeneratedStampValidator.cs) |
| G64 | Package refuses stale/missing generation stamps before README updates, output creation, metadata generation or pack | [PackageTask](../../build/_build/Targets/Package/PackageTask.cs), using [GeneratedStampValidator](../../build/_build/Validation/BindingGeneration/GeneratedStampValidator.cs) |
| G65 | A version for nuget.org has the label `preview.N`, `rc.N` or none | [PublicVersionPolicy](../../build/_build/Targets/PublishPublic/Services/PublicVersionPolicy.cs) |
| G66 | nuget.org holds neither the version nor a higher one of its major/minor line, unlisted versions included | [PublicVersionPolicy](../../build/_build/Targets/PublishPublic/Services/PublicVersionPolicy.cs) |
| G67 | Both feeds wait for the consumer matrix, Windows outputs, Linux containers and the layout comparison and take the packages they tested by artifact ID | [release.yml](../../.github/workflows/release.yml), held by [PipelineStepsGateTests](../../build/_build.Tests/Integration/QualityGates/PipelineStepsGateTests.cs) |
| G68 | A native library has every function that the bindings import, each import calls the function that it is named after, and no foreign function is visible | [LibraryExportPolicy](../../build/_build/Validation/Harvesting/LibraryExportPolicy.cs) |
| G69 | No run that a bot started or repeated reaches nuget.org. A program with a person's token looks like that person | `check-inputs` and `publish-public` in [release.yml](../../.github/workflows/release.yml), held by [PipelineStepsGateTests](../../build/_build.Tests/Integration/QualityGates/PipelineStepsGateTests.cs) |

Native payload-only projects do not generate symbol packages; G25 covers the managed member.
The native metadata file preserves exact upstream patch and port-version separately from D-3seg.
For each packaged RID it records the vcpkg package ABI, features, each direct dependency with its triplet and ABI,
the C compiler name and version, and the file inventory. Even locally, Harvest requires a detection log whose
combined C and C++ compiler hash matches the installed port's ABI record. A missing dependency list in
vcpkg output or `[]` means no dependencies; an explicit `null` is invalid. Harvest and Pack require `port:triplet`,
each part made of lowercase ASCII letters, digits or hyphens. A build tool can have the host triplet.
Consolidation and Pack require one to four dot-separated numbers for the compiler version and 64 hexadecimal digits for each dependency ABI.
`source_commit` records Git HEAD at harvest for each RID; `build_commit` records HEAD at pack time.
Neither identifies where a cached binary was built. Harvest records `source_changed` per RID.
Staged and unstaged edits, nonignored untracked files and moved submodules count. `harvest-linux` carries the caller's state into its detached checkout.
Pack captures HEAD and checkout status once before updating the README. The root `source_changed` is true if that checkout or any included harvest has changes or unknown status.
Local packs then add “This package includes local changes.” to both descriptions and keep the requested version.
The release workflow sets `JANSET_RELEASE_COMMIT` even for rehearsals. Pack requires a clean checkout and explicitly clean harvests at that commit.
The package ABI identifies build inputs. SHA-512 identifies the delivered
bytes, including any forwarder. Each installed symbolic link names its immediate relative target.
Its schema is owned by [NativePackageMetadataDocument](../../build/_build/Data/NativePackageMetadata/NativePackageMetadataDocument.cs).

Consolidation skips a library if `rid-status` is missing or contains no JSON files. A JSON `null` receipt
stops consolidation and the error names the file, even when other receipts are valid. Consolidation reads each
receipt once and checks each RID and triplet against the manifest. For successful receipts it also checks the
upstream version and port revision against the manifest, plus compiler, dependencies, package ABI, source commit, features and file inventory. Pack repeats these checks.
Consolidation reports input failures across libraries together. It starts staging, cleaning temporary files
and replacing outputs only after every library's receipts pass. A later write failure leaves earlier replacements intact.

`AllowEmptyNativePayload=true` is the explicit, loudly reported opt-in for deliberate empty native
shape checks. It is not a production pack path. Normal packs pass `NativePayloadSource` from harvest.
Do not add another bypass to make an invalid payload pass.

### Consumer checks

The [package programs](../../tests/smoke-tests/package-smoke/) compare SHA-256 hashes of loaded
files with native entries in the packages of the run. They read the module list on Windows,
`/proc/self/maps` on Linux and dyld's image list on macOS before opening handles to probe paths.
An extra Core fails the comparison. Each satellite causes an error that Core must see on the same
thread after clearing the error. Net also reads an error set by Core.

A private earlier version has different native bytes and older timestamps. Publishing the current
version into its folder must load the current files. Comparing the earlier run with the current
Core must fail. A file from another package must keep its bytes through build and publish, with
and without a runtime identifier.

On the default framework, both layouts run before and after an in-place upgrade and again after a second publish.
An isolated `dotnet test` project reaches Image through a class library. The test checks its process architecture
against the requested runtime and compares the loaded Image and Core files with this run's packages.

The preview.1 targets can delete a whole native directory. The new guard detects their
`_JansetSdlNativePayload` items and names the older packages before either cleanup can run.
New items and targets have separate names so a later import cannot replace them. On purpose, no test covers the guard.
Whoever changes [the consumer targets](../../src/native/_shared/Janset.SDL2.Native.Common.targets) tries two mixes by hand:
Core of preview.1 from nuget.org with new satellites, and new Core with satellites of preview.1. NuGet refuses a Core
below the version that a satellite asks for; `-p:NoWarn=NU1605` lets it restore. Local and CI versions sort below
preview.1. Build, publish and publish without build must all fail with `JANSET_SDL_NATIVE_MIX` and leave a file of
another package in the output intact.
See [the upgrade instructions](../../README.md#platform-support) for the one-time change of output folders.

### Generated-project package validation

Each pack of a generated family runs the .NET SDK's package validation in strict mode.
[Janset.PackageValidation.props](../../build/msbuild/Janset.PackageValidation.props) holds the setting. Each `lib/`
asset is compared in both directions with its nearest compatible asset: netstandard2.0 with net472 and
net10.0, net10.0 with net11.0. A difference fails the pack with the member and both assets.
A [test](../../build/_build.Tests/Integration/PackageValidation/PackageValidationTests.cs) packs a small library
with the same file and reads the setting back from every family project, because a setting that stopped
working would pass in silence. The pull request check also compares the assemblies in each package with the
framework list: one of the family for each framework, and no other.

The same pack compares each family with its last public version, which that file names. A removed member, a changed signature or a renamed parameter
fails it, unless `CompatibilitySuppressions.xml` beside the project lists it; so does an entry that nothing needs. Only an approved break with its way to
move in the changelog gets one. The reviewed API text, not this pack, holds changed constants, default values and the order of fields.

One rule is off in every pack: `CP0008`, interfaces that a type has on one framework only. Every enum has
`System.ISpanFormattable` on .NET 6 and later, through `System.Enum`; C# cannot give an enum another one. The
reviewed API text shows the interfaces of records, handles and classes and is compared with every framework.

## Operational principles

Release preflight runs its stamp check separately from PreFlightCheck. Local setup remains able to
provision headers with stale stamps; only Package refuses stale output. The
[generation contract](binding-generation.md#generation-stamp-contract) owns freshness and headerless semantics.
PackageTask packs a family pair at one resolved version;
post-pack validation independently compares the two emitted versions. The
[release workflow](../../.github/workflows/release.yml) owns stage dependencies and orchestration.
Resolved version mappings are produced by
[ResolveVersionsFromManifest](../../build/_build/Targets/ResolveVersionsFromManifest/) or
[ResolveVersionsFromExplicit](../../build/_build/Targets/ResolveVersionsFromExplicit/).
Stage targets consume them through `--versions-file`, not a tag-trigger assumption.

### Release scope requirements

G58 requires dependencies in the same invocation; it does not query a feed to satisfy missing Core.
[PackageConsumerSmokeTask](../../build/_build/Targets/PackageConsumerSmoke/PackageConsumerSmokeTask.cs)
requires all concrete manifest families or no family selection. A structurally valid partial pack
does not establish that partial-scope consumer smoke is supported.
A limitation of the release and a proposal to relax one belong in an
[issue](../engineering/workflow.md#where-work-stands). The registries above describe implemented checks only.

## Versioning and labels

Apply [ADR-0001](../adr/0001-d3seg-and-package-first.md), including its rule for a separate ADR when
a managed-only breaking change needs a transition plan. The brand's v1.0 launch is not a package
version reset. Package versions remain anchored to their upstream major/minor line.

| Distribution | Label | Feed |
|---|---|---|
| Local rehearsal | `-local.<timestamp>` | Local folder feed; never pushed (`PublishStaging` refuses it) |
| Internal CI wave | `-ci.<run-id>.<attempt>` | GitHub Packages |
| Public preview | `-preview.N`, incremented per wave | nuget.org |
| Release candidate | `-rc.N`, incremented per wave | nuget.org |
| Stable | No prerelease suffix | nuget.org |

Skip an alpha label: internal builds already serve the untrusted-development role. Public previews
are expected to work even though their API may still move. Never promote merely because time passed.

## Publishing to GitHub Packages

After a green CI run of `master`, a last job asks [PackagesChanged](../../build/_build/Targets/PackagesChanged/) whether the packages differ from the newest
complete internal set. If so, a second one dispatches the release workflow for GitHub Packages and for the commit that CI tested. A run that failed or was
replaced published nothing, so the next green CI still sees its change. The target holds the list of files that count. The code of the build host
is not on it: when only that changes a package, the change goes along with the next set. Such runs wait in a group of
their own, where only the newest stays, and the workflow refuses them for nuget.org and for another commit. No set is deleted.

Whoever dispatches one by hand makes the same check of the CI run as for [a wave for nuget.org](#each-wave).

A push in progress can finish after cancellation. If every file was confirmed, the wave is complete even though
the run was cancelled. If no upload started, this run used no versions.

If the message names an unconfirmed file, check whether it arrived on GitHub Packages. Leave uploaded versions
in place. For an incomplete wave, start a new run with a new [internal suffix](#versioning-and-labels) for the
whole wave. Repeating a push with the old version fails on duplicates.

## Publishing to nuget.org

A version on nuget.org can be unlisted but never replaced. So the release workflow does not publish: it fills a
[staging group](../../GLOSSARY.md), and only a person who presses **Promote group** on nuget.org makes the packages public
([announcement](https://devblogs.microsoft.com/dotnet/nuget-staged-publishing/)).
The credential of the workflow may only stage, and it is made for one run by
[Trusted Publishing](https://learn.microsoft.com/nuget/nuget-org/trusted-publishing), so no key is stored.
A required reviewer on GitHub would add little: the login that starts the run can also approve it.

A version need not have been on GitHub Packages first. nuget.org validates the staged packages itself, and a second
feed that keeps every version would stop the reuse of a number after a failed run. For the same reason one run
publishes to one feed: it refuses both boxes. The internal wave that the promotion gates ask for stays.

### Setup, once

1. **nuget.org:** an account with two-factor sign-in, and an organization that owns the packages.
2. **nuget.org, Trusted Publishing:** a policy with that organization as owner, this repository, the workflow
   `release.yml`, the environment `nuget-org`, the pattern `Janset.SDL2.*` and only the permission to stage packages.
3. **GitHub:** the environment `nuget-org`, limited to the branch `master`. Create it before the first run; GitHub
   otherwise creates it without the limit.
4. **GitHub:** the variable `NUGET_TRUSTED_PUBLISHING_USER` with the profile name of the person who created the policy,
   not the name of the organization.

### Each wave

All families go out together, each with the next number of the wave. Before dispatch, finalize the
[changelog](../../CHANGELOG.md) entry on `master` with the package versions, changes users will notice and any upgrade steps.

1. Dispatch the release workflow on `master` with the versions of all families. It starts only when CI was green for the newest commit there. The first preview:

   ```bash
   [ "$(gh run list --workflow ci.yml --event push --commit "$(gh api repos/{owner}/{repo}/commits/master --jq .sha)" --json conclusion --jq '.[0].conclusion')" = success ] &&
   gh workflow run release.yml --ref master -f mode=explicit -f publish-public=true \
     -f explicit-versions=sdl2-core=2.32.0-preview.1,sdl2-image=2.8.0-preview.1,sdl2-mixer=2.8.0-preview.1,sdl2-ttf=2.24.0-preview.1,sdl2-gfx=1.1.0-preview.1,sdl2-net=2.2.0-preview.1
   ```

2. When the run is green, compare the group with the list in the run's summary. Every entry must be ready. When only the job `linux-desktop` is red,
   somebody reads why before the promotion; it does not stop the wave by itself.
   Then run the [long run](../../tests/smoke-tests/package-smoke/LongRun/) on Windows x64, Linux x64 and macOS ARM64, in a checkout of the run's
   commit whose folders `artifacts/packages` and `artifacts/resolve-versions` are empty. It repeats real work of all six packages for 11 minutes and watches
   the memory. Keep the machines awake, and do not run Windows and its WSL at the same time: in both trials Windows lost a connection.

   ```bash
   gh run download <run> --name nupkg-output --dir artifacts/packages
   gh run download <run> --name resolve-versions-output --dir artifacts/resolve-versions
   dotnet run --file tools.cs -- build --target LongRun --versions-file artifacts/resolve-versions/versions.json
   ```

   When the long run ends with an error, nobody promotes: delete the group, and the versions are free again.
3. Promote the group. The packages become restorable within minutes of each other, not at the same moment.
4. Create one tag and one GitHub release for the wave, for example `sdl2-2.32.0-preview.1`, at the commit of the run, with
   its native archives, which the run keeps for 30 days. Look first that the packages are public, the tag is new and the changelog has the wave.

   ```bash
   gh run download <run> --name native-archives --dir native-archives
   gh release create <tag> native-archives/* --target <commit> --prerelease --title <title> --notes-file <file>
   ```

   Copy that wave's changelog entry into the release description, followed by the run summary.
   Keep each file with its SHA-512, the commit and who started the run. These files are the backup: the run drops its
   packages after seven days. The feeds need no restore, because neither replaces a published version; a fault is met with
   [the steps below](#when-something-fails).
5. Raise the six versions in [Janset.PackageValidation.props](../../build/msbuild/Janset.PackageValidation.props) to this wave and delete every
   `CompatibilitySuppressions.xml`. For a later approved break, a pack with `-p:ApiCompatGenerateSuppressionFile=true` writes the file anew.
6. Move the [playground](../../playground/) to the new wave: raise the versions in its [package list](../../playground/Directory.Packages.props) and run each program.

Stopping after step 2 is the rehearsal: delete the group and [the versions are free again](https://github.com/NuGet/NuGetGallery/blob/e7340a6efd1b81e20fbd6d1406575009b6685d80/src/NuGetGallery/Services/PackageStagingUploadService.cs#L428-L437).
The package names stay reserved.
Record every rehearsal of the release workflow, with or without a feed, in the issue that asks for it: the run, its commit and who
started it; the exact versions and the SHA-512 of each file; what the feed held before and after, and which uploads it confirmed.
An upload is cut on purpose only against the feeds in the tests.

The name of a group ends in a short hash of all versions. The same versions find their group again; one changed version gets a new
group, so a group never mixes two sets.

### When something fails

| What happened | What to do |
|---|---|
| A check refused the versions | Nothing was uploaded. Dispatch again with other versions |
| A nuget.org upload failed, timed out or was cancelled | Nothing is public. Do not promote. Check the group against the confirmed uploads in the message. The last file may have arrived too. Re-run the failed job within seven days with the same versions to fill the same group. [An identical file changes nothing](https://github.com/NuGet/NuGetGallery/blob/e7340a6efd1b81e20fbd6d1406575009b6685d80/src/NuGetGallery/Services/PackageStagingUploadService.cs#L467-L498) |
| The packages themselves are wrong | Fix them and dispatch again with the same versions. nuget.org replaces the staged files |
| The next run has other versions | It fills a new group. A package whose version did not change [moves there](https://github.com/NuGet/NuGetGallery/blob/e7340a6efd1b81e20fbd6d1406575009b6685d80/src/NuGetGallery/Services/PackageStagingUploadService.cs#L815) from the old group, which keeps the rest. Delete the old group; never promote it |
| A group expired | nuget.org deletes a group that nobody promotes. Until then it [refuses new files](https://github.com/NuGet/NuGetGallery/blob/e7340a6efd1b81e20fbd6d1406575009b6685d80/src/NuGetGallery/Services/StagingExpirationPolicy.cs) for it: delete the group and re-run |
| nuget.org answers 409 | Look at the group and at the package page. The version is public or belongs to another owner, the name or its prefix is taken, [the group expired, or a limit for files or groups is reached](https://github.com/NuGet/NuGetGallery/blob/e7340a6efd1b81e20fbd6d1406575009b6685d80/src/NuGetGallery/Services/PackageStagingUploadService.cs#L154-L168), or the group is being promoted or changed at that moment. For a limit, delete old groups |
| Promotion left some packages behind | They stay in the group with the reason. Promote it again |
| A public version is bad | Unlist every package of the wave on nuget.org and publish the next number |

## Promotion gates

| Promotion | Required evidence |
|---|---|
| Internal to public preview | AST-generated coverage for the promoted family; for each family, a test in our [package consumer](../../tests/smoke-tests/package-smoke/) that uses the installed package for real, such as a decoded picture or sound, a drawn text or sent bytes; every supported RID green; at least one green internal wave through native and consumer smoke. A project outside this repository is an extra look, not a condition |
| Preview to release candidate | Every in-scope family has a public preview; every public function has a safe form or a written reason; no consumer-reported preview defect remains open for two weeks; one upstream-bump regeneration validated |
| Release candidate to stable | Brand launch artifacts ready (blog, documentation site, samples); real downstream production-scenario validation; explicit maintainer commitment to maintenance |

No minimum time lies between two public waves. Neither time nor wave counts replace the evidence above.
[Workflow](../engineering/workflow.md#agent-autonomy) reserves dispatch and publication for Deniz.

## Maintenance

Maintain the latest stable line, with no backport commitment or formal SLA. On an upstream bump,
regenerate and validate a release wave; aim for release within four weeks of the upstream stable
release. Critical interop and payload bugs take priority over cosmetic issues.
Native and consumer smoke catch loading and packaging regressions. Semantic API drift also needs
occasional real play-test passes at the maintainer's discretion.

Add a guardrail only for a wrong package that could really reach a user and that no existing check, tool or
earlier step stops, and name that package. Choose the earliest boundary with its inputs and add the real owner
to this registry. Its test needs a reason under [testing style](../engineering/testing-style.md#1-a-test-protects-the-product),
like every other test. Track planned checks
and open release questions in [issues](../engineering/workflow.md#where-work-stands).
