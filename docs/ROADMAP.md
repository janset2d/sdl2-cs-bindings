# Roadmap — Janset.SDL2 / Janset.SDL3

Date: 2026-12-29

Operational summary. Remove completed work; rules belong in architecture, engineering and ADRs.
Read native versions and runtime coverage from [the manifest](../build/manifest.json), and framework
values from [build properties](../Directory.Build.props). Issues hold detailed work and acceptance.

## Now

The native harvest, family packaging, internal GitHub Packages staging and the upload into a private group on nuget.org exist. Lightweight
managed CI runs separately from the reserved full release matrix. The six libraries under [src](../src/) compile
the generated bindings, and their packages carry them. The generator is a target of the build host, reached through
`tools.cs generate-bindings`. Deterministic family stamps are committed, and release and pack validate freshness
without regenerating. The first preview of all six libraries is public on [nuget.org](https://www.nuget.org/profiles/janset2d).

## Next

In this order:

1. **Second public SDL2 preview:** a publish for Linux and macOS from Windows brings SDL along, or stops with an error that says what to do ([#337](https://github.com/janset2d/sdl2-cs-bindings/issues/337)), more tests with
   the installed packages ([#359](https://github.com/janset2d/sdl2-cs-bindings/issues/359), [#362](https://github.com/janset2d/sdl2-cs-bindings/issues/362), [#364](https://github.com/janset2d/sdl2-cs-bindings/issues/364)), and a guide for people who come from SDL2-CS ([#339](https://github.com/janset2d/sdl2-cs-bindings/issues/339)).
2. **SDL3** ([#71](https://github.com/janset2d/sdl2-cs-bindings/issues/71), [#72](https://github.com/janset2d/sdl2-cs-bindings/issues/72)) follows that preview, on the same generator, native build and package pipeline. First the repository gets a
   name for both generations ([#382](https://github.com/janset2d/sdl2-cs-bindings/issues/382)), and each generation its own native dependencies ([#356](https://github.com/janset2d/sdl2-cs-bindings/issues/356)). SDL3 keeps the older frameworks.
3. **Before the SDL2 release candidate:** a safe form or a written reason for every public function, sample programs
   ([#60](https://github.com/janset2d/sdl2-cs-bindings/issues/60)), a documentation site ([#396](https://github.com/janset2d/sdl2-cs-bindings/issues/396)), a text in the editor for the functions of SDL2_gfx ([#307](https://github.com/janset2d/sdl2-cs-bindings/issues/307)), a message box with
   own buttons ([#324](https://github.com/janset2d/sdl2-cs-bindings/issues/324)), duplicate Core-type diagnostics ([#398](https://github.com/janset2d/sdl2-cs-bindings/issues/398)) and native libraries that show only their own functions ([#288](https://github.com/janset2d/sdl2-cs-bindings/issues/288), [#286](https://github.com/janset2d/sdl2-cs-bindings/issues/286)).

Two platforms follow with SDL3. Each begins with a trial, and support follows only when the trial works. Android: the trial before the shape of the SDL3 packages
is fixed, support after the first SDL3 preview ([#395](https://github.com/janset2d/sdl2-cs-bindings/issues/395)). musl, the C library of Alpine Linux: for SDL3 and SDL2 ([#82](https://github.com/janset2d/sdl2-cs-bindings/issues/82)).

[Generation gates](architecture/binding-generation.md#promotion-evidence-gates) own the evidence for a new family.

## Release path

Internal waves, then public previews, release candidates and the stable launch.
[Packaging and release](architecture/packaging-and-release.md) owns labels, dwell times and the evidence for each step.
The brand v1.0 goal is SDL2 Core, Image, Mixer, Ttf, Gfx and Net plus SDL3 Core, Image, Mixer and Ttf, all generated, on
every supported platform and on nuget.org. SDL3 Net and shadercross wait until their upstream maturity and packaging
are assessed. The brand launch is not a package-version reset. The convenience package ([#61](https://github.com/janset2d/sdl2-cs-bindings/issues/61)) and more headless
tests ([#59](https://github.com/janset2d/sdl2-cs-bindings/issues/59)) are part of the release work.

## Open questions

| Question | Decision point |
|---|---|
| dotnet-affected library versus CLI integration | Feasibility evidence and an ADR before integration |
| Manual operation | A decision to implement or defer the family Pack/Smoke/Push helpers ([#119](https://github.com/janset2d/sdl2-cs-bindings/issues/119)) |
| RID-specific smoke versus framework-dependent resolver coverage | Promote the runtime checkpoint only with Windows/Linux/macOS evidence |
| Shared-native duplicate policy | Reopen only if pure-dynamic packaging returns; dormant under hybrid-static |
| Ultimate convenience-package versioning | After a real full-train rehearsal; core-anchored, train-anchored and prerelease-only alternatives remain open. Individual package installation must remain clear without a metapackage |
| Public dwell-time revision | Only with real consumer feedback; packaging canon owns the current rule |

The role-meta/Bindings/Native topology refactor stays parked. Any one trigger reopens it: three or
more real-consumer issues requesting bindings-only/native-only use; friction from learning-sdl2 or
another active downstream with the current two-package shape; SDL3 launch planning selects the
new shape at introduction; or brand-launch planning selects it for that wave. Evidence: internal
research, 2026-05-12, "Package Topology Refactor Research - DEFERRED".

## Known gaps

The issue holds the facts, this list says when.

- **Setup from nuget.org:** `setup` reads GitHub Packages or builds here, and cannot fetch a public set ([#370](https://github.com/janset2d/sdl2-cs-bindings/issues/370)).
- **Recovery:** an upload that stops half way and the hiding of a public version have not been tried
  ([the written way out](architecture/packaging-and-release.md#when-something-fails), [#119](https://github.com/janset2d/sdl2-cs-bindings/issues/119)).
- **Platform attributes:** only the modern assets carry `SupportedOSPlatform`, and no check compares them ([#211](https://github.com/janset2d/sdl2-cs-bindings/issues/211)).
- **win-x86 on .NET 11:** the ABI suite cannot pass until the first runtime with the upstream fix ([#229](https://github.com/janset2d/sdl2-cs-bindings/issues/229)).
- **Packed libraries:** nothing compares their exports with the imports of the bindings ([#286](https://github.com/janset2d/sdl2-cs-bindings/issues/286)).
- **One family alone:** a release always takes all of them. This ends before the first SDL3 preview, which would otherwise publish SDL2 again ([#287](https://github.com/janset2d/sdl2-cs-bindings/issues/287)).
- **Linux exports:** the satellites show symbols of the libraries inside them ([#288](https://github.com/janset2d/sdl2-cs-bindings/issues/288)).
- **MIDI on Linux:** it cannot use a sound font until SDL releases that ([#300](https://github.com/janset2d/sdl2-cs-bindings/issues/300)).
- **Memory-safety rules of C# 15:** the net11.0 assets say which calls are unsafe once Microsoft makes the switch stable, which it expects with .NET 12 or 13
  ([#313](https://github.com/janset2d/sdl2-cs-bindings/issues/313)).

## Backlog

- **Smoke fixtures and upstream tests:** tiny, test-owned, licensed samples in place of the shared branding PNG, manual diagnostics
  alongside them, and more cases from SDL's own tests ([#59](https://github.com/janset2d/sdl2-cs-bindings/issues/59)).

| Group | Issues |
|---|---|
| Behaviour of the bindings | [#100](https://github.com/janset2d/sdl2-cs-bindings/issues/100), [#207](https://github.com/janset2d/sdl2-cs-bindings/issues/207), [#209](https://github.com/janset2d/sdl2-cs-bindings/issues/209), [#211](https://github.com/janset2d/sdl2-cs-bindings/issues/211), [#229](https://github.com/janset2d/sdl2-cs-bindings/issues/229) |
| Generator | [#199](https://github.com/janset2d/sdl2-cs-bindings/issues/199), [#210](https://github.com/janset2d/sdl2-cs-bindings/issues/210), [#257](https://github.com/janset2d/sdl2-cs-bindings/issues/257) |
| Build host | [#88](https://github.com/janset2d/sdl2-cs-bindings/issues/88), [#90](https://github.com/janset2d/sdl2-cs-bindings/issues/90), [#92](https://github.com/janset2d/sdl2-cs-bindings/issues/92), [#108](https://github.com/janset2d/sdl2-cs-bindings/issues/108), [#110](https://github.com/janset2d/sdl2-cs-bindings/issues/110), [#166](https://github.com/janset2d/sdl2-cs-bindings/issues/166), [#253](https://github.com/janset2d/sdl2-cs-bindings/issues/253) |
| Packages, feeds and supply chain | [#65](https://github.com/janset2d/sdl2-cs-bindings/issues/65), [#66](https://github.com/janset2d/sdl2-cs-bindings/issues/66), [#89](https://github.com/janset2d/sdl2-cs-bindings/issues/89), [#119](https://github.com/janset2d/sdl2-cs-bindings/issues/119), [#120](https://github.com/janset2d/sdl2-cs-bindings/issues/120), [#173](https://github.com/janset2d/sdl2-cs-bindings/issues/173) |
| Waits for a date, an upstream fix or a need | [#67](https://github.com/janset2d/sdl2-cs-bindings/issues/67), [#80](https://github.com/janset2d/sdl2-cs-bindings/issues/80), [#118](https://github.com/janset2d/sdl2-cs-bindings/issues/118), [#122](https://github.com/janset2d/sdl2-cs-bindings/issues/122), [#165](https://github.com/janset2d/sdl2-cs-bindings/issues/165), [#202](https://github.com/janset2d/sdl2-cs-bindings/issues/202) |

Groups overlap. Cross-link issues rather than implementing the same work twice. Retired historical
plans and research are preserved in the companion repository; current rules remain public canon.
