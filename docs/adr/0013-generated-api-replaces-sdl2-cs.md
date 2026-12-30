# The generated API replaces the SDL2-CS API

Date: 2026-12-29

The managed packages compile the generated bindings in place of the SDL2-CS sources, all five families in one change,
and the assemblies take the names of their packages: `Janset.SDL2.Core.dll` instead of `SDL2.Core.dll`. The namespaces are
ours as well: `Janset.SDL2` for Core and `Janset.SDL2.Image`, `.Mixer`, `.Ttf` and `.Gfx` for the satellites. Users of the
first public preview avoid the switch from SDL2-CS. They still need to [migrate six groups of constants](0015-sdl3-names-for-sdl2-constants.md).

[ADR-0001](0001-d3seg-and-package-first.md#breaking-managed-api-changes) asks for this record when the managed API breaks
without a new upstream version.

## Considered options

- **Ship a preview on SDL2-CS and switch later:** every early user would migrate once for nothing.
- **Keep the old assembly names:** another package with SDL2-CS inside can bring the same file name, and the name would say
  nothing about the origin.
- **Keep the namespace `SDL2`:** the examples on the web begin with `using SDL2;`. But SDL2-CS and its forks define
  `SDL2.SDL` too, and a project that references one of them beside us does not compile (CS0433). With our own name both
  stand side by side, so a program can move file by file.
- **Family by family:** a satellite uses the types of Core, so a mixed set does not compile.

## Consequences

- Only the internal packages on GitHub Packages carried the old API. Whoever uses one upgrades all families together
  and compiles again. There is no compatibility layer.
- Types stand beside the class instead of inside it: `SDL_Event`, not `SDL.SDL_Event`.
- .NET Standard and .NET Framework consumers get `System.Memory` as a dependency.
- A satellite from before the change and a Core from after it do not work together, nor the other way round.
