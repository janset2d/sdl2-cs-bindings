using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Build.Targets.GenerateBindings.Documentation;

/// <summary>
/// The <c>cref</c> of each C name that the family declares. A name of another family has none, because a family is generated without the
/// code of the others. The compiler checks every one.
/// </summary>
internal sealed class DocumentationLinks
{
    private readonly Dictionary<string, string> _targets = [with(StringComparer.Ordinal)];

    public DocumentationLinks(IEnumerable<CompilationUnitSyntax> sources, string className)
    {
        var members = sources.SelectMany(source => source.DescendantNodes().OfType<MemberDeclarationSyntax>()).ToArray();

        var types = members.Where(member => member.Parent is BaseNamespaceDeclarationSyntax);

        foreach (var type in types.Select(TypeName).OfType<string>())
        {
            _targets[type] = type;
        }

        // SDL is a word in the texts, and the name of the class too.
        _targets.Remove(className);

        foreach (var value in members.OfType<EnumMemberDeclarationSyntax>())
        {
            _targets.TryAdd(value.Identifier.ValueText, $"{((EnumDeclarationSyntax)value.Parent!).Identifier.ValueText}.{value.Identifier.ValueText}");
        }

        foreach (var constant in members.Where(member => IsInClass(member, className)).Select(ConstantName).OfType<string>())
        {
            _targets.TryAdd(constant, $"{className}.{constant}");
        }

        var methods = members.OfType<MethodDeclarationSyntax>().Where(method => IsInClass(method, className));

        foreach (var overloads in methods.GroupBy(method => method.Identifier.ValueText, StringComparer.Ordinal))
        {
            // Both backends declare the same methods.
            var distinct = overloads.DistinctBy(Reference, StringComparer.Ordinal).ToArray();

            if (Preferred(distinct) is { } target)
            {
                _targets[overloads.Key] = $"{className}.{(distinct.Length > 1 ? Reference(target) : overloads.Key)}";
            }
        }
    }

    public string? Find(string name) => _targets.GetValueOrDefault(name);

    /// <summary>A <c>cref</c> has no spelling for a function pointer.</summary>
    public static bool CanRefer(MethodDeclarationSyntax method) => !method.ParameterList.DescendantNodes().OfType<FunctionPointerTypeSyntax>().Any();

    /// <summary>The <c>cref</c> of one overload inside its class.</summary>
    public static string Reference(MethodDeclarationSyntax method) => $"{method.Identifier.ValueText}({string.Join(", ", method.ParameterList.Parameters.Select(Reference))})";

    private static string Reference(ParameterSyntax parameter)
    {
        var modifier = parameter.Modifiers.FirstOrDefault(token => token.Kind() is SyntaxKind.RefKeyword or SyntaxKind.OutKeyword or SyntaxKind.InKeyword).ValueText;
        var type = parameter.Type!.ToString().Replace("string?", "string", StringComparison.Ordinal).Replace('<', '{').Replace('>', '}');
        return string.IsNullOrEmpty(modifier) ? type : $"{modifier} {type}";
    }

    /// <summary>A form without pointers first. One name alone needs no parameters, so it can always be linked.</summary>
    private static MethodDeclarationSyntax? Preferred(MethodDeclarationSyntax[] overloads) => overloads.Length == 1
        ? overloads[0]
        : overloads.Where(CanRefer).OrderBy(method => method.ParameterList.Parameters.Any(parameter => parameter.Type is PointerTypeSyntax)).FirstOrDefault();

    private static bool IsInClass(MemberDeclarationSyntax member, string className) =>
        member.Modifiers.Any(SyntaxKind.PublicKeyword) && member.Parent is ClassDeclarationSyntax parent && parent.Identifier.ValueText == className;

    private static string? TypeName(MemberDeclarationSyntax member) => member switch
    {
        BaseTypeDeclarationSyntax type => type.Identifier.ValueText,
        DelegateDeclarationSyntax callback => callback.Identifier.ValueText,
        _ => null,
    };

    private static string? ConstantName(MemberDeclarationSyntax member) => member switch
    {
        PropertyDeclarationSyntax property => property.Identifier.ValueText,
        FieldDeclarationSyntax field => field.Declaration.Variables[0].Identifier.ValueText,
        _ => null,
    };
}
