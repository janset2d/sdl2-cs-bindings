# Binding generator projects

The generated bindings live here until they replace the vendored imports in [src](../../src/). They are separate
from production packaging until they meet the
[promotion gates](../../docs/architecture/binding-generation.md#promotion-evidence-gates); the
[roadmap](../../docs/ROADMAP.md) says what is left.

Open the [solution](clangsharp/Janset.SDL2.ClangSharpSpike.slnx) for the [family projects](clangsharp/src/) and
the [tests](clangsharp/tests/). Satellites take shared types from [Core](clangsharp/src/Janset.SDL2.Core/).
`Generated/Modern` is compiled for modern .NET and `Generated/Compat` for the older frameworks; both ship in one
package per family.

| To | Read |
|---|---|
| Generate, or check that the output is current | [Generator maintenance](../../docs/engineering/binding-generator-maintenance.md) |
| Understand how the output is made | [Binding generation](../../docs/architecture/binding-generation.md) |
| Decide how a declaration should look | [ABI and API policy](../../docs/architecture/binding-abi-policy.md) |
| Choose and run tests | [Binding testing](../../docs/engineering/binding-testing.md) |
| Review a generated difference | [Output review](../../docs/engineering/binding-output-review.md) |

The generator itself is the [`GenerateBindings`](../../build/_build/Targets/GenerateBindings/) target of the build
host, with its [response files and platform-header shims](../../build/binding-generation/) beside it. The shims stand
in for system headers that Windows does not have. They serve local work and prove nothing about the real
platform. Reference repositories under `references/` stay untracked.

## Historical evidence

These explain earlier choices and are not current rules:
the [toolchain decision](../../docs/adr/0005-clangsharp-generator-in-csharp-tooling.md),
the [toolchain comparison](output/reports/iteration-2-comparison.md) with the other [reports](output/reports/),
the [earlier analyses](docs/canonical/), per [satellite](docs/canonical/satellites/) and of
[ppy/SDL3-CS](docs/canonical/references/ppy-reference-analysis-2026-05-25.md), and the
[ledger of findings](docs/next-iteration-plan.md).
