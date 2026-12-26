# Repository Workflow

Date: 2026-12-26

## Branches and changesets

Work on a work branch with WIP checkpoints and one squash commit per changeset to `master`.
A pure `git mv` is its own changeset; only forced links and matching gate-baseline paths change with it.
A changeset that moves files and then splits or edits them in later commits is rebase-merged, so
the pure move commit stays in the history of `master` and `git log --follow` keeps working.
Merge current `origin/master` into a branch that
falls behind. Rewriting a pushed branch's history is a reserved action, except the restack below.
A pull request does one thing. Stack related pull requests when they build on each other. Each has its
own squash changeset.
Restacking unmerged stack branches with `gh stack` and `git push --force-with-lease` is authorized;
this exception does not permit rewriting `master`.

## Commits and pull requests

Use Conventional Commits. When a change relates to an issue, reference it with `refs #N` or `closes #N`.
Use `wip:` for checkpoints. `perf` is not `refactor`: it carries the measurement before and after the change.
A PR says what changed and why, and names its proposed squash title and message, the linked issue, and
the verification commands with results. A new suppression, a new exception of a gate and a declined review
finding each get a line there.
Never put `[skip ci]` in a commit or a PR.
Commit messages, tag messages and PR descriptions carry no AI-tool co-author trailer, session link
or generated-with footer, regardless of harness defaults.

## Agent autonomy

On work branches agents commit and push freely, open PRs once the local check passes, and file GitHub issues
for product, test and documentation findings. Reserved for Deniz: merging into `master`, release dispatch and publish, tags,
history rewrites, deleting branches or tags, repository creation and settings, anything touching
the Linux builder base or glibc floor. At a reserved action, stop that action and report the evidence.

A brief for delegated work under [build](../../build/) names [build/AGENTS.md](../../build/AGENTS.md)
as required reading. Workers started at the repository root may not load those scoped rules.

## Findings

A finding that the change at hand does not fix gets its record before the work moves on. Notes, chat and
review reports are evidence, not records.

Product, test and documentation findings become GitHub issues. Capture current reality, why it
matters, canonical references and concrete exit criteria. Use existing `type:*` and `area:*` labels,
an optional `platform:*` label, and an existing milestone. Search for duplicates first.
Deferred work has an explicit backlog issue or operational-state entry. Close a declined issue as not
planned, with the reason. A finding that a pull request declines gets one line with its reason in that
pull request, when a later reader would find the same thing again.
Process findings belong in the companion repository.

## Claims that something is missing

This covers every new claim that SDL, a satellite library, ClangSharp or vcpkg cannot do something, in any
text: a design, an issue, a pull request, a review, a message. What one part does not offer, another part
often does. Look in all of these places at the pinned version:

1. the public headers, and the whole family of functions around the subject;
2. the source, with its hints, environment variables, compile-time options and vcpkg features;
3. the project's own tests, examples and tools: how they meet the same need;
4. the documentation, the change log and the issue tracker, closed issues included;
5. a peer binding: SDL3-CS, Silk.NET, TerraFX or the bindings of another language;
6. a run against the real library or tool. If the other places gave nothing to try, say so.

Write the result of each place where the claim is first made; later text links to it. Until every place is
checked, write only where you looked, and rest no decision on it.

## Deviation

Classify before acting; when two levels fit, take the higher. A departure from what SDL does at the pin is
never level 0, also where the canon is silent: bring it as level 2. A design, plan or brief that silently
leaves out something that the [purpose](../../AGENTS.md#purpose) covers is level 3; one that names what it
leaves for later is not a deviation.

| Level | Situation | Action |
|---|---|---|
| 0 — Implementation detail | Canon and the approved plan are silent, or the choice is below their resolution | Decide and continue; record it if a reviewer might wonder |
| 1 — Recorded fallback | The mechanism fails and current canon records a fallback for exactly this case | Execute that fallback; state its trigger and update affected docs in the same change |
| 2 — Canonical correction | Reality contradicts a current non-decision claim or an approved plan constraint, with no fallback | Stop affected work; report commands, output, source references, options and a recommendation; wait for approval |
| 3 — Locked-decision challenge | New evidence contradicts a normative decision or ADR | Stop the slice; only Deniz reopens the decision, through evidence and explicit confirmation or amendment |

Agents never self-resolve levels 2 or 3. A worker reports to its coordinator; the coordinator brings
the conflict to Deniz. Temporary, unapproved design exploration is reference material, not policy.
A deviation without a record is a defect. Correct the contradicted document with the approved change,
not as follow-up work. Neighboring work may continue only when the contradiction does not affect it.

## Isolated checkouts

Use the main checkout by default; use an isolated worktree for genuinely parallel work.
Worktrees and isolated checkouts run managed builds, tests and target discovery only.
Do not initialize submodules or run vcpkg and native flows merely to verify a managed refactor.
Run harvest and the `setup` and `ci-sim` commands on validation hosts in their provisioned main checkout
at the commit under validation.
The [development guide](developing.md) owns the local procedures.

## Dependency refresh

Refresh CPM packages, the SDK, dotnet tools, vcpkg pins and GitHub Action versions to the latest stable
version when the work touches them; a prerelease arrives only with the work that needs it.
Keep `rollForward: latestFeature` in [global.json](../../global.json).
A refresh of several kinds is one pull request with one commit for each kind, so that one can be reverted
alone, in this order:

1. the SDK, runtime packages, Polyfill and other dependencies of shipped code. Read the `#if` blocks that
   name a framework gap again: one may close now;
2. the generator and its tools, with the [declaration review](binding-generator-maintenance.md);
3. analyzers. Decide each new diagnostic by its rule under the [analyzer policy](quality-gates.md#analyzers);
4. the test stack last, so that a fault of the test host is the last commit. Review a changed snapshot format
   as a complete difference.

This policy never upgrades OS or container base images. The Linux builder floor remains reserved.
Read pins from [central package management](../../Directory.Packages.props), the SDK file and the
[vcpkg manifest](../../vcpkg.json); do not maintain a second version table.
