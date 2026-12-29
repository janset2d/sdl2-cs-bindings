# Support

## Getting help

### Questions about using the packages

Read the [README](../README.md) first. It covers the packages, the platforms and the installation. How an SDL
function behaves is in the [SDL2 documentation](https://wiki.libsdl.org/SDL2/FrontPage). If neither answers
your question:

Ask in the
[Q&A category of Discussions](https://github.com/janset2d/sdl2-cs-bindings/discussions/categories/q-a); usage
questions are answered there.

### Bugs, missing bindings and ideas

Blank issues are disabled. Use the form that fits:

- the [bug form](https://github.com/janset2d/sdl2-cs-bindings/issues/new?template=bug_report.yml), when a
  package behaves differently than documented;
- the
  [missing-binding form](https://github.com/janset2d/sdl2-cs-bindings/issues/new?template=binding_gap.yml),
  when something that a C header declares is absent, mis-shaped or mis-typed in the bindings;
- the [feature-idea form](https://github.com/janset2d/sdl2-cs-bindings/issues/new?template=feature_idea.yml),
  for an idea that would make the packages more useful.

Before you file a bug:

1. Search the [existing issues](https://github.com/janset2d/sdl2-cs-bindings/issues). They hold the known gaps too.
2. Check which SDL library the process loaded. Each package is built and tested against one SDL version, its
   pin. The `janset-native-metadata.json` in the native package names it. Another SDL library on the machine
   is worth ruling out first.
3. Please try the latest release and tell us whether it still happens.

The bug form asks for the package version and where the package came from, the SDL library that was loaded,
the target framework, the operating system and process architecture, and a minimal reproduction. Remove
credentials and project content from everything you attach.

### SDL itself

These are unofficial .NET bindings. They are not SDL. Wrong behaviour that a C program shows with SDL's own
build too, or a function that SDL does not have, belongs to
[SDL's issue tracker](https://github.com/libsdl-org/SDL/issues), not here.

### Security issues

Use [GitHub's private vulnerability report form](https://github.com/janset2d/sdl2-cs-bindings/security/advisories/new).
Never report a vulnerability in a public issue. See the [security policy](../SECURITY.md) for the versions that receive fixes.

## Support policy

**Package versions.** Only the latest release of the `Janset.SDL2` packages is supported.

**SDL.** Each release is built and tested against one SDL version, which comes with the package. Another SDL
library may work, but the tests do not run against it.

**.NET versions.** Support covers the runtimes the packages target: .NET 10, .NET 11, and .NET Framework 4.7.2
or later. A project on another runtime, such as .NET 8, can install the `netstandard2.0` asset, but that
runtime is not tested or supported.

**Response time.** Response time is not guaranteed.
