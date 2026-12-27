# Roadmap — Janset.SDL2 / Janset.SDL3

Date: 2026-12-27

Operational summary. Remove completed work; rules belong in architecture, engineering and ADRs.
Read native versions and runtime coverage from [the manifest](../build/manifest.json), and framework
values from [build properties](../Directory.Build.props). Issues hold detailed work and acceptance.

## Now

The native harvest, family packaging and internal GitHub Packages staging pipeline exist. Lightweight
managed CI runs separately from the reserved full release matrix. The five libraries under [src](../src/) compile
the generated bindings, and their packages carry them. The generator is a target of the build host, reached through
`tools.cs generate-bindings`. Deterministic family stamps are committed, and release and pack validate freshness
without regenerating. No published package carries the generated bindings yet.

## Next

In this order:

1. **Everyday calls without `unsafe`:** a type for each record that SDL owns, such as `SDL_Surface`, because loading a picture
   still needs a pointer; then text that the caller frees such as the clipboard,
   the error macros of the satellites, macro helpers, buffers behind a `void *` ([#283](https://github.com/janset2d/sdl2-cs-bindings/issues/283)), runtime endian aliases and Mixer callback lifetimes. The net11.0 and net10.0 assets take the memory-safety rules of C# 15 with it, although they
   are a preview. Benchmarks measure speed and garbage ([#241](https://github.com/janset2d/sdl2-cs-bindings/issues/241)).
2. **Nothing of SDL goes unnoticed** ([#281](https://github.com/janset2d/sdl2-cs-bindings/issues/281)): a header, function or type that SDL adds stops the generation until it is
   generated or left out with a reason.
3. **SDL's documentation in the editor** ([#279](https://github.com/janset2d/sdl2-cs-bindings/issues/279)).
4. **First public SDL2 preview** ([#63](https://github.com/janset2d/sdl2-cs-bindings/issues/63)): Core, Image, Mixer, Ttf and Gfx with generated bindings, green on every supported
   platform. It does not wait for the last friendly form or for Net ([#58](https://github.com/janset2d/sdl2-cs-bindings/issues/58)).
5. **SDL3** ([#71](https://github.com/janset2d/sdl2-cs-bindings/issues/71), [#72](https://github.com/janset2d/sdl2-cs-bindings/issues/72)) starts when that preview is out, on the same generator, native build and package pipeline. It
   keeps the older frameworks.
6. **Before the SDL2 release candidate:** a safe form or a written reason for every public function, Net, samples
   ([#60](https://github.com/janset2d/sdl2-cs-bindings/issues/60)), duplicate Core-type diagnostics and pack symbol checks.

New platforms follow with SDL3. Android serves a game library first; Alpine's musl ([#82](https://github.com/janset2d/sdl2-cs-bindings/issues/82)) comes after it.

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
| Public orchestration and promotion mechanism | Before first nuget.org prerelease; manual dispatch versus a single release-object event remains a design question, not a return to per-tag fan-out |
| Recovery/manual operation | Decided: reuse the normal pipeline with an explicit version mapping. Open: an operator runbook with credential provisioning, explicit feed and audit trail, and a decision to implement or defer the family Pack/Smoke/Push helpers ([#119](https://github.com/janset2d/sdl2-cs-bindings/issues/119)) |
| RID-specific smoke versus framework-dependent resolver coverage | Promote the runtime checkpoint only with Windows/Linux/macOS evidence |
| Linux MIDI runtime packaging | Before first public Mixer release; Timidity configuration/patch data and native MIDI are distinct contracts |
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

Before the first public preview:

- **Publishing:** nothing publishes to nuget.org yet, and setup cannot read from it ([#63](https://github.com/janset2d/sdl2-cs-bindings/issues/63)). The newest packages on GitHub Packages
  still carry the SDL2-CS API, so the sandbox and the consumer tests need `setup --source=local` until the first wave with generated bindings.
- **Checks before publishing:** nothing refuses a version that a feed already holds, or a satellite without its Core ([#285](https://github.com/janset2d/sdl2-cs-bindings/issues/285)).
- **Recovery:** a run that published only some of the packages has no written way out ([#119](https://github.com/janset2d/sdl2-cs-bindings/issues/119)).
- **Native AOT:** no published consumer proves it ([#252](https://github.com/janset2d/sdl2-cs-bindings/issues/252)).

Later:

- **Platform attributes:** only the modern assets carry `SupportedOSPlatform`, and no check compares them ([#211](https://github.com/janset2d/sdl2-cs-bindings/issues/211)).
- **win-x86 on .NET 11:** the ABI suite cannot pass until the first runtime with the upstream fix ([#229](https://github.com/janset2d/sdl2-cs-bindings/issues/229)).
- **Packed libraries:** nothing compares their exports with the imports of the bindings ([#286](https://github.com/janset2d/sdl2-cs-bindings/issues/286)).
- **One family alone:** a release always takes all of them ([#287](https://github.com/janset2d/sdl2-cs-bindings/issues/287)).
- **Linux exports:** the satellites show symbols of the libraries inside them ([#288](https://github.com/janset2d/sdl2-cs-bindings/issues/288)).

## Backlog

- **Smoke fixtures and upstream tests:** tiny, test-owned, licensed samples in place of the shared branding PNG, manual diagnostics
  alongside them, and more cases from SDL's own tests ([#59](https://github.com/janset2d/sdl2-cs-bindings/issues/59)).

| Group | Issues |
|---|---|
| Behaviour of the bindings | [#100](https://github.com/janset2d/sdl2-cs-bindings/issues/100), [#207](https://github.com/janset2d/sdl2-cs-bindings/issues/207), [#209](https://github.com/janset2d/sdl2-cs-bindings/issues/209), [#211](https://github.com/janset2d/sdl2-cs-bindings/issues/211), [#229](https://github.com/janset2d/sdl2-cs-bindings/issues/229), [#252](https://github.com/janset2d/sdl2-cs-bindings/issues/252) |
| Generator | [#199](https://github.com/janset2d/sdl2-cs-bindings/issues/199), [#210](https://github.com/janset2d/sdl2-cs-bindings/issues/210), [#257](https://github.com/janset2d/sdl2-cs-bindings/issues/257) |
| Build host | [#88](https://github.com/janset2d/sdl2-cs-bindings/issues/88), [#90](https://github.com/janset2d/sdl2-cs-bindings/issues/90), [#92](https://github.com/janset2d/sdl2-cs-bindings/issues/92), [#108](https://github.com/janset2d/sdl2-cs-bindings/issues/108), [#110](https://github.com/janset2d/sdl2-cs-bindings/issues/110), [#166](https://github.com/janset2d/sdl2-cs-bindings/issues/166), [#253](https://github.com/janset2d/sdl2-cs-bindings/issues/253) |
| Packages, feeds and supply chain | [#65](https://github.com/janset2d/sdl2-cs-bindings/issues/65), [#66](https://github.com/janset2d/sdl2-cs-bindings/issues/66), [#89](https://github.com/janset2d/sdl2-cs-bindings/issues/89), [#119](https://github.com/janset2d/sdl2-cs-bindings/issues/119), [#120](https://github.com/janset2d/sdl2-cs-bindings/issues/120), [#173](https://github.com/janset2d/sdl2-cs-bindings/issues/173) |
| Waits for a date, an upstream fix or a need | [#67](https://github.com/janset2d/sdl2-cs-bindings/issues/67), [#80](https://github.com/janset2d/sdl2-cs-bindings/issues/80), [#118](https://github.com/janset2d/sdl2-cs-bindings/issues/118), [#122](https://github.com/janset2d/sdl2-cs-bindings/issues/122), [#165](https://github.com/janset2d/sdl2-cs-bindings/issues/165), [#202](https://github.com/janset2d/sdl2-cs-bindings/issues/202) |

Groups overlap. Cross-link issues rather than implementing the same work twice. Retired historical
plans and research are preserved in the companion repository; current rules remain public canon.
