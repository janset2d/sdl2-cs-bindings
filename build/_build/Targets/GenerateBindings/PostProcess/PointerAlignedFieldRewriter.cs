using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Build.Targets.GenerateBindings.PostProcess;

/// <summary>
/// The SDL headers pack to the pointer size on Windows. The CLR aligns a 64-bit field to eight bytes,
/// so on win-x86 the field moves. Private pointer-aligned storage behind a property keeps the native offset.
/// </summary>
internal sealed class PointerAlignedFieldRewriter : CSharpSyntaxRewriter
{
    public bool AnyChanges { get; private set; }

    public void Reset() => AnyChanges = false;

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
        var name = field.Declaration.Variables.Single().Identifier.Text;
        var (read, write) = type == "long" ? ("(long)", "(ulong)") : (string.Empty, string.Empty);
        var indent = field.GetLeadingTrivia().Last(trivia => trivia.IsKind(SyntaxKind.WhitespaceTrivia)).ToString();
        var text = $$"""
            {{indent}}public {{type}} {{name}}
            {{indent}}{
            {{indent}}    readonly get => {{read}}_{{name}}.Value;
            {{indent}}    set => _{{name}}.Value = {{write}}value;
            {{indent}}}
            """;
        var storage = SyntaxFactory.ParseMemberDeclaration($"private PointerAligned64 _{name};")!;
        var property = (PropertyDeclarationSyntax)SyntaxFactory.ParseMemberDeclaration(text)!;

        yield return storage.WithTriviaFrom(field);
        yield return property
            .WithAttributeLists(field.AttributeLists)
            .WithLeadingTrivia(SyntaxFactory.ParseLeadingTrivia("\n" + indent))
            .WithTrailingTrivia(field.GetTrailingTrivia());
    }
}
