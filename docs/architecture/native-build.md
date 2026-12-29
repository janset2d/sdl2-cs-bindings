# Native Build

Date: 2026-12-29

## Sources and package boundary

Build native libraries from source through [vcpkg](../../external/vcpkg/). Do not substitute downloaded
binary bundles. [vcpkg.json](../../vcpkg.json) owns dependencies, features, overrides and the baseline;
the [manifest](../../build/manifest.json) owns library metadata and the RID/triplet/runner matrix.
Every manifest runtime is built and validated; the RID matrix is not reduced to unblock a release.
The managed package brings its family's separate `.Native` package transitively.
[Packaging and release](packaging-and-release.md) owns the package contract.
Evidence: internal research, 2026-04-11, "Research: Native Library Packaging Patterns in .NET".

## Hybrid-static model

Each SDL library remains dynamic. Its non-system transitive dependencies are linked statically into it.
Satellites may depend dynamically on SDL core and permitted OS libraries, not separate codec DLLs or SOs.
This keeps the native payload small without embedding a separate SDL core in every satellite.
It also leaves no dependency file that two packages would both bring. Only a return to dynamic dependencies opens that question again
([#75](https://github.com/janset2d/sdl2-cs-bindings/issues/75)).

On Linux SDL opens the desktop libraries of the user's system at run time: X11, Wayland, PulseAudio, ALSA and D-Bus.
Their headers come from the builder image. A static copy is wrong for ALSA above all: it is LGPL, and it loads plugins
that must match it. SDL's build only warns when their headers are missing, so the native smoke test refuses to
compile against an SDL that does not open each of them.

The [hybrid triplets](../../vcpkg-overlay-triplets/) encode the model in their names.
Their [shared fragment](../../vcpkg-overlay-triplets/_hybrid-common.cmake) owns linkage and visibility
settings: default static linkage, dynamic CRT, and a dynamic override for SDL ports.
Unix builds hide dependency symbols; Linux also fixes ELF rpaths.
Every triplet builds only the release configuration.
The macOS triplets fix the oldest system at 11.0, the first one on Apple Silicon. Otherwise each library would ask
for the macOS version of its build machine.
Runtime rows have no strategy field; there is no strategy CLI switch.

Harvest derives the binary closure from actual binaries and vcpkg metadata. It does not use a
hand-maintained expected-dependency list. [BinaryClosureWalker](../../build/_build/Targets/Harvest/Services/BinaryClosureWalker.cs)
walks dependencies through dumpbin, ldd or otool. The manifest owns system exclusions.
[HybridStaticLeakValidator](../../build/_build/Validation/Harvesting/HybridStaticLeakValidator.cs)
rejects non-system transitive shared-library leaks.

## Codecs and attribution

Use the LGPL-free codec stack. SDL2_mixer decodes with the sources that it bundles, or with a library under a
permissive license:

| Format | Backend | Source | License |
| --- | --- | --- | --- |
| MP3 | minimp3 | bundled | CC0 Public Domain |
| FLAC | drflac | bundled | Unlicense/MIT-0 |
| OGG Vorbis | libvorbis | vcpkg | BSD-3-Clause |
| Opus | opusfile | vcpkg, a feature | BSD-3-Clause |
| WavPack | wavpack | vcpkg, a feature | BSD-3-Clause |
| WAV | built in | SDL2_mixer | Zlib |
| MOD/Tracker | libmodplug | vcpkg, a feature | Public Domain |
| MIDI | Timidity | bundled | Artistic License 1.0 |
| MIDI | Native MIDI: winmm, AudioToolbox | bundled, Windows and macOS | Zlib |

The stock port would take mpg123, libflac and FluidSynth for some of these. Our
[vcpkg manifest](../../vcpkg.json) does not ask for those features, and the
[shared fragment](../../vcpkg-overlay-triplets/_hybrid-common.cmake) switches the bundled decoders on.
Evidence: internal research, 2026-04-14, "LGPL-Free Codec Migration — SDL2_mixer";
internal research, 2026-04-13, "SDL2 Native Dependency License Inventory".

SDL2_image decodes AVIF with libavif (BSD-2-Clause and Apache-2.0) and dav1d (BSD-2-Clause and ISC). The manifest
asks for dav1d itself, because vcpkg's libavif has no decoder by default.

### MIDI on Linux

Native MIDI uses the instruments of the OS on Windows and macOS. Timidity on Linux needs a configuration file and GUS
patches, and we ship neither. The [README](../../README.md#midi-on-linux) owns the instructions.

Tested on 2026-12-27 with SDL2_mixer 2.8.2 on x64: Debian 12, Ubuntu 22.04 and 24.04 with freepats 20060219-4, Fedora 45
with fluid-soundfont-lite-patches 3.1-37, and Windows with patches beside the program.

- **Silence is no error:** Timidity [skips](https://github.com/libsdl-org/SDL_mixer/blob/release-2.8.2/src/codecs/timidity/timidity.c)
  a line that names a sound font, and goes on without a patch that it cannot open.
- **`Mix_Init` reports a Timidity that [did not open](https://github.com/libsdl-org/SDL_mixer/blob/release-2.8.2/src/mixer.c);** only
  `SDL_MIXER_DISABLE_TIMIDITY=1` makes it say no. Before any music is loaded, `Mix_HasMusicDecoder("MIDI")` tells whether a
  configuration was read, after `Mix_OpenAudio` and `Mix_Init(MIX_INIT_MID)`. Loading a MIDI file registers the decoder too.
- **The user's environment wins over the program:** `TIMIDITY_CFG` over
  [`Mix_SetTimidityCfg`](https://github.com/libsdl-org/SDL_mixer/blob/release-2.8.2/src/codecs/music_timidity.c), and `SDL_NATIVE_MUSIC=1` takes
  [the system's instruments](https://github.com/libsdl-org/SDL_mixer/blob/release-2.8.2/src/music.c) on Windows and macOS.
- **No instrument package of ours:** freepats is incomplete and
  [GPL](https://metadata.ftp-master.debian.org/changelogs/main/f/freepats/stable_copyright). The complete set, Fedora's
  patches from the MIT-licensed [Fluid sound font](https://src.fedoraproject.org/rpms/fluid-soundfont), is a download of 117 MB.
- **No FluidSynth:** it is [LGPL](https://github.com/FluidSynth/fluidsynth/blob/master/LICENSE), so it does not go into our
  library. Opening the system's copy at run time, as Debian does, ships no LGPL code, but the user would still have to
  install the library and a sound font.

### Notices

Harvest takes the copyright file of every vcpkg package that is linked into a library, and fails when one is
missing. A satellite leaves the licenses of SDL2 to the core package. An SDL library also compiles code of others that
is part of its own source, such as TiMidity in SDL2_mixer. Those notices are in the `licenses` folder of each
[native project](../../src/native/). Consolidation and package validation must not drop any of them.

## .NET Framework consumers

A .NET Framework program loads a native library from its own folder, which holds one architecture. The shared
[consumer targets](../../src/native/_shared/Janset.SDL2.Native.Common.targets) therefore select the DLLs that fit the final
`PlatformTarget`, and MSBuild copies, publishes and cleans them. AnyCPU gets x64, on Windows ARM64 too, or x86 with
`Prefer32Bit`. `RuntimeIdentifier` and `Platform` count only through the `PlatformTarget` that the SDK derives from them.
The packages have `buildTransitive` targets only, which `packages.config` does not import.

A program that brings its own library, on any framework, keeps ours out with
`<PackageReference Include="Janset.SDL2.Core.Native" ExcludeAssets="all" />` and the version of the managed package.

## Unix identity and visibility

Unix native payloads travel as per-package tar.gz archives. ZIP-based NuGet packages cannot preserve
the symlink chains that SONAME and dylib identities need. The shared
[consumer targets](../../src/native/_shared/Janset.SDL2.Native.Common.targets) extract the archive at
consumer build time. A package-specific tarball name prevents collisions when NuGet flattens native assets.
macOS install names use `@rpath`; Linux symlink chains retain the versioned identity.
Evidence: internal research, 2026-04-22, "Unix Native Identity Strategy — vcpkg, SDL2 Family, Overlay Ports, and the Single-File Question".

`-fvisibility=hidden` reduces exports from static dependencies. Explicit default-visibility annotations
can still expose them. Windows PE exports are opt-in; macOS two-level namespaces isolate symbol lookup;
Linux's flat ELF scope can interpose symbols from the first loaded library.
Evidence: internal research, 2026-04-14, "Symbol Visibility in Hybrid Static Packaging — Analysis & Strategy".

## Builder and validation boundaries

[ADR-0010](../adr/0010-linux-builder-glibc-floor.md) owns the Linux builder and its floor.
Generator runtime requirements are separate from consumer-native requirements.
Linux static dependencies linked into shared objects require position-independent code; vcpkg supplies it.

The [C smoke harness](../../tests/smoke-tests/native-smoke/) uses CMake and vcpkg to prove
OS-level loading and initialization without managed interop. It remains IDE-debuggable.
Package consumer smoke then checks the actual NuGet restore, native extraction and P/Invoke path.
[Maintenance](../engineering/native-dependency-maintenance.md) owns update procedures and platform checks;
[quality gates](../engineering/quality-gates.md) owns completion evidence.
