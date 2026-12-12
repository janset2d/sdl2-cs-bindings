# Binding Generator Spikes

This folder hosts the SDL2 binding-generator prototypes. The 2026-05-21
[toolchain comparison](output/reports/iteration-2-comparison.md) informed the choice of
ClangSharp and Microsoft.CodeAnalysis postprocessing. The generated projects remain here
until promotion.

## Status

- The 2026-11-14 status report covered raw generation for Core, Image, Gfx, Ttf and Mixer.
  It did not establish native layout on every platform or promote these projects into production.
  The original report is archived in the private companion repository.
- Start with the [API policy](../../docs/architecture/binding-abi-policy.md) and
  [one-class decision](../../docs/adr/0006-one-public-class-per-family.md) for the binding and friendly tiers.
  Despite its name, [`docs/canonical/`](docs/canonical/) contains historical analyses and references.
- The [roadmap](../../docs/ROADMAP.md) owns current work and the
  [promotion gates](../../docs/architecture/binding-generation.md#promotion-evidence-gates) own exit evidence.
  The [spike ledger](docs/next-iteration-plan.md) preserves earlier findings for review.

## Build host and spike projects

The spike is a **temporary proving ground**, not the final home. The `GenerateBindings` Cake target
owns orchestration, staged generation and complete-family publication.
The [ClangSharp wrapper](../../build/_build/Tools/ClangSharp/) renders and captures one invocation.
[Response files](../../build/binding-generation/rsp/) and [platform-header shims](../../build/binding-generation/shims/)
live beside the build manifest. The [root tool manifest](../../dotnet-tools.json) pins ClangSharp.
The [postprocess rewriters](../../build/_build/Targets/GenerateBindings/PostProcess/)
and [oracle](../../build/_build/Targets/GenerateBindings/Oracle/) run in the host process.
Their tests belong to the [build-host suite](../../build/_build.Tests/).

The [manifest](../../build/manifest.json) owns family order, platform views and typed generation
profiles. Library profiles reuse existing package identities and library metadata.

## Read first

| Doc | Why |
| --- | --- |
| **[AGENTS.md](../../AGENTS.md#task-routing)** | Task-to-canon routing. |
| **[`binding-abi-policy.md`](../../docs/architecture/binding-abi-policy.md)** | ABI/API/translation policy (pure principles). |
| **[ROADMAP](../../docs/ROADMAP.md)** | Current forward work. |
| **[`binding-testing.md`](../../docs/engineering/binding-testing.md)** | Test boundaries, coverage and headless runtime checks. |
| **[`binding-generation.md`](../../docs/architecture/binding-generation.md)** | Mechanism + classification labels + hardcoding rules. |
| **[`binding-generator-maintenance.md`](../../docs/engineering/binding-generator-maintenance.md)** | Version-bump procedures + manifest generation profiles + RSP maintenance. |
| **[`binding-output-review.md`](../../docs/engineering/binding-output-review.md)** | Multi-oracle review workflow. |
| [Satellite analyses](docs/canonical/satellites/) | Per-family and cross-family evidence. |
| [ppy/SDL3-CS analysis](docs/canonical/references/ppy-reference-analysis-2026-05-25.md) | Historical peer comparison. |
| [Spike follow-up ledger](docs/next-iteration-plan.md) | Historical findings to check against current policy. |
| [Reference-clone appendix](../../docs/engineering/binding-output-review.md#reference-clone-appendix) | Pinned comparison checkouts and clone workflow. |
| [Toolchain comparison](output/reports/iteration-2-comparison.md) | Decision evidence (function counts, dynapi coherence, multi-TFM trajectory). |
| `artifacts/binding-generation/oracle-evidence.md` (repository root, untracked) | Current family-aware raw ABI evidence. |
| [ClangSharp failure buckets](output/reports/clangsharp-failure-buckets.md) | Eight RSP-fix iterations. |

## Decision recorded — 2026-05-21

The original spike used a Python orchestrator modeled on ppy, a C# console postprocessor
and production-shaped family projects in one solution. [ADR-0005](../../docs/adr/0005-clangsharp-generator-in-csharp-tooling.md)
explains the move to C# tooling.

The [comparison](output/reports/iteration-2-comparison.md) records how using `compatible-codegen`
and `latest-codegen` reduced the legacy compile errors from 474 to zero. The Alimer-style scaffold
and generated compile-check output have since been removed. The build host emits committed `.g.cs`
files and [generation stamps](../../docs/architecture/binding-generation.md#generation-stamp-contract);
release and pack check freshness without regenerating.

## Layout

Open the [spike solution](clangsharp/Janset.SDL2.ClangSharpSpike.slnx) for the current
[family projects](clangsharp/src/) and [tests](clangsharp/tests/). Satellites reference
[Core](clangsharp/src/Janset.SDL2.Core/) for shared types. The [reports](output/reports/)
preserve the toolchain comparisons, including [Alimer's per-header results](output/reports/alimer-full.md).

## Quick commands

Use the provisioned checkout for generation; see [maintenance](../../docs/engineering/binding-generator-maintenance.md) for selection and guarantees:

```pwsh
# Read-only plan, no installed headers needed:
dotnet run --file tools.cs -- generate-bindings
# Complete generation; optionally repeat --scope with exact package-family IDs:
dotnet run --file tools.cs -- generate-bindings --execute --rid win-x64 --platform-header-shims
# Check committed output without installed headers:
dotnet run --file tools.cs -- generate-bindings --check
# Non-mutating evidence; optionally repeat --scope with exact package-family IDs.
dotnet run --file tools.cs -- generate-bindings --evidence

# Postprocess and oracle tests are part of the build-host suite.
dotnet test --project build/_build.Tests/Build.Tests.csproj -c Release

# Multi-TFM compile-check (all spike projects / TFMs)
dotnet build spikes/binding-generators/clangsharp/Janset.SDL2.ClangSharpSpike.slnx -c Release

# Per-TFM ABI runtime smoke
dotnet test --project spikes/binding-generators/clangsharp/tests/abi-tests/AbiTests.csproj -c Release
```

The [normalization sequence](../../docs/architecture/binding-generation.md#parser-and-backend-mechanism)
owns the pass order and backend-specific behavior.

The [platform-header shims](../../build/binding-generation/shims/platform-headers/) supply minimal synthetic
C headers for platform SDK includes unavailable on Windows (`endian.h`, `AvailabilityMacros.h`,
`TargetConditionals.h`). They are local iteration aids, not production evidence; see
[native-platform evidence](../../docs/engineering/binding-generator-maintenance.md#linux-baked-image-evidence).

## Working rules

- Keep spike package and ABI-test projects separate from production packaging. The evidence target inspects the manifest-configured generated trees; generator machinery belongs in the host.
- Binding and test projects import the repository's shared build defaults directly.
- Reference repositories under `references/` are gitignored. Do not vendor them.
- Generated `.g.cs` outputs live under `clangsharp/src/Janset.SDL2.<Family>/Generated/` for the active prototype.
- ppy's `generate_bindings.py` informed per-header response files, manual-symbol exclusion feedback, configuration validation and platform passes. Evaluate peer patterns against the [generator contract](../../docs/architecture/binding-generation.md#authority-and-generator-boundary).
- Postprocess transforms belong in the [host's target-local collaborators](../../build/_build/Targets/GenerateBindings/PostProcess/), under its analyzers and central Roslyn version.
- Prefer direct, readable code over framework-shaped abstractions.

## Per-TFM ABI runtime smoke

The [ABI test project](clangsharp/tests/abi-tests/AbiTests.csproj) exercises generated bindings,
including the [thread ID width checks](clangsharp/tests/abi-tests/ThreadIdAbiTests.cs). It selects targets
from the [shared build properties](../../Directory.Build.props). Provision the project's native
package references for the tested RID through [local setup](../../docs/engineering/developing.md).

The [C long backend](../../docs/architecture/binding-generation.md#c-long-backend-detail)
determines which native width the thread ID checks exercise.

For the Linux x64 Modern path, use the [baked-image procedure](../../docs/engineering/binding-generator-maintenance.md#linux-baked-image-evidence).
It owns the feed, package versions and container commands. Check that `build/msbuild/Janset.Local.props`
exists after setup. Run .NET Framework checks on Windows; one image run covers only its own RID.
