# Roadmap — Janset.SDL2 / Janset.SDL3

Date: 2026-12-12

Operational summary. Remove completed work; rules belong in architecture, engineering and ADRs.
Read native versions and runtime coverage from [the manifest](../build/manifest.json), and framework
values from [build properties](../Directory.Build.props). Issues hold detailed work and acceptance.

## Now

The native harvest, family packaging and internal GitHub Packages staging pipeline exist. Lightweight
managed CI runs separately from the reserved full release matrix. Generated bindings are still a
[ClangSharp/Roslyn spike](../spikes/binding-generators/clangsharp/); production projects still compile
vendored SDL2-CS sources. Generator orchestration, postprocess and oracle evidence now live in the
target-centric build host, reached through `tools.cs generate-bindings`. Deterministic family stamps
are committed and release/pack validate freshness without regenerating. Source promotion remains open.

| Workstream | Milestone |
|---|---|
| Packaging/publication | [CI/CD & Packaging](https://github.com/janset2d/sdl2-cs-bindings/milestone/10) |
| SDL2 release completeness | [SDL2 Complete](https://github.com/janset2d/sdl2-cs-bindings/milestone/11) |
| Generation | [Binding Auto-Generation](https://github.com/janset2d/sdl2-cs-bindings/milestone/12) |
| SDL3 | [SDL3 Support](https://github.com/janset2d/sdl2-cs-bindings/milestone/13) |
| Deferred ideas | [Parking Lot](https://github.com/janset2d/sdl2-cs-bindings/milestone/14) |
| Hardening | [Hardening](https://github.com/janset2d/sdl2-cs-bindings/milestone/15) |

## Next

1. **Binding correctness and tests:** resolve the layout and runtime evidence gaps below before
   building friendly overloads on the affected types. Extend [headless tests](engineering/binding-testing.md#native-and-package-smoke)
   with each change, starting with observable drawing and decoding results
   ([#59](https://github.com/janset2d/sdl2-cs-bindings/issues/59)). Track [coverage by boundary](engineering/binding-testing.md#coverage-and-consumer-behavior);
   automated reporting is proposed in [#122](https://github.com/janset2d/sdl2-cs-bindings/issues/122).
2. **Friendly API:** reconcile overload selection with the null-literal policy and address UTF-8
   value differences ([#218](https://github.com/janset2d/sdl2-cs-bindings/issues/218)).
   Test caller compatibility and allocation costs. Complete macro helpers, runtime endian aliases
   and Mixer callback lifetimes.
3. **Linux-canonical generation and generator image:** canonical headers come from the unchanged builder;
   separate the generator runtime from consumer natives and prove drift on every development OS.
4. **Native pins and glibc research:** exercise the regenerate/classify maintenance loop on native
   updates. Research a lower glibc floor without raising or proposing to raise the constitutional floor
   in [ADR-0010](adr/0010-linux-builder-glibc-floor.md).
5. **Production flip:** promote Core generated source and reproducibility/stale-output checks
   ([#69](https://github.com/janset2d/sdl2-cs-bindings/issues/69)); close SysWM layout, satellite sweep,
   duplicate Core-type diagnostics, pack symbol checks and remaining vendored-import retirement
   ([#70](https://github.com/janset2d/sdl2-cs-bindings/issues/70)). Net needs a concrete managed/native
   family, manifest re-entry, vcpkg features and harvest proof ([#58](https://github.com/janset2d/sdl2-cs-bindings/issues/58)).
6. **Retire the spike with promotion:** review the [ledger](../spikes/binding-generators/docs/next-iteration-plan.md),
   [historical analyses](../spikes/binding-generators/docs/canonical/) and [reports](../spikes/binding-generators/output/reports/).
   Preserve current guidance in its canonical home, transfer open findings to issues or this roadmap,
   and [verify the archive copies](engineering/documentation.md#moves) before removing the originals.
   Update incoming links and gate baselines in the same change.

[Generation promotion gates](architecture/binding-generation.md#promotion-evidence-gates) own the exit
contract. Optional enum source-fidelity polish (composed keycodes/character literals) follows correctness;
numeric values remain acceptable when ABI-correct.

## Release path

First public previews carry generated bindings, not transitional SDL2-CS imports: avoid imposing a
second API migration on preview consumers. Complete Core, then SDL2 satellite generation and package
evidence before the first public wave. SDL3 follows a real SDL2 public release and its own native
package support; do not make its bring-up block the first SDL2 public release.

The brand v1.0 goal is SDL2 Core/Image/Mixer/Ttf/Gfx/Net plus SDL3 Core/Image/Mixer/Ttf, all generated,
with native coverage across the supported matrix and stable nuget.org distribution. SDL3 Net and
shadercross stay deferred until their upstream maturity and packaging are deliberately assessed.
The brand launch is not a package-version reset. Labels, dwell times, promotion evidence and
post-launch maintenance are owned by [packaging and release](architecture/packaging-and-release.md).
The path is internal waves → public previews → release candidates → stable launch with real-consumer
feedback, samples, documentation and launch artifacts, then Janset2D development on these bindings.

Public promotion and first release metadata are tracked in
[#63](https://github.com/janset2d/sdl2-cs-bindings/issues/63). Samples
[#60](https://github.com/janset2d/sdl2-cs-bindings/issues/60), convenience packages
[#61](https://github.com/janset2d/sdl2-cs-bindings/issues/61), contributor guidance
[#62](https://github.com/janset2d/sdl2-cs-bindings/issues/62), smoke expansion
[#59](https://github.com/janset2d/sdl2-cs-bindings/issues/59) and Linux compatibility
[#64](https://github.com/janset2d/sdl2-cs-bindings/issues/64) remain explicit release work.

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
research, 2026-05-12, "Package Topology Refactor Research - DEFERRED". Its dependency-lower-bound
carve-out is independent work in [#104](https://github.com/janset2d/sdl2-cs-bindings/issues/104), using
the existing family version set rather than waiting for a topology redesign.

## Known gaps

- **Public path:** PublishPublic is a stub; staging publishes to GitHub Packages only. The setup
  remote-nuget source also returns not implemented. Use local or remote-github setup meanwhile.
- **API enforcement:** per-framework API snapshots cover the five generated families. Strict package
  validation gates them with one permitted framework-inherited difference. Attribute comparison is
  outside the gate's scope. Modern alone carries `SupportedOSPlatform` on platform-view functions
  ([#211](https://github.com/janset2d/sdl2-cs-bindings/issues/211)).
- **Native layouts:** `SDL_AudioCVT` has different native and managed strides on Windows x86,
  Linux and macOS ([#94](https://github.com/janset2d/sdl2-cs-bindings/issues/94)). Reconcile the
  [x86 callback fixture](../spikes/binding-generators/clangsharp/tests/framework-callbacks/Janset.SDL2.FrameworkCallbacks.Tests/GeneratedCompatSurfaceTests.cs)
  and [decision evidence](adr/0011-callback-fields-as-pointer-structs.md#evidence) with the C measurement.
  Windows x86 also has event and touch layout discrepancies
  ([#219](https://github.com/janset2d/sdl2-cs-bindings/issues/219)).
  [Characterization](engineering/binding-testing.md#upstream-traceability-and-actual-layout)
  reproduces known differences; it does not clear them for release.
- **Runtime checks in CI:** [spike checks](../.github/workflows/spike-checks.yml) build `LayoutProof`
  but do not run it or the real-native ABI suite. The [release workflow](../.github/workflows/release.yml)
  uploads the harvest without the native layout receipt. Pair the measurements with the matching
  managed builds and report missing RID/asset combinations. Package smoke exercises the production
  bindings.
- **Tooling:** `tools.cs generate-bindings` reaches the complete Cake generator, including header/config
  resolution, output safeguards, dynapi validation and committed stamps with release/pack checks.
  Linux-canonical generation and the generator image remain open. The integrated pack symbol check
  still needs a consumer; stamp freshness is not native symbol validation.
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
| Correctness, CLI/UX, style, API/performance | [#110](https://github.com/janset2d/sdl2-cs-bindings/issues/110), [#111](https://github.com/janset2d/sdl2-cs-bindings/issues/111), [#112](https://github.com/janset2d/sdl2-cs-bindings/issues/112), [#113](https://github.com/janset2d/sdl2-cs-bindings/issues/113) |
| Extractions, reporters, tests, conditional watch list | [#114](https://github.com/janset2d/sdl2-cs-bindings/issues/114), [#115](https://github.com/janset2d/sdl2-cs-bindings/issues/115), [#116](https://github.com/janset2d/sdl2-cs-bindings/issues/116), [#117](https://github.com/janset2d/sdl2-cs-bindings/issues/117) |
| Consumer/harvest boundaries, paths and readiness | [#101](https://github.com/janset2d/sdl2-cs-bindings/issues/101), [#87](https://github.com/janset2d/sdl2-cs-bindings/issues/87), [#102](https://github.com/janset2d/sdl2-cs-bindings/issues/102), [#103](https://github.com/janset2d/sdl2-cs-bindings/issues/103) |
| Dependency ranges, reporter/fixture API, diagnostics, oracles and deferred triggers | [#104](https://github.com/janset2d/sdl2-cs-bindings/issues/104), [#105](https://github.com/janset2d/sdl2-cs-bindings/issues/105), [#106](https://github.com/janset2d/sdl2-cs-bindings/issues/106), [#107](https://github.com/janset2d/sdl2-cs-bindings/issues/107), [#108](https://github.com/janset2d/sdl2-cs-bindings/issues/108), [#109](https://github.com/janset2d/sdl2-cs-bindings/issues/109) |
| Bad-native combinations, recovery, feed health and culture | [#118](https://github.com/janset2d/sdl2-cs-bindings/issues/118), [#119](https://github.com/janset2d/sdl2-cs-bindings/issues/119), [#120](https://github.com/janset2d/sdl2-cs-bindings/issues/120), [#121](https://github.com/janset2d/sdl2-cs-bindings/issues/121) |
| Optional coverage, metadata caching, tool reproducibility, logs and CI caches | [#122](https://github.com/janset2d/sdl2-cs-bindings/issues/122), [#123](https://github.com/janset2d/sdl2-cs-bindings/issues/123), [#124](https://github.com/janset2d/sdl2-cs-bindings/issues/124), [#125](https://github.com/janset2d/sdl2-cs-bindings/issues/125), [#126](https://github.com/janset2d/sdl2-cs-bindings/issues/126), [#127](https://github.com/janset2d/sdl2-cs-bindings/issues/127) |
| Validator output shape | [#128](https://github.com/janset2d/sdl2-cs-bindings/issues/128) |
| Package/feed and supply-chain integrity | [#65](https://github.com/janset2d/sdl2-cs-bindings/issues/65), [#66](https://github.com/janset2d/sdl2-cs-bindings/issues/66), [#81](https://github.com/janset2d/sdl2-cs-bindings/issues/81) |
| Native overrides, dependency-free variant and musl | [#67](https://github.com/janset2d/sdl2-cs-bindings/issues/67), [#80](https://github.com/janset2d/sdl2-cs-bindings/issues/80), [#82](https://github.com/janset2d/sdl2-cs-bindings/issues/82) |
| History cleanup and local-development validation | [#56](https://github.com/janset2d/sdl2-cs-bindings/issues/56), [#57](https://github.com/janset2d/sdl2-cs-bindings/issues/57) |
| SDL3 bindings and release support | [#71](https://github.com/janset2d/sdl2-cs-bindings/issues/71), [#72](https://github.com/janset2d/sdl2-cs-bindings/issues/72) |

Groups overlap. Cross-link issues rather than implementing the same work twice. Retired historical
plans and research are preserved in the companion repository; current rules remain public canon.
