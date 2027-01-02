# Native Dependency Maintenance

Date: 2027-01-02

[Native build](../architecture/native-build.md) owns linkage, codecs, Unix identity and builder policy.
This guide owns dependency and overlay procedures. Run native work in a provisioned checkout under
[workflow](workflow.md#isolated-checkouts). Run commands from the repository root.

## Sources of truth

Read the baseline, dependencies, features and overrides from [vcpkg.json](../../vcpkg.json).
Read library metadata, concrete families and RID/triplet mappings from the
[manifest](../../build/manifest.json). Read port differences from the
[overlay registry](../../vcpkg-overlay-ports/README.md) and triplet mechanics from
[the triplet directory](../../vcpkg-overlay-triplets/). Do not maintain a second version or runtime table.
Family versioning belongs to [packaging and release](../architecture/packaging-and-release.md#versioning-and-labels).

## Install and caches

Pass both overlay directories to manual vcpkg invocations. Choose the triplet from the manifest:

```bash
./external/vcpkg/vcpkg install --triplet x64-windows-hybrid \
  --overlay-triplets=./vcpkg-overlay-triplets --overlay-ports=./vcpkg-overlay-ports
```

The [vcpkg setup action](../../.github/actions/vcpkg-setup/action.yml) owns CI cache path, key and
restore-key order. `EnsureVcpkgDependencies` installs the libraries, in CI as on a developer's machine.
Ordinary local installs use vcpkg's OS-default user cache. To reproduce a CI cache issue, set
`VCPKG_DEFAULT_BINARY_CACHE` explicitly to the chosen cache directory. Keep cache paths consistent
with [.gitignore](../../.gitignore) when changing CI cache configuration.

## Baseline and version update

Use this single procedure for a security fix, upstream library release or vcpkg port update.

1. Read the current pin and desired versions. Inspect available ports with `vcpkg search sdl2` or
   `vcpkg search sdl3`; inspect a port's history with `vcpkg x-history <port>`.
2. Fetch the approved vcpkg commit in [the submodule](../../external/vcpkg/) and check it out.
   Record `git -C external/vcpkg rev-parse HEAD` as `builtin-baseline` in the root vcpkg manifest.
   Run its `bootstrap-vcpkg` script again. Every existing checkout needs that after the update: an older vcpkg
   program may refuse the new tree, and the build host only bootstraps when there is no program at all.
   Compare the new tool's package and triplet syntax with [VcpkgPackageKey](../../build/_build/Tools/Vcpkg/VcpkgPackageKey.cs).
3. Update root overrides and matching `library_manifests[].vcpkg_version` / `vcpkg_port_version`
   together. Those fields preserve exact upstream patch and port metadata; family patch is independent.
4. Compare every overlay directory with its upstream port at that commit. Sync unchanged files
   byte-identically. Reapply intentional portfile and feature changes. Update overlay version,
   port-version, source hash and CMake options to match upstream. G60 rejects overlay version drift;
   a successful install alone is not proof of version coherence.
5. If source changed, regenerate patches with the
   [patch procedure](../../vcpkg-overlay-ports/README.md#creating-or-updating-a-patch) and
   apply the whole series to pristine source. Never hand-write patch hunks.
   Compare the notices of code that a library bundles in its source with the `licenses` folder of its
   [native project](../../src/native/). The TiMidity README there names the SDL2_mixer release.
6. Compare the hybrid triplets with stock triplets. Preserve the dynamic SDL override, Unix visibility,
   position-independent code and platform identity settings. Read the portfile of each port that
   [the shared fragment](../../vcpkg-overlay-triplets/_hybrid-common.cmake) gives CMake options to: a renamed option
   is silently ignored. Never change the builder floor as part
   of an update.
7. Reinstall for each affected triplet with both overlays. If an investigation needs a clean rebuild,
   remove only the affected port's build/package cache and installed triplet after reviewing the paths.
8. Resolve versions and run preflight:

   ```pwsh
   dotnet run --file tools.cs -- build --target ResolveVersionsFromManifest --suffix=local.check --versions-file artifacts/resolve-versions/versions.json
   dotnet run --file tools.cs -- build --target PreFlightCheck --versions-file artifacts/resolve-versions/versions.json
   ```

9. Run the generator and classify the complete diff under
   [binding maintenance](binding-generator-maintenance.md). An upstream patch may change headers;
   minor releases may add functions. Do not infer compatibility from the version label alone.
10. Run harvest and native smoke, then the package-first consumer loop in
     [developing](developing.md). Inspect receipts under `artifacts/harvest_output/` and perform the
     checks below on every affected OS/architecture. For diagnostic harvest output, pass
     `--verbosity Diagnostic` through the build forwarder.
     The `Package` target regenerates the README mapping block before pack validation; review that diff.
11. Update the overlay registry's rationale and source references, consumer documentation if format
    coverage changed, and this procedure if mechanics changed. Commit submodule pin, manifests,
    overlays, regenerated outputs and documentation together under [workflow](workflow.md).

On version lookup failure, confirm the override exists at the new baseline. On build failure,
inspect the upstream portfile and its changed dependencies before changing system exclusions.
On preflight failure, reconcile the named manifest, overlay or project; do not bypass the check.

## Add a triplet

1. Start from the closest stock triplet in the vcpkg submodule's triplet directories.
2. Add the architecture/system settings in [overlay triplets](../../vcpkg-overlay-triplets/) and include
   [the shared fragment](../../vcpkg-overlay-triplets/_hybrid-common.cmake). Keep build logic out of triplets.
3. Add the manifest runtime mapping. The [triplet README](../../vcpkg-overlay-triplets/README.md) changes only with the mechanics.
4. Install with both overlays. Verify closure, payload and public exports below on the actual target.

## Add or retire an overlay port

Copy the entire upstream port directory into [overlay ports](../../vcpkg-overlay-ports/).
Make targeted changes and explain each locally. Keep every unchanged patch, usage file and manifest
byte-identical to upstream. The [overlay README](../../vcpkg-overlay-ports/README.md) is the canonical
registry of why an overlay exists and what differs; update it in the same change.

If upstream removes the need for an overlay, delete that overlay and validate the upstream port with
the same native and package checks. The setup action supplies each overlay flag while its directory
exists, even when empty. Remove an empty overlay directory to stop supplying its flag.
A port that only needs other CMake options needs no overlay: the shared fragment gives them to it.

## Add a satellite family

[Adding a library](adding-a-library.md) has the whole order with a proof for each step. This is the part of the native build.

1. Add the port, intended features and version override in the root vcpkg manifest. Follow the codec
   policy in [native build](../architecture/native-build.md#codecs-and-attribution).
2. Add its library metadata and primary-binary patterns to the build manifest. Copy an existing
   `package_families` entry and adapt every field, including its same-major core dependency.
   Extend the port matcher in [the shared fragment](../../vcpkg-overlay-triplets/_hybrid-common.cmake) when a new
   SDL port needs dynamic linkage. With static dependencies it also needs a line for macOS there, with the names that it shows.
3. Create managed and native projects following existing siblings under [src](../../src/) and
   [native](../../src/native/). Use the shared native packaging properties and consumer targets.
   Both the package wrapper and the common targets must reach consumers on every platform.
4. Add header/config coverage and **run the generator** through
   [binding maintenance](binding-generator-maintenance.md). Do not source declarations from an
   unrelated community file or write P/Invokes by hand. Review all output against ABI policy.
5. Add the projects to [the solution](../../Janset.SDL2.sln). Follow the baseline procedure above for
   version resolution, preflight and the package-first loop, including mapping-block regeneration.
6. Install using hybrid triplets and both overlays. Harvest the library on each supported target,
   check the receipt, add native and package consumer smoke coverage, and validate dependency bounds.
7. Update the [README](../../README.md) package list, status and installation guidance.
   [File an issue](workflow.md#findings) for each remaining gap.
   If a convenience metapackage exists, update its dependencies too.

## Platform checks

Every hybrid build must satisfy the payload and dynamic-closure checks. Export checks distinguish
required public API from unintended dependency symbols; a successful compile is not runtime evidence.

| Check | Windows | Linux | macOS |
|---|---|---|---|
| Payload | SDL-family DLLs only | Plain SOs including any forwarder | Plain dylibs including any forwarder |
| Dynamic closure | `dumpbin /dependents` | `ldd` | `otool -L` |
| Public exports | `Library-Exports` | `Library-Exports` | `Library-Exports` |

Satellites may reference SDL core and manifest-excluded OS libraries. Codec libraries such as zlib,
libpng and FreeType must not appear as separate dynamic dependencies. For example:

```pwsh
dumpbin /dependents vcpkg_installed/x64-windows-hybrid/bin/SDL2_image.dll
```

```bash
ldd vcpkg_installed/x64-linux-hybrid/lib/libSDL2_image.so
otool -L vcpkg_installed/x64-osx-hybrid/lib/libSDL2_image.dylib
dotnet run --file tools.cs -- build --target Library-Exports --dll vcpkg_installed/x64-linux-hybrid/lib/libSDL2_image.so
```

`Library-Exports` prints what a library of this system shows. Harvest compares the same list with the imports of the bindings;
[native build](../architecture/native-build.md#unix-identity-and-visibility) owns the rule. When it is red:

- **A function of ours is missing:** look for a build option or a feature that leaves it out on this system. On macOS, compare its
  name with the pattern of its port in the [shared fragment](../../vcpkg-overlay-triplets/_hybrid-common.cmake).
- **A foreign function is visible:** look for the linker option in `build.ninja` of the port, below `external/vcpkg/buildtrees`. If it is
  there, the function is compiled into the library itself. Then the port needs a list of the functions to show, as SDL3_ttf has one.
  Play a file of each codec again after the repair.
- **The function is ours, and the bindings leave it out:** its name begins with no `owned_prefixes` entry of the library. Add the prefix,
  then run the generator for that family: the prefix is part of its stamp. SDL2_gfx has many names without one.

Check the installed links against the real file and compare its bytes with the packaged
copy. Check any forwarding library separately against the naming rule there.

For review, record upstream byte comparisons, pristine-source patch checks, preflight results,
install/harvest evidence, payload/closure/export results, generated-output review and the affected
package consumer matrix. [Quality gates](quality-gates.md) owns completion requirements.
