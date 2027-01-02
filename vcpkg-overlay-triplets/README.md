# vcpkg overlay triplets

The triplets in this folder build the native packages: every dependency static, the SDL family dynamic.
A satellite such as `SDL2_image` therefore carries zlib or libpng inside its own binary, and no second copy
of such a library can collide in a consumer's folder
([#75](https://github.com/janset2d/sdl2-cs-bindings/issues/75)).
[Native build](../docs/architecture/native-build.md#hybrid-static-model) owns the policy.

| File | Content |
|---|---|
| [_hybrid-common.cmake](_hybrid-common.cmake) | Everything that the triplets share: linkage, the list of SDL ports that stay dynamic, release-only builds, hidden symbols on Linux and macOS, the oldest macOS |
| `<arch>-<system>-hybrid.cmake` | Architecture and system name, then the include of the shared fragment |

The [manifest](../build/manifest.json) maps each runtime to its triplet. A new SDL port needs its name in the matcher of the
shared fragment and, with static dependencies, a line for macOS with the names that it shows.

vcpkg finds these triplets only when a call passes the overlay flag, and the ports need theirs too.
[Native dependency maintenance](../docs/engineering/native-dependency-maintenance.md) has the commands and the
procedure for a new triplet or a new baseline.
