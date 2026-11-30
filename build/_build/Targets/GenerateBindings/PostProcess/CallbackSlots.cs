using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Build.Targets.GenerateBindings.PostProcess;

internal static class CallbackSlots
{
    public static IEnumerable<(string Key, string Type)> Collect(CompilationUnitSyntax root)
    {
        foreach (var type in root.DescendantNodes().OfType<TypeSyntax>())
        {
            if (type.DescendantNodesAndSelf().Any(node => node is FunctionPointerTypeSyntax) && Key(type) is { } key)
            {
                yield return (key, type.ToString());
            }
        }
    }

    public static IdentifierNameSyntax? FindIntPtr(SyntaxNode node) =>
        node.DescendantNodesAndSelf().OfType<IdentifierNameSyntax>().FirstOrDefault(name => name.Identifier.ValueText == "IntPtr");

    public static string BufferElement(StructDeclarationSyntax buffer) => Member(buffer, $"{buffer.Identifier.ValueText}.e0");

    public static string? Key(TypeSyntax type) => type.Parent switch
    {
        ParameterSyntax { Parent.Parent: MethodDeclarationSyntax method } parameter => Member(method, $"{method.Identifier.ValueText}({parameter.Identifier.ValueText})"),
        MethodDeclarationSyntax method => Member(method, $"{method.Identifier.ValueText}:return"),
        VariableDeclarationSyntax { Parent: FieldDeclarationSyntax field, Variables: [var variable] } => Member(field, variable.Identifier.ValueText),
        _ => null,
    };

    private static string Member(SyntaxNode node, string member)
    {
        var declaringTypes = node.Ancestors().OfType<BaseTypeDeclarationSyntax>().Reverse().Select(type => type.Identifier.ValueText);
        return $"{string.Join('.', declaringTypes)}.{member}";
    }
}
