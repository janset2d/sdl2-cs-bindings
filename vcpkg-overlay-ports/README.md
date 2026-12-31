# vcpkg Overlay Ports

A folder here replaces the vcpkg port of the same name. There are two: [sdl2](#sdl2) and [sdl2-ttf](#sdl2-ttf). Every other port
comes from vcpkg as it is.

An overlay is a copy that goes stale, so it is the last choice. A port that only needs other CMake options gets
them in [the shared triplet fragment](../vcpkg-overlay-triplets/_hybrid-common.cmake), through `PORT` and
`VCPKG_CMAKE_CONFIGURE_OPTIONS`. An overlay is for a port whose source or dependencies must change.
[Native dependency maintenance](../docs/engineering/native-dependency-maintenance.md#add-or-retire-an-overlay-port) owns the
procedure. An overlay gets a section in this file: why it exists, its upstream issue, its tracking issue, the files
that differ and how.

[Native build](../docs/architecture/native-build.md#repairs-that-we-carry) says what goes wrong without them. We know of no
upstream issue for either.

## sdl2

Tracking issue: [#303](https://github.com/janset2d/sdl2-cs-bindings/issues/303). `nv12-odd-rectangle.patch` is new and last in the
`PATCHES` list of `portfile.cmake`. Retire it when `SDL_SW_UpdateYUVTexture` and `SDL_SW_UpdateNVTexturePlanar` of the pinned
release take the color plane from `rect->y / 2` and `rect->x / 2`.

## sdl2-ttf

Tracking issue: [#207](https://github.com/janset2d/sdl2-cs-bindings/issues/207). `negative-face-index.patch` is new, and
`portfile.cmake` names it. Retire it when the pinned release passes no negative index to `FT_Open_Face`.

## How Patches Work in vcpkg

vcpkg extracts source tarballs and applies patches using `git apply`. This means:

- Patch files **must** be in unified diff format (standard `git diff` output)
- **Never write patch files by hand** — they will almost certainly have encoding, whitespace, or line count issues that cause `error: corrupt patch`
- On Windows, `git diff` can sometimes output UTF-16 — patches must be UTF-8

### Creating or Updating a Patch

```bash
# 1. Find the pristine source tarball (vcpkg caches downloads)
ls external/vcpkg/downloads/{library}-{version}.tar.*

# 2. Extract to a temp directory
mkdir -p /tmp/{library}-patch
cp external/vcpkg/downloads/{library}-{version}.tar.bz2 /tmp/{library}-patch/
cd /tmp/{library}-patch
tar xjf {library}-{version}.tar.bz2
cd {library}-{version}

# 3. Initialize a git repo on the pristine source
git init && git add -A && git commit -m "pristine"

# 4. Apply the patches that the port keeps, in the order of its PATCHES list, and commit them
git apply /path/to/vcpkg-overlay-ports/{library}/001-kept.patch && git commit -am "kept patches"

# 5. Make your changes (edit files directly)

# 6. Generate the patch
git diff > /path/to/vcpkg-overlay-ports/{library}/your-patch.diff

# 7. Validate the whole series from pristine source, in the order of the PATCHES list
git stash && git checkout "$(git rev-list --max-parents=0 HEAD)"
git apply /path/to/vcpkg-overlay-ports/{library}/001-kept.patch
git apply --check /path/to/vcpkg-overlay-ports/{library}/your-patch.diff
```

**Important:** If the upstream port already has patches (like `have-fpu.diff` or `pkgconfig.diff`), keep them and their order, and generate your patch against the source **with those patches applied**. When your patch replaces an upstream one, remove that one from the list and carry its change in yours.

## Maintenance Rules

### On vcpkg baseline bump

Follow [Native dependency maintenance — Baseline and version update](../docs/engineering/native-dependency-maintenance.md#baseline-and-version-update).
That guide owns the shared update procedure; this README owns port-specific differences and patch mechanics.

### On upstream fix

Follow [Native dependency maintenance — Add or retire an overlay port](../docs/engineering/native-dependency-maintenance.md#add-or-retire-an-overlay-port).

### On dependency version change

If the parent library (e.g. `sdl2-mixer`) bumps its dependency version (e.g. mpg123 1.33.4 → 1.34.x), the overlay's SHA512 in `portfile.cmake` and all patches may need updating against the new source.

## Overlay Port Checklist

Use this when adding or updating an overlay:

- [ ] All unchanged files are byte-identical to upstream (`diff` against `external/vcpkg/ports/{port}/`)
- [ ] Patches generated via `git diff` (never hand-written), on top of the patches that the port keeps
- [ ] The whole series applies in order to the pristine source
- [ ] This README updated with: why, upstream issue link, tracking issue, dependency chain
- [ ] CI passes on all affected platforms

Keep this README current — it is the canonical registry of why each overlay exists.

## Version coherence

[OverlayPortVersionCoherenceValidator](../build/_build/Validation/Vcpkg/OverlayPortVersionCoherenceValidator.cs)
runs at preflight and rejects version or port-version drift between each overlay and its upstream
port at the pinned vcpkg commit. Missing counterparts and invalid manifests fail closed too.
[Packaging and release](../docs/architecture/packaging-and-release.md#preflight-registry) owns G60.
