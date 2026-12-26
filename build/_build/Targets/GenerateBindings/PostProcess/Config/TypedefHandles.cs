using Build.Data.BindingGeneration.Models;

namespace Build.Targets.GenerateBindings.PostProcess.Config;

/// <summary>Handles behind a C typedef: those that a family owns, and the names that it knows, Core's included.</summary>
internal sealed record TypedefHandles(IReadOnlyList<OpaqueHandleEntry> Owned, IReadOnlyList<string> KnownNames);
