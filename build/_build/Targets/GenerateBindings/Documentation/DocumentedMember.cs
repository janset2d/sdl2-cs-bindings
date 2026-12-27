using Build.Data.BindingGeneration.Models;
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
        if (member is not EnumMemberDeclarationSyntax && !member.Modifiers.Any(SyntaxKind.PublicKeyword))
        {
            return [];
        }

        // A type inside a record counts as the field that has it, as _info_e__Union does for info.
        var types = member.Ancestors().OfType<BaseTypeDeclarationSyntax>().Select(type => type.Identifier.ValueText).Reverse().ToArray();
        var owner = types.Length == 0 ? null : string.Join('.', types.Select(type => type.IndexOf("_e__", StringComparison.Ordinal) is > 0 and var end ? type[1..end] : type));
        var name = member switch
        {
            BaseTypeDeclarationSyntax type => type.Identifier.ValueText,
            DelegateDeclarationSyntax callback => callback.Identifier.ValueText,
            EnumMemberDeclarationSyntax value => value.Identifier.ValueText,
            MethodDeclarationSyntax method when owner == className => method.Identifier.ValueText,
            PropertyDeclarationSyntax property => property.Identifier.ValueText,
            FieldDeclarationSyntax field => field.Declaration.Variables[0].Identifier.ValueText,
            _ => null,
        };

        if (name is null || (member is BaseTypeDeclarationSyntax or DelegateDeclarationSyntax && (owner is not null || name == className)))
        {
            return [];
        }

        return owner is null || owner == className ? [name, WithoutSuffix(name)] : [$"{owner}.{name}", $"{WithoutSuffix(owner)}.{name}"];
    }

    public static ParameterListSyntax? Parameters(MemberDeclarationSyntax member) => member switch
    {
        MethodDeclarationSyntax method => method.ParameterList,
        DelegateDeclarationSyntax callback => callback.ParameterList,
        _ => null,
    };

    /// <summary>What an earlier pass says about its own form. It joins the text of SDL, so each sentence stays with the pass that knows it.</summary>
    public static IEnumerable<string> OwnText(MemberDeclarationSyntax member) => member
        .GetLeadingTrivia()
        .Select(trivia => trivia.GetStructure())
        .OfType<DocumentationCommentTriviaSyntax>()
        .SelectMany(comment => comment.Content.OfType<XmlElementSyntax>())
        .Select(element => string.Join('\n', element.Content
            .ToFullString()
            .Split('\n')
            .Select(line => line.Trim())
            .Select(line => line.StartsWith("///", StringComparison.Ordinal) ? line[3..].TrimStart() : line)
            .Where(line => line.Length > 0)));

    /// <summary>A form without the pointers of C. The pointer form of a macro has a body too.</summary>
    public static bool IsFriendlyForm(MethodDeclarationSyntax method, string name, BindingGenerationConfig profile)
    {
        var parameters = method.ParameterList.Parameters;

        if (parameters.Any(parameter => profile.CallbackTypes.ContainsKey(parameter.Type!.ToString().TrimEnd('?'))))
        {
            return true;
        }

        return method.Body is not null
            && profile.FriendlyForms.TryGetValue(name, out var kinds)
            && (method.ReturnType is not PointerTypeSyntax || kinds.GetValueOrDefault(FriendlyFormKind.Result) == FriendlyFormKind.Pointer)
            && !parameters.Any(parameter => parameter.Type is PointerTypeSyntax
                && kinds.GetValueOrDefault(parameter.Identifier.ValueText) is not (null or FriendlyFormKind.Pointer));
    }

    public static bool TakesTextAsBytes(MethodDeclarationSyntax method, string name, BindingGenerationConfig profile) =>
        profile.FriendlyForms.TryGetValue(name, out var kinds) && method.ParameterList.Parameters.Any(parameter =>
            parameter.Type!.ToString() == "ReadOnlySpan<byte>" && kinds.GetValueOrDefault(parameter.Identifier.ValueText) == FriendlyFormKind.Utf8);

    public static bool IsDocumentation(SyntaxTrivia trivia) => trivia.GetStructure() is DocumentationCommentTriviaSyntax;

    private static string WithoutSuffix(string name) => name.EndsWith(PointerSuffix, StringComparison.Ordinal) ? name[..^PointerSuffix.Length] : name;
}
