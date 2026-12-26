# Contributing

Bug reports, documentation fixes, ideas and pull requests are welcome. A small fix needs no agreement in
advance. For anything larger, open an issue first, so that the approach is agreed before you spend the time.

Whatever tools you use, AI tools included, read your change yourself before you submit it, and be ready to
explain it.

## Your change

1. **Fork and branch.** For a documentation fix you can also edit the file on GitHub.
2. **Set up.** [Developing](docs/engineering/developing.md) has the prerequisites for each operating system.
   Most changes need only the .NET SDK that [global.json](global.json) names. The native build also needs the
   submodules and a C++ toolchain.
3. **Change one thing.** Write in the style that the code around it has.
   [Coding style](docs/engineering/coding-style.md) and [testing style](docs/engineering/testing-style.md)
   have the rules that no analyzer checks.
4. **Never edit a generated file.** Files under a `Generated` folder change through the
   [generator](docs/engineering/binding-generator-maintenance.md), which needs Windows x64 today. If you have no
   such machine, change the generator or its configuration and say so in the pull request.
5. **Run the checks** that [quality gates](docs/engineering/quality-gates.md#completion-gate) names for what you
   changed.
6. **Open the pull request against `master`.** Say what changed and why, link the issue with `closes #N` or
   `refs #N`, and list what you ran with its result.

Commit messages follow [Conventional Commits](https://www.conventionalcommits.org/). A pull request normally
lands as one squash commit; [workflow](docs/engineering/workflow.md) has the exceptions.

## When the build refuses your code

Warnings are errors here, and the message names the rule.

- **Fix what the rule names.** A formatting difference goes away when you run the same `dotnet format` command
  without `--verify-no-changes`.
- **If the rule is wrong for valid code, say so** in the pull request, with the rule ID and a small example.
- **Do not silence it yourself.** Every suppression is counted by a test and needs the maintainer's approval.
- **A changed public API** shows as a difference in a reviewed text under
  [baselines](spikes/binding-generators/clangsharp/tests/api-snapshot/baselines/). Commit a deliberate change
  together with the code.
- Do not skip, weaken or delete a test to get a green run.

## What to work on

The [roadmap](docs/ROADMAP.md) says what comes next and links the issues. Problems of SDL itself belong to the
[SDL project](https://github.com/libsdl-org/SDL).

Contributions come under the [MIT License](LICENSE) of this repository.
