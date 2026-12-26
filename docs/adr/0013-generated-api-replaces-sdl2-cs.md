# The generated API replaces the SDL2-CS API

Date: 2026-12-26

The managed packages compile the generated bindings in place of the SDL2-CS sources, all five families in one change,
and the assemblies take the names of their packages: `Janset.SDL2.Core.dll` instead of `SDL2.Core.dll`. The first public
preview then carries the API that stays, so its users never migrate.

[ADR-0001](0001-d3seg-and-package-first.md#breaking-managed-api-changes) asks for this record when the managed API breaks
without a new upstream version.

## Considered options

- **Ship a preview on SDL2-CS and switch later:** every early user would migrate once for nothing.
- **Keep the old assembly names:** another package with SDL2-CS inside can bring the same file name, and the name would say
  nothing about the origin.
- **Family by family:** a satellite uses the types of Core, so a mixed set does not compile.

## Consequences

- Only the internal packages on GitHub Packages carried the old API. Whoever uses one upgrades all families together
  and compiles again. There is no compatibility layer.
- Types stand beside the class instead of inside it: `SDL_Event`, not `SDL.SDL_Event`. The satellites have a namespace
  each, for example `SDL2.Image`.
- .NET Standard and .NET Framework consumers get `System.Memory` as a dependency.
- A satellite from before the change and a Core from after it do not work together, nor the other way round.
