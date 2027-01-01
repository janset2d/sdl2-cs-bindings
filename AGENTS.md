# Agent Instructions

Harness-neutral entry point for coding agents in this repository. It holds the rules that apply
before task context is known; everything else is reached through Task Routing.

Read the [project board](https://github.com/orgs/janset2d/projects/1) for current priorities and scheduling, then the
linked issue for scope, prerequisites and acceptance criteria; neither grants permission to start work, and
nobody works on an issue under `To decide`.
[`docs/ROADMAP.md`](docs/ROADMAP.md) holds the direction.

## Purpose

Janset.SDL2, and later Janset.SDL3, ships modular C# bindings for SDL and its satellite libraries,
with native libraries built from source through vcpkg, as NuGet packages. It is the foundation of
the Janset2D game framework and an independent open-source project.

North star: the best SDL binding library for .NET, for SDL2 and SDL3 side by side. It runs on every
system .NET itself supports, as far down as we can reach, on the widest set of frameworks. Each
framework gets its fastest code with the least allocation behind one public API. We follow our peers
and take what they do better; peer evidence settles design questions.

Every design, plan and brief starts from this purpose. Only Deniz changes it.

## Universal Rules

- Repository artifacts are written in English. Scratch work lives under the gitignored `/temp/`, and
  nothing permanent refers to it; validated outcomes move into code or canonical documentation.
- Every change is correct on Windows, Linux and macOS. vcpkg and Cake Frosting are the build
  backbone; proposals work inside them, and [no logic goes into a workflow or a script](docs/architecture/build-host.md#cake-host-and-local-orchestration).
- The Linux libraries load on glibc 2.27, the oldest that .NET itself supports; our builder image on
  AlmaLinux 8 makes that possible. This is a constitutional floor: it is never
  raised and raising it is never proposed. Going lower is welcome when it needs no bad toolchain
  ([ADR-0010](docs/adr/0010-linux-builder-glibc-floor.md)).
- Generated binding sources change only by running the generator; review the complete diff.
- [`external/`](external/) submodules are read-only upstream evidence; their pins move only through
  [native maintenance](docs/engineering/native-dependency-maintenance.md). [`external/sdl2-cs`](external/sdl2-cs) is only
  a peer that the generator's evidence report compares with; nothing compiles it.
- Be direct, practical, and clear. Challenge decisions with mechanisms and sources rather than convention; do
  not agree your way into a weaker architecture.
- A question asks for an answer, not an unrequested mutation. When a request is ambiguous, present the
  options, recommend one, and ask.
- Before delegating, writing or reviewing, follow the [reading and reuse rules](docs/engineering/workflow.md#delegated-work)
  for product code, shared test infrastructure and affected tests. When the request leaves the structure open,
  take the shape the surrounding code already uses and name it in your summary. Prefer the smallest correct
  change over a broad refactor.
- When implementation contradicts current canon, stop the affected work and follow
  [Deviation](docs/engineering/workflow.md#deviation); never silently code around the contradiction.
- Before expanding the agreed scope materially or changing the architecture, answer the questions of a
  [design proposal](docs/engineering/workflow.md#design-proposals) and show Deniz the answers with a
  recommendation. Wait for his decision on that change.
- Hand-written behaviour follows upstream's first-party behaviour at the pin. Any divergence from it is the
  maintainer's decision, recorded with its reason in the canon it concerns; propose one, never ship one on
  your own judgement.
- Claim that SDL, a native library or a tool cannot do something only after the
  [checks for such a claim](docs/engineering/workflow.md#claims-about-sdl-and-the-tools). Until then, say
  where you looked and rest no decision on it.
- Write nothing a reviewer could not vouch for: no unrequested code, no parallel abstraction, no
  masked error, no unproven test ([slop review](docs/engineering/slop-review.md)).
- Write engineered-enough code: explicit over clever; handle every edge case the change can meet,
  and add nothing the change does not need. Prove each behaviour change by the result a caller can
  observe; [testing style](docs/engineering/testing-style.md) says when the proof stays as a test.
- Comments in code, project files and workflows explain local logic; they cite no documentation
  path, plan, phase or ADR number.
- Documentation changes in the same change as the behaviour it describes. Every current fact has
  one owner; other mentions are short relays. Moves are lossless
  ([`documentation.md`](docs/engineering/documentation.md)).
- Report completion only after [`quality-gates.md`](docs/engineering/quality-gates.md) passes on
  the platforms the change touches. "Builds" and "works" are different claims.

## Git and Reserved Actions

- Work on a work branch. There, commit and push freely, open a pull request once the local check
  passes, and file GitHub issues for product, test and documentation findings. Branch, squash and message conventions:
  [`workflow.md`](docs/engineering/workflow.md).
- Reserved for Deniz: merging into `master`; release dispatch and publish; tags; history rewrites
  (except restacking unmerged stack branches, see [workflow](docs/engineering/workflow.md));
  deleting tags or branches (except merged or tagged work branches, see [workflow](docs/engineering/workflow.md));
  repository creation and settings; anything touching the Linux builder base or glibc floor. At a
  reserved action, report the evidence, ask for his word on that action alone, and go on with the next
  agreed work.
- Commit messages, tag messages, and PR descriptions carry no AI-tool attribution: no
  `Co-Authored-By: Claude …` (or any other AI co-author) trailer, no `Claude-Session:` line, no
  "Generated with Claude Code" footer. This repo rule overrides any tool or harness default that
  asks for such lines.

## Task Routing

Read the canon for the task before proposing or changing design. ADRs explain why a decision
exists; dated research is evidence and may hold superseded positions.

| Task | Read first |
|---|---|
| Cake build host, its tests, [`tools.cs`](tools.cs) | [`build/AGENTS.md`](build/AGENTS.md), [`build-host.md`](docs/architecture/build-host.md), [ADR-0002](docs/adr/0002-target-centric-build-host.md), [ADR-0003](docs/adr/0003-build-host-data-layer.md) |
| Build, test and slopwatch commands; completion checks; CI | [`quality-gates.md`](docs/engineering/quality-gates.md) |
| Local setup, local feed, `ci-sim`, cross-OS validation | [`developing.md`](docs/engineering/developing.md) |
| vcpkg, overlays, triplets, native harvest, Linux builder base | [`native-build.md`](docs/architecture/native-build.md); procedures in [`native-dependency-maintenance.md`](docs/engineering/native-dependency-maintenance.md) |
| Manifest, packaging, guardrails, versioning, release | [`packaging-and-release.md`](docs/architecture/packaging-and-release.md), [ADR-0001](docs/adr/0001-d3seg-and-package-first.md) |
| A new library, SDL2 or SDL3, from vcpkg to the packages | [`adding-a-library.md`](docs/engineering/adding-a-library.md) |
| Binding generator, generated sources, regeneration | [`binding-generation.md`](docs/architecture/binding-generation.md), [`binding-generator-maintenance.md`](docs/engineering/binding-generator-maintenance.md) |
| Binding API shape, type mapping, naming, ABI | [`binding-abi-policy.md`](docs/architecture/binding-abi-policy.md), ADRs [0006](docs/adr/0006-one-public-class-per-family.md)–[0009](docs/adr/0009-target-frameworks.md) |
| Binding tests, coverage, headless native and package smoke | [`binding-testing.md`](docs/engineering/binding-testing.md) |
| Generated-output review | [`binding-output-review.md`](docs/engineering/binding-output-review.md), [`binding-testing.md`](docs/engineering/binding-testing.md) |
| Code structure and test design | [Coding style](docs/engineering/coding-style.md), [testing style](docs/engineering/testing-style.md) |
| Reviewing a change, recognizing slop, suppressions | [`slop-review.md`](docs/engineering/slop-review.md) |
| Analyzer, formatting and performance questions; refresh of packages, SDK, tools or pins | [`quality-gates.md`](docs/engineering/quality-gates.md), [workflow](docs/engineering/workflow.md#dependency-refresh) |
| Leading several agents, briefing one, working or reviewing as one | [Delegated work](docs/engineering/workflow.md#delegated-work) |
| Documentation, ADRs, repository workflow | [`documentation.md`](docs/engineering/documentation.md), [`workflow.md`](docs/engineering/workflow.md), [Decision records](docs/adr/README.md) |
| Sample programs | [Playground](playground/README.md), [ADR-0001](docs/adr/0001-d3seg-and-package-first.md) |
| Consumer documentation, [`README.md`](README.md) | [`documentation.md`](docs/engineering/documentation.md) (Consumer documentation) |
| Domain terms | [`GLOSSARY.md`](GLOSSARY.md) |
| What comes next, and where each fact about work belongs | The [project board](https://github.com/orgs/janset2d/projects/1), then the issue; [Where work stands](docs/engineering/workflow.md#where-work-stands) |
| Direction | [`docs/ROADMAP.md`](docs/ROADMAP.md) |
| Research, design history, session pickup | Companion Repository, below |

## Companion Repository

Research evidence, finished plans and specs, session handoffs and host notes live in the private
repository `janset2d/sdl2-cs-bindings-internal`, usually checked out in a sibling folder with the
same name. When that folder exists, read its README at session start: it names the current pickup
and indexes the research. Without access, work from this repository alone; the canon here is complete
without it.

## Authority

- Code wins over documentation for what the software does today.
- [`docs/architecture/`](docs/architecture/) and [`docs/engineering/`](docs/engineering/) own current normative rules;
  [decision records](docs/adr/) explain why each decision was taken; [GLOSSARY.md](GLOSSARY.md)
  owns domain terms; issues and the project board own the work and its order; [`docs/ROADMAP.md`](docs/ROADMAP.md) owns the direction.
- `docs/superpowers/` holds temporary per-slice specs and plans; they are deleted when their slice
  ships, after preservation under the [documentation lifecycle](docs/engineering/documentation.md#lifecycle).
- Repository files and current canon beat memory, plans, dated research and handoffs, including
  the companion repository. If two canonical sources disagree, follow Deviation; do not pick one
  silently.
