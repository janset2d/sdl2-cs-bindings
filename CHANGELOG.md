# Janset.SDL2 changelog

## [preview.3](https://github.com/janset2d/sdl2-cs-bindings/releases/tag/sdl2-2.32.0-preview.3)

| Managed package | Package version | Bundled library |
|---|---|---|
| Janset.SDL2.Core | 2.32.0-preview.3 | SDL2 2.32.10 |
| Janset.SDL2.Image | 2.8.0-preview.3 | SDL2_image 2.8.12 |
| Janset.SDL2.Mixer | 2.8.0-preview.3 | SDL2_mixer 2.8.2 |
| Janset.SDL2.Ttf | 2.24.0-preview.3 | SDL2_ttf 2.24.0 |
| Janset.SDL2.Gfx | 1.1.0-preview.3 | SDL2_gfx 1.1.0 |
| Janset.SDL2.Net | 2.2.0-preview.3 | SDL2_net 2.2.0 |

The C# API, the versions of the bundled libraries, the supported systems and the frameworks are those of preview.2.

### Upgrading from preview.2

Update all Janset.SDL2 packages together. Your code stays as it is.

### Linux and macOS: libraries that show only their own functions

SDL2_ttf, SDL2_image and SDL2_mixer also showed the functions of libraries inside them, such as FreeType, WebP and Opus.
On Linux, a native program that hosts .NET or uses the native archives, and has its own copy of one of these, could make
ours call that copy. Now each library shows only its own functions. An ordinary .NET program was not affected.

### Which native libraries changed

Compared file by file with preview.2, six libraries on seven systems:

- **SDL2_image, SDL2_mixer and SDL2_ttf on Linux and macOS:** changed, as described above.
- **The other 30 have the same code.** SDL2, SDL2_gfx and SDL2_net on Linux and macOS have the same bytes.
  The Windows libraries differ only in the build time and the debug ID that they contain.

### Known limitations

The three of preview.2 remain. One more was found, and preview.2 has it too: on Linux, a game that runs on Wayland directly needs
`libwayland-egl.so.1`, or it crashes. [The README](https://github.com/janset2d/sdl2-cs-bindings/blob/master/README.md#platform-support) names the package to install.

## [preview.2](https://github.com/janset2d/sdl2-cs-bindings/releases/tag/sdl2-2.32.0-preview.2)

| Managed package | Package version | Bundled library |
|---|---|---|
| Janset.SDL2.Core | 2.32.0-preview.2 | SDL2 2.32.10 |
| Janset.SDL2.Image | 2.8.0-preview.2 | SDL2_image 2.8.12 |
| Janset.SDL2.Mixer | 2.8.0-preview.2 | SDL2_mixer 2.8.2 |
| Janset.SDL2.Ttf | 2.24.0-preview.2 | SDL2_ttf 2.24.0 |
| Janset.SDL2.Gfx | 1.1.0-preview.2 | SDL2_gfx 1.1.0 |
| Janset.SDL2.Net | 2.2.0-preview.2 | SDL2_net 2.2.0 |

The versions of the bundled libraries, the supported systems and the frameworks are those of preview.1.

### Upgrading from preview.1

Update all Janset.SDL2 packages together. Use fresh build and publish folders once
so that links and libraries left by preview.1 cannot interfere. If the project
mixes the two package layouts, the build or publish stops with
`JANSET_SDL_NATIVE_MIX` and names the older packages.

Rebuild your program: six groups of constants have a type now, see below.

### C# API: constants with a type

A mouse mask passed to `SDL_Init` used to compile. These constants, and the functions
and fields that take or return them, have an enum now, with the name that SDL3 uses. Names and
values of the constants stay.

| Type | Constants |
|---|---|
| `SDL_InitFlags` | `SDL_INIT_*` |
| `SDL_MouseButtonFlags` | `SDL_BUTTON_LMASK` and the other masks |
| `SDL_HapticDirectionType` | `SDL_HAPTIC_POLAR`, `CARTESIAN`, `SPHERICAL`, `STEERING_AXIS` |
| `TTF_FontStyleFlags` | `TTF_STYLE_*` |
| `TTF_HintingFlags` | `TTF_HINTING_*` |
| `TTF_HorizontalAlignment` | `TTF_WRAPPED_ALIGN_*` |

These take or return them: `SDL_Init`, `SDL_InitSubSystem`, `SDL_QuitSubSystem`, `SDL_WasInit`, `SDL_BUTTON`, `SDL_GetMouseState`,
`SDL_GetGlobalMouseState`, `SDL_GetRelativeMouseState`, `SDL_MouseMotionEvent.state`, `SDL_HapticDirection.type`, and the `Get` and `Set`
functions `TTF_…FontStyle`, `TTF_…FontHinting` and `TTF_…FontWrappedAlign`.

Calls such as `SDL_Init(SDL_INIT_VIDEO | SDL_INIT_AUDIO)` compile as before. Where you
keep a value as a number, use the enum or a cast:

```csharp
SDL_InitFlags flags = SDL_INIT_VIDEO;          // was: uint flags
if ((int)TTF_GetFontStyle(font) == -1) { }     // was: without the cast
```

As text such a value prints its name now, `SDL_INIT_VIDEO` and not `32`. The compiler does
not tell you, so look where you log or save one. A cast to the number brings the old text back.

[All cases with their replacement](https://github.com/janset2d/sdl2-cs-bindings/blob/master/docs/adr/0015-sdl3-names-for-sdl2-constants.md#moving-from-preview1).

A handle such as `SDL_Window` prints its address, for example `0x1F0A2C40`, and
`SDL_bool` prints `SDL_TRUE` or `SDL_FALSE`.

Six functions that preview.1 left out are there now: `SDL_lround`, `SDL_lroundf`, `SDL_ltoa`, `SDL_ultoa`,
`SDL_strtol` and `SDL_strtoul`. Where C says `long`, they use the C# `long` or `ulong`.

### Unsupported frameworks

A program for a framework that we do not support, such as .NET 8, gets the build warning `JANSET_SDL_FRAMEWORK_UNSUPPORTED`.
[The README](https://github.com/janset2d/sdl2-cs-bindings/blob/master/README.md#platform-support) lists the supported ones and shows how to turn the warning off.

### Windows

On Windows 10 and newer there is nothing to install beside your program any more. The native libraries of preview.1 needed the
Microsoft Visual C++ Redistributable, and nothing said so: without it the first SDL call failed with a `DllNotFoundException`.

### Repairs in the native libraries

Our SDL2 and SDL2_ttf differ from the original releases in two places, on every system:

- `TTF_OpenFontIndex` and its variants open the first face for a negative index. It used to end the program.
- `SDL_UpdateTexture` and `SDL_UpdateNVTexture` put the colors of an NV12 or NV21 picture in the right place when the rectangle
  starts at an odd row or column. SDL's software renderer used to color other pixels and could write outside of its memory.

### Linux and macOS

The packages now carry the native libraries as ordinary files. The .NET SDK
copies them on build and publish, so your build no longer needs to run `tar`.

- A portable build or publish without `-r` includes SDL for the supported
  platforms. You can use the same output on those systems.
- Building or publishing no longer clears the native directory that other
  packages share with SDL. In preview.1 this could remove a library such as
  `libSkiaSharp.so` and cause a `DllNotFoundException` at startup.
- Publishing from Windows for Linux or macOS now includes the native libraries.
  For example, `dotnet publish -r linux-x64` on Windows used to leave SDL in
  an archive that the program could not load.

### Intel Macs

JPEG files open now. With preview.1 `IMG_Load` returned nothing for every JPEG on an
Intel Mac, and `IMG_GetError` said `JPEG loading error`. TIFF files with JPEG inside
failed there too. Other systems, Apple Silicon included, were not affected.

### Which native libraries changed

Compared file by file with preview.1, six libraries on seven systems:

- **Windows:** all six changed, because they no longer need the Visual C++ Redistributable.
- **SDL2 and SDL2_ttf:** changed on every system, by the two repairs above.
- **SDL2_image on Intel Macs:** changed, by the JPEG repair.
- **The other 15 did not change.** SDL2_mixer, SDL2_gfx and SDL2_net on Linux and macOS have the same bytes.
  SDL2_image on Linux and Apple Silicon differs only in the build date that it contains.

New beside SDL2 on Linux and macOS is a small `libSDL2.so` or `libSDL2.dylib`. It only leads .NET to the real library.

### Known limitations

These three of preview.1 remain:

- MIDI playback on Linux needs instrument patches and a TiMidity configuration.
  The packages contain no instruments.
- For scripts such as Arabic, set the font's script and text direction so
  SDL_ttf joins the letters correctly.
- In 32-bit processes on Windows, .NET 11.0.0 and 11.0.1 can return an incorrect
  value from a native call.

## [preview.1](https://github.com/janset2d/sdl2-cs-bindings/releases/tag/sdl2-2.32.0-preview.1)

The first public preview supplies C# bindings for SDL2 and five companion
libraries. Reference the managed package for each feature you use. NuGet
brings in the matching native package and any required Core package.

| Managed package | Package version | Bundled library |
|---|---|---|
| Janset.SDL2.Core | 2.32.0-preview.1 | SDL2 2.32.10 |
| Janset.SDL2.Image | 2.8.0-preview.1 | SDL2_image 2.8.12 |
| Janset.SDL2.Mixer | 2.8.0-preview.1 | SDL2_mixer 2.8.2 |
| Janset.SDL2.Ttf | 2.24.0-preview.1 | SDL2_ttf 2.24.0 |
| Janset.SDL2.Gfx | 1.1.0-preview.1 | SDL2_gfx 1.1.0 |
| Janset.SDL2.Net | 2.2.0-preview.1 | SDL2_net 2.2.0 |

The packages target .NET 10, .NET 11, .NET Framework 4.7.2 and .NET Standard 2.0.
They include native libraries for Windows (x86, x64 and ARM64), Linux with
glibc 2.27 or later (x64 and ARM64), and macOS 11 or later (x64 and ARM64).

### Known limitations

- On Linux and macOS, a build or publish without `-r` can remove native files
  from other packages. Specify the target runtime, for example `-r linux-x64`.
- To publish for Linux or macOS, run the publish command on Linux or macOS.
  A Windows host leaves the libraries packed.
- MIDI playback on Linux needs instrument patches and a TiMidity configuration.
  The packages contain no instruments.
- For scripts such as Arabic, set the font's script and text direction so
  SDL_ttf joins the letters correctly.
- In 32-bit processes on Windows, .NET 11.0.0 and 11.0.1 can return an incorrect
  value from a native call.
