# Testing style

Date: 2026-12-26

How tests are written in this repository. [Coding style](coding-style.md) applies to test code too.
[Quality gates](quality-gates.md) owns the commands and the completion gate, [binding testing](binding-testing.md)
the evidence for the native boundary.

## A test protects the product

A test protects product behaviour or a failure that happened. If nobody can name what would break unnoticed
without it, do not write it, and delete it where it exists.

**Prove every change, but do not keep every proof as a test.** A new test stays only when it catches a real
defect that nothing else catches: not the compiler, an analyzer, a gate, the reviewed API text or another
test. "No new test" is a valid result when the pull request says how the change was proven. When a test is
needed, extend an existing one or add a case to it first, and test the behaviour at one layer, the cheapest
one that shows the defect.

The last test for a distinct failure in one of these always stays, unless another enforced check shows the
same failure:

- the public API, record layout, calling convention and entry point of a binding;
- ownership, lifetime and release of native memory, handles and callbacks;
- process behaviour and cancellation;
- a refusal of the generator, because the stamp check accepts whatever today's generator wrote;
- a rare value that a consumer can receive, such as an event type that the bindings do not name;
- a package that would land without its native library or a framework.

**Before a test goes, break what it protects** in the real code and see another check turn red. The pull
request shows the break and the red check. If nothing turns red, the test stays or moves
([proof by a planted fault](#proof-by-a-planted-fault)).

Test a helper directly only if it can silently give a wrong result, such as a gate that could pass without
checking anything, or has done so before. Otherwise the tests that use the helper fail when it breaks.

Test our rules at our boundaries, not the inside of a library: ClangSharp, TUnit and the BCL have their own
tests. Do not assert how many functions or files one upstream version has; every refresh would break it.

A flaky test is fixed at its cause: no retry, no wider limit, no quarantine.

## Proof by a planted fault

A change to a rule about record layout, calling convention, native memory, loss of data, or work that never
ends or ends with a wrong result carries one such proof. So does the removal of a test. Break or remove the
rule in the product code, see a named check fail for the expected reason, and restore it. It counts when:

1. the change is committed or saved first, and the restored file is identical byte for byte;
2. the broken tree builds. If the compiler or an analyzer refuses it, record that as the check that catches it,
   and say when the fault built only with `RunAnalyzers=false`;
3. every binary that the check loads was built again;
4. the check fails on every framework and architecture that the rule covers;
5. the run printed a total above zero, or the process ended with an error code. No total is no result.

## Where a build-host test lives

| Folder | Use |
|---|---|
| [Unit](../../build/_build.Tests/Unit/) | A policy, validator or algorithm, constructed directly |
| [Scenarios](../../build/_build.Tests/Scenarios/) | The real task in process, with `FakeCakeWorld` and `TargetTestHost<TTask>` |
| [Integration](../../build/_build.Tests/Integration/) | A boundary that only the real tool, archive or disk can show, and the repository gates |

A test mirrors the folder of its subject: `Unit/Targets/<Target>/` or `Scenarios/<Target>/`.

Unit and scenario tests use Cake's `FakeFileSystem`; raw `System.IO` and `System.IO.Abstractions` do not
appear in them. Real disk needs a reason: the code bypasses Cake, or the boundary is the subject.
`TempDirectory` owns such a folder. `FixtureLoader` finds test data; no test walks up from
`AppContext.BaseDirectory`.

## Test data

A test body states intent. Its data lives in one of three homes:

1. **An embedded file** under [Fixtures/Data](../../build/_build.Tests/Fixtures/Data/), for source text, JSON
   and logs that span lines. One small file for one quirk, named for it. Load it with `FixtureLoader`.
2. **A builder**, for families of variations: `FakeCakeWorld` with its `With…` methods, or a manifest changed
   with `with`. A test composes a valid base and one offending part.
3. **A named constant**, for a small value. One class uses it: a private constant. Several use it: a static
   `<Domain>Data` class.

Version, manifest and harvest data always come from a file or from `ManifestFixture`; so does data that three
test methods or two files use. A short literal is right when the literal is the subject. A variation of one line earns no class and no file.
A second copy of the same arrangement is the signal for a builder; nothing is built ahead of it.

Construct records and pure classes; substitute only an interface at a seam. When a substitute is painful to
set up, the seam is wrong: fix it there and not with a helper over the test.

## Task scenarios

- Set the world up, run the host, assert the result, the exception, the log, the files or the commands.
- Every command needs a configured result; one without fails the test. On Windows the key is the file name
  with its extension, such as `dumpbin.exe`.
- Give each tool its own path with `WithToolPath(name, path)` when a scenario starts more than one.
- A tool that writes files does so through `WithProcessSideEffect`. Files seeded earlier disappear when the
  task cleans its folder first.
- The host constructs the task. Do not register the task type as a service. `ServiceCollectionTestHost` checks
  the registration itself.
- The world carries the log (`TestLog`), the clock (`Clock`) and the host processes (`HostProcessRunner`).
  Assert on `ProcessInvocations` when the command is part of the contract.

## TUnit

- Name a test `<Subject>_Should_<Expected_Behaviour>[_When_<Condition>]`. A test class is `<Subject>Tests`,
  one class for one file.
- Setup belongs in the constructor or in `[Before(Test)]`. No state passes between tests, and there is no
  shared `TestBase`. Shared behaviour lives in small helpers with one job. `ClassDataSource<T>` shares only
  what is expensive to make.
- Await every assertion. An assertion prints what it saw: compare the collection, not
  `Any(…)` with `IsTrue()`. State the order: `IsEquivalentTo(…, CollectionOrdering.Matching)`, or say why the
  order does not matter.
- A snapshot locks a text that a person reviews line by line: the public API and the suppression ledger. The
  behaviour of code is asserted, never recorded.
- A cleanup that can fail stands in a hook, a fixture or a `using`, not in `Dispose` of the test class, where
  TUnit drops the exception.
- **The event decides, never the clock.** An upper time limit in a test is a guard against a hang and decides
  no verdict. The limit of a helper stays above the limit of the operation that it wraps, so the named failure
  is the one that the run reports.
- **A process that a test starts never outlives it.** Teardown ends it and waits until it has closed its
  handles, before it removes the folder.
- A test leaves the machine as it was: no user or system environment variable, registry value, global tool or
  certificate changes.
- Zero tests is a failure. Fail with an instruction when something is missing; a skip needs a capability that
  the host cannot have.
- `[NotInParallel]` orders tests in one process only. Processes for other frameworks run at the same time.

## Closed questions

`FakeRepoPlatform.Unix` stays one platform. `TestConsole` stays inside `FakeCakeWorld`. The retired builders,
context shims and shim trackers of the earlier test harness do not come back.
