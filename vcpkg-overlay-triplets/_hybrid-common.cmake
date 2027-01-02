# Shared hybrid-static + dynamic-SDL-family fragment for all hybrid overlay triplets.
#
# Each per-triplet file (x64-windows-hybrid, arm64-linux-hybrid, ...) sets arch /
# CMake system name / OSX architectures, then includes this file. All behavioral
# invariants for the hybrid packaging strategy live here so a new SDL port (e.g.
# sdl3-image) lands in one place rather than being duplicated across 7 triplet files.
#
# Invariants:
#   - Default library linkage: static. Transitive deps (zlib, libpng, libjpeg, etc.)
#     become .lib/.a archives that link directly into satellite DLLs/so/dylibs.
#   - Windows C runtime: the part of the compiler is linked in, the Universal C Runtime stays shared.
#   - SDL family linkage override: DYNAMIC so we ship SDL2.dll / libSDL2.so and the
#     satellite shared libraries that depend on it. Core SDL2 is the only external
#     dynamic dependency a satellite is allowed to carry; PreFlight validation rejects
#     any broader dynamic closure.
#   - Unix-only (Linux/Darwin): -fvisibility=hidden and a linker option, so a satellite
#     shows its own functions and none of its static dependencies.
#   - Linux-only: VCPKG_FIXUP_ELF_RPATH so the satellite .so files resolve libSDL2.so
#     at runtime via the packaged rpath layout.
#   - VCPKG_BUILD_TYPE=release: we ship no debug builds.

# vcpkg puts only the triplet file itself into the key of its binary cache. Without this line it reuses a package that
# was built with other settings of this file.
set(VCPKG_HASH_ADDITIONAL_FILES "${CMAKE_CURRENT_LIST_FILE}")

set(VCPKG_CRT_LINKAGE dynamic)
set(VCPKG_LIBRARY_LINKAGE static)
set(VCPKG_BUILD_TYPE release)

if(NOT VCPKG_CMAKE_SYSTEM_NAME)
    # No system name is Windows. It has no VCRUNTIME140 or MSVCP140, so they are linked in. A static runtime would bring its
    # own Universal C Runtime too, with memory and FILE* of its own, unless the linker takes the import library of the
    # shared one. Only for release: CMake links its probes with the debug runtime.
    set(VCPKG_CRT_LINKAGE static)
    set(VCPKG_LINKER_FLAGS_RELEASE "/NODEFAULTLIB:libucrt.lib /DEFAULTLIB:ucrt.lib")
endif()

# SDL family: these are the dynamic shared libraries we ship. Extend this regex when
# a new SDL port enters scope (e.g. SDL3 bring-up) so the hybrid model covers it
# automatically across every triplet.
if(PORT MATCHES "^(sdl2|sdl2-image|sdl2-mixer|sdl2-ttf|sdl2-gfx|sdl2-net)$")
    set(VCPKG_LIBRARY_LINKAGE dynamic)
endif()

# SDL2_mixer: the decoders that come with its source instead of codec libraries. The stock port switches them off
# when it gets no codec feature. These options follow the port's own ones, and CMake takes the last.
if(PORT STREQUAL "sdl2-mixer")
    set(VCPKG_CMAKE_CONFIGURE_OPTIONS
        -DSDL2MIXER_MP3=ON
        -DSDL2MIXER_FLAC=ON
        -DSDL2MIXER_FLAC_DRFLAC=ON
        -DSDL2MIXER_MIDI_NATIVE=ON
        -DSDL2MIXER_MOD_XMP=OFF)
endif()

# Without it a library asks for the macOS version of the machine that built it. 11.0 is the first macOS on Apple Silicon.
if(VCPKG_CMAKE_SYSTEM_NAME STREQUAL "Darwin")
    set(VCPKG_OSX_DEPLOYMENT_TARGET 11.0)
    # CMake 4 names no SDK by itself. Apple's compiler then reads /usr/local/include, Homebrew's folder on Intel, before
    # vcpkg's headers.
    set(VCPKG_OSX_SYSROOT macosx)
endif()

if(VCPKG_CMAKE_SYSTEM_NAME STREQUAL "Linux" OR VCPKG_CMAKE_SYSTEM_NAME STREQUAL "Darwin")
    # Hide transitive-dep symbols from the dynamic satellite's export table.
    set(VCPKG_C_FLAGS "-fvisibility=hidden")
    set(VCPKG_CXX_FLAGS "-fvisibility=hidden -fvisibility-inlines-hidden")

    if(VCPKG_CMAKE_SYSTEM_NAME STREQUAL "Linux")
        set(VCPKG_FIXUP_ELF_RPATH ON)
        # Some dependencies mark their functions as public, and that wins over the flags above.
        set(VCPKG_LINKER_FLAGS "-Wl,--exclude-libs,ALL")

        if(PORT STREQUAL "sdl2")
            # ALSA and D-Bus are the system's, like X11 and PulseAudio: SDL opens them at run time. The vcpkg ports are
            # static libraries, so ALSA, which is LGPL, would be linked into SDL and could not load its own plugins.
            set(VCPKG_CMAKE_CONFIGURE_OPTIONS -DSDL_ALSA=ON -DSDL_DBUS=ON)
        endif()
    # Apple's linker gets the names that stay visible.
    elseif(PORT STREQUAL "sdl2-image")
        set(VCPKG_LINKER_FLAGS "-Wl,-exported_symbol,_IMG_*")
    elseif(PORT STREQUAL "sdl2-mixer")
        set(VCPKG_LINKER_FLAGS "-Wl,-exported_symbol,_Mix_*")
    elseif(PORT STREQUAL "sdl2-ttf")
        set(VCPKG_LINKER_FLAGS "-Wl,-exported_symbol,_TTF_*")
    endif()
endif()
