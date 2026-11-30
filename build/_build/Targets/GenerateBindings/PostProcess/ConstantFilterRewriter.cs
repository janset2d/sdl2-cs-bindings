using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Build.Targets.GenerateBindings.PostProcess;

/// <summary>Removes host-frozen byte-order aliases and platform-control constants from the family class.</summary>
internal sealed class ConstantFilterRewriter : CSharpSyntaxRewriter
{
    private static readonly HashSet<string> SuppressedConstNames = new(
    [
        "SDL_BYTEORDER",
        "SDL_FLOATWORDORDER",
        "MIX_DEFAULT_FORMAT",
        "WIN32",
        "_WIN32",
    ], StringComparer.Ordinal);

    public bool AnyChanges { get; private set; }

    public void Reset() => AnyChanges = false;

    public override SyntaxNode? VisitClassDeclaration(ClassDeclarationSyntax node)
    {
        var removed = node.Members
            .OfType<FieldDeclarationSyntax>()
            .Where(field => field.Modifiers.Any(SyntaxKind.ConstKeyword) && field.Declaration.Variables.All(variable => IsSuppressed(variable.Identifier.ValueText)))
            .ToList();

        if (removed.Count == 0)
        {
            return node;
        }

        AnyChanges = true;
        return node.RemoveNodes(removed, SyntaxRemoveOptions.KeepNoTrivia);
    }

    private static bool IsSuppressed(string name)
        => SuppressedConstNames.Contains(name) ||
           name.StartsWith("__", StringComparison.Ordinal) ||
           name.StartsWith("HAVE_", StringComparison.Ordinal) ||
           name.StartsWith("WINAPI_", StringComparison.Ordinal) ||
           name.StartsWith("SDL_WINAPI_", StringComparison.Ordinal) ||
           (name.StartsWith("AUDIO_", StringComparison.Ordinal) && name.EndsWith("SYS", StringComparison.Ordinal));
}
