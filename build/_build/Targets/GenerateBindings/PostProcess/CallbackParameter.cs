using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Build.Targets.GenerateBindings.PostProcess;

/// <summary>Where a function takes its callback.</summary>
/// <param name="Syntax">The parameter with the callback, or with the record that holds it.</param>
/// <param name="Signature">The callback.</param>
/// <param name="Field">The field of the record, or nothing.</param>
/// <param name="Last">The callback with which SDL ends the first one, if the function takes such a second one.</param>
internal sealed record CallbackParameter(ParameterSyntax Syntax, CallbackSignature Signature, string Field, CallbackSignature? Last);
