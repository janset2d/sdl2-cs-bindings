using System.Globalization;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Build.Targets.GenerateBindings.PostProcess;

/// <summary>An array wrapper reads and writes whole elements. A returned reference would skip the bounds check and could outlive the record.</summary>
internal sealed class ElementIndexerRewriter : CSharpSyntaxRewriter
{
    public bool AnyChanges { get; private set; }

    public void Reset() => AnyChanges = false;

    public override SyntaxNode? VisitIndexerDeclaration(IndexerDeclarationSyntax node)
    {
        if (node.Type is not RefTypeSyntax reference || node.Parent is not StructDeclarationSyntax wrapper)
        {
            return node;
        }

        AnyChanges = true;
        var element = reference.Type.ToString();
        var length = wrapper.Members.OfType<FieldDeclarationSyntax>().Count().ToString(CultureInfo.InvariantCulture);
        var indent = node.GetLeadingTrivia().Last(trivia => trivia.IsKind(SyntaxKind.WhitespaceTrivia)).ToString();
        var slot = $"(uint)index < {length} ? index : throw new System.ArgumentOutOfRangeException(nameof(index))";
        var text = $$"""
            public unsafe {{element}} this[int index]
            {{indent}}{
            {{indent}}    readonly get
            {{indent}}    {
            {{indent}}        fixed ({{element}}* first = &e0)
            {{indent}}        {
            {{indent}}            return first[{{slot}}];
            {{indent}}        }
            {{indent}}    }

            {{indent}}    set
            {{indent}}    {
            {{indent}}        fixed ({{element}}* first = &e0)
            {{indent}}        {
            {{indent}}            first[{{slot}}] = value;
            {{indent}}        }
            {{indent}}    }
            {{indent}}}
            """;
        return SyntaxFactory.ParseMemberDeclaration(text)!.WithTriviaFrom(node);
    }
}
