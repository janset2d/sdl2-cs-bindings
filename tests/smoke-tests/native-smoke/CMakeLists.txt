cmake_minimum_required(VERSION 3.20)
project(native-smoke LANGUAGES C)

# ---------------------------------------------------------------------------
# Build options
# ---------------------------------------------------------------------------
option(SMOKE_INTERACTIVE "Enable interactive mode (real display + audio)" OFF)
# sdl2-net is in native scope today but remains a managed-package placeholder.
# Give CI / contributors a safe off-switch for triplets where the upstream vcpkg
# port is flaky so a net-only failure does not block the rest of the native smoke.
option(SMOKE_INCLUDE_NET "Include SDL2_net in the native smoke harness" ON)

# ---------------------------------------------------------------------------
# SDL2 core + all satellites via vcpkg
# ---------------------------------------------------------------------------
set(layout_install "${VCPKG_INSTALLED_DIR}/${VCPKG_TARGET_TRIPLET}")
find_package(SDL2       CONFIG REQUIRED PATHS "${layout_install}" NO_DEFAULT_PATH)
find_package(SDL2_image CONFIG REQUIRED PATHS "${layout_install}" NO_DEFAULT_PATH)
find_package(SDL2_mixer CONFIG REQUIRED PATHS "${layout_install}" NO_DEFAULT_PATH)
find_package(SDL2_ttf   CONFIG REQUIRED PATHS "${layout_install}" NO_DEFAULT_PATH)
find_package(sdl2-gfx   CONFIG REQUIRED PATHS "${layout_install}" NO_DEFAULT_PATH)
if(SMOKE_INCLUDE_NET)
    find_package(SDL2_net CONFIG REQUIRED PATHS "${layout_install}" NO_DEFAULT_PATH)
endif()

# ---------------------------------------------------------------------------
# Executable
# ---------------------------------------------------------------------------
add_executable(native-smoke main.c binding_layout.c)
set_target_properties(native-smoke PROPERTIES EXPORT_COMPILE_COMMANDS ON)

# Hash installed header inputs by name and content, independent of the checkout path.
file(GLOB layout_headers RELATIVE "${layout_install}/include/SDL2" "${layout_install}/include/SDL2/*.h")
list(SORT layout_headers)
set(layout_header_hashes "")
foreach(header IN LISTS layout_headers)
    file(SHA256 "${layout_install}/include/SDL2/${header}" digest)
    string(APPEND layout_header_hashes "${header}:${digest}\n")
endforeach()
string(SHA256 layout_headers_sha "${layout_header_hashes}")

set(layout_root "${CMAKE_CURRENT_SOURCE_DIR}/../../..")
set(layout_config_hashes "")
foreach(input IN ITEMS "vcpkg.json" "build/manifest.json" "vcpkg-overlay-triplets/${VCPKG_TARGET_TRIPLET}.cmake"
    "vcpkg-overlay-triplets/_hybrid-common.cmake"
    "tests/smoke-tests/native-smoke/CMakePresets.json" "tests/smoke-tests/native-smoke/CMakeLists.txt")
    file(SHA256 "${layout_root}/${input}" digest)
    string(APPEND layout_config_hashes "${input}:${digest}\n")
endforeach()
file(SHA256 "${CMAKE_TOOLCHAIN_FILE}" layout_toolchain_sha)
string(APPEND layout_config_hashes "toolchain:${layout_toolchain_sha}\n")
string(SHA256 layout_config_sha "${layout_config_hashes}")

execute_process(COMMAND git rev-parse HEAD WORKING_DIRECTORY "${layout_root}"
    OUTPUT_VARIABLE layout_commit OUTPUT_STRIP_TRAILING_WHITESPACE COMMAND_ERROR_IS_FATAL ANY)
set(layout_sources "")
set(layout_sources_match true)
foreach(input IN ITEMS CMakeLists.txt CMakePresets.json binding_layout.c binding_layout.inc main.c)
    set(source "tests/smoke-tests/native-smoke/${input}")
    file(SHA256 "${layout_root}/${source}" digest)
    string(APPEND layout_sources "${input}:${digest}\n")
    execute_process(COMMAND git hash-object --no-filters "${source}" WORKING_DIRECTORY "${layout_root}"
        OUTPUT_VARIABLE source_blob OUTPUT_STRIP_TRAILING_WHITESPACE COMMAND_ERROR_IS_FATAL ANY)
    execute_process(COMMAND git rev-parse --verify "${layout_commit}:${source}" WORKING_DIRECTORY "${layout_root}"
        OUTPUT_VARIABLE committed_blob OUTPUT_STRIP_TRAILING_WHITESPACE ERROR_QUIET)
    if(NOT source_blob STREQUAL committed_blob)
        set(layout_sources_match false)
    endif()
endforeach()
string(SHA256 layout_sources_sha "${layout_sources}")
file(GENERATE OUTPUT "${CMAKE_CURRENT_BINARY_DIR}/binding-layout-profile.txt"
    CONTENT "${CMAKE_C_COMPILER_ID}\n${CMAKE_C_COMPILER_VERSION}\n${CMAKE_C_COMPILER}\n${VCPKG_TARGET_TRIPLET}\n${layout_headers_sha}\n${layout_config_sha}\n${layout_commit}\n${layout_sources_sha}\n${layout_sources_match}\n")

target_link_libraries(native-smoke PRIVATE
    $<TARGET_NAME_IF_EXISTS:SDL2::SDL2main>
    SDL2::SDL2
    SDL2_image::SDL2_image
    SDL2_mixer::SDL2_mixer
    SDL2_ttf::SDL2_ttf
    SDL2::SDL2_gfx
)

if(SMOKE_INCLUDE_NET)
    target_link_libraries(native-smoke PRIVATE SDL2_net::SDL2_net)
    target_compile_definitions(native-smoke PRIVATE SMOKE_INCLUDE_NET=1)
endif()

if(SMOKE_INTERACTIVE)
    target_compile_definitions(native-smoke PRIVATE SMOKE_INTERACTIVE=1)
endif()

set(SMOKE_PNG_ASSET "${CMAKE_CURRENT_SOURCE_DIR}/../../../assets/janset2d-sdl-min.png")
configure_file("${SMOKE_PNG_ASSET}" "${CMAKE_CURRENT_BINARY_DIR}/janset2d-sdl-min.png" COPYONLY)

# ---------------------------------------------------------------------------
# Copy SDL2 DLLs next to the executable (Windows only)
# vcpkg hybrid triplet builds release-only DLLs. On Windows the dynamic
# linker searches the executable's directory first, so we need them there.
# ---------------------------------------------------------------------------
if(WIN32)
    set(_SDL_BIN_DIR "${VCPKG_INSTALLED_DIR}/${VCPKG_TARGET_TRIPLET}/bin")
    file(GLOB _SDL_DLLS "${_SDL_BIN_DIR}/SDL2*.dll")
    foreach(_dll ${_SDL_DLLS})
        add_custom_command(TARGET native-smoke POST_BUILD
            COMMAND ${CMAKE_COMMAND} -E copy_if_different "${_dll}" "$<TARGET_FILE_DIR:native-smoke>"
            COMMENT "Copying ${_dll}")
    endforeach()
endif()
