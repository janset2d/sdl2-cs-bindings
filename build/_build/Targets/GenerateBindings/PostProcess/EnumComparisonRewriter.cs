using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Build.Targets.GenerateBindings.PostProcess;

/// <summary>
/// C compares an enumerator with any integer, C# only with its own enum. The preprocessor has replaced every constant in a
/// translated body by its value, so a name in a comparison that is no parameter and no local is an enumerator.
/// </summary>
internal sealed class EnumComparisonRewriter : GeneratedCodeRewriter
{
    private HashSet<string> _variables = new([], StringComparer.Ordinal);

    public override SyntaxNode? VisitMethodDeclaration(MethodDeclarationSyntax node)
    {
        _variables = node.ParameterList.Parameters
            .Select(parameter => parameter.Identifier.ValueText)
            .Concat(node.DescendantNodes().OfType<VariableDeclaratorSyntax>().Select(local => local.Identifier.ValueText))
            .ToHashSet(StringComparer.Ordinal);
        return base.VisitMethodDeclaration(node);
    }

    public override SyntaxNode? VisitBinaryExpression(BinaryExpressionSyntax node)
    {
        var visited = (BinaryExpressionSyntax)base.VisitBinaryExpression(node)!;

        if (!visited.IsKind(SyntaxKind.EqualsExpression) || visited.Right is not IdentifierNameSyntax name || _variables.Contains(name.Identifier.ValueText))
        {
            return visited;
        }

        AnyChanges = true;
        return visited.WithLeft(AsInt(visited.Left)).WithRight(AsInt(name));
    }

    private static CastExpressionSyntax AsInt(ExpressionSyntax value) =>
        SyntaxFactory.CastExpression(SyntaxFactory.PredefinedType(SyntaxFactory.Token(SyntaxKind.IntKeyword)), value.WithoutTrivia()).WithTriviaFrom(value);
}
