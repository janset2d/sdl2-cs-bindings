using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Build.Targets.GenerateBindings.PostProcess;

internal sealed class CompatCallbackTypingRewriter(string file, IReadOnlyDictionary<string, TypeSyntax> types) : CSharpSyntaxRewriter
{
    private TypeSyntax? _bufferElement;

    public override SyntaxNode? VisitDelegateDeclaration(DelegateDeclarationSyntax node) => null;

    public override SyntaxNode? Visit(SyntaxNode? node)
    {
        if (node is TypeSyntax type && CallbackSlots.FindIntPtr(type) is not null && CallbackSlots.Key(type) is { } key)
        {
            var slot = $"{file}|{key}";
            var typed = types.TryGetValue(slot, out var modern)
                ? modern
                : throw new InvalidOperationException($"callback-typing: Compat callback slot '{slot}' has no typed Modern counterpart.");

            if (type.Parent is VariableDeclarationSyntax && _bufferElement is { } element && !typed.IsEquivalentTo(element, topLevel: false))
            {
                var fieldType = typed.ToString();
                var elementType = element.ToString();
                throw new InvalidOperationException($"callback-typing: Modern callback buffer slot '{slot}' has type '{fieldType}', expected element type '{elementType}'.");
            }

            return typed.WithTriviaFrom(type);
        }

        if (_bufferElement is { } bufferElement && node is NameSyntax name && name.GetLastToken().ValueText == "IntPtr"
            && name.FirstAncestorOrSelf<IndexerDeclarationSyntax>() is not null)
        {
            return bufferElement.WithTriviaFrom(name);
        }

        return base.Visit(node);
    }

    public override SyntaxNode? VisitStructDeclaration(StructDeclarationSyntax node)
    {
        var enclosingBuffer = _bufferElement;
        _bufferElement = node.Identifier.ValueText.EndsWith("_e__FixedBuffer", StringComparison.Ordinal)
            ? types.GetValueOrDefault($"{file}|{CallbackSlots.BufferElement(node)}")
            : null;
        var rewritten = (StructDeclarationSyntax)base.VisitStructDeclaration(node)!;
        _bufferElement = enclosingBuffer;
        return MarkUnsafe(node, rewritten);
    }

    public override SyntaxNode? VisitClassDeclaration(ClassDeclarationSyntax node) =>
        MarkUnsafe(node, (ClassDeclarationSyntax)base.VisitClassDeclaration(node)!);

    private static TypeDeclarationSyntax MarkUnsafe(TypeDeclarationSyntax original, TypeDeclarationSyntax rewritten)
    {
        if (ReferenceEquals(original, rewritten) || rewritten.Modifiers.Any(SyntaxKind.UnsafeKeyword))
        {
            return rewritten;
        }

        var leading = rewritten.GetLeadingTrivia();
        rewritten = rewritten.WithoutLeadingTrivia();
        var index = rewritten.Modifiers.IndexOf(SyntaxKind.PartialKeyword);
        var token = SyntaxFactory.Token(SyntaxKind.UnsafeKeyword).WithTrailingTrivia(SyntaxFactory.Space);
        return rewritten
            .WithModifiers(rewritten.Modifiers.Insert(index >= 0 ? index : rewritten.Modifiers.Count, token))
            .WithLeadingTrivia(leading);
    }
}
