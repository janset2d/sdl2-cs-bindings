# Janset.SDL2 / Janset.SDL3

Modular C# bindings for SDL and its satellite libraries, bundled with Windows, Linux and macOS
native libraries built from source through vcpkg. The packages are an independent foundation for
Janset2D, not a game engine or a high-level game-object wrapper.

## Status

**Public preview.** The packages are prereleases on [nuget.org](https://www.nuget.org/profiles/janset2d). They are meant to work, but the
API may still change before the stable release. The bindings are generated from the headers of the SDL versions that the packages carry. SDL3 and convenience metapackages are planned, not available packages.
The [project board](https://github.com/orgs/janset2d/projects/1) shows what comes next, and the [roadmap](https://github.com/janset2d/sdl2-cs-bindings/blob/master/docs/ROADMAP.md) where the project goes.

## Why these bindings?

- **Bindings and natives together.** Reference the managed family package; its `.Native` dependency
  supplies the corresponding native binaries. You do not need to find a separate SDL binary bundle.
- **Source-built native stack.** Pinned vcpkg inputs and explicit features make native builds auditable.
  SDL libraries stay dynamic; non-system dependencies are incorporated statically into satellites.
- **Ordinary native files on every platform.** The .NET SDK copies the files on build and publish.
  You can run the same portable build on the supported systems without choosing a runtime identifier.
- **SDL's documentation in the editor.** The tooltip of a function, a type or a constant shows what SDL's header says about it,
  adapted where the C# form differs from C. SDL2_gfx documents its functions outside its headers, so they have no text.
- **Choose the capabilities you need.** Core, image, mixer, font, graphics and network packages are separate
  families, each with coherent managed/native versions.

The product is C#/.NET bindings and packaging, not cross-language bindings or a tutorial framework.
Samples are separate work. Low-level SDL semantics and resource ownership remain explicit.

## Packages

| Managed package | Capability |
|---|---|
| Janset.SDL2.Core | Windowing, input, events, rendering and core SDL APIs |
| Janset.SDL2.Image | Image decoding, including PNG, JPEG, WebP, TIFF and AVIF |
| Janset.SDL2.Mixer | Audio mixing and the LGPL-free codec stack |
| Janset.SDL2.Ttf | Font rendering and HarfBuzz text shaping |
| Janset.SDL2.Gfx | Graphics primitives and rotozoom; a `...Color` function takes `0xRRGGBBAA` |
| Janset.SDL2.Net | TCP and UDP sockets over IPv4 |

Planned SDL3 coverage is Core, Image, Mixer and Ttf; it will coexist
with SDL2 rather than replacing the SDL2 package identities.

## Platform support

The native build matrix covers seven desktop RIDs:

| Platform | Native RIDs |
|---|---|
| Windows | win-x64, win-x86, win-arm64 |
| Linux | linux-x64, linux-arm64 |
| macOS | osx-x64, osx-arm64 |

**Linux requires glibc 2.27 or newer**, as .NET itself does: for example Ubuntu 18.04, Debian 10 or RHEL 8. musl-based systems such as Alpine are not covered by these
Linux assets. The host must also provide the normal OS libraries required by SDL; bundled codecs
do not remove all operating-system dependencies.
For a Linux game on Steam, see [Choosing the Steam runtime and SDL2 library](https://github.com/janset2d/sdl2-cs-bindings/blob/master/docs/guides/steam.md).

**macOS requires 11.0 or newer.** .NET 10 and 11 themselves need a newer one.

**Upgrading from preview.1?** Update all Janset.SDL2 packages together. Use fresh build and publish
folders once so the old links and extracted libraries cannot interfere. Delete an old folder only if
everything in it is build output. If you have other files there, choose a new folder instead.
Use fresh folders when going back to an older version too. A publish into the same folder can
keep a newer file. Going back to preview.1 also brings back its cleanup of the whole native
folder on Linux and macOS, including files from other packages.

**.NET Framework** needs `PackageReference`; `packages.config` is not supported. On Windows a program gets the native libraries that fit
its process, normally x64 when it names no `PlatformTarget`. For a library or a test that another program loads, set `PlatformTarget` to
the architecture of that program.

The [manifest](https://github.com/janset2d/sdl2-cs-bindings/blob/master/build/manifest.json) owns the
native matrix and exact upstream versions. Managed framework targets are defined in
[build properties](https://github.com/janset2d/sdl2-cs-bindings/blob/master/Directory.Build.props).
Use package metadata for the framework assets in a specific published wave.

### Bringing your own SDL2 on Linux or macOS

Keep the managed packages. Add a direct reference to `Janset.SDL2.Core.Native` at the version
of `Janset.SDL2.Core`, with `ExcludeAssets="all"`. Start with empty build and publish folders.
After building or publishing, put one compatible SDL2 library beside the native satellites.
Give it the name the satellites need and make a symbolic link to it for .NET.

| System | File | Link to that file |
|---|---|---|
| Linux | `libSDL2-2.0.so.0` | `libSDL2.so` |
| macOS | `libSDL2-2.0.0.dylib` | `libSDL2.dylib` |

Without `-r`, use `runtimes/<rid>/native` under the output folder. For example, in
`runtimes/linux-x64/native` run `ln -s libSDL2-2.0.so.0 libSDL2.so`. With `-r`, use the
folder containing the program. Preserve the link when you distribute that folder.

The file alone can satisfy the satellites while .NET fails to find SDL2. Two separate copies
can split SDL's state. Another SDL2 already loaded or earlier on the loader's search path can
take precedence over yours.

## Getting started

Select the managed family packages you need:

```bash
dotnet add package Janset.SDL2.Core --prerelease
dotnet add package Janset.SDL2.Image --prerelease
```

The namespace of Core is `Janset.SDL2`, without the last part of the package name. The others have the name of their package:

```csharp
using Janset.SDL2;         // class SDL
using Janset.SDL2.Image;   // class SDL_image
```

Native dependencies are pulled transitively; do not add a separate `.Native` reference for ordinary
use. Use a coherent release wave for related families. There is no all-in-one metapackage to install
yet. To build the packages yourself, follow the [development guide](https://github.com/janset2d/sdl2-cs-bindings/blob/master/docs/engineering/developing.md).

Mixer intentionally excludes LGPL backends such as mpg123 and FluidSynth. The
[codec registry](https://github.com/janset2d/sdl2-cs-bindings/blob/master/docs/architecture/native-build.md#codecs-and-attribution)
owns backend and license details.

### MIDI on Linux

A MIDI file holds notes, not sound. Windows and macOS have instruments for it; Linux needs them from you, and the
packages contain none. Without a configuration `Mix_LoadMUS` fails with `Couldn't open timidity.cfg`; with one whose
instruments are missing, all calls succeed and you hear nothing. MP3 and OGG need no setup.

Either the user installs them:

- **Debian and Ubuntu:** `sudo apt install freepats`. It lacks 56 of the 128 standard instruments, and those stay silent.
- **Fedora:** `sudo dnf install fluid-soundfont-lite-patches`. It has all of them.
- The packages `timidity` and `timidity++` do not help: they put their configuration where SDL does not look.

Or your program brings a folder with instrument patches (`.pat` files) and a `timidity.cfg` that lists them, with paths
relative to itself. From `freepats` that is `/usr/share/midi/freepats` and, as `timidity.cfg`, `/etc/timidity/freepats.cfg`.
Mind the license of the instruments: FreePats is under the GPL. The code for the start of the program, with the package
`Janset.SDL2.Mixer` and implicit usings:

```csharp
using Janset.SDL2;
using Janset.SDL2.Mixer;

// Only when the program brings its own instruments, and before Mix_OpenAudio: SDL then looks nowhere else.
SDL_mixer.Mix_SetTimidityCfg(Path.Combine(AppContext.BaseDirectory, "instruments", "timidity.cfg"));

if (SDL.SDL_Init(SDL.SDL_INIT_AUDIO) != 0
    || SDL_mixer.Mix_OpenAudio(SDL_mixer.MIX_DEFAULT_FREQUENCY, SDL.AUDIO_S16LSB, SDL_mixer.MIX_DEFAULT_CHANNELS, 1024) != 0)
{
    throw new InvalidOperationException(SDL.SDL_GetError());
}

SDL_mixer.Mix_Init(MIX_InitFlags.MIX_INIT_MID);
if (SDL_mixer.Mix_HasMusicDecoder("MIDI") != SDL_bool.SDL_TRUE)
{
    Console.WriteLine($"No MIDI: {SDL.SDL_GetError()}");
}
```

Keep this order; the result of `Mix_Init` is no answer, because it reports MIDI without instruments too. Windows normally
plays your instruments as well, unless you call `Mix_SetTimidityCfg` on Linux only. Sound fonts (`.sf2`) do not work yet and
give the same silence.

## Licensing and acknowledgements

Repository-authored code is [MIT-licensed](https://github.com/janset2d/sdl2-cs-bindings/blob/master/LICENSE).
SDL, satellite libraries and bundled dependencies retain their own licenses; native packages include
third-party attribution, and `THIRD-PARTY-NOTICES.txt` in the managed packages covers the documentation, which is an altered version of
the comments in SDL's headers. Keep those notices when redistributing. Portions of this software are copyright © The FreeType
Project ([freetype.org](https://freetype.org)), all rights reserved. This software is based in part on the work of the
Independent JPEG Group. An LGPL-free codec choice does not
make every component MIT-licensed.

Thanks to Ethan Lee and SDL2-CS, on which this project started, the SDL maintainers, Microsoft
vcpkg, Cake Frosting, and the SkiaSharp/LibGit2Sharp packaging precedents.

## Contributing

See [CONTRIBUTING.md](https://github.com/janset2d/sdl2-cs-bindings/blob/master/CONTRIBUTING.md).

## Version mapping

Family versions track the upstream major/minor line with a repository-owned patch counter. The
generated table records exact upstream patch and port metadata; it is not a publication inventory.

<!-- JANSET:MAPPING-TABLE-START -->
| Family | Version | Upstream | vcpkg Port |
| --- | --- | --- | --- |
| Janset.SDL2.Core | 2.32.0 | SDL 2.32.10 | 1 |
| Janset.SDL2.Image | 2.8.0 | SDL2_image 2.8.12 | 0 |
| Janset.SDL2.Mixer | 2.8.0 | SDL2_mixer 2.8.2 | 1 |
| Janset.SDL2.Ttf | 2.24.0 | SDL2_ttf 2.24.0 | 0 |
| Janset.SDL2.Gfx | 1.1.0 | SDL2_gfx 1.1.0 | 0 |
| Janset.SDL2.Net | 2.2.0 | SDL2_net 2.2.0 | 3 |
<!-- JANSET:MAPPING-TABLE-END -->
