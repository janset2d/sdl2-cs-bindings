using Build.Targets.GenerateBindings.PostProcess;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Build.Targets.GenerateBindings.Documentation;

/// <summary>Finds the C name of a public member. A pointer form and a view of a record have a name of their own, which ends in <c>Ptr</c>.</summary>
internal static class DocumentedMember
{
    private const string PointerSuffix = "Ptr";

    /// <summary>The names under which SDL can describe the member, the nearest one first.</summary>
    public static IEnumerable<string> NativeNames(MemberDeclarationSyntax member, string className)
    {
        if ((member is not EnumMemberDeclarationSyntax && !member.Modifiers.Any(SyntaxKind.PublicKeyword)) || member.GetLeadingTrivia().Any(IsDocumentation))
        {
            return [];
        }

        // The fields of a type inside a record count as those of the record.
        var owner = member.Ancestors().OfType<BaseTypeDeclarationSyntax>().LastOrDefault()?.Identifier.ValueText;
        var name = member switch
        {
            BaseTypeDeclarationSyntax type => type.Identifier.ValueText,
            EnumMemberDeclarationSyntax value => value.Identifier.ValueText,
            MethodDeclarationSyntax method when owner == className => method.Identifier.ValueText,
            PropertyDeclarationSyntax property => property.Identifier.ValueText,
            FieldDeclarationSyntax field => field.Declaration.Variables[0].Identifier.ValueText,
            _ => null,
        };

        if (name is null || (member is BaseTypeDeclarationSyntax && (owner is not null || name == className)))
        {
            return [];
        }

        return owner is null || owner == className ? [name, WithoutSuffix(name)] : [$"{owner}.{name}", $"{WithoutSuffix(owner)}.{name}"];
    }

    /// <summary>A form without the pointers of C. The pointer form of a macro has a body too.</summary>
    public static bool IsFriendlyForm(MethodDeclarationSyntax method, IReadOnlyDictionary<string, string> kinds) =>
        method.Body is not null
        && (method.ReturnType is not PointerTypeSyntax || kinds.GetValueOrDefault(FriendlyFormKind.Result) == FriendlyFormKind.Pointer)
        && !method.ParameterList.Parameters.Any(parameter =>
            parameter.Type is PointerTypeSyntax && kinds.TryGetValue(parameter.Identifier.ValueText, out var kind) && kind != FriendlyFormKind.Pointer);

    public static bool TakesTextAsBytes(MethodDeclarationSyntax method, IReadOnlyDictionary<string, string> kinds) => method.ParameterList.Parameters.Any(parameter =>
        parameter.Type!.ToString() == "ReadOnlySpan<byte>" && kinds.GetValueOrDefault(parameter.Identifier.ValueText) == FriendlyFormKind.Utf8);

    private static bool IsDocumentation(SyntaxTrivia trivia) => trivia.GetStructure() is DocumentationCommentTriviaSyntax;

    private static string WithoutSuffix(string name) => name.EndsWith(PointerSuffix, StringComparison.Ordinal) ? name[..^PointerSuffix.Length] : name;
}
