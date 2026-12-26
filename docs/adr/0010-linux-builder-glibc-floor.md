# Linux Builder glibc Floor

Date: 2026-12-26

The Linux builder is our own image on AlmaLinux 8, with glibc 2.28 and GCC 14. The libraries that it builds load on glibc
2.27, on x64 and arm64. That is the oldest glibc that .NET 10 and 11 themselves support, so a consumer's program never
stops at our libraries first.

This is a constitutional floor: it is never raised and raising it is never proposed. Going lower is welcome when it needs
no bad toolchain; below 2.27 it helps only .NET Framework on Mono.

## Why AlmaLinux 8

The published packages of the builder before it, Ubuntu 20.04 with glibc 2.31, needed glibc 2.29 because of three functions:
`exp`, `log` and `pow`. They did not load on RHEL 8 or Debian 10, and .NET supports RHEL 8. A library that is linked against
2.28 takes the older versions of the three, and nothing else in our libraries is newer than 2.27.

AlmaLinux 8 is a free rebuild of RHEL 8 with security updates until 2029. Its GCC Toolset brings GCC 14 and keeps the old
`libstdc++`. Ubuntu 20.04 had taken GCC 11 from an unofficial archive, and its free updates ended on
[31 May 2025](https://ubuntu.com/20-04).

## Considered options

- **Stay on Ubuntu 20.04:** no work, and no RHEL 8.
- **Ubuntu 18.04 as a system root for a newer Clang, as .NET builds itself:** the same floor. Its Wayland 1.16 is too old for
  SDL, which wants 1.18, and vcpkg would need its own toolchain file for the system root.
- **CentOS 7 or zig for glibc 2.17:** out of support, or not pinned by those who use it, and .NET does not run there.

## History

The first plan was Debian 10, whose archive had just moved. Ubuntu 20.04 followed on 2026-04-22.

## Consequences

- What a distribution lacks, the image adds: a newer autoconf, Python 3.12, the MIDI instruments for a test. Nothing that
  is added may bring a newer glibc into a library. The release run checks the harvested files with `VerifyGlibcFloor`.
- A harvest directly on a developer's Linux binds to the glibc of that machine. The release run and `tools.cs harvest-linux`
  build in the image, for others too.
- The generator may run in a newer-glibc stage. Its glibc never reaches consumer natives.
- The [Dockerfile](../../docker/linux-builder.Dockerfile) explains itself.
