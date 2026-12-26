# Quality Gates

Date: 2026-12-26

## Commands

[tools.cs](../../tools.cs) owns local orchestration. Use its Cake forwarder for ordinary target calls.
Direct Cake calls are for CI debugging and target discovery only. Native setup and validation require
a provisioned checkout under the [workflow rules](workflow.md#isolated-checkouts).

```pwsh
dotnet run --file tools.cs -- build --target Info
dotnet run --file tools.cs -- build --tree
dotnet run --file tools.cs -- setup
dotnet run --file tools.cs -- ci-sim
dotnet run --file tools.cs -- generate-bindings --check
dotnet run --file tools.cs -- build-binding-generator-image

# Strict package validation of the generated families (fails on any difference outside the permitted one):
dotnet run --file tools.cs -- build --target ValidateBindingPackages

# Generated storage against the native layout receipt of a RID (run NativeSmoke for it first):
dotnet run --file tools.cs -- build --target ValidateBindingLayouts --rid win-x64

# CI debugging and target discovery only:
dotnet run --project build/_build -- --tree
dotnet run --project build/_build -- --target Info

# Build-host regression suite:
dotnet test --project build/_build.Tests/Build.Tests.csproj -c Release

# Managed-only build, without the native pipeline:
dotnet build src/SDL2.Core/SDL2.Core.csproj
```

`setup` selects its feed with `--source=local|remote-github`.
`build-binding-generator-image` builds the Linux x64 ABI-test image only.
`generate-bindings` plans by default; [maintenance](binding-generator-maintenance.md) owns its
generation, stamp-check and evidence procedures.
Tests use TUnit on Microsoft.Testing.Platform; [global.json](../../global.json) selects the MTP runner.
Use `--treenode-filter`, not VSTest `--filter`, for a focused run:

```pwsh
dotnet test --project build/_build.Tests/Build.Tests.csproj -c Release --treenode-filter "/*/Build.Tests.Integration.RepositoryGates/*/*"
```

Replace the namespace, class or method segments to focus further.

## Completion gate

After the last edit, run the checks for the changed area and inspect their actual output:

| Changed | Run |
|---|---|
| Any C# source, project or test | Slopwatch, a Release build with analyzers, both [format passes](#analyzers) |
| Only documentation | The repository gates |
| [build](../../build/), shared build properties, package pins, `global.json` | The full build-host suite |
| The native declaration reader | Its separate Windows x64 suite with the restored tool root ([command](binding-generator-maintenance.md#configuration-audit)) |
| Generator, its configuration or generated sources | Regeneration and the stamp check; then the API, ABI, layout and .NET Framework callback tests ([binding testing](binding-testing.md)) |
| Native build, packaging, interop | The affected RID/TFM runtime checks, on Windows, Linux and macOS where their contracts apply |

Read the supported matrices from the [manifest](../../build/manifest.json)
and [build properties](../../Directory.Build.props), not a copied list.
Run the checks on a machine that does nothing else: several tests start real processes and have time limits.
Record commands, exit codes and test totals; a run without a total, or with a total of zero, is no result.
Record a red result before any rerun, and report a failed, skipped, weakened or unrun check as what it is.
A successful build is not runtime evidence.
Confirm CI is green on all required platforms before claiming integration readiness. If a platform
cannot be checked locally, state the missing evidence; never imply that an unrun check passed.

Every additional check, tool or test names a consumer or a concrete failure that it prevents.

## Analyzers

The analyzer wall is closed by default. The build owns compiler, SDK, third-party and build-enforceable
style diagnostics; `dotnet format style` owns the style rules that no build reports. Do not weaken either
to get a change through. When two rules contradict each other, or a rule is wrong for valid code, the order is
the fix, a narrow exception that names the winning rule, and only then a [suppression](slop-review.md#suppressions).

Shipped libraries await with `ConfigureAwait(false)`. [.editorconfig](../../.editorconfig) names the test folders and
hosts that are exempt; any other project follows the rule. The packages of the
analyzers are updated by hand: compare the pinned .NET analyzers with the SDK at each [refresh](workflow.md#dependency-refresh).

```pwsh
dotnet format whitespace <project> --verify-no-changes --no-restore --exclude external
dotnet format style <project> --verify-no-changes --no-restore --severity warn --exclude external
```

Run a command without `--verify-no-changes` to apply its fixes.

## Performance

Shipped calls aim for speed and no avoidable allocation; the build host avoids obvious repeated parsing and
copying. A claim is settled by a measurement before and after, with exact bytes and not rounded kilobytes.
A cost that the contract asks for is named, not hidden as an optimization to come.

## Slopwatch

Run after authored source, project or test changes. It rejects disabled tests, broad suppressions,
empty catches, arbitrary test delays and central-package-management bypasses.

```pwsh
dotnet tool restore
dotnet tool run slopwatch analyze --fail-on warning --exclude "artifacts/**,external/**,vcpkg_installed/**,spikes/binding-generators/references/**,.nuget/**,**/bin/**,**/obj/**"
```

The exclusions mirror [.slopwatch/slopwatch.json](../../.slopwatch/slopwatch.json).
They cover generated payloads, upstream submodules, installed natives, reference clones,
the CI package cache and build output. Fix new findings rather than hiding them in the baseline.
After deleting or moving code, rebuild the baseline to remove stale paths, using the same exclusions:

```pwsh
dotnet tool run slopwatch init -f --exclude "artifacts/**,external/**,vcpkg_installed/**,spikes/binding-generators/references/**,.nuget/**,**/bin/**,**/obj/**"
```

Review the baseline diff: it must not conceal a new finding.

## CI

[ci.yml](../../.github/workflows/ci.yml) runs light managed checks on pushes to `master` and every pull request, including
Markdown-only changes. It calls the reusable [build-host workflow](../../.github/workflows/build-cake-host.yml)
and [spike checks](../../.github/workflows/spike-checks.yml); workflow lint runs alongside them.
The spike checks refuse stale generation stamps and gate on strict package validation. They publish the
validation report to the job summary and as an artifact even when validation fails.
The Lint job format-checks whitespace and style and builds feed-independent projects with analyzers, runs analyzer tests, and builds `tools.cs`.
The x86 job builds every library's `net472` target on Windows with `-p:Platform=x86`, the global property the
release consumer smoke passes for .NET Framework, so a project reference that inherits the platform fails in the pull request.
The ordinary host suite follows the build-host workflow's analyzer switch. CI disables analyzers for that suite
and runs them in Lint. Release retains analysis by default. The native-reader suite always builds with analysis
enabled on the Windows x64 runner.
Slopwatch uses the root tool manifest: `dotnet tool restore`, then `dotnet tool run slopwatch analyze` with the exclusions above.
[release.yml](../../.github/workflows/release.yml) owns the heavy native and package matrix. It runs
by manual dispatch or the explicitly enabled schedule and reuses the same build-host workflow.
It checks committed generation stamps before the matrix, requires the recorded headers on win-x64,
compares the generated bindings with each RID's native layout after NativeSmoke,
and repeats freshness validation at Package; [generation canon](../architecture/binding-generation.md#generation-stamp-contract)
owns the check contract.
Release dispatch, publishing and merge remain Deniz's actions under [workflow](workflow.md#agent-autonomy).
