# Quality Gates

Date: 2027-01-02

Assurance posture, Analyzer policy, Clone gate and Performance are the text of
[opencode-sdk-dotnet](https://github.com/opencode-dotnet/opencode-sdk-dotnet) with the names of this repository, and so are
the paragraphs around the table of the completion gate. The commands, the table and the CI section are this repository's own.

## Assurance posture

The repository is defensive and fail-closed by default. Guard public preconditions and local representability,
assert internal invariants, and fail loudly rather than guess. Do not turn that posture into a second
validator for what SDL checks itself.

Assurance intensity follows blast radius:

1. Shipped bindings and native libraries receive the strongest layout, conversion, ownership, multi-TFM, and
   behavioral evidence.
2. Committed generated output is protected by reviewed diffs, the analyzer wall, regeneration, public-API
   locks, and ABI tests.
3. Repository tooling internals receive targeted evidence for their actual consumers and known lossy seams.
   Every additional mechanism must name a consumer or a concrete failure it prevents.

The testing posture is deliberately strict: observation-based gates, deterministic tests, fakes only for
published contracts, TUnit on Microsoft.Testing.Platform, real-native integration where the native boundary is
the product, and three-OS runtime acceptance. A flaky test is fixed at its root cause. It is never retried,
given a wider bound, or quarantined.

## Analyzer policy

The analyzer wall is fail-closed and final. Build owns compiler, SDK CA, third-party analyzer,
source-generator, and build-enforceable IDE diagnostics; the warning-level style formatter owns
Roslyn rules classified `EnforceOnBuild.Never` plus deterministic import organization. Do not
relitigate or broadly weaken either side to make a change pass. Redundant rules are deliberate where
their coverage differs or supplies defense in depth. When a rule misfires on valid code, use a
narrowly scoped per-rule arbitration comment that names the winning rule or contract; never roll
back the policy globally. [.editorconfig](../../.editorconfig) contains the established pattern. A suppression of any
kind follows the suppression policy in [slop review](slop-review.md#suppression-policy).

- If a rule cannot fire here but still costs build time, disable it compilation-wide in a repository-root
  `.globalconfig`. Name the winning rule or contract and the removal trigger. A file-scoped `.editorconfig`
  severity only hides the diagnostic: Roslyn skips an analyzer only when all its diagnostics are off for the whole compilation.
- `LangVersion=15.0` and `AnalysisLevel=11.0` are deliberate numeric pins. Never replace either with `latest`.
- C# 15 on net472 is unsupported by the platform documentation but deliberate repository practice, enabled in
  the tests by source polyfills. Future language changes move the numeric pin intentionally.
- `GenerateDocumentationFile=true` is load-bearing because CLI builds do not report IDE0005 consistently
  without it. Keep the adjacent guard comment in `Directory.Build.props`.
- Analyzer package currency is manual. Since SDK 9, the build does not warn reliably when the pinned
  NetAnalyzers package falls behind the SDK; deliberate analyzer-package updates own that comparison
  explicitly.
- Repository-wide analyzer packages inherit into every project, and global warning escalation has no
  `WarningsNotAsErrors` escape. The few project `NoWarn` rows apply equally to build and format, so build
  mechanically owns enabled warning/error diagnostics from every third-party analyzer.
- MSBuild task warnings escalate too (`MSBuildTreatWarningsAsErrors`): `TreatWarningsAsErrors` reaches only
  the compiler, so a warning a target or task raises, such as SourceLink's missing commit, would otherwise
  pass. Pack steps name the package projects.
- Product code uses `ConfigureAwait(false)`, triple-enforced by CA2007, MA0004 in `Always` mode, and
  VSTHRD111. The test folders and console hosts that `.editorconfig` names are exempt from all three rules.
- `CA1502` attributes local functions declared in top-level statements to the compiler-generated `Main`, so a
  top-level `Program.cs` accumulates every mode's dispatch complexity onto one method. Split the dispatch into
  a named class instead of arbitrating the rule.

The two format passes:

```pwsh
dotnet format whitespace <project> --verify-no-changes --no-restore --exclude external
dotnet format style <project> --verify-no-changes --no-restore --severity warn --exclude external
```

Run a command without `--verify-no-changes` to apply its fixes.

## Commands

[tools.cs](../../tools.cs) owns local orchestration. Use its Cake forwarder for ordinary target calls.
Direct Cake calls are for CI debugging and target discovery only. Native setup and validation require
a provisioned checkout under the [workflow rules](workflow.md#isolated-checkouts).

```pwsh
dotnet run --file tools.cs -- build --target Info
dotnet run --file tools.cs -- build --tree
dotnet run --file tools.cs -- setup
dotnet run --file tools.cs -- ci-sim
dotnet run --file tools.cs -- harvest-linux
dotnet run --file tools.cs -- generate-bindings --check
dotnet run --file tools.cs -- build-binding-generator-image

# Pack one generated family; the pack compares its framework assets with each other and with the last public version, and fails on an unlisted break:
dotnet pack src/SDL2.Core/SDL2.Core.csproj -c Release -o artifacts/generated-packages

# Whitespace, style and analyzers of every project that needs no local package feed, as CI checks them:
dotnet run --file tools.cs -- build --target Lint

# Every library as CI checks it: build, pack, frameworks of the package, and x86 on Windows:
dotnet run --file tools.cs -- build --target CheckLibraries

# Generated storage against the native layout receipt of a RID (run NativeSmoke without --library first):
dotnet run --file tools.cs -- build --target ValidateBindingLayouts --rid win-x64

# CI debugging and target discovery only:
dotnet run --project build/_build -- --tree
dotnet run --project build/_build -- --target Info

# Build-host regression suite:
dotnet test --project build/_build.Tests/Build.Tests.csproj -c Release

# Managed-only build, without the native pipeline:
dotnet build src/SDL2.Core/SDL2.Core.csproj
```

`setup` selects its feed with `--source=local|remote-github|remote-nuget`. See [published waves](developing.md#validate-a-published-wave).
`harvest-linux` runs `ci-sim` in the builder image and brings the [Linux libraries](developing.md#linux-libraries-on-any-machine).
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

"Builds" and "works" are different claims. A pull request is ready to merge when the CI it triggers is green,
and the change is complete when the run of its merge commit on `master` is green too. Neither run contains the
native release matrix; a change that needs it says what has not run.

Before a pull request opens, run the local check from the repository root. It catches failures
before they cost a CI run. A current handoff may add scope-specific checks but cannot weaken it. After the last edit, run the checks for the
changed area and inspect their actual output:

| Changed | Run |
|---|---|
| Anything, documentation and workflows included | The repository's own guard tests |
| Any C# source, project or test | Slopwatch, a Release build with analyzers, both [format passes](#analyzer-policy) and the [clone gate](#clone-gate) |
| A test, a fixture or a file that a test project links | The suite of each project that compiles it |
| [build](../../build/) | The full build-host suite |
| `Directory.Build.*`, package pins, `global.json`, `dotnet-tools.json` | Every row of this table that the host can run |
| The native declaration reader | Its separate suite with the restored tool ([command](binding-generator-maintenance.md#configuration-audit)) |
| Generator, its configuration or generated sources | Regeneration and the stamp check; then the API, ABI and layout tests ([binding testing](binding-testing.md)) |
| Native build, packaging, interop | The affected RID/TFM runtime checks, on Windows, Linux and macOS where their contracts apply |

Read the supported matrices from the [manifest](../../build/manifest.json)
and [build properties](../../Directory.Build.props), not a copied list.
Any local run of the suites or of a measurement has an otherwise idle machine: several real-process tests have
wall-clock bounds, and a concurrent build, package install or second gate on the same machine can
turn them red without any change to the code. A red result is recorded before any rerun.
A verdict never rides the clock ([testing style](testing-style.md)); a test whose hang guard a loaded host can still reach —
a real tool's own bound, a `[Timeout]` measured in seconds — carries the keyless `[NotInParallel]`.

Record commands, exit codes and test totals.
A failed, skipped, weakened, or unrun gate must be reported
honestly.
Confirm CI is green on all required platforms before claiming integration readiness. If a platform
cannot be checked locally, state the missing evidence; never imply that an unrun check passed.

## Performance

Performance is a standing concern weighted by artifact. Shipped hot paths target speed and zero avoidable
allocation; tooling also avoids obvious redundant parsing, copying, buffering, and enumeration. Do not
speculate: performance claims are settled by benchmarks with `MemoryDiagnoser` enabled.

Performance changes carry exact before/after evidence. Intentional contract costs, such as the copy of a
string that SDL owns, are not disguised as optimization opportunities.

A claim quotes exact allocated bytes, not a rounded `KB`.
Before/after runs stay within one environment, and allocation is the primary comparison.
Both runs take the same input and check its result, and a claim names the runtime and says whether the call was
the first one or a warm one.

Memory is checked by a test, speed is measured by hand. The [allocation test](../../tests/abi-tests/AllocationAbiTests.cs)
holds the exact managed memory that a warm call of each kind of friendly form allocates on its own thread, on .NET 10 and later. The
[benchmarks](../../tests/benchmarks/) show the time of such a call beside the same call through the raw import. They need the packages of a
[local setup](developing.md#fresh-clone-and-package-first-setup), an idle machine and one run for each framework, the last one on Windows only:

```pwsh
dotnet run --project tests/benchmarks/Benchmarks.csproj -c Release -f net11.0 -- --filter "*"
dotnet run --project tests/benchmarks/Benchmarks.csproj -c Release -f net10.0 -- --filter "*"
dotnet run --project tests/benchmarks/Benchmarks.csproj -c Release -f net472 -- --filter "*"
```

The cases run inside the started process, because the stable BenchmarkDotNet, 0.15.8,
[crashes when it starts one for .NET 11](https://github.com/dotnet/BenchmarkDotNet/issues/3354). That ends with the first stable version
that can. Until then the cases of a run influence each other: the forms that convert non-ASCII text took up to half as long again in a full
run as alone. So a comparison uses the same filter on both sides, and a number to quote comes from a run of that case alone, such as
`--filter '*.Out_String(Text: "long")'`.

`--job short` gives a quick look, not a number to quote. The tables land in `BenchmarkDotNet.Artifacts/`, which Git ignores.
Time is compared only on one machine: before and after a change that claims speed, and against the previous release before a
public one. CI never judges time.

## Slopwatch

Run after authored source, project or test changes. It rejects disabled tests, broad suppressions,
empty catches, arbitrary test delays and central-package-management bypasses.

```pwsh
dotnet tool restore
dotnet tool run slopwatch analyze --fail-on warning --exclude "artifacts/**,external/**,vcpkg_installed/**,temp/**,**/bin/**,**/obj/**"
```

The exclusions mirror [.slopwatch/slopwatch.json](../../.slopwatch/slopwatch.json).
They cover generated payloads, upstream submodules, installed natives, reference clones,
scratch work and build output. Fix a new finding. The baseline is empty and stays
empty: Slopwatch gives an entry of a project file another identity on Linux than on Windows, so one
baseline cannot serve both.

Agent sessions also get Slopwatch's verdict while they edit. A Claude Code `PostToolUse` hook in
[its settings](../../.claude/settings.json) and an opencode
[plugin](../../.opencode/plugins/slopwatch-gate.ts) both run the manifest's Slopwatch in `--hook` mode after
every edit with the agent's own edit tools, and hand its report to the model. That report covers every uncommitted change, so an earlier
violation keeps reappearing until it is fixed. Neither one blocks the edit or replaces the gate above.

## Clone gate

Each scope's jscpd run is bounded to 10 minutes and fails the gate naming the scope if exceeded.

The detector ignores using directives and three anchored argument-guard lines: the one-field constructor
assignment `_name = name ?? throw new ArgumentNullException(nameof(name));`,
`ArgumentNullException.ThrowIfNull(name);` and `ArgumentException.ThrowIfNullOrWhiteSpace(name);`. They carry
no logic, so a guard prelude alone is never a clone, while a duplicated body around it still is. jscpd skips
an ignore pattern it cannot compile (it rejects backreferences) without failing, so
[a check](../../build/jscpd/check-patterns.mjs) proves that each pattern takes effect in a real run. A
baseline entry that matches no clone fails the gate like a new clone does.

The Lint job runs the Cake target `VerifyClones`: the pinned jscpd in [build/jscpd](../../build/jscpd/),
installed with npm from its own lockfile, at a 50-token minimum over three scopes; a clone in tests also has at least five
lines. Hand-written product code and tests are gated against the committed baselines there: a clone a baseline does not hold fails the job,
product code also fails above 3% duplicated lines, and tests above 4.5%. The tests ceiling is the measurement
plus 0.25 points, rounded up to the next 0.5%, and it only ever falls: a change that removes test clones
lowers it to that value when it is lower than the current ceiling. Generated output is reported, not gated.
The `Generated` folders decide which files are generated. A failure names each new clone with its two
`file:line` ranges and its size in tokens, and the job keeps the jscpd reports as an artifact. Locally the
same command runs from the repository root once `npm ci --prefix build/jscpd` has run, and the local check
above runs it: `dotnet run --file tools.cs -- build --target VerifyClones`.

`VerifyClones` requires a version 2 baseline for each gated scope. In one scan, jscpd marks new clones against a
copy under `artifacts/clones/` and rewrites that copy with the current token fingerprints and counts. The target
names each committed fingerprint with fewer copies than recorded. Only `UpdateCloneBaselines` rewrites the
committed baselines. Before cleaning up or writing each scope's JSON report, both targets
refuse linked directories from `artifacts/` through the scope folder. A pull request whose baseline gains a
fingerprint or a higher count accounts for each gain in its body, the same way a new suppression is called
out. A duplicate that existed before and that the change only moved, renamed or re-tokened maps to the old
fingerprint it replaces, with the fragments' locations before and after. Any other gain is a new clone: the
body names the reason it stays and the change that will remove it. A shrinking baseline needs no reason.

## Test source gate

A [repository gate](../../build/_build.Tests/Integration/RepositoryGates/TestSourceGateTests.cs) with the rules of the
same gate in [opencode-sdk-dotnet](https://github.com/opencode-dotnet/opencode-sdk-dotnet) counts six things in test code:
an `IsEquivalentTo` that does not name its `CollectionOrdering`, an `Assert.That(…)` that reduces a collection to true or false,
a new `DOTNET_CLI_HOME`, a file over 800 lines, a unit test in another folder than its subject's, and a use of the real clock in the ABI
suite. In every other project the analyzer bans the real clock; [Directory.Build.props](../../Directory.Build.props) names the
two exceptions. The baseline shrinks only. Beside it, one test each caps the size of the test infrastructure, refuses a merge marker
in any tracked text, refuses a hand-written file in a `Generated` folder and compares the README's version table and the versions of
`vcpkg.json` with the manifest. Another
[gate](../../build/_build.Tests/Integration/RepositoryGates/HandWrittenBindingsGateTests.cs) asks for the reason of every hand-written C# file
below `src/`, and turns red when a pinned library moves to a version whose source nobody has read for what no tool compares.

The [suppression ledger](../../build/_build.Tests/Integration/QualityGates/SuppressionLedgerTests.cs) counts every suppression.
It also refuses a rule that one file silences through two channels, and an `.editorconfig` section that is declared twice or
names a folder or a file that is gone. The files of a submodule are not tracked here, so a section below one is not judged.

## CI

[ci.yml](../../.github/workflows/ci.yml) runs light managed checks on every push to `master`, and on every pull request that changes more than Markdown.
Of the Markdown, only the root README and the release notes of our analyzers count as code. So run the local check before a pull request with
documents alone: a broken link that it misses turns `master` red after the merge. The workflow calls the reusable [build-host workflow](../../.github/workflows/build-cake-host.yml)
and [binding checks](../../.github/workflows/binding-checks.yml); workflow lint runs alongside them.
The binding checks refuse stale generation stamps and run [CheckLibraries](../../build/_build/Targets/CheckLibraries/): it builds each family of the
manifest and its managed tests, packs the family with package validation and compares the frameworks in the package with the declared ones.
The Lint job runs Slopwatch, the clone check, the analyzer tests and the target [Lint](../../build/_build/Targets/Lint/LintTask.cs), and builds `tools.cs`.
`Lint` takes the libraries from the manifest and names the other projects itself; nothing notices a new project that is missing there.
When the build host or our own analyzers do not compile under the analyzers, `Lint` cannot start, and only that error shows.
It also builds the [playground](../../playground/) with the packages of nuget.org, from its own folder and under its own settings.
On a push to `master` the last of two more jobs [may start a release run](../architecture/packaging-and-release.md#publishing-to-github-packages); it alone has the right to start workflows.
Every job installs the same .NET: the SDK of `global.json` and the older one that we support.
An `if` or a loop in a `run` block, another language than `bash` and `pwsh`, and a new script file fail the build-host suite; the
[baseline](../../build/_build.Tests/Integration/RepositoryGates/workflow-scripts.baseline) names what is left, with the reason, and only shrinks.
Every job in these workflows has a time limit. A test run that executes no test fails by itself. Checks that do not
depend on each other also run after another one failed, so one run shows every failure.

Every test pass of the pull request checks runs under an 8-minute session `--timeout`, about four times the slowest measured module
(the build host's tests on Windows, under two minutes), so a hung module fails inside its step instead of at the
job timeout. That timeout runs inside the test host, and a hang that stops the host's own timer stops it too.
So each test step also carries `timeout-minutes`, which the runner enforces from outside the host.

A test host that runs for 5 minutes is taken as hung. Microsoft.Testing.Platform's hang-dump extension
(`--hangdump --hangdump-timeout 5m --hangdump-type Mini`), whose controller is a process of its own, then
lists the tests still running, writes a mini dump of the host into the pass's results directory, which the job
uploads, and ends the host. A normal module takes under two minutes. The test runs of the release workflow have
the time limit of their job only.

On Windows `CheckLibraries` also builds every library's .NET Framework target with `-p:Platform=x86`, the global property the
release consumer smoke passes, so a project reference that inherits the platform fails in the pull request.
CI runs the analyzers in Lint and switches them off for the host suite. A release switches them off too, except in the
consumer smoke on win-x64, the only place that analyzes the ABI tests and most package programs; affected pull requests analyze `PackageConsumer.Smoke`
too, and nothing analyzes `LongRun`. So a release runs only on a commit whose CI run
on `master` was green; [whoever dispatches it](../architecture/packaging-and-release.md#each-wave) checks that before. The generation job installs the SDL headers on Linux,
generates every family, compares the result with the committed files and runs the native-reader suite.

[NativePackagesAffected](../../build/_build/Targets/NativePackagesAffected/) holds the list of paths and compares a pull request with the branch that it goes into. When it touches one,
[CheckNativePackages](../../build/_build/Targets/CheckNativePackages/) reuses the existing vcpkg installation on Linux x64, packs and tests only current glibc. Distribution builds still run `VerifyGlibcFloor`.
Only this consumer publish adds HangDump. Each order mounts its own writable `TestResults` directory for the `hang-generation` upload. The game and packages stay read-only.

Slopwatch uses the root tool manifest: `dotnet tool restore`, then `dotnet tool run slopwatch analyze` with the exclusions above.
[release.yml](../../.github/workflows/release.yml) owns the heavy native and package matrix. It runs
by manual dispatch or the explicitly enabled schedule and reuses the same build-host workflow.
It checks committed generation stamps before the matrix, requires the installed headers on every RID,
compares the generated bindings with each RID's native layout beside Pack and before publishing,
and repeats freshness validation at Package; [generation canon](../architecture/binding-generation.md#generation-stamp-contract)
owns the check contract.

Each release runs the portable and matching runtime-specific Windows publishes without rebuilding on every non-Windows manifest runner.
On each Linux architecture, [LinuxRuntimeSmoke](../../build/_build/Targets/LinuxRuntimeSmoke/) also runs one self-contained publish on glibc 2.27 and 2.41 or newer.
Each run starts fresh processes for Core first and Image first. The full suite checks architecture and loaded files against the transferred packages.
Initially and after changes to the images, compiler, .NET, loader or execution, check both architectures: clean packages must pass on both glibc versions.
With a newer glibc symbol added, require success on current glibc and a loader failure naming the library and required version on 2.27.

The job `linux-desktop` of a release starts an X11 screen, a Wayland compositor, PulseAudio and ibus on one Linux x64 machine and runs the
[desktop tests](binding-testing.md#abi-suite-boundary) there. No publish job waits for it, so read it before you promote: a failure turns the run red.
Whoever adds a test raises the number in [LinuxDesktopSmoke](../../build/_build/Targets/LinuxDesktopSmoke/LinuxDesktopSmokeTask.cs), which makes a skip fail.

Release dispatch, publishing and merge remain Deniz's actions under [workflow](workflow.md#agent-autonomy).
