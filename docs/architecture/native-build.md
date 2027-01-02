# Native Build

Date: 2027-01-02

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
settings: default static linkage and a dynamic override for SDL ports.
On Windows our libraries hold the part of the C runtime that belongs to the compiler (`VCRUNTIME140`, `MSVCP140`), as
those of .NET do. Windows does not have it, and players would have to install it. The Universal C Runtime is a part of
Windows and stays shared, so memory and `FILE*` come from one runtime. A Microsoft fix in the first part needs a new release of ours.
Unix builds hide dependency symbols; Linux also fixes ELF rpaths.
Every triplet builds only the release configuration.
The macOS triplets fix the oldest system at 11.0, the first one on Apple Silicon. Otherwise each library would ask
for the macOS version of its build machine.
They also name the macOS SDK, because [CMake 4](https://cmake.org/cmake/help/latest/variable/CMAKE_OSX_SYSROOT.html) no longer does. Without
a name Apple's `/usr/bin/cc` puts `/usr/local/include` before vcpkg's headers. Homebrew installs there on Intel Macs, and
a library compiled with its headers and linked with vcpkg's can fail at run time.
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
is part of its own source, such as TiMidity in SDL2_mixer. Those notices, and the credits that FreeType and libjpeg-turbo ask for, are in
the `licenses` folder of each [native project](../../src/native/). Consolidation and package validation must not drop any of them.

## Repairs that we carry

Two libraries differ from their pinned release by a change of our own. The maintainer decided on 2026-12-31 to carry both,
because without them a call that C# allows can end the process or damage memory:

| Library | What the release does | What ours does |
|---|---|---|
| SDL 2.32.10 | The software renderer puts the colors of an NV12 or NV21 rectangle with an odd start in the wrong place, for some rectangles behind its own memory ([#303](https://github.com/janset2d/sdl2-cs-bindings/issues/303)) | The color plane starts at `y / 2` and `x / 2`, as in SDL's OpenGL, Direct3D 11 and Metal renderers. An even start gives the same result as the release |
| SDL_ttf 2.24.0 | A negative face index ends the process ([#207](https://github.com/janset2d/sdl2-cs-bindings/issues/207)) | It opens the first face, as in SDL_ttf 3.2.2 |

Each repair is a patch in an [overlay port](../../vcpkg-overlay-ports/README.md). It goes as soon as the pinned release has the
repair itself. A test in the ABI suite fails when a patch gets lost.

## .NET Framework consumers

A .NET Framework program loads a native library from its own folder, which holds one architecture. The shared
[consumer targets](../../src/native/_shared/Janset.SDL2.Native.Common.targets) therefore select the DLLs that fit the final
`PlatformTarget`, and MSBuild copies, publishes and cleans them. AnyCPU gets x64, on Windows ARM64 too, or x86 with
`Prefer32Bit`. `RuntimeIdentifier` and `Platform` count only through the `PlatformTarget` that the SDK derives from them.
The packages have `buildTransitive` targets only, which `packages.config` does not import.

## Unix identity and visibility

Harvest resolves the links that vcpkg installed to find the one real file of each library. Even for
`--library`, it reads the dependencies of the whole generation first. This gives a Core-only harvest
the same names as a complete one. The manifest's `name` supplies the import name used by the generator.
For example, an import of `SDL2` looks for `libSDL2.so` on Linux and `libSDL2.dylib` on macOS.

- If another library in the generation links to this library, or the manifest marks it as
  `core_lib`, keep the SONAME on Linux or the file name from the install name on macOS.
  When the import asks for a different name, build a forwarding library beside it under that name.
- Otherwise copy the real file once under the name the import asks for.

The rule has no library-specific code. Every real file keeps the installed bytes. Harvest refuses
missing libraries, conflicting names and references to an installed alias in place of the identity.
On macOS both the identity and references within the generation must start with `@rpath/` or
`@loader_path/`. The independent rule that a satellite may link only Core and permitted system
libraries still applies.

On Linux the forwarder's SONAME is the import file name. Its only NEEDED entry is the real file,
its RUNPATH is `$ORIGIN`, and its GNU_STACK is present and non-executable. It defines no functions
and requires no glibc version. On macOS it identifies itself under `@rpath`, re-exports the real
library, searches `@loader_path` and targets the selected architecture with minimum macOS 11.0.
Harvest reads these properties back from the linker output.

These names let the imports and satellites reach one Core in a normal installation. The system
loader still controls the process. A preloaded Core, a search path such as `LD_LIBRARY_PATH` or
a missing package file can lead it to another copy. See [the package decision](../adr/0014-plain-native-files.md).

A native library of ours shows its own functions and nothing else, on every system. Linux looks a name up in one order
for the whole process, so a visible FreeType in SDL2_ttf can lose to the copy that a native host program brought along.
macOS records which library each name comes from, so the rule only keeps the three systems equal there.
`-fvisibility=hidden` is not enough, because FreeType, WebP, dav1d, Opus and opusfile mark their functions as public, and the
compiler flag does not reach the assembler code of WavPack on Linux x64. The
[shared fragment](../../vcpkg-overlay-triplets/_hybrid-common.cmake) therefore tells the linker: on Linux to hide everything that
comes from a static library, on macOS which names a library shows. On Windows a library exports only what its source marks.
[Harvest](../../build/_build/Validation/Harvesting/LibraryExportPolicy.cs) checks it and stops the build: each function that the bindings
import is there, each import calls the C function that it is named after, and every function that a library shows is imported or begins with
an `owned_prefixes` entry of its library in the [manifest](../../build/manifest.json). It cannot see a foreign function that begins with our own prefix.
Evidence: internal research, 2026-04-14, "Symbol Visibility in Hybrid Static Packaging — Analysis & Strategy".

## Builder and validation boundaries

[ADR-0010](../adr/0010-linux-builder-glibc-floor.md) owns the Linux builder and its floor.
Generator runtime requirements are separate from consumer-native requirements.
Linux static dependencies linked into shared objects require position-independent code; vcpkg supplies it.

The [C smoke harness](../../tests/smoke-tests/native-smoke/) uses CMake and vcpkg to prove
OS-level loading and initialization without managed interop. It remains IDE-debuggable.
Package consumer smoke then checks the actual NuGet restore, loaded files and P/Invoke path.
[Maintenance](../engineering/native-dependency-maintenance.md) owns update procedures and platform checks;
[quality gates](../engineering/quality-gates.md) owns completion evidence.
