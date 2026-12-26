# Coding Style — hand-written code

Date: 2026-12-26

Mandatory authoring style for every hand-written line in this repository — product code, `build/`, and tests.
Generated output is governed by the generator ([binding generation](../architecture/binding-generation.md));
mechanical formatting is governed by [.editorconfig](../../.editorconfig). This document governs what neither can see: how code is
decomposed, composed, and shaped.

Sections 1 to 6 are the text of [opencode-sdk-dotnet](https://github.com/opencode-dotnet/opencode-sdk-dotnet),
changed only where a name, a missing counterpart or a decision of this repository asks for it. Section 7 holds
the rules that exist only here; where it names an exception, the exception applies.

## 1. The central rule

**Private methods are for local mechanics and narrative flow. Code that carries
behavior, policy, an algorithm, or a concept that deserves a name is extracted into a
named collaborator class.**

Private methods are right for:

- **Narrative helpers** — keeping a public method readable as a short story.
- **Local invariants** — internal state handling no other class needs.
- **Small technical details** — repeated mechanics with no domain meaning.

Red flags that demand extraction:

1. Private methods calling each other in chains — a workflow engine hiding in a class.
2. A private method containing a business rule, a policy, or a branching algorithm.
3. Five or more parameters — the parameter list is a class asking to exist.
4. Mutating three or more fields — temporal coupling.
5. The urge to unit-test a private method independently — extract it and test the class.
6. Generic, meaningless names on privates: `Process`, `Handle`, `Do`, `Execute`, `Run`.

Extraction targets by what the code *is*: a rule → `*Policy` / `*Validator`; an
algorithm → `*Classifier` / `*Calculator` / `*Normalizer`; a traversal → `*Walker` /
`*Projector`; an assembly job → `*Builder` / `*Composer`. Name the concept, not the
mechanism. A class is a unit of *meaning* with a testable contract — not a namespace
for a pile of static steps.

## 2. Interfaces, sealing, and dependency injection

- **Interfaces exist at seams**: filesystem, process, network, console, clock, environment, any external
  system, and cross-module boundaries — the places a test substitutes (NSubstitute) or a composition swaps. A
  seam's interface lives in the owning slice, next to what it abstracts.
- **Everything else is a `sealed class`.** Pure logic a test can construct directly gets no interface ceremony
  — no `IThing` for a single implementation nobody substitutes. The analyzer wall already enforces
  sealed-by-default (MA0053).
- **One exception: stateless policy is a `static class`.** A policy that is a pure function over the data it
  is given — no I/O, no collaborator, no mutable state — is a static class with static methods, because CA1822
  and S2325 make a member that touches no instance state static, and an instance the type would never use
  earns nothing. The generator's post-processing policies are the common case. The moment a policy needs a
  collaborator, I/O or state, it becomes a sealed class that receives its collaborators through its
  constructor: from the `ServiceCollection` in an executable, and by hand-written composition in the bindings,
  which take no DI dependency.
- **Two homes are static because the language puts them there:** native interop declaration holders (the
  `LibraryImport`/`DllImport` entry points of one family) and extension-method containers. They hold
  declarations and thin forwarding only; any policy or I/O around a native call lives in a sealed class behind
  a seam. A static class that performs I/O or takes a collaborator outside these two homes is a defect to fix,
  not a pattern to follow.
- **DI-first composition.** Every executable has exactly one composition root: a `ServiceCollection` that
  registers each collaborator behind its seam, handed to Cake Frosting through `CakeHost.ConfigureServices`.
  Tasks and services receive dependencies through constructors — no service locators, no static mutable state,
  and no behavior on static classes beyond the stateless policies above. The executable's static
  composition-root factory is wiring only: it may construct/register concrete adapters but performs no I/O
  itself. A sample app shows the shape a consumer writes, with the library calls in view: a console sample is
  exempt from this composition rule, and an app keeps its host's DI but need not extract policies for
  readability's sake. The shape:

  ```csharp
  internal static void ConfigureBuildServices(IServiceCollection services, ParsedArguments parsedArgs, DirectoryPath repoRootPath)
  {
      services.AddSingleton(AnsiConsole.Console);
      services
          .AddHostBuildingBlocks(parsedArgs, repoRootPath)
          .AddData()
          .AddValidators()
          .AddHarvest()
          .AddPackage();
  }

  static int RunCake(string[] args, Action<IServiceCollection> configureServices)
  {
      return new CakeHost()
          .UseContext<BuildContext>()
          .ConfigureServices(configureServices)
          .Run(args);
  }
  ```

- **CLI composition is full-battery, not skeletal.** The single root owns configuration and mutable invocation
  options where needed, every external seam (Cake's `IFileSystem`, `IAnsiConsole`, process/network
  collaborators), the log and application services. Host logging uses Cake's `ICakeLog` end to end, configured
  by the global verbosity setting. Tests start from the same production registration path and replace seams
  after composition; they never reproduce the registration list in a parallel test-only root.
- **Cross-cutting CLI options are bound once** in `CakeHostCommandLine` (logging verbosity, global options),
  never copy-pasted per task. Cake owns refusal output and exit mapping; a task reports an expected failure as
  a `CakeException` and never swallows it. The command line owns the Ctrl+C and SIGTERM subscription; a task
  takes the token from `BuildContext`.
- **Statics never perform outside-world operations.** The composition root may instantiate and register
  adapters; actual filesystem, console, time, environment, process, and network work occurs only through
  injected seams. The banned-symbol lists enforce files, processes, environment variables, JSON and the clock
  mechanically.

## 3. Signature hygiene

- **No tuple returns** across class boundaries — a result worth returning is worth a named record. Tuples are
  tolerated only inside a method body.
- **No concrete collection parameters** (`List<T>`, `Dictionary<K,V>`) on non-private members — accept
  `IReadOnlyList<T>` / `IReadOnlyDictionary<K,V>` / `IEnumerable<T>` or a domain type. Collaborators that own
  mutable private state return a snapshot or a read-only view appropriate to that ownership boundary.
- **A parameter cluster traveling together is a record asking to exist** — the same three values on four
  signatures means the domain grew a concept the code has not named yet.
- **Guard public inputs** with BCL throw-helpers; assert internal invariants with `Debug.Assert` - the
  repository's defensive-programming default ([quality gates](quality-gates.md)).
- Immutability by default: records with `required`/`init`; name actual collection ownership rather than
  treating `IReadOnly*` as a deep-immutability guarantee. Hand-written domain types choose stronger ownership
  only when a concrete consumer or concurrency boundary requires it.
- **Regular expressions:** a regex whose pattern matches in linear time and whose input is repository-pinned
  or test-local passes `Timeout.Infinite` (`matchTimeoutMilliseconds:`), or `Regex.InfiniteMatchTimeout` where
  the API takes a `TimeSpan`. A regex over untrusted input, or one whose pattern can backtrack superlinearly,
  keeps a finite timeout with its reason beside it. The match timeout is wall-clock: on a linear pattern over
  pinned input it guards nothing and fails on a stalled runner.

## 4. Layout

- **Vertical feature slices as folders**: a feature's types live together under its folder
  (`Targets/Harvest/`, `Targets/Package/`, …), never in horizontal type-kind buckets spanning the project.
- **Within a slice, conventional groups**: `Models/` (or the slice's domain-record folder) for data shapes,
  `Services/` for its collaborators and their seams, `Reporting/` for what it prints. Similar things sit
  together; a reader predicts where a type lives before opening the tree.
- **A test project mirrors the layout of the project under test**: the folder path of a SUT predicts the
  folder path of its tests ([testing style](testing-style.md#test-layout) owns the rule).
- File = type (MA0048) and folder = namespace (IDE0130) are mechanical everywhere; `.editorconfig` names each
  exception. This document adds the *placement* discipline analyzers cannot see.
- **Split before it hurts:** a class approaching a few hundred lines, or a folder flattening into dozens of
  siblings, is a slice asking to be verticalized. Growth is handled by extraction and sub-foldering at the
  moment of pressure, not by a rewrite after the pain.

## 5. Simplicity, calibrated

Take from minimalist ecosystems the product discipline — small surface, few concepts,
no speculative abstraction. Do not take their function-soup idiom into C#: this
repository writes classicist .NET — classes and interfaces, DI, detailed tests against
seams. Both failure modes are named so neither wins:

- **Private-method soup**: one giant class, dozens of private/static steps, `List`
  parameters and tuple returns threading state through a hidden workflow — untestable
  except end-to-end. A known LLM-generation failure mode; review rejects it on sight.
- **Enterprise cosplay**: interfaces, factories, and layers wrapped around code with
  one caller and one shape. Extraction needs a *reason* from §1's red flags; a seam
  needs a *substitution* someone actually performs.

## 6. Enforcement

The analyzer wall already carries part of this document: MA0051 (method length), CA1501, CA1502 and CA1505
(inheritance depth, cyclomatic complexity, maintainability), MA0048/IDE0130 (file/folder discipline), MA0053
(sealed), CA1062 (guards), the banned-symbol lists (I/O seam). No rule measures class length; review enforces
what this document states and the wall does not measure — and in agent-driven development, the executing
agent's plan carries these rules as constraints, so violations are defects, not style preferences.

## 7. Only in this repository

- **Older code of the build host is not rewritten for these rules alone.** New and changed code follows them.
- **The build host has more reasons for an interface** than a substitution
  ([decision](../adr/0002-target-centric-build-host.md#25-interfaces-and-dependency-injection)): several production
  implementations, an independent axis of change, or a contract that tasks and tests depend on. Shared validators
  and data adapters are behind interfaces on purpose. The file system is Cake's own abstraction; no second one comes.
- **Decisions of this repository inside sections 1 to 6:** an interface stands beside its implementation; a slice has
  `Services/` and `Reporting/`; a task translates an expected failure into `CakeException`; the log is Cake's, without
  a log file of its own ([decision](../adr/0002-target-centric-build-host.md#26-cake-nativeness)).
- **Static homes.** Cake aliases are extension methods. The public class of a family also holds its friendly
  overloads, which convert text and spans and forward to the import. `EntryPoint` finds the repository root before
  any Cake service exists, and `.editorconfig` records that exception. `tools.cs` is one file without a container, so
  its static methods do the work themselves.
- **More names for an extraction:** a syntax change → `*Rewriter`; a tool or feed boundary → `*Invoker` /
  `*Client`; file-backed state → `*Repository`; a lookup with branches → `*Resolver`. `Manage`, `Prepare`, `Build` and
  `Validate` without a noun are generic names too.
- **A task reads like the story of the build.** It owns the order, input validation and the translation into
  `CakeException`. A step that branches or grows past about fifteen lines asks to become a collaborator, and so does the
  work of a task with five private methods that carry logic. A generic `Pipeline` wrapper is not a collaborator.
  [Build-host architecture](../architecture/build-host.md) owns the folders and the Cake-first rule.
- **A public overload of a binding** refuses a value that the native type cannot hold, and does not repeat a check
  that SDL makes itself.
- **A nested or awaited argument gets its own variable** when the reader would have to evaluate it to follow the
  call. A type name comes through a `using` directive unless two names collide.
