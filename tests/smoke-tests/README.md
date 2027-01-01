# Smoke Tests

Smoke checks prove artifacts work, not merely that they compile.
New harnesses use a kebab-case `<subject>-smoke/` folder.

| Harness | Boundary | Orchestration |
|---|---|---|
| [native-smoke](native-smoke/) | C/CMake loading, initialization and native API behavior | Cake `NativeSmoke` |
| [package-smoke](package-smoke/) | PackageReference restore, native files in build and publish output, managed P/Invoke, a native AOT publish and a .NET Framework publish | Cake `PackageConsumerSmoke` |
| [LongRun](package-smoke/LongRun/) | Memory of the process while the installed packages repeat real work for minutes | By hand, [before a promotion](../../docs/architecture/packaging-and-release.md#each-wave) |

`native-smoke` and `PackageConsumer.Smoke` check Gfx pixels. The C program reads the software renderer of a hidden window;
the [package consumer](package-smoke/PackageConsumer.Smoke/PackageSmokeTests.cs) reads an ARGB
surface through the packaged bindings. Each draws a visible circle, then clears the target and
checks that an off-screen circle leaves every pixel unchanged.

[Developing and local validation](../../docs/engineering/developing.md) owns package-first setup,
the host-RID ci-sim loop, manual diagnosis, TFM behavior and cross-OS evidence. Prepare its local
feed before an IDE-driven consumer restore. [Native harness details](native-smoke/README.md) cover
direct CMake debugging. [Quality gates](../../docs/engineering/quality-gates.md) owns completion checks.

These are integrity gates, not samples or build-host unit tests. Consumer validation uses packages,
not source-graph native injection, as decided in
[ADR-0001](../../docs/adr/0001-d3seg-and-package-first.md).
