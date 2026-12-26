# Roadmap — Janset.SDL2 / Janset.SDL3

Date: 2026-12-26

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

In this order. The builder image does not depend on the others and runs beside them.

1. **Lower Linux floor:** our own builder image on AlmaLinux 8 with GCC 14, so that the packages load on every glibc-based Linux
   that .NET itself supports. The published ones need glibc 2.29 and do not load on RHEL 8 ([#64](https://github.com/janset2d/sdl2-cs-bindings/issues/64)). A trial build of SDL2
   needed 2.27 on x64 and arm64. The image that is in use stays until all seven platforms are green on the new one.
   [ADR-0010](adr/0010-linux-builder-glibc-floor.md) owns the floor.
2. **Everyday calls without `unsafe`:** `out` and `ref` forms, buffers, text that the caller frees such as the clipboard,
   the error macros of the satellites, macro helpers, runtime endian aliases and Mixer callback lifetimes. An event loop
   needs a pointer today. Benchmarks measure speed and garbage ([#241](https://github.com/janset2d/sdl2-cs-bindings/issues/241)).
3. **First public SDL2 preview** ([#63](https://github.com/janset2d/sdl2-cs-bindings/issues/63)): Core, Image, Mixer, Ttf and Gfx with generated bindings, green on every supported
   platform. It does not wait for the last friendly form or for Net ([#58](https://github.com/janset2d/sdl2-cs-bindings/issues/58)).
4. **SDL3** ([#71](https://github.com/janset2d/sdl2-cs-bindings/issues/71), [#72](https://github.com/janset2d/sdl2-cs-bindings/issues/72)) starts when that preview is out, on the same generator, native build and package pipeline. It
   keeps the older frameworks.
5. **Before the SDL2 release candidate:** a safe form or a written reason for every public function, Net, samples
   ([#60](https://github.com/janset2d/sdl2-cs-bindings/issues/60)), duplicate Core-type diagnostics and pack symbol checks.

After the preview, not before: generation on Linux ([#187](https://github.com/janset2d/sdl2-cs-bindings/issues/187)), which now runs on Windows x64 only, and the first refresh of the
native pins through the regenerate-and-classify loop. The layout comparison with each platform's C compiler already
finds a record that differs between systems.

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
| Gfx Unix export regression guard | Next touching baseline/hardening change; compare smoke-time nm/readelf checks, pack checks or both |
| Shared-native duplicate policy | Reopen only if pure-dynamic packaging returns; dormant under hybrid-static |
| Ultimate convenience-package versioning | After a real full-train rehearsal; core-anchored, train-anchored and prerelease-only alternatives remain open. Individual package installation must remain clear without a metapackage |
| Public dwell-time revision | Only with real consumer feedback; packaging canon owns the current rule |

The role-meta/Bindings/Native topology refactor stays parked. Any one trigger reopens it: three or
more real-consumer issues requesting bindings-only/native-only use; friction from learning-sdl2 or
another active downstream with the current two-package shape; SDL3 launch planning selects the
new shape at introduction; or brand-launch planning selects it for that wave. Evidence: internal
research, 2026-05-12, "Package Topology Refactor Research - DEFERRED".

## Known gaps

- **Public path:** PublishPublic is a stub; staging publishes to GitHub Packages only. The setup
  remote-nuget source also returns not implemented. The newest packages on GitHub Packages still carry the SDL2-CS API,
  so the sandbox and the consumer tests need `setup --source=local` until the first wave with generated bindings.
- **API enforcement:** one API text per generated family is compared with every framework, and every pack of one
  compares the framework assets with each other. The text leaves out the attributes that only modern .NET knows. Modern alone carries `SupportedOSPlatform` on platform-view functions
  ([#211](https://github.com/janset2d/sdl2-cs-bindings/issues/211)).
- **Runtime checks in CI:** layouts and the ABI suite are proven on win-x64, linux-x64 and osx-arm64, and win-x86 has its
  layouts and its ABI suite on .NET 10 and .NET Framework. The [release workflow](../.github/workflows/release.yml)
  compares the layouts on each platform, but no run has executed that step yet: win-arm64, linux-arm64 and osx-x64
  have no layout evidence. No workflow runs the real-native ABI suite.
- **win-x86 on .NET 11:** .NET 11.0.0 and 11.0.1 can pass a native call's argument on instead of its
  result. The full ABI suite cannot pass there until the first runtime with the upstream fix
  ([#229](https://github.com/janset2d/sdl2-cs-bindings/issues/229)).
- **Tooling:** the generator runs on Windows x64 only. The integrated pack symbol check still needs a consumer; stamp
  freshness is not native symbol validation.
- **Scope:** G58 requires Core in the same version invocation; feed-probe relaxation must query the
  actual destination feed. A CI prerelease does not satisfy a stable lower bound. Partial-scope
  consumer smoke remains an open relaxation; evaluate file count, manifest drift, scope isolation
  and cross-family coverage before choosing per-family projects.
- **Publication checks:** planned family/SemVer validation, feed monotonicity, existing-version refusal,
  smoke-before-publish, staging-before-public and destination Core availability are not established
  by the old proposed ValidateTask. Preserve these intended safeguards when implementing promotion.
- **Train/recovery:** checks for unique identities, dependency ordering, partial-train recovery,
  operator-version agreement with audit tags, explicit destination and who/what/when/hash records
  are not wired into an operator recovery path.
- **Linux exports:** hidden-default compiler flags leave explicitly default-visible dependency symbols exposed.

## Backlog

- **Smoke fixtures:** replace the shared branding PNG with tiny, test-owned, licensed samples for native
  and package checks. Expand manual diagnostics alongside them ([#59](https://github.com/janset2d/sdl2-cs-bindings/issues/59)).
- **Upstream-derived ABI coverage:** broaden headless, capability-aware and mechanical proof with source-case traceability; coordinator issue needed.
- **Linux dependency-symbol hardening:** evaluate per-satellite version scripts, preserve gfx exports and audit Mixer codec parity; coordinator issue needed.

| Group | Issues |
|---|---|
| Behaviour of the bindings | [#100](https://github.com/janset2d/sdl2-cs-bindings/issues/100), [#207](https://github.com/janset2d/sdl2-cs-bindings/issues/207), [#209](https://github.com/janset2d/sdl2-cs-bindings/issues/209), [#211](https://github.com/janset2d/sdl2-cs-bindings/issues/211), [#229](https://github.com/janset2d/sdl2-cs-bindings/issues/229), [#252](https://github.com/janset2d/sdl2-cs-bindings/issues/252) |
| Generator | [#199](https://github.com/janset2d/sdl2-cs-bindings/issues/199), [#203](https://github.com/janset2d/sdl2-cs-bindings/issues/203), [#210](https://github.com/janset2d/sdl2-cs-bindings/issues/210), [#257](https://github.com/janset2d/sdl2-cs-bindings/issues/257) |
| Build host | [#88](https://github.com/janset2d/sdl2-cs-bindings/issues/88), [#90](https://github.com/janset2d/sdl2-cs-bindings/issues/90), [#92](https://github.com/janset2d/sdl2-cs-bindings/issues/92), [#108](https://github.com/janset2d/sdl2-cs-bindings/issues/108), [#110](https://github.com/janset2d/sdl2-cs-bindings/issues/110), [#166](https://github.com/janset2d/sdl2-cs-bindings/issues/166), [#253](https://github.com/janset2d/sdl2-cs-bindings/issues/253) |
| Packages, feeds and supply chain | [#65](https://github.com/janset2d/sdl2-cs-bindings/issues/65), [#66](https://github.com/janset2d/sdl2-cs-bindings/issues/66), [#89](https://github.com/janset2d/sdl2-cs-bindings/issues/89), [#119](https://github.com/janset2d/sdl2-cs-bindings/issues/119), [#120](https://github.com/janset2d/sdl2-cs-bindings/issues/120), [#173](https://github.com/janset2d/sdl2-cs-bindings/issues/173) |
| Waits for a date, an upstream fix or a need | [#67](https://github.com/janset2d/sdl2-cs-bindings/issues/67), [#80](https://github.com/janset2d/sdl2-cs-bindings/issues/80), [#118](https://github.com/janset2d/sdl2-cs-bindings/issues/118), [#122](https://github.com/janset2d/sdl2-cs-bindings/issues/122), [#165](https://github.com/janset2d/sdl2-cs-bindings/issues/165), [#202](https://github.com/janset2d/sdl2-cs-bindings/issues/202) |

Groups overlap. Cross-link issues rather than implementing the same work twice. Retired historical
plans and research are preserved in the companion repository; current rules remain public canon.
