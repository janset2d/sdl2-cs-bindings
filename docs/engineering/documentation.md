# Documentation

Date: 2026-12-31

The general rules here are the text of [opencode-sdk-dotnet](https://github.com/opencode-dotnet/opencode-sdk-dotnet) with the
names of this repository. The companion repository, the moves, the repository gates and the packed README are its own.

Current rules for documentation ownership, authority, references and lossless maintenance.

## Document roles

| Role | Home | Meaning |
|---|---|---|
| Agent entry point | [AGENTS.md](../../AGENTS.md) | Universal rules and task routing |
| Architecture | [Architecture](../architecture/) | Current normative technical rules |
| Engineering | [Engineering](./) | Current authoring, quality and workflow rules |
| Decision rationale | [Decision records](../adr/) | Context, trade-offs and consequences |
| Domain vocabulary | [GLOSSARY.md](../../GLOSSARY.md) | Current terms and explicitly avoided synonyms |
| Work and its order | [Issues and the project board](workflow.md#where-work-stands) | What is to do, when, and who is on it |
| Direction | [Roadmap](../ROADMAP.md) | Where the project goes and in which order |
| Consumer documentation | [README](../../README.md) | How to use the shipped packages |
| Consumer guides | [Guides](../guides/) | How to use the packages in one situation, such as a game on Steam |
| Contributor entry point | [CONTRIBUTING.md](../../CONTRIBUTING.md) | How a person outside the project changes something |
| Research and session operations | Private companion repository | Non-normative evidence and handoffs |

Audience decides placement. Knowledge for consumers of the packages belongs in the consumer documentation;
knowledge shared by maintainers and agents belongs in architecture, engineering, ADR, domain, or operational
documents; guidance needed only by coding agents belongs in [AGENTS.md](../../AGENTS.md) or the private
companion repository.

## Companion repository

Research, finished plans and specs, handoffs and host notes live in the private repository
`janset2d/sdl2-cs-bindings-internal`. Public canon is complete without access to it.
Repository files and current canon beat memory, dated evidence, temporary plans and handoffs.
If current canonical sources disagree, follow [Deviation](workflow.md#deviation).

## One owner per fact

Every current fact has one canonical owner. Other appearances are short relays that link to the
owner instead of restating the full rule. Change-prone values are read from their mechanical source
instead of copied into prose.
One topic per file keeps each owner clear. The mechanical sources are
versions and TFMs from [build properties](../../Directory.Build.props) and [package pins](../../Directory.Packages.props),
RIDs and schema version from the [manifest](../../build/manifest.json), test counts from the test run.

Documentation refactors are lossless relocations, not summarization exercises. Preserve useful,
unique information in an appropriate canonical, rationale, evidence, or operational home. Delete a
passage only after proving it is an exact duplicate, obsolete without historical value, or retained
in a more authoritative source. Git history is not a substitute for accessible, useful canon.

[AGENTS.md](../../AGENTS.md) owns universal rules that no other canon holds. It relays the
reserved-action, attribution and Deviation rules owned by [workflow](workflow.md).
[build/AGENTS.md](../../build/AGENTS.md) relays build-boundary and test rules
owned by [build-host architecture](../architecture/build-host.md) and
[testing style](testing-style.md). A relay changes in the same change as its owner.

## Dates

Every hand-written document under this documentation tree carries `Date: YYYY-MM-DD` on its own
line within the first ten lines, except temporary specs and plans under `docs/superpowers/`.
For current-state and operational documents, it is the latest substantive update.
For an ADR, it is the decision date; a material revision moves it, an editorial link fix does not.
For a historical snapshot, an editorial correction does not rewrite its date.

## Lifecycle

Per-slice specs and plans live temporarily in `docs/superpowers/specs/` and `docs/superpowers/plans/`.
When the slice ships, move durable insight to canon or an ADR, copy the temporary files
byte-identically to `docs/archive/superpowers/` in the companion repository, then delete the public copies.

A sentence that must change when a task completes belongs in its issue, on the project board or in a temporary
handoff, not in evergreen architecture or engineering canon. Keep affected documentation current in the same
change as code; documentation is not follow-up work.

Current-state documents describe the status quo rather than narrating their amendment history.
Dated research preserves the history and may state decisions later superseded; it must never be
used as current policy without following its links to current canon. ADRs record decision rationale,
not work-queue state.

Handovers are consumed against
live Git and GitHub, then deleted when the follow-up ships or a newer handoff supersedes them.

## References

References point one way: documentation may cite code; code artifacts never cite documentation.
Code, project and workflow comments explain local logic, without doc paths, plan or ADR numbers.
An empty-at-rest output directory is named as a code span; every other path is a checked Markdown link.
Use section names rather than line-number ranges for references to prose.
Canon cites private evidence inline as `internal research, YYYY-MM-DD, "Title"`, never by path
or internal numbering. Canon never cites roadmap content; naming the roadmap or the project board as the home of a fact
is routing and is allowed.

## Moves

Read a retiring document in full. List every unique useful passage and its destination section.
Delete only after each passage is preserved, proven duplicate, or proven obsolete without historical value.
Git history is not a substitute for accessible useful canon.
Run `git mv` before editing. A pure move is its own changeset: renames, forced link fixes and matching
baseline-path changes only. Verify rename detection at 90% similarity before handing it over.

Copy departing material byte-identically before public deletion. Run byte copies in bash, not PowerShell
redirection. Use this companion mapping:

| Public path | Companion destination |
|---|---|
| `docs/research/<f>` | `docs/research/<f>` |
| Any other `docs/<p>` | `docs/archive/<p>` |
| Non-`docs/` path `<p>` | `docs/archive/<p>` |
| Temporary specs and plans | `docs/archive/superpowers/` |

Compare Git blob hashes to prove byte identity.

## Consumer documentation

A change that alters what a consumer sees updates the README section that describes it, in the same pull
request.
Consumer documentation names upstream where SDL's behaviour matters, but never sends a reader to upstream's
code, issues or documentation to learn how the bindings behave; what a consumer needs is stated here.

The root [README](../../README.md) is packed into every NuGet package. It must stand alone for consumers.
The `Package` target writes its `JANSET:MAPPING-TABLE` marker block, and a repository gate compares it with the manifest;
preserve the block when editing surrounding prose. Use absolute GitHub blob URLs on `master` for
repository links in the README, so they work on nuget.org and the link gate checks them. The packed copy leads to the commit
of its package instead; [the pack](../../src/Directory.Build.targets) replaces `/blob/master/`.
Each `csharp` block in the README and the guides is a complete example, and a [test](../../tests/api-snapshot/ReadmeExampleTests.cs) compiles it.
The README may restate the supported RID set and Linux glibc floor for consumers.
The [manifest](../../build/manifest.json) owns the RID set;
[ADR-0010](../adr/0010-linux-builder-glibc-floor.md) owns the floor.
A change to either updates the README in the same change.

## Repository gates

The [repository gates](../../build/_build.Tests/Integration/RepositoryGates/) check tracked Markdown
links with exact case, date lines, private companion paths, and documentation citations, decision numbers and plan numbers in non-Markdown files.
Baselines shrink only: remove fixed or deleted entries in the same change.
The sole growth exception is a pure move into a gate's scope: add only the moved paths for existing debt.
Commands and completion evidence belong in [quality gates](quality-gates.md).
