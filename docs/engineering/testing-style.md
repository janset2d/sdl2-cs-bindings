# Testing Style — authoring tests

Date: 2026-12-26

Mandatory authorship style for every test in this repository. [Quality gates](quality-gates.md) owns the current assurance
posture and completion gates; operational build-out state belongs in the [roadmap](../ROADMAP.md). This document governs
how tests are written inside that architecture and applies [coding style](coding-style.md) to test code - test
infrastructure is code and follows every rule there. For the statics rule, a fake world, client, process
runner or other seam that a test helper receives as an argument counts as an injected seam.

Sections 1 to 8 are the text of [opencode-sdk-dotnet](https://github.com/opencode-dotnet/opencode-sdk-dotnet),
changed only where a name, a missing counterpart or a decision of this repository asks for it. Section 9 holds
the rules that exist only here; where it names an exception, the exception applies.
[Binding testing](binding-testing.md) owns the evidence for the native boundary.

## 1. A test protects the product

A test protects product behaviour or a failure that happened. If nobody can name what would
break unnoticed without it, do not write it, and delete it where it exists.

Prove every change, but do not keep every proof as a test. A new test stays only when it catches a
real defect that nothing else catches: not the compiler, an analyzer, a guard, an approved snapshot
or another test. "No new test" is a valid result when the pull request says how the change was
proven. When a test is needed:

- extend an existing test, or add a case to it, before writing a new one;
- test a behaviour at one layer, the cheapest one that shows the defect.

The last test for a distinct failure in one of these always stays, unless another enforced check shows
the same failure:

- the public API and the native contract: record layout, calling convention and entry point;
- secrets;
- process behaviour, cancellation and the release of resources;
- a refusal of the generator, because the stamp check accepts whatever today's generator writes;
- rare data that a consumer can receive, such as an unknown enum value or event type.

Keep a test that alone catches a product regression, whichever folder it lives in. Test a helper directly only
if it can silently give a wrong result, such as a gate that could pass without checking anything, or has done
so before. Otherwise the tests that use the helper fail when it breaks. A
[repository gate](quality-gates.md#test-source-gate) caps the lines under `Fixtures/` and `Infrastructure/`. A
pull request that raises the ceiling gives the reason.

Tests must not persist changes to user or machine environment variables, registry settings,
global tools or user certificates. Keep the existing .NET CLI home. A fresh profile can make
`dotnet` register its tools directory in the Windows user `PATH` even after the directory is
deleted. When a test must isolate a home, set `DOTNET_ADD_GLOBAL_TOOLS_TO_PATH=false` in the
final child environment and test the value there. A parent setting does not survive a child
environment rebuilt from an allowlist.

Test setup is designed, reviewed, and refactored like product code — never accumulated
as copy-paste arrange blocks. The canonical shape is a scenario, context, and builder,
sized to need:

- **Inline scenarios are the default for small, one-off variations.** The shared scenario mechanism owns
  assembly (a fresh fake filesystem, the log, and the context); the test supplies only domain-aware builder
  calls. A one-line variation does not earn a class and file:

  ```csharp
  var world = FakeCakeWorld.CreateWindows()
      .WithManifestObject(ManifestFixture.CreateTestManifestConfig())
      .WithExplicitVersion("sdl2-core=3.0.0");
  var result = await CreateHost(world).RunAsync();
  ```

- **Named scenario classes are promoted, not automatic.** A scenario class earns one-concept/one-file status
  when at least one of these holds: the same arrangement is reused across test classes; setup is non-trivial
  (roughly more than five fluent statements, or an embedded fixture plus additional shaping); or the situation
  carries durable domain/landmark identity used across slices. The promoted shape:

  ```csharp
  internal static class GeneratedStampWorld
  {
      public static FakeCakeWorld Create() =>
          FakeCakeWorld.CreateLinux()
              .WithManifestObject(ManifestFixture.RealManifest)
              .WithScope("sdl2-image");
  }

  var world = GeneratedStampWorld.Create();
  ```

  (`FakeCakeWorld` and `GeneratedStampWorld` live in [Fixtures](../../build/_build.Tests/Fixtures/).)
- **Domain-aware fluent builders.** Scenario state is expressed in domain verbs (`WithManifestObject(...)`,
  `WithRid(...)`, `WithLddLibrary(...)`), not raw file writes scattered through test bodies. Builders compose
  over the canonical filesystem fake and follow coding-style rules (sealed, no tuple returns, no
  concrete-collection parameters); where they live follows the test layout below.
- **Grow on demand.** The scenario mechanism, context, and builder are the pattern; named scenarios, test
  hosts, and builder vocabulary grow only when a promotion/reuse signal fires. No speculative infrastructure,
  and no infrastructure duplication either. Class promotion follows the rule above rather than file-count
  convention.

### Test layout

- A test mirrors its subject's source path under the folder of its kind: `Targets/Harvest/Services/X.cs` is
  tested in `Unit/Targets/Harvest/Services/XTests.cs`, and the task of `Targets/Harvest/` in
  `Scenarios/Harvest/`. Test namespaces follow test folders, so a test folder named like a BCL type shadows it
  there. A [repository gate](quality-gates.md#test-source-gate) names a build-host unit test in another folder
  than its subject's.
- Helpers and fixtures stay in the test project's root `Fixtures/`, in a folder of their area when one slice
  uses them. A file that another test project uses is compiled there through an explicit link. There is no
  separate test-support project.
- Where a test helper earns its own test (above), the mirror rule applies: `Fixtures/X.cs` is tested in
  `Unit/Fixtures/XTests.cs`. A subject with several test files keeps those files in that one folder.

## 2. Filesystem rule

**Cake's `FakeFileSystem` is the build host's only filesystem double** through the shared
`Cake.Core.IO.IFileSystem` contract ([decision](../adr/0002-target-centric-build-host.md#27-testing-model)):

- Unit and scenario tests: `FakeFileSystem`, assembled through `FakeCakeWorld`.
- Tests that run a real process or tool, tests of code that bypasses Cake, and full-artifact smoke tests: the
  real disk, in a `TempDirectory`.
- Raw `System.IO` never appears in a unit or scenario test, and no second filesystem fake is ever introduced —
  one canonical fake per repository. Fault injection decorates that fake: an NSubstitute `IFileSystem` that
  delegates to Cake's double and fails the chosen calls is the same fake with a failure, not a second one.
- The build host and its tests consume Cake's `IFileSystem` directly.

## 3. Test data policy — no inline dumps

**Raw JSON/XML/string-literal dumps pasted inline in test methods are forbidden.** A
test body states *intent*; the data it runs on lives in one of three sanctioned homes:

1. **Embedded fixture files** — under [Fixtures/Data](../../build/_build.Tests/Fixtures/Data/), loaded through
   `FixtureLoader` by name. The default for manifest, header, source and log data: one small file per quirk,
   named for the construct it isolates, reviewable on its own.
2. **Typed builders** — for variation families where files would multiply: red tests composing a valid base
   plus exactly one offending construct through the builder. The variation reads as a domain statement in the
   test body, not as a diff between two pasted strings.
3. **Named constants** — small values. A value that one test class uses is a `private const` or
   `private static readonly` field of that class. A value that several files use, or a family of related
   values, lives in a static `<Domain>Data` class. A field in either place may hold a small JSON body: one
   top-level JSON value whose text sits on one source line within the 180-column limit. Nesting is allowed, as
   is composition from the class's own constants on that line; the declaration may wrap after `=`. A body
   spanning several source lines or a wider line goes through 1 or 2. A fragment that is not a complete JSON
   value stays only while something uses it.

A short literal is acceptable only when the literal *is* the subject under test (a version string in a
version-parsing test). Structured data beyond the boundary in item 3 goes through 1 or 2.

Representative native calls prove runtime behavior, not exhaustive coverage of the API. Do not invent one
hand-authored call per function and call that contract breadth: names, exports, values, layouts and callback
signatures are checked mechanically, while a small set of real calls exercises conversion, ownership and
callbacks. Real observed results are promoted into that set when available. Documentation states the observed
count rather than projecting completeness onto it.

Runtime tests assert layout, text conversion, ownership, required .NET shape, and callbacks. They do not pass
otherwise representable values solely to prove that the bindings revalidate a range or a state that SDL checks
itself; that remains SDL's responsibility. Generator tests still fail closed on unsupported C constructs and
prove the exact C# mapping.

## 4. Fakes and mocks

- **Substitute at seams only** (NSubstitute over interfaces). Records, IR types, and pure classes are
  constructed, never mocked.
- **Never hand-build types you do not own** where a published contract can be exercised instead: C# fixtures
  are parsed by the pinned Roslyn — a syntax tree that stands for source text is never constructed by hand in
  tests. This is the authorship side of the fakes-only-for-published-contracts posture ([quality gates](quality-gates.md)).
- **No giant shared `TestBase`.** Shared behavior lives in scenario bases and small single-responsibility
  helpers; a base class accumulating unrelated conveniences is split like any other class (§1 red flags apply
  to test code).
- **If mocking hurts, fix the seam, not the test.** A painful mock setup means the production boundary is
  wrong — redesign the seam instead of layering test helpers over it.

## 5. TUnit mechanics

- Naming: `{Symbol}_Should_{Expected_Behavior}[_When_{Condition}]`. Symbol names stay intact as one token
  (`TryResolve`, `NuGet`); every other word is underscore-separated and starts with a capital. Test classes
  are `{Sut}Tests`, one class per file; promote a SUT to a folder with per-area test files only when it
  outgrows comfortable navigation.
- TUnit creates a fresh instance per test: setup belongs in the constructor or `[Before(Test)]`; no state
  carried between tests, no shared mutable fields.
- Assertions state intent in the test body — snapshot testing is reserved for its two sealed uses (the public
  API surface lock and the suppression ledger); behavior tests never snapshot.
- Parallel keys and `[NotInParallel]` order tests inside one host only, while the hosts of one run — one per
  target framework — run at the same time. A resource two hosts must not use at once takes a named file lock
  that the operating system releases with a dead holder. A test whose load a runner cannot carry beside
  another host's timed tests carries a category the documented gate runs in a pass of its own
  ([quality gates](quality-gates.md)).
- A test releases every thread, handle and process it starts, directly or through a tool it launches.
- A test does not block a thread-pool thread on a release that another pool item must perform; it holds the
  blocking side on a dedicated thread, unless the product itself runs that side on the pool.
- A proof that a path leaves no handle behind counts only the kinds that path creates, and compares them
  exactly. A whole-process count is never the measure: it moves with the runtime's own thread churn, which no
  such path controls. A wait before the count is for an asynchronous release the path starts and names, and
  for nothing else.

## 6. Owned processes are hermetic

A test that starts a process owns it.

- **A cleanup that can fail stands in a fixture, an `[After]` hook or a `using`,** not in `Dispose` or
  `DisposeAsync` of the test class: TUnit drops an exception from there without a word, and the run stays
  green. A run root that is still in use when its test disposes it is deleted at the end of the session; one
  that cannot be deleted then fails the run.
- **An owned process never outlives its fixture.** Teardown ends every process its test started and waits for
  each to be finished before it removes the run root: a process still running under a removed root recreates
  it and keeps running unowned. Finished means the process has closed its handles. On Windows the exit code is
  set before a killed process closes its files, and `HasExited`, `WaitForExitAsync`, and `GetProcessById`
  report it gone from that moment, so the test holds each process's handle from while it runs and waits for
  that handle to signal.
- **The event decides a verdict, never the clock.** A test whose verdict rests on a product bound passing, or
  not passing, runs that bound on a manual `TimeProvider`, which moves only when the test moves it, and moves
  it only after the event the verdict rests on. A test that needs the bound running first waits for the timer
  to be created. Every other upper bound in a test is a hang guard: it decides no verdict, and only a hang
  reaches it.
- **A wrapper's deadline stays above the bound it wraps.** When a test helper wraps an operation that has its
  own named bound, the wrapper's deadline stays above that bound, so the named failure is the one reported. It
  is derived from that bound rather than copied. A cleanup with several steps times every step, so a step that
  exceeds its budget names the steps before it and how long each took.
- **Fail fast, never skip.** A missing submodule, a missing install, or a missing native library is an
  instructive error, not a skipped test.

## 7. Anti-patterns (never)

- Inline data dumps (§3).
- Real file I/O or raw `System.IO` in a unit or scenario test.
- Full-header count assertions against the pin — a count describes one snapshot, and a count test turns every
  legitimate SDL refresh into noise.
- `Skip` for a missing prerequisite: that is an instructive failure (§6). The one sanctioned skip is a named
  attribute or check for a capability the host cannot have, such as another operating system or a graphics
  driver ([binding testing](binding-testing.md#abi-suite-boundary)). A platform-gated live leg is not a skip:
  it asserts the arm the platform can reach, names the branch it took, and both branches assert.
- Retrying, widening a bound for, or quarantining a flaky test. A flaky test is fixed at its root cause; a
  test is deleted only with evidence that its subject is gone, that another test proves the same thing, or
  that it protects nothing §1 names.
- A second filesystem fake, a resurrected retired helper, or infrastructure kept "just in case" — deleted code
  is recoverable from git.
- Testing library internals (ClangSharp's parsing, TUnit itself, the BCL) — test our rules at our boundaries.

## 8. Mutation proofs

A change to a rule about permissions, security, data loss, writes to a user's machine, or about work
that never ends or ends with a wrong or incomplete result carries one mutation proof for each rule
that it changes. Other changes need none. A planted fault that no test notices gets a test only when
the behaviour is promised; otherwise one sentence in the pull request says that it is not.

Invert or remove the rule in product code, show that a named test or other check fails for the
asserted reason, then restore it. A proof counts only when:

1. the slice is committed, or the mutated file holds no other uncommitted edit; the restore is by a saved copy
   or `git checkout HEAD --`, and the diff is byte-identical afterwards;
2. the mutated tree builds, and the record says whether it builds under the full analyzer build or only with
   `RunAnalyzers=false`. A mutant the full build rejects for a semantic diagnostic (dead code, a tautology, an
   unused member, a nullable error) is recorded as unreachable through that rule ID, not as a kill. A mutant
   rejected only for its spelling is re-spelled in an analyzer-clean form;
3. every binary the test exercises was rebuilt, including the copy that a child process loads;
4. it fails on every target framework the rule ships on;
5. a test run that prints no total, or a total of 0, is not a result.

Mutation-tool scores are advisory. A tool that compiles mutants without the analyzer wall reports
kills that the real build would reject, so its results are replayed through the full build before
anyone relies on them.

## 9. Only in this repository

- **Low-level evidence is kept.** The comparison with the C compiler, calls into the real SDL and a real .NET
  Framework process may fail on one fault together and still catch different ones. The list of §1 therefore also
  holds the ownership of native memory, handles and callbacks, and a package that lands without its native library
  or a framework.
- **Before a test goes, break what it protects** in the real code and see another check turn red. The pull request
  shows the break and the red check. If nothing turns red, the test stays or moves. A test whose subject is gone has
  nothing to break.
- **Decisions of this repository inside sections 1 to 8:** Cake's file system in place of Testably; the real disk is
  open to integration and ABI tests; tests stand under `Unit/`, `Scenarios/` or `Integration/`, and every fixture under
  `Fixtures/`; a named skip for a capability that the host cannot have; the line limit is that of `.editorconfig`.
- **§8 also covers** a rule about record layout, calling convention or native memory. Such a proof fails on every
  architecture that the rule covers.
- **State the order of a collection:** `IsEquivalentTo(…, CollectionOrdering.Matching)`, or say in the test why the
  order does not matter. Await every assertion.

### Build-host tests

| Folder | Use |
|---|---|
| [Unit](../../build/_build.Tests/Unit/) | A policy, validator or algorithm, constructed directly |
| [Scenarios](../../build/_build.Tests/Scenarios/) | The real task in process, with `FakeCakeWorld` and `TargetTestHost<TTask>` |
| [Integration](../../build/_build.Tests/Integration/) | A boundary that only the real tool, archive or disk can show, and the repository gates |

- `System.IO.Abstractions` is not introduced. No test walks up from `AppContext.BaseDirectory`.
- Version, manifest and harvest data always come from a file or from `ManifestFixture`. Data that three test methods
  or two files use becomes a file, not a shared constant.
- Every command needs a configured result; one without fails the test. On Windows the key is the file name with its
  extension, such as `dumpbin.exe`. Give each tool its own path with `WithToolPath(name, path)` when a scenario starts
  more than one.
- A tool that writes files does so through `WithProcessSideEffect`. Files seeded earlier disappear when the task
  cleans its folder first.
- The host constructs the task. Do not register the task type as a service; `ServiceCollectionTestHost` checks the
  registration itself.
- Assert on `ProcessInvocations` when the command is part of the contract.
- `ClassDataSource<T>` shares only what is expensive to make.
- `FakeRepoPlatform.Unix` stays one platform, and `TestConsole` stays inside `FakeCakeWorld`. The retired builders,
  context shims and shim trackers of the earlier harness do not come back.
