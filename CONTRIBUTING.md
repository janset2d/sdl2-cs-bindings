# Contributing to Janset.SDL2

Bug reports, documentation fixes, ideas and pull requests are welcome. A small fix needs no
agreement in advance.

You can contribute with Git and the .NET tools below. Whatever tools you use, AI tools included,
review your changes yourself before you submit them, and be ready to explain them.

## A small pull request

1. **Branch, or edit on GitHub.** Fork the repository and create a branch:

   ```bash
   git checkout -b fix/short-description
   ```

   For a documentation fix, you can also edit the file on GitHub, which creates the fork and the branch for
   you.
2. **Change one thing.** A pull request that does one thing is reviewed sooner.
3. **Run the check that applies.**
   - A change to only Markdown files or `LICENSE` needs the repository's own guard tests.
   - Any other change needs the local check. Both are under [Build and test](#build-and-test).
4. **Open the pull request against `master`.** Fill in the
   [pull request template](.github/PULL_REQUEST_TEMPLATE.md): what changed and why, the linked issue, and what
   you ran. Commit messages follow the rules under [Commits](#commits).

Then:

- **CI.** Your pull request shows the result of every job. Every pull request runs on Windows, Linux and
  macOS, one of only Markdown included.
- **Review.** The maintainer reviews the change.
- **Merge.** When its checks are green, the maintainer merges it, normally as one squash commit.
  [Workflow](docs/engineering/workflow.md#branches-and-changesets) has the exact rules. The change is complete
  when the CI run of the merge commit on `master` is green.

For anything larger than a small fix, open an issue first, so that the approach is agreed before you spend the
time. Issues with the
[`good first issue`](https://github.com/janset2d/sdl2-cs-bindings/labels/type%3Agood%20first%20issue) label,
when there are any, are small, self-contained, and do not require reading the generator to start.

The issue list holds work that a person outside the project can act on or follow. The
[project board](https://github.com/orgs/janset2d/projects/1) says what comes next; it is a plan, not a promise. The
[roadmap](docs/ROADMAP.md) says where the project goes.

To ask a question, report a bug or propose a feature, see [SUPPORT.md](.github/SUPPORT.md). Never open a
public issue for a vulnerability.

## Set up for a code change

You need:

- the .NET SDK that [`global.json`](global.json) pins, and the latest .NET 10 runtime patch for the `net10.0`
  tests (the .NET 10 SDK carries it);
- Node.js with npm, for the clone detector;
- Git.

Only a change to the native libraries or to the generator needs a C++ toolchain and vcpkg:
[Developing](docs/engineering/developing.md#prerequisites) has the list for each operating system. In your
clone:

```bash
git clone https://github.com/YOUR-USERNAME/sdl2-cs-bindings.git
cd sdl2-cs-bindings
dotnet tool restore
npm ci --prefix build/jscpd
```

`dotnet tool restore` installs the repository's local tools. `npm ci` installs the clone detector. A managed
build needs no submodule. On an Intel Mac `dotnet tool restore` fails, because the generator has no package
for it; CI runs Slopwatch for you there.

`external/` holds read-only upstream checkouts. Never edit them by hand.

## Build and test

Build, then run the tests you are working on. This runs every build-host test class whose name contains
`Harvest`:

```bash
dotnet build build/_build.Tests/Build.Tests.csproj --configuration Release
dotnet test --project build/_build.Tests/Build.Tests.csproj --configuration Release --no-build --treenode-filter "/*/*/*Harvest*/*"
```

The tests use [TUnit](https://tunit.dev/) on Microsoft.Testing.Platform.

**Before you open a pull request for a code change, run the local check.**
[Completion gate](docs/engineering/quality-gates.md#completion-gate) lists its steps and their commands: the
static steps, the repository's own guard tests, and the tests of the area you changed. It also says which
extra steps a change to packaging, to the generator or to the native build needs. Run it on a machine that is
doing nothing else, because several tests start real processes and have time limits.

The local check is not the verdict: CI is.

## What the analyzers ask of you

Every compiler and analyzer warning is an error, so the first build of new code can fail. A
diagnostic names the rule id and what the rule wants. Example diagnostic:

```text
error CA2007: Consider calling ConfigureAwait on the awaited task
```

| Rule id | What it asks |
|---|---|
| `CA2007`, `MA0004`, `VSTHRD111` | Product code awaits with `ConfigureAwait(false)`. The test folders and console hosts that `.editorconfig` names are exempt. |
| `CS1591` | A public type or member in product code has an XML documentation comment. Tests are exempt. |
| `RS0030` | The code calls a banned API. The message names the replacement. [`BannedSymbols.txt`](BannedSymbols.txt), [`BannedSymbols.Clock.txt`](BannedSymbols.Clock.txt) and [`BannedSymbols.Host.txt`](BannedSymbols.Host.txt) hold the lists: for example, product code takes time from an injected `TimeProvider`, so `DateTime.UtcNow` and `Task.Delay(TimeSpan)` are banned there. |
| A formatting difference from `dotnet format` | Run the same command without `--verify-no-changes` to apply the fix. |

Other ids come from the .NET SDK's analyzers (`CA`, `IDE`), Meziantou (`MA`), Roslynator (`RCS`), Sonar (`S`),
Visual Studio Threading (`VSTHRD`), and, in tests, NSubstitute (`NS`). The build host reaches the file system
through Cake's `IFileSystem`, not through `File` or `Directory` directly.

When a rule fires:

1. **Fix the code.** The message nearly always says how.
2. **If the rule is wrong for valid code, say so** in your issue or pull request, with the rule id
   and a small example. The maintainer decides. The answer is a narrow exception for that one rule
   that names its reason.
3. **Do not silence the rule yourself.** A suppression of any kind (`#pragma warning disable`,
   `[SuppressMessage]`, `<NoWarn>`, an `.editorconfig` severity) needs the maintainer's approval
   and is named in the pull request description. A test counts every suppression in the
   repository, so one that is not recorded fails that test.

Two failures that are not analyzers:

- **The public API test.** A reviewed snapshot holds the public API. A deliberate change updates the text of
  its library under [baselines](tests/api-snapshot/baselines/), in the same commit. An accidental change fails
  the tests. A break with the last public version also needs an entry in `CompatibilitySuppressions.xml` beside the project.
- **A target that does not compile.** The packages target `netstandard2.0`, `net472`, `net10.0` and `net11.0`.
  Code must build on every one of them. The pull request checks compile `net472` and compare its API; the
  tests on that runtime need Windows, or Mono on macOS.

## What slopwatch asks of you

Slopwatch is a .NET tool that [`dotnet-tools.json`](dotnet-tools.json) pins. It is the first
step of the local check, and CI runs it on every code change. It looks for shortcuts that make a
build or a test pass without fixing the cause. Its rules include:

- an empty `catch` block (`SW003`);
- an arbitrary delay in a test (`SW004`);
- a warning that a project file switches off (`SW005`).

It applies to every change, whoever or whatever wrote it. If it flags your change, fix the cause it names.
Where the flagged code is right, such as cleanup after the outcome is already decided, the code carries
`[SlopwatchSuppress("SW003", "…")]` with a reason that says where the failure is observed. That is a
suppression, so it needs the maintainer's approval like any other.
[Slop review](docs/engineering/slop-review.md#suppression-policy) owns the policy.

## Rules for every change

- **Generated code changes through the generator.** A file under a `Generated` folder is never edited by hand.
  Change the generator or its configuration, then run it
  ([generator maintenance](docs/engineering/binding-generator-maintenance.md)). It gives the same files on
  Windows, Linux and macOS.
- **A behaviour change is proven.**
  [Testing style](docs/engineering/testing-style.md#1-a-test-protects-the-product) says when the proof stays
  as a test, and has the conventions. No test is skipped, weakened or deleted to make the tests pass.
- **A change that a consumer can see** updates the README section that describes it, in the same pull request.
- **Follow the code around your change.** [Coding style](docs/engineering/coding-style.md) has the rules for
  hand-written code.
- **Keep scratch files** under the gitignored `temp/` folder.

## Commits

- Use [Conventional Commits](https://www.conventionalcommits.org/): `feat`, `fix`, `perf`, `docs`, `test`,
  `refactor`, `build`, `ci` or `chore`. For example: `fix: free the text that SDL allocated`.
- Commit messages and pull request descriptions carry no AI-attribution trailers: no co-author line for a
  tool, no session link, no "generated with" note.
- Never put `[skip ci]` in a commit. The checks would not report.

## License and conduct

By submitting a pull request, you agree to license your contribution under the [MIT License](LICENSE), the
same terms as the rest of the project. There is no separate CLA. Everyone who takes part follows the
[Code of Conduct](.github/CODE_OF_CONDUCT.md). Contributors appear on the
[Contributors](https://github.com/janset2d/sdl2-cs-bindings/graphs/contributors) page.
