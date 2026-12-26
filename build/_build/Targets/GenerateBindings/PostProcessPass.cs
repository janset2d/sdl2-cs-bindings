using Build.Data.BindingGeneration.Models;

namespace Build.Targets.GenerateBindings;

/// <summary>One postprocess step on the output of one backend and family.</summary>
internal sealed record PostProcessPass(string Mode, string Codegen, BindingGenerationConfig Family);
