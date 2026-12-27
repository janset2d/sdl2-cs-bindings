using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Build.Targets.GenerateBindings.PostProcess;

/// <summary>
/// The SDL headers pack to the pointer size on Windows. The CLR aligns a 64-bit field to eight bytes,
/// so on win-x86 the field moves. Private pointer-aligned storage behind a property keeps the native offset.
/// </summary>
internal sealed class PointerAlignedFieldRewriter : GeneratedCodeRewriter
{
    public override SyntaxNode? VisitStructDeclaration(StructDeclarationSyntax node)
    {
        var visited = (StructDeclarationSyntax)base.VisitStructDeclaration(node)!;

        if (!visited.Members.Any(Is64BitField))
        {
            return visited;
        }

        AnyChanges = true;
        var members = visited.Members.SelectMany(member => Is64BitField(member) ? Split((FieldDeclarationSyntax)member) : [member]);
        return visited.WithMembers(SyntaxFactory.List(members));
    }

    private static bool Is64BitField(MemberDeclarationSyntax member) =>
        member is FieldDeclarationSyntax { Modifiers: [var modifier], Declaration.Type: PredefinedTypeSyntax type } &&
        modifier.IsKind(SyntaxKind.PublicKeyword) && type.Keyword.Kind() is SyntaxKind.LongKeyword or SyntaxKind.ULongKeyword;

    private static IEnumerable<MemberDeclarationSyntax> Split(FieldDeclarationSyntax field)
    {
        var type = field.Declaration.Type.ToString();
        var (read, write) = type == "long" ? ("(long)", "(ulong)") : (string.Empty, string.Empty);
        return BehindProperty(field, "PointerAligned64", type, storage => $"{read}{storage}.Value", storage => $"{storage}.Value = {write}value");
    }

    /// <summary>The storage of a field goes private, and a property with the name of C stands in front of it.</summary>
    /// <param name="field">The field.</param>
    /// <param name="storageType">What keeps the bytes of C.</param>
    /// <param name="type">What the property gives.</param>
    /// <param name="read">The expression that reads the storage with this name.</param>
    /// <param name="write">The one that writes it.</param>
    internal static IEnumerable<MemberDeclarationSyntax> BehindProperty(
        FieldDeclarationSyntax field, string storageType, string type, Func<string, string> read, Func<string, string> write)
    {
        var identifier = field.Declaration.Variables.Single().Identifier;
        var storage = $"_{identifier.ValueText}";
        var indent = field.GetLeadingTrivia().Last(trivia => trivia.IsKind(SyntaxKind.WhitespaceTrivia)).ToString();
        var text = $$"""
            {{indent}}public {{type}} {{identifier.Text}}
            {{indent}}{
            {{indent}}    readonly get => {{read(storage)}};
            {{indent}}    set => {{write(storage)}};
            {{indent}}}
            """;

        yield return SyntaxFactory.ParseMemberDeclaration($"private {storageType} {storage};")!.WithTriviaFrom(field);
        yield return SyntaxFactory.ParseMemberDeclaration(text)!
            .WithAttributeLists(field.AttributeLists)
            .WithLeadingTrivia(SyntaxFactory.ParseLeadingTrivia("\n" + indent))
            .WithTrailingTrivia(field.GetTrailingTrivia());
    }
}
