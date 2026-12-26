using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Build.Targets.GenerateBindings.PostProcess;

/// <summary>A parameter, return value or field with a function pointer, named by its declaring types and member.</summary>
internal sealed record CallbackSlot(string Key, TypeSyntax Type);
