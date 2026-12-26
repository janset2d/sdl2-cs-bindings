# Slop review

Date: 2026-12-26

What slop means here, how to recognize it, and the rubric that every change and every review applies.
[Coding style](coding-style.md) and [testing style](testing-style.md) say how to write code and tests; this
page says how to recognize text that should not have been written.

## Definition

**Slop** is code, a test, configuration or prose whose cost to verify and maintain exceeds the value it adds.
It compiles, passes the gate and looks plausible, yet it has at least one of these properties:

- **removable:** deleting or simplifying it loses no behaviour and no information;
- **unrequested:** no stated purpose of the change needs it;
- **out of place:** it ignores an existing API, seam, convention or rule;
- **unproven:** no check would fail if it were wrong, or its author cannot explain it.

Every line that reaches `master` needs someone who can vouch for it. Slop differs from technical debt: debt is
a deliberate, priced trade-off. Slop is usually nobody's decision, and it grows with volume and with parallel
work that cannot see its own prior art.

## Not slop here

- Low-level evidence: the comparison with the C compiler, calls into the real SDL, a real .NET Framework
  process. Two of these checks may fail on one fault and still catch different ones.
- The shape of generated output. It is judged as shipped product and fixed in the generator.
- `ConfigureAwait(false)` in shipped libraries, and an `#if` that an analyzer or a framework forces.
- An internal interface with one implementation that tests substitute.
- A suppression that follows the policy below.

## Catalog

A finding cites the ID. **H** hides wrong behaviour or makes a gate lie, **M** costs maintainability, **L** is noise.

| ID | In code | Sev |
|---|---|---|
| SLOP-01 | A parallel abstraction for a concern that Cake, the BCL, Polyfill, MSBuild, the .NET SDK or an existing seam already covers | M |
| SLOP-02 | A near-duplicate helper or idiom in another slice | M |
| SLOP-03 | An interface, factory or options type with no named reason | M |
| SLOP-04 | A wrapper with one caller that adds no policy | L–M |
| SLOP-05 | Guards on internal invariants, missing guards at real boundaries | L / H |
| SLOP-06 | A failure that is caught and continued, or turned into a default | H |
| SLOP-07 | A silent fallback that turns a failure into a valid-looking result | H |
| SLOP-08 | A null-forgiving `!` with no stated guarantee | M |
| SLOP-09 | A comment that restates, narrates history or no longer holds | L / M |
| SLOP-10 | Dead code and leftovers of an abandoned approach | M |
| SLOP-11 | An unrequested option, feature or rewrite | M |
| SLOP-12 | `CancellationToken.None` or `default` passed to get past a rule | M |
| SLOP-13 | Background work with no owner and no fault path | M–H |
| SLOP-14 | A policy value repeated instead of one named constant | L–M |
| SLOP-15 | Private-method soup | M |
| SLOP-16 | Thresholds raised, or one rule silenced through several channels | H |
| SLOP-17 | A number, flag, rule ID or knob that nobody checked | M–H |
| SLOP-18 | Generic names and boolean parameters that hide intent | L |
| SLOP-19 | A native handle, buffer, process or disposable with no named owner | H |
| SLOP-20 | An exemption that no longer exempts anything, or whose reason is false | M |
| SLOP-21 | An `#if` for a framework or system that repeats what a helper already decides | M |

| ID | In tests | Sev |
|---|---|---|
| SLOP-T01 | An expected value copied from our own output | H |
| SLOP-T02 | A test weakened to go green, or product code special-cased for a test | H |
| SLOP-T03 | An assertion collapsed to a boolean, or blind to order | M–H |
| SLOP-T04 | A copied arrangement in place of a builder | M |
| SLOP-T05 | A test that another enforced check makes redundant | M |
| SLOP-T06 | Asserting the implementation in place of the contract | L–M |
| SLOP-T07 | A verdict decided by the clock | M–H |
| SLOP-T08 | A case that no caller can produce | L |
| SLOP-T09 | An API text accepted without reading it | H |
| SLOP-T10 | A test of a test helper that could not silently give a wrong result | M |
| SLOP-T11 | A test of an imitation in place of the product | H |

| ID | In prose, configuration and the generator | Sev |
|---|---|---|
| SLOP-P01 | A copied rule that drifts from its owner | M |
| SLOP-P02 | Configuration appended in place of merged | L |
| SLOP-P03 | Filler in commits, pull requests and ADRs | L |
| SLOP-P04 | Evidence that no program reads and no reader needs | M |
| SLOP-G1 | Manifest rows that repeat one rule, or a value that the generator can derive | M |
| SLOP-G2 | One marker or emitted text written in several generator files in place of one owner | L–M |

## Rubric

Apply it for each file or slice after the gate is green. Do not flag what the gate already catches.

**Code**

- **R1. It earns its place.** Deleting or simplifying it would lose behaviour or information.
- **R2. One abstraction for one concern.** Look in Cake, the BCL, Polyfill and the existing seams first.
- **R3. Every interface names its reason:** a seam that tests substitute, an extension point, or in the build host
  one of the [reasons of its decision](../adr/0002-target-centric-build-host.md#25-interfaces-and-dependency-injection).
- **R4. Guard at boundaries, trust nullable annotations inside.**
- **R5. No masked errors.** A catch rethrows, filters or converts into an outcome that the caller sees.
- **R6. No silent fallback.** A degraded path is visible to the caller or in the result.
- **R7. Every `!` states its guarantee** in one sentence, or it goes.
- **R8. Cancellation flows.** `CancellationToken.None` appears only with its reason.
- **R9. Comments say why, in the present tense.**
- **R10. One source for each policy value.**
- **R11. Every hunk traces to the stated purpose of the change.**
- **R12. Every native handle, buffer, callback, process and disposable has a named owner.**
- **R13. An `#if` names the gap** that Polyfill does not cover, or the rule that forces it.

**Tests**

- **T1. The expected value comes from outside:** the C header or compiler, SDL's source or tests, or an
  observed native result. It is never pasted from our own output.
- **T2. The test fails when the change is reverted.** A fix shows red, then green. A test that pins behaviour for a
  rewrite is proven by a [planted fault](testing-style.md#proof-by-a-planted-fault).
- **T3. The assertion prints a useful failure.**
- **T4. Existing assertions are not weakened** without a recorded decision and evidence that the old
  expectation was wrong.
- **T5. It earns its place:** deleting it would let a named defect through ([testing style](testing-style.md#a-test-protects-the-product)).
- **T6. A test of code that shapes text covers its edges:** empty text, a separator at both ends, an escape
  character beside a quote, a character of more than one byte.

**Prose**

- **P1. One home for each fact,** with short relays elsewhere.
- **P2. A `<summary>` says what the member is for,** in more than its name. Mechanism goes into `<remarks>`.

## Suppressions

The order is: fix the code; then one narrow [.editorconfig](../../.editorconfig) entry whose comment names the
rule that wins and says that the other stays on elsewhere; then a suppression.

- It names the rule and a reason that is true for the code beside it. "Waiting for a decision" is a dated
  exception with its issue, not a winning rule.
- It has Deniz's approval. A new one is called out in the pull request.
- One channel for each rule and file. The ledger test fails on any change that the ledger does not show.
- One that no longer suppresses anything is removed.
- A swallowed failure is one that the caller cannot act on, such as a cleanup after the result is known. Its
  suppression says where the failure is observed.

## In a review

- A design or a plan is compared with the [purpose](../../AGENTS.md#purpose) first: what it serves, and what it
  leaves out without saying so.
- The review names the total since `master`: product, tests, tools and documents apart.
- It answers "what can be deleted?". A finding that asks for one more guard, test or tool names the failure
  that it prevents, says whether that failure happened here, and shows the plain alternative beside the price:
  a sentence, or a setting that the .NET SDK, Cake or the compiler already has.
- The reviewer judges before reading the pull request text, and comes from another model family than the author
  when a model wrote the change.
- Every finding that the change does not fix gets a record under [Findings](workflow.md#findings).

## Gardening

After a wave of work, one pass over the commits, reverts and review findings:

1. A mistake that happened twice is a class. Fix the class.
2. Take the highest level that works: remove the second way of doing it, then a type or an analyzer, then a
   gate whose message names the fix, then a test of behaviour. Prose comes last, **and only for a judgement
   call**, because nothing fails when a contributor skips it.
3. Show that a new gate fails on the real mistake.
4. Delete the prose that a gate now enforces.
5. When a kind of slop keeps coming back, find the instruction that asks for it and fix that too.

After every release, prune the tests once. Before tests are deleted in bulk, two readers from different model
families judge each one, and the fault that a test covers is planted with all the proposed deletions applied.
When no other check fails, the test stays.
