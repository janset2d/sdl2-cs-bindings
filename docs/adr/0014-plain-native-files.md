# Ship plain native files in NuGet packages

Date: 2026-12-29

Unix links let .NET and the satellites reach the same Core through different names, but NuGet
cannot carry the links directly. We ship the original bytes under the name required by native
callers and use a forwarding library when .NET needs a second name. This gives the SDK ordinary
runtime assets for portable builds, cross-publishing and single-file applications.

## Considered options

Archives preserve the links but require extraction on the consumer's build machine.
The preview.1 targets also removed directories that other packages shared. Two copies of Core
could load twice with separate error state. Rewriting identities would change the binaries we
verify against vcpkg and could invalidate signatures. A managed resolver would move platform
knowledge into each consumer and would have to cover Native AOT and .NET Framework.

## Consequences

The build now needs a linker and must verify what it produced. A package update from preview.1
needs fresh output folders once. Native downloads can still preserve links in an archive.
Revisit this choice if the SDK can carry links through restore, build and publish on every host
and preserve one loaded Core for both portable and runtime-specific programs.
