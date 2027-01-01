# Roadmap — Janset.SDL2 / Janset.SDL3

Date: 2027-01-01

Where the project goes, and in which order. It lists no single jobs: an [issue](https://github.com/janset2d/sdl2-cs-bindings/issues)
says what a job is and what is missing, and the [project board](https://github.com/orgs/janset2d/projects/1) says which release it belongs to.
[Where work stands](engineering/workflow.md#where-work-stands) has the rule. This page changes when the direction changes, not when a job is done.

## The goal

The best SDL binding library for .NET, for SDL2 and SDL3 side by side. Version 1.0 of the brand is SDL2 Core, Image, Mixer, Ttf, Gfx
and Net plus SDL3 Core, Image, Mixer and Ttf: all generated, on every supported platform and on nuget.org. It does not reset the
versions of the packages.

## The order

1. **SDL2 as public previews.** The first two made the packages dependable: a publish from Windows for Linux or macOS
   brings SDL along or stops with an error that says what to do, and more tests run with the installed packages.
2. **SDL2 in longer and real use.** The packages run for a long time and in sample programs, they open real windows and play
   real sound, and a check refuses a native library that shows more than its own functions. A third public preview ends this
   step, so that what it repairs reaches users before SDL3 builds on the same generator.
3. **Room for two generations.** The repository gets a name for both, then each generation its own native dependencies and its own
   release.
4. **SDL3 beside SDL2**, on the same generator, native build and package pipeline. SDL3 keeps the older frameworks.
5. **The SDL2 release candidate.** Before it, every public function has a safe form or a written reason, and there is a
   documentation site.
6. **The stable launch.**

[Packaging and release](architecture/packaging-and-release.md#promotion-gates) owns the evidence for each step, and the
[generation gates](architecture/binding-generation.md#promotion-evidence-gates) the evidence for a new family.

## More platforms and libraries

Android and musl begin with a trial each, and support follows only when the trial works.

- **Android**, with SDL3 only. The trial comes before the shape of the SDL3 packages is fixed, the support after the first SDL3
  preview for the desktop.
- **musl**, the C library of Alpine Linux, for SDL3 with its first packages and for SDL2 before its release candidate.
- **SDL3_net** has a release upstream; whether and when it joins is not decided. **SDL3_shadercross** waits until upstream is ready
  and somebody has looked at how to package it.
