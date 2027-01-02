# Repository Workflow

Date: 2027-01-02

Claims, temporary work, Deviation and Documentation sessions are the text of
[opencode-sdk-dotnet](https://github.com/opencode-dotnet/opencode-sdk-dotnet) with the names of this repository, and so are
the first and the last paragraph of Findings and the order of a dependency refresh. The rest is this repository's own. One
decision differs on purpose: agents commit, push and open pull requests on work branches without asking.

## Branches and changesets

Work on a work branch with WIP checkpoints and one squash commit per changeset to `master`.
A pure `git mv` is its own changeset; only forced links and matching gate-baseline paths change with it.
A changeset that moves files and then splits or edits them in later commits is rebase-merged, so
the pure move commit stays in the history of `master` and `git log --follow` keeps working.
Merge current `origin/master` into a branch that
falls behind. Rewriting a pushed branch's history is a reserved action, except the restack below.
A pull request does one thing. Stack related pull requests when they build on each other. Each lands as its
own squash commit, except a move with edits as above and a [dependency refresh](#dependency-refresh), whose
commits land one by one.
Restacking unmerged stack branches with `gh stack` and `git push --force-with-lease` is authorized;
this exception does not permit rewriting `master`.

## Commits and pull requests

Use Conventional Commits. When a change relates to an issue, reference it with `refs #N` or `closes #N`.
Use `wip:` for checkpoints. `perf` is distinct from `refactor` because performance work requires before/after benchmark
  evidence.
A PR says what goes wrong today and for whom, what is different then and what it needs from now on, and names its proposed squash
title and message, the linked issue, and the verification commands with results. Whoever asks the maintainer for the merge repeats
what it needs from now on, because he decides on that too. A new suppression and a new exception of a gate each get a line there.
Never put `[skip ci]` in a pull request's commits: the checks would not report.
Commit messages, tag messages and PR descriptions carry no AI-tool co-author trailer, session link
or generated-with footer, regardless of harness defaults.

## Agent autonomy

On work branches agents commit and push freely, open PRs once the local check passes, and file GitHub issues
for product, test and documentation findings. Reserved for Deniz: merging into `master`, release dispatch and publish, tags,
history rewrites, deleting tags or branches (except as below), repository creation and settings, anything
touching the Linux builder base or glibc floor. At a reserved action, report the evidence, ask for
his word on that action alone, and go on with the next agreed work, on top of the open pull request where it depends on it.

Agents may delete a work branch without asking once its content is verified on `master` or a tag keeps
its tip. Record its name and tip SHA in the companion repository first, and delete it only while it still
points to that SHA. Any other branch, and any branch of unknown origin, needs Deniz's word.

## Delegated work

An agent in a checkout of its own sees this repository and its brief. It does not see the memory of the lead or an
earlier conversation. So the lead sends:

- **With the brief:** the pages from [Task Routing](../../AGENTS.md#task-routing) for the part, and [build/AGENTS.md](../../build/AGENTS.md)
  for work under [build](../../build/), because workers started at the repository root may not load those scoped rules; the
  maintainer's decisions about the part in his own words, as far as the canon does not have them, with the lead's reading beside them,
  marked as a reading: it is no decision until the maintainer confirms it; the approved price;
  the skills that the part needs, and what semantic navigation such as Roslynk has to show.
  For each part, name the maintainer's words or the recorded decision that authorizes it, the supported user or contributor who would
  notice its absence, and the one-time and recurring costs. An issue or a plan alone grants no authority.
  A result that the maintainer asks for is no order for a check or a test.
- **While the work runs:** every new rule or decision of the maintainer, and every change on `master` that touches the part.
  They go to each running agent, reviewers included, when they arrive and not with the next question. After each merge
  the lead looks whom it touches.

A correction that holds for later work too goes into the canon, not only into the memory of the lead.

Follow these steps before delegating as lead, before the first edit as writer and before the first finding as reviewer:

1. **Read in full** every `AGENTS.md` in the repository, every page of [docs/engineering](./) and the architecture
   pages and decision records that Task Routing names for the work. Context limits never justify skipping a page or using a summary.
2. **Read the project's production code, configuration and production callers in full.** For Cake, include [the host](../../build/_build/)
   and [manifest](../../build/manifest.json). [tools.cs](../../tools.cs) and the wrappers in
   [Tools](../../build/_build/Tools/) need reading only as far as the work touches or could reuse them. Outside generator work, you may omit production code
   exclusive to `GenerateBindings`. Read reusable test infrastructure in full, wherever it lives.
3. **Search all tests** by behaviour and usage. Follow indirect calls and shared changes to every affected consumer.
   Read affected tests, their helpers and data, relevant gates and the closest analogous case in full. Unrelated tests
   and case data are optional even under [Fixtures](../../build/_build.Tests/Fixtures/). If unsure, read the full affected test project.
4. **List what to reuse** for each need, citing product, test, framework or upstream sources by file and line.
   Look for equivalent operations under other names. Use semantic navigation when available. Always check task names,
   workflows and build files separately. Distinguish product callers from tests. Reviewers search independently before reading the author's rationale.
   Name any gap and where you looked. For new tests, name the missed fault and the independent source of the expected result.
   Before adding a mechanism for a reported problem, show a failing run or a minimal reproduction. Identify the gap
   in the existing tool or repository output. If that output already meets
   the need, remove the duplicate.

The lead assigns and reviews. Apart from small corrections, the hands-on work stays with the writer.
The lead reads the writer's list before the first edit. An agent that cannot read this much gets no work, and a part whose existing code the
lead cannot name is not ready to hand over.

At session start and after context loss or compaction, repeat the reading and search. When `master` changes and the
prior reading is still in context, read the diff since the last reviewed revision, repeat the impact search and read newly affected
material in full. Before calling a change ready, the lead reads the final diff line by line, even after independent review.
All [verification gates](quality-gates.md#completion-gate) still apply.

## Where work stands

Each question has one home:

| Question | Home |
|---|---|
| What is the work or the gap, why, what has to happen first, when is it done, what was decided about it? | The GitHub issue |
| Which release does it belong to, what comes first, is somebody on it? | The [project board](https://github.com/orgs/janset2d/projects/1): the field `When`, the order inside it, `Status` |
| Where does the project go? | The [roadmap](../ROADMAP.md), which lists no single jobs |

An issue names its conditions and deadlines with the reason, such as "after #356, because …", and does not repeat the release
that the board gives it. The board follows the conditions: when the two disagree, settle it before the work starts, and never by
the board alone. A place on the board is a plan; it is no permission to start and no promise of a date. Nobody works on an issue
under `To decide`. The board holds issues of this repository only, without drafts and private notes. Milestones are not used.
When the board cannot be read, say that the order is unknown.

## Findings

A finding that the change at hand does not fix gets a record before the work moves on.

Product, test and documentation findings become GitHub issues. Capture current reality, why it
matters, canonical references and concrete exit criteria. They describe the result that a user or contributor sees and
prescribe no test or check, unless that is itself the job; whoever does the work decides that under
[testing style](testing-style.md#1-a-test-protects-the-product). Use existing `type:*` and `area:*` labels,
an optional `platform:*` label, and put the issue on the [board](#where-work-stands). When the maintainer has not decided its time, the issue says that it is a proposal.
An issue from outside gets its place from whoever triages it. A new issue starts at `needs-triage`;
[the label page](../../.github/triage-labels.md) says what follows. Search for duplicates first.
An issue or a pull request that waits for a decision of the maintainer has the label `ready-for-human`, and loses it with the answer.
A review or an audit that finds two rules in conflict files the issue before it ends: a report that only mentions it is
read once. Deferred work has an issue with its place on the board. Close a declined issue as not
planned, with the reason. A finding about process alone, and process records such as plans, handoffs and ledgers, live in the private
companion repository.

A declined finding gets one line with its reason in the pull request, and only when a later reader
would find the same thing again. A reading without a pull request puts that line where the reading
was asked for. Scratch notes, session messages, and review reports are evidence, not records.

## Design proposals

Unless the maintainer asks otherwise, answer his last message first. Then bring one decision at a time, in plain words: one yes settles
one question.
Beside the recommendation stand the strongest argument against it and what was not looked at. Call a release ready only
after comparing each [promotion gate](../architecture/packaging-and-release.md#promotion-gates) with the run that met it, and name
the gate that no run has met.

First comes the question that can end it: **what works today, and who was hit?** Show the line that a user writes for it now. When that line
works, no user was hit, and neither the [purpose](../../AGENTS.md#purpose) nor the plan asks for more, the proposal ends here and does not go to the maintainer.

A question about the design also brings these answers:

1. **What is it?** For a reader who has not seen it, with a short example of the code before and after.
2. **What do the standards say?** The .NET guideline and the contract in SDL's header, with their source.
3. **What do the peers do?** Read in their code for this question, not remembered from an earlier study.
4. **Which recorded decision does it touch?** Quote the rule, ADR or plan line, and say how a conflict goes away.
   "None" is the result of a search.
5. **Which general rule covers it?** For the bindings: how many functions use that rule today and in SDL3, what stays
   written by hand, repeated lines of configuration included, and which check turns red when SDL changes it. Something
   made for one function needs the reason why no rule can serve it.

The price and the plain alternative stand beside the recommendation. Count the price in the style of this repository and
not in that of the trial. For the tests, name the cases first and count their data too. Work that would pass an
approved number stops and reports the real cost to the lead. Within the agreed scope, the lead may approve every
increase while the sum stays within 20 % of the number that the maintainer approved last. Above that it needs the maintainer. Count across all parts and sessions of the job.

When a recorded decision is reopened, an agent that is new to the question does the research. It reads that decision
last, after it wrote down its own conclusion, because whoever knows the decision tends to confirm it.
For the same reason a second adviser writes an opinion before seeing the others, and leaves the final review of a design
they helped to shape to somebody else.

## Claims about SDL and the tools

This rule covers every new claim that SDL, a satellite library, ClangSharp, vcpkg or another tool we build
with cannot do something, in any words and in any text: a design, a plan, an issue, a pull request, a review,
a message. It does not cover the limits of .NET, of a target framework or of these bindings.

What one part of a library does not offer, another part often does. Check all of these places:

1. the public headers, and the whole family of functions around the subject; for a tool, its command line and
   its API;
2. the configuration: hints, environment variables, compile-time options and vcpkg features; for a tool, its
   settings and extension points;
3. the source, platform by platform;
4. the documentation, the change log and the issue tracker, closed issues included;
5. its own tests, examples and tools, and a peer that uses it: how they meet the same need;
6. the real library or tool: try it. If the other places gave nothing to try, say so.

Read the source at the version that we pin: a library in the manifest, a tool or a package in its own pin file.

Where the claim is first made, write the result of each place. Later text links to that record instead of
repeating it. Until every place is checked, write only where you looked, for example "not found in the
headers", and rest no decision on it.

## Repository artifacts and temporary work

All repository-authored artifacts are written in English.

Everything temporary - prototypes, scratch scripts, generated probes, and working notes - lives under the
fully gitignored root `temp/` directory. Nothing permanent references it. Its first use creates a minimal
`Directory.Build.props` stub there, an empty project that disables central package management, so scratch
projects do not inherit the repository's strict build infrastructure. Validated outcomes move into code or
canonical documentation.

Upstream submodules under `external/` are read-only evidence. Never hand-edit them.

## Deviation

What to do when implementation reality contradicts current canon, an approved plan, or a sealed
decision.
This is the process rendering of the repo's engineering default — fail loudly rather than
guess; silent fallbacks only as explicitly recorded tolerances in current canon. An executing
agent never silently codes around a contradiction, and never silently "fixes" a sealed
design back toward convention.

Classify the deviation before acting. When in doubt between two levels, take the higher.

### Level 0 — Implementation detail

Current canon and the approved plan are silent, or the question sits below their resolution (a
private helper's name, test internals, a local refactor). **Decide and move on.** Note it in the
PR description only if a reviewer might wonder.

A departure from upstream's first-party behaviour at the pin is never level 0, even where canon is silent:
whether to diverge is the maintainer's decision. Bring it as level 2 with the evidence, the options, and a
recommendation, and wait.

### Level 1 — Recorded fallback

The chosen mechanism fails, but current architecture or an ADR records a fallback or reversal trigger for
exactly this case. **Execute the recorded fallback.** Pre-authorized — no stop needed, but the slice PR must
state that the trigger fired, and the documents the fallback touches are corrected in the same change. Add the
evidence to the companion repository when it is worth keeping.

### Level 2 — Canonical correction

Reality contradicts a current non-decision claim — operational state, `GLOSSARY.md`, an active plan's binding
constraint, or a verified research fact — and no fallback is recorded: upstream behaves differently, an API
does not exist, a count is wrong, a detail cannot be built as written. **Stop the affected task** (neighboring
tasks may continue if untouched). Capture the evidence — commands, output, source references. Propose the
correction to the maintainer; on approval, the document is corrected in place and the task resumes. Evidence
worth keeping goes to the companion repository; a correction that does not land in this change gets a record
under [Findings](#findings).

Vision and reference documents in the private companion repository (design explorations and
specs that no approved plan binds) are not protocol subjects: contradicting one is a level-0 note
in the PR, and the document is corrected opportunistically. A binding constraint of the plan the
maintainer approved for the current work (a named mechanism, order, or scope) is not reference
material: contradicting it is level 2, and the mechanism is never swapped without the maintainer.

### Level 3 — Locked-decision challenge

New evidence contradicts the [purpose](../../AGENTS.md#purpose), a normative architecture or engineering
decision, or an ADR. A design, plan or brief that silently leaves out a function or an upstream behaviour that
the purpose covers is this level too. One that names what it leaves for later is not. **Stop the slice.**
Bring the evidence to the maintainer; the decision is re-litigated in a research/grill pass — from mechanisms
and sources, per the working agreements. The outcome is either a superseding/amended ADR or a recorded
confirmation. Locked decisions are reopened by evidence, never by convenience.

### Rules that apply at every level

- **Escalation path:** a subagent reports the contradiction to its orchestrating session; the session
  classifies the level and, at level 2+, stops and involves the maintainer. Subagents never self-resolve level
  2+.
- **A deviation without a trace is a defect**, even when the deviation itself was right.
- **The docs pass is part of the deviation, not follow-up work:** whichever document carried the contradicted
  claim is corrected in the same change ([documentation](documentation.md)).

## Isolated checkouts

Use the main checkout by default; use an isolated worktree for genuinely parallel work.
Worktrees and isolated checkouts run managed builds, tests and target discovery only.
Do not initialize submodules or run vcpkg and native flows merely to verify a managed refactor.
Run harvest and the `setup` and `ci-sim` commands on validation hosts in their provisioned main checkout
at the commit under validation.
The [development guide](developing.md) owns the local procedures.

## Dependency refresh

Refresh CPM packages, the SDK, dotnet tools, vcpkg pins and GitHub Action versions when the work touches them.
Keep `rollForward: latestFeature` in [global.json](../../global.json).
A refresh takes the latest stable versions; a prerelease arrives only with the
work that needs it. It lands as one pull request with one commit per class, in this order, so a
class can be reverted alone, and the pull request passes the full completion gate:

1. **Servicing and shipped dependencies** — the SDK feature band, the runtime's servicing packages, and
   Polyfill. The pull request names every raised dependency floor of a shipped package and the security fixes
   it carries; Polyfill's new members are audited against `BannedSymbols.txt`, and the `#if` blocks that name
   a framework gap are read again: one may close now.
2. **Generator and tooling** — `generate-bindings --check` passes, and the generated output stays
   byte-identical or its complete diff is reviewed
   ([generator maintenance](binding-generator-maintenance.md)).
3. **Analyzers** — every new diagnostic is decided per rule under the analyzer policy in [quality gates](quality-gates.md#analyzer-policy),
   never by a blanket suppression.
4. **Test stack** — last, so a test-host regression is the last commit; a snapshot format change is reviewed
   as a complete diff. Verify's open-source maintenance-fee exemption in `Directory.Build.props` runs at most
   12 months, and every refresh moves its end month.

This policy never upgrades OS or container base images. The Linux builder floor remains reserved.
Read pins from [central package management](../../Directory.Packages.props), the SDK file and the
[vcpkg manifest](../../vcpkg.json); do not maintain a second version table.

## Documentation sessions

Research and decision sessions end with a documentation pass. Current canon or ADR updates when a decision
changes land here as one coherent commit; the issue and the board follow in the same session. The chronological research
log (question -> finding -> decision) and topic evidence go to the private companion repository, and canon
cites them by date and title ([documentation](documentation.md#references)).
