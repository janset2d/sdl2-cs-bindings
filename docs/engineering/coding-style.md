# Coding style

Date: 2026-12-26

How handwritten code is decomposed, composed and shaped, tests included. Generated bindings change only
through the generator. [.editorconfig](../../.editorconfig) and the analyzers own everything mechanical;
this page adds what they cannot see. New and changed code follows these rules. Older code is not rewritten
for their sake alone.

## The central rule

**Private methods are for local mechanics and narrative flow. Code that carries behaviour, policy, an
algorithm or a concept that deserves a name is extracted into a named collaborator class.**

Private methods are right for narrative helpers that keep a public method readable as a short story, for
local invariants that no other class needs, and for small repeated mechanics without a domain meaning.

Red flags that demand extraction:

1. Private methods that call each other in chains: a workflow engine hides in a class.
2. A private method that contains a business rule, a policy or a branching algorithm.
3. Five or more parameters: the parameter list is a class asking to exist.
4. Mutating three or more fields: temporal coupling.
5. The urge to test a private method on its own: extract it and test the class.
6. Generic names on private methods: `Process`, `Handle`, `Do`, `Execute`, `Run`.

Name the extracted class for the concept: a rule becomes a `*Policy` or `*Validator`, an algorithm a
`*Classifier` or `*Calculator`, a traversal a `*Walker`, a syntax change a `*Rewriter`, an assembly job a
`*Builder` or `*Composer`. A class is a unit of meaning with a testable contract, not a namespace for a
pile of static steps.

## Interfaces, sealing and composition

- **Interfaces exist at seams:** a process, the network, the clock, the environment, an expensive native
  tool. These are the places that a test substitutes.
- **The build host has its own [decision](../adr/0002-target-centric-build-host.md#25-interfaces-and-dependency-injection),
  and it wins there.** Several implementations, an independent axis of change, or a contract that tasks and
  tests depend on are reasons too. Shared validators and data adapters are behind interfaces on purpose. The
  file system is Cake's own abstraction; no second one comes.
- **Everything else is a `sealed class`.** Pure logic that a test can construct directly gets no interface.
- **A stateless policy is a `static class`:** a pure function over its input, without I/O, a collaborator
  or mutable state. The moment it needs one of them, it becomes a sealed class that receives its
  collaborators through its constructor.
- **Two other homes are static because the language puts them there:** native import holders and
  extension methods, Cake aliases included. They declare and forward. Do not add another static class that
  performs I/O or takes a collaborator.
- **One composition root.** The build host registers its collaborators in one `ServiceCollection`; tasks
  and services receive them through constructors. [Build-host architecture](../architecture/build-host.md#rules)
  owns the registration and the exceptions.

## Signatures

- **No tuple returns across class boundaries.** A result worth returning is worth a named record. Tuples
  stay inside a method body.
- **No concrete collection parameters** (`List<T>`, `Dictionary<K,V>`, `HashSet<T>`) on non-private members.
  Accept `IReadOnlyList<T>`, `IReadOnlyDictionary<K,V>`, `IReadOnlySet<T>`, `IEnumerable<T>` or a domain type.
- **Parameters that travel together are a record asking to exist.**
- **Guard public inputs** with the BCL throw helpers, and refuse a value that the native type cannot hold.
  Inside, trust the nullable annotations and assert an invariant with `Debug.Assert`. Do not repeat a check
  that SDL makes itself.
- **Immutable by default:** records with `required` and `init`. Say who owns a mutable collection.
- **A nested or awaited argument gets its own variable** when the reader would have to evaluate it to
  follow the call. Use a `using` directive, not a fully qualified name, unless two names collide.
- **A regular expression over pinned or test-local input** that matches in linear time passes
  `Timeout.Infinite`. One over other input keeps a finite timeout with its reason beside it.

## Cake tasks

The task owns the order of the work, input validation and the translation into `CakeException`. A step
that branches, or grows past about fifteen lines, is a decision or an operation with its own contract:
extract it. A task with five private methods that carry logic is asking for collaborators. No generic
pipeline wrapper, and no forwarding class without a policy of its own.

[Build-host architecture](../architecture/build-host.md) owns the folders, the promotion of shared code and
the Cake-first rule. **Split before it hurts:** a class that approaches a few hundred lines is a slice asking
to be split at the moment of pressure, not by a rewrite after the pain.

## Simplicity, calibrated

Small surface, few concepts, no speculative abstraction. Two failure modes have names, so that neither wins:

- **Private-method soup:** one giant class, dozens of private or static steps, lists as parameters and
  tuples that thread state through a hidden workflow. Review rejects it on sight.
- **Enterprise cosplay:** interfaces, factories and layers around code with one caller and one shape. An
  extraction needs a red flag from above; a seam needs a substitution that someone performs.

Violations are defects, not style preferences. [Slop review](slop-review.md) is the rubric that every change
and every review applies.
