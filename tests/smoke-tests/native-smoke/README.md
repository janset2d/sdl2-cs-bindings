# Native Smoke Test

This C program exercises the vcpkg-built SDL2 libraries before packaging. It runs without
the managed bindings. See [binding testing](../../../docs/engineering/binding-testing.md#native-and-package-smoke)
for the functional tests to add and the separate package-consumer checks.

## What It Tests

The [headless checks](main.c) use dummy video and audio drivers.

| Library | What the harness checks | What it leaves untested |
| --- | --- | --- |
| Core | Audio, timer and video initialization | Physical devices |
| Image | Codec flags, dimensions and pixels against BMP or reference points for PNG, JPEG, TIFF, WebP and AVIF | Animation playback |
| Mixer | Decoder registration, exact lossless PCM (24-bit FLAC as 16-bit), lossy frame counts, energy, channel tones, tracker metadata and MOD/S3M playback | Speakers and system MIDI output |
| Ttf | Amiri ink and gaps for three Arabic letters with and without joining | Other scripts |
| Gfx | Hidden software renderer, visible and clipped circles, box, line, triangle, text, rotation and pixel inversion | Hardware rendering |
| Net | UDP loopback payload | External networks |

The [shared fixtures](../../fixtures/media/) include source revisions, sizes, hashes and licenses.
The headless program loads pictures, audio and the font by path and stream. Linux synthesizes
one MIDI note with the FluidR3 whistle. Windows and macOS check MIDI loading and type only.
The [package tests](../package-smoke/PackageConsumer.Smoke/PackageSmokeTests.cs) exercise PNG, TIFF, WebP, AVIF,
WAV, FLAC, Arabic rendering, circle pixels and TCP loopback through the installed bindings.

## Two Modes

| Mode | Source | Preset name | Tests | What it does | Use case |
| --- | --- | --- | --- | --- | --- |
| **Headless** | `CMakePresets.json` (VCS-tracked) | `<rid>` (Release), `<rid>-debug` (Debug) | Core, codecs, rendering, Net | Dummy audio/video drivers, no display needed | CI, automated validation |
| **Interactive** | `CMakeUserPresets.json` (developer-local; opt-in via `CMakeUserPresets.json.example` template) | `<rid>-interactive` | Library checks and window lifecycle | Real display + audio, opens a window, renders SDL2_gfx circle | Local debugging, F5 in IDE |

The interactive variant moved out of `CMakePresets.json` (P8 closure, 2026-04-25) into a developer-local opt-in pattern aligned with the official [`cmake-presets(7)` recommendation](https://cmake.org/cmake/help/latest/manual/cmake-presets.7.html#user-presets) — VCS-tracked presets carry only the canonical Release/Debug axis; per-developer feature toggles like `SMOKE_INTERACTIVE` ride `CMakeUserPresets.json` (gitignored). See **[Interactive Mode](#interactive-mode)** below for opt-in steps.

## Prerequisites

Build the hybrid triplet for the selected RID first. See the
[vcpkg install procedure](../../../docs/engineering/native-dependency-maintenance.md#install-and-caches)
and [tracked presets](CMakePresets.json).

### Windows

- **Visual Studio 2022/2025** with C++ desktop workload (provides MSVC compiler)
- **CMake 3.20+**: `winget install Kitware.CMake`
- **Ninja**: `winget install Ninja-build.Ninja`

> **Note:** CMake and vcpkg do NOT conflict. vcpkg downloads and uses its own internal cmake via absolute path (`external/vcpkg/downloads/tools/cmake-*/`). Your global cmake installation is only used for this smoke test project, never for vcpkg port builds.

### Linux

- GCC or Clang: `sudo apt install build-essential`
- CMake: `sudo apt install cmake`
- Ninja: `sudo apt install ninja-build`
- The headers of the desktop libraries that SDL opens at run time. The [builder image](../../../docker/linux-builder.Dockerfile)
  has the complete list; on Ubuntu it starts with `libasound2-dev libpulse-dev libdbus-1-dev libibus-1.0-dev libx11-dev
  libxext-dev libwayland-dev libxkbcommon-dev libegl1-mesa-dev`.
- NASM on x64, for the AVIF decoder: `sudo apt install nasm`

### macOS

- Xcode Command Line Tools: `xcode-select --install`
- CMake: `brew install cmake`
- Ninja: `brew install ninja`
- NASM on Intel, for the AVIF decoder: `brew install nasm`

## Build & Run

### Windows — Developer PowerShell (recommended)

Open **"Developer PowerShell for VS"** from Start menu (this loads MSVC environment), then:

```powershell
cd tests\smoke-tests\native-smoke
cmake --preset win-x64
cmake --build build\win-x64
.\build\win-x64\native-smoke.exe
```

### Windows — Developer Command Prompt

```cmd
cd tests\smoke-tests\native-smoke
cmake --preset win-x64
cmake --build build\win-x64
build\win-x64\native-smoke.exe
```

### Windows — any other shell

From the repository root. Both targets find Visual Studio by themselves. The second one builds and runs the program and checks the harvest too:

```bash
dotnet run --file tools.cs -- build --target Harvest --rid win-x64
dotnet run --file tools.cs -- build --target NativeSmoke --rid win-x64
```

### Linux

```bash
cd tests/smoke-tests/native-smoke
cmake --preset linux-x64
cmake --build build/linux-x64
./build/linux-x64/native-smoke
```

### macOS

```bash
cd tests/smoke-tests/native-smoke
cmake --preset osx-x64
cmake --build build/osx-x64
./build/osx-x64/native-smoke
```

## Interactive Mode

Interactive presets are developer-local — opt in by copying the template into a real `CMakeUserPresets.json` (gitignored, auto-detected by CMake / CLion / VS 2022 17.5+ alongside `CMakePresets.json`):

```bash
# From tests/smoke-tests/native-smoke/
cp CMakeUserPresets.json.example CMakeUserPresets.json
```

The template ships interactive variants for every supported RID (`win-{x64,x86,arm64}-interactive`, `linux-{x64,arm64}-interactive`, `osx-{x64,arm64}-interactive`); each inherits its `<rid>-debug` parent and adds `SMOKE_INTERACTIVE=ON`. Once `CMakeUserPresets.json` exists, the IDE preset drop-down shows the interactive variants alongside the canonical Release/Debug pair without further configuration.

Configure + build + run:

```bash
# Configure + build (Windows x64 example)
cmake --preset win-x64-interactive
cmake --build build/win-x64-interactive

# Run — opens a window with SDL2_gfx circle + text, auto-closes after 3s
.\build\win-x64-interactive\native-smoke.exe
```

CLI alternative without the UserPresets file (one-off, no IDE wiring):

```bash
cmake --preset win-x64-debug -DSMOKE_INTERACTIVE=ON
cmake --build build/win-x64-debug
.\build\win-x64-debug\native-smoke.exe
```

Interactive mode runs the library checks first, then opens and renders a window.

- Creates an 800x600 SDL window
- Renders a circle using SDL2_gfx primitives
- Displays "Janset.SDL2 Hybrid Static - All satellites OK"
- Auto-closes after 3 seconds

## IDE Setup

### Visual Studio 2022/2025

1. File → Open → Folder → select `tests/smoke-tests/native-smoke/`
2. VS auto-detects `CMakePresets.json` and shows presets in toolbar dropdown
3. Select a preset such as "Windows x64 (Release)" or a local interactive preset
4. Build: Ctrl+Shift+B
5. Debug: F5 (set breakpoints in main.c, full MSVC debugging)

### VS Code + CMake Tools

1. Open `tests/smoke-tests/native-smoke/` folder in VS Code
2. Install the **"CMake Tools"** extension (ms-vscode.cmake-tools)
3. CMakePresets.json auto-detected — select configure preset from status bar
4. Build: Ctrl+Shift+B or CMake sidebar
5. Debug: F5 (configure a `cppdbg` launch config, or use CMake Tools' debug button)

### CLion 2026.1+ / JetBrains

CLion has native CMake support and reads CMakePresets.json directly. Setup requires one-time toolchain configuration on Windows:

**First-time setup (Windows):**

1. Open `tests/smoke-tests/native-smoke/` folder in CLion
2. Settings → Build, Execution, Deployment → **Toolchains**:
   - **Make "Visual Studio" the default toolchain** (move it above MinGW)
   - CLion bundles MinGW which uses GCC — our vcpkg libraries are MSVC-compiled, ABI incompatible with MinGW
   - Visual Studio toolchain should auto-detect VS install path, amd64 architecture, MSVC compiler
3. Settings → Build, Execution, Deployment → **CMake**:
   - **Delete or disable the "Debug" profile** — this is CLion's auto-generated default that doesn't use our presets
   - Look for the tracked profiles, such as "Windows x64 (Release)", and any local interactive profiles.
   - Enable the profiles you want to use
4. Click OK, CLion reloads CMake

**First-time setup (Linux/macOS):**

1. Open `tests/smoke-tests/native-smoke/` folder in CLion
2. Toolchains: default system toolchain (GCC/Clang) works out of the box
3. CMake: select a preset such as "Linux x64 (Release)"

**Building and running:**

- Select preset from the CMake tab or toolbar dropdown
- Build: Ctrl+F9 or Build menu
- Run: Shift+F10
- Debug: Shift+F9 (LLDB on Windows/macOS, GDB on Linux — breakpoints, stepping, watch all work)

**Known issues:**

- `CMAKE_TOOLCHAIN_FILE` "unused variable" warning — cosmetic, vcpkg toolchain works correctly despite the warning
- Linux/macOS presets show as unavailable on Windows (expected — they have platform conditions)
- CLion uses its own bundled CMake+Ninja, not system-installed ones — this is fine

### IntelliJ IDEA

IntelliJ IDEA does **not** include C/C++ support. CLion is a separate JetBrains product. If you have the JetBrains All Products Pack, use CLion. Otherwise, VS Code + CMake Tools is the best free cross-platform alternative.

## Expected Output

The program prints the mode, library versions, individual results, decoder names and a
summary. Interactive mode also reports the window lifecycle. Check the exit code as well as
the summary: writing requested layout measurements can fail after `Result: ALL PASS`.

## Native layout receipt

The Cake `NativeSmoke` target runs the preset executable it built with the resolved vcpkg
installation. A full run clears the previous `artifacts/binding-layout/<rid>/native.json` and
publishes schema 2 after the smoke checks and verification of the complete family set and closure.
A list that names every library once counts as a full run. A run with fewer libraries neither clears nor
writes the receipt, so an older one stays on disk. For fresh evidence run `NativeSmoke` without `--library`
directly before the comparison.

Before it measures, a full run checks that the harvested payload is complete and has the bytes of the
installation. Where vcpkg wrote an SPDX record, the installed libraries and headers must match it. A difference
fails the target.

The receipt holds the measured rows, the RID, the commit and whether the measured sources match it, the
compiler with its version, target and compile command, and a hash over the installed headers.

`binding_layout.inc` lists complete records and enums from the selected public C headers.
The compiler measures record size, alignment and member paths, including union arms.
Array rows include element extent, count and stride. A member's effective alignment accounts
for the enclosing storage. Enum rows include width, signedness and the signed and unsigned
interpretations of enumerator bits. WinRT-only enums carry their guard and owning view.
`binding_macros.inc` calls the function-like macros with a few arguments, and each row holds the result.
Opaque pointer shells and quarantined declarations have explicit dispositions.

The [binding testing guide](../../../docs/engineering/binding-testing.md) describes what
compiler and runtime evidence prove.

## How It Works

The project uses existing vcpkg packages with `VCPKG_MANIFEST_MODE=OFF`. Direct CMake preset runs
default to the checkout's `vcpkg_installed/` tree. Cake passes the install root and toolchain it
resolved for the invocation.

[Harvest](../../../docs/architecture/native-build.md#hybrid-static-model) checks the binary
dependency closure. The [CMake project](CMakeLists.txt) links against the vcpkg installation
and on Windows copies `SDL2*.dll` from that installation beside the executable. A successful
run alone does not identify the file the loader chose or test the files of a NuGet package.

## Troubleshooting

### "Could not find SDL2" / find_package fails

- Make sure you've run the vcpkg hybrid build first (`vcpkg install --triplet x64-windows-hybrid --overlay-triplets=./vcpkg-overlay-triplets --overlay-ports=./vcpkg-overlay-ports` from repo root)
- Check that `vcpkg_installed/x64-windows-hybrid/share/SDL2/SDL2Config.cmake` exists
- In IDE: verify the correct preset is selected (not the default "Debug" profile)

### CLion: "No CMAKE_C_COMPILER could be found"

- CLion is using MinGW (default). Switch to Visual Studio toolchain:
  - Settings → Toolchains → move "Visual Studio" above "MinGW"
- Our vcpkg libraries are MSVC-compiled — MinGW (GCC) has ABI incompatibility

### CLion: "Debug" profile fails but preset profiles work

- Delete or disable the "Debug" profile in Settings → CMake
- It's CLion's auto-generated default that doesn't use CMakePresets.json

### "CMAKE_TOOLCHAIN_FILE unused variable" warning

- Cosmetic warning, safe to ignore. The vcpkg toolchain does its work during the `project()` call, then CMake reports it as "unused" even though it has already been processed.

### Interactive mode: no audio

- Interactive mode opens the device and checks codec registration. The sample comparisons and MOD and S3M playback use the headless dummy driver.
