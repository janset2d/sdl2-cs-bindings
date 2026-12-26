using Microsoft.CodeAnalysis.CSharp;

namespace Build.Targets.GenerateBindings.PostProcess;

/// <summary>A pass over generated files. The runner resets it before each file and writes a file only after a change.</summary>
internal abstract class GeneratedCodeRewriter : CSharpSyntaxRewriter
{
    public bool AnyChanges { get; protected set; }

    public virtual void Reset() => AnyChanges = false;
}
