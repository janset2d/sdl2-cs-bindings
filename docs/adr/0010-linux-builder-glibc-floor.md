# Linux Builder glibc Floor

Date: 2026-10-06

The Linux builder base is Ubuntu 20.04 focal with glibc 2.31. This is a constitutional floor:
it is never raised and raising it is never proposed. Going lower is welcome when it needs no bad toolchain.

## Considered options

The [builder Dockerfile](../../docker/linux-builder.Dockerfile) records the original Debian buster /
glibc 2.28 plan. Buster's end of life in August 2022 and move to archived mirrors in March 2024
made that maintenance route unsuitable. Focal was adopted on 2026-04-22 for its maintained mirrors. The reach
loss for RHEL 8, AlmaLinux 8 and Debian 10 consumers on glibc 2.28 was accepted for them.

Corrected on 2026-12-26: this record had counted on standard support through 2030. That support
[ended on 31 May 2025](https://ubuntu.com/20-04); until May 2030 security updates come only with Ubuntu Pro, which
the image does not use. A monthly rebuild therefore brings no new security fixes to the packages from Ubuntu's
archive. CMake and the compilers come from other archives. This changes nothing about the floor. The SDL family and its codecs do not depend on it: vcpkg builds
them from source at our pinned baseline.

## Consequences

The generator may run in a newer-glibc stage, but it parses canonical headers from the unchanged
builder. Its newer glibc must never reach consumer natives. Builder and generator runtime requirements
are separate contracts.

AlmaLinux 8 / glibc 2.28 is a research lane for a lower floor, not permission to raise this one.
The Dockerfile retains its self-contained local explanation.
