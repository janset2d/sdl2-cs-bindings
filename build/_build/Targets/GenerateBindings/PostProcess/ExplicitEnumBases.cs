using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Build.Targets.GenerateBindings.PostProcess;

internal sealed class ExplicitEnumBases : CSharpSyntaxRewriter
{
    public bool AnyChanges { get; private set; }

    public void Reset() => AnyChanges = false;

    public override SyntaxNode VisitEnumDeclaration(EnumDeclarationSyntax node)
    {
        if (node.BaseList is not null)
        {
            return node;
        }

        AnyChanges = true;
        var type = EnumTyping.ResolveUnderlyingType(node)
            .WithLeadingTrivia(SyntaxFactory.Space)
            .WithTrailingTrivia(node.Identifier.TrailingTrivia);
        var bases = SyntaxFactory.BaseList(SyntaxFactory.SingletonSeparatedList<BaseTypeSyntax>(SyntaxFactory.SimpleBaseType(type)));
        return node.WithIdentifier(node.Identifier.WithTrailingTrivia(SyntaxFactory.TriviaList())).WithBaseList(bases.WithLeadingTrivia(SyntaxFactory.Space));
    }
}
