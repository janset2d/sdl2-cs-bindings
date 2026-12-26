using System.Globalization;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Build.Targets.GenerateBindings.PostProcess;

internal sealed class FixedBufferRewriter : CSharpSyntaxRewriter
{
    public bool AnyChanges { get; private set; }

    public void Reset() => AnyChanges = false;

    public override SyntaxNode? VisitStructDeclaration(StructDeclarationSyntax node)
    {
        var visited = (StructDeclarationSyntax)base.VisitStructDeclaration(node)!;
        var members = visited.Members.ToList();
        var needsUnsafe = false;

        foreach (var nested in visited.Members.OfType<StructDeclarationSyntax>())
        {
            if (ReadInlineArray(nested) is not { } buffer)
            {
                continue;
            }

            var index = members.FindIndex(member => member is FieldDeclarationSyntax field && OwnsBuffer(field, nested));

            if (index < 0)
            {
                continue;
            }

            AnyChanges = true;

            if (buffer.Element.ToString() is not ("bool" or "byte" or "sbyte" or "short" or "ushort" or "int" or "uint" or "long" or "ulong" or "char" or "float" or "double"))
            {
                members[members.IndexOf(nested)] = Wrapper(nested, buffer.Element.ToString(), buffer.Length);
                continue;
            }

            members[index] = FixedField((FieldDeclarationSyntax)members[index], buffer.Element, buffer.Length);
            members.Remove(nested);
            needsUnsafe = true;
        }

        if (needsUnsafe && !visited.Modifiers.Any(SyntaxKind.UnsafeKeyword))
        {
            var partialIndex = visited.Modifiers.IndexOf(SyntaxKind.PartialKeyword);
            var unsafeToken = SyntaxFactory.Token(SyntaxKind.UnsafeKeyword).WithTrailingTrivia(SyntaxFactory.Space);
            visited = visited.WithModifiers(visited.Modifiers.Insert(partialIndex >= 0 ? partialIndex : visited.Modifiers.Count, unsafeToken));
        }

        return visited.WithMembers(SyntaxFactory.List(members));
    }

    private static (TypeSyntax Element, int Length)? ReadInlineArray(StructDeclarationSyntax nested)
    {
        var inline = nested.AttributeLists
            .SelectMany(list => list.Attributes)
            .FirstOrDefault(attribute => attribute.Name.ToString() == "InlineArray");

        if (inline?.ArgumentList is not { Arguments: [var argument] } ||
            argument.Expression is not LiteralExpressionSyntax { Token.Value: int length } || length <= 0 ||
            nested.Members is not [FieldDeclarationSyntax element] ||
            element.Declaration.Variables is not [var variable] || variable.Identifier.ValueText != "e0" ||
            !element.Modifiers.Any(SyntaxKind.PublicKeyword))
        {
            return null;
        }

        return (element.Declaration.Type, length);
    }

    private static bool OwnsBuffer(FieldDeclarationSyntax field, StructDeclarationSyntax nested) =>
        field.Declaration is { Type: IdentifierNameSyntax type, Variables: [var variable] } &&
        type.Identifier.ValueText == nested.Identifier.ValueText &&
        nested.Identifier.ValueText == $"_{variable.Identifier.ValueText}_e__FixedBuffer";

    private static FieldDeclarationSyntax FixedField(FieldDeclarationSyntax field, TypeSyntax element, int length)
    {
        var name = field.Declaration.Variables[0].Identifier.Text;
        var declaration = string.Create(CultureInfo.InvariantCulture, $"public fixed {element} {name}[{length}];");
        var fixedField = (FieldDeclarationSyntax)SyntaxFactory.ParseMemberDeclaration(declaration)!;
        return field.WithModifiers(field.Modifiers.Add(fixedField.Modifiers.Last())).WithDeclaration(fixedField.Declaration);
    }

    private static MemberDeclarationSyntax Wrapper(StructDeclarationSyntax nested, string element, int length)
    {
        var indent = nested.GetLeadingTrivia().LastOrDefault(trivia => trivia.IsKind(SyntaxKind.WhitespaceTrivia)).ToString();
        var fields = string.Join('\n', Enumerable.Range(0, length)
            .Select(index => string.Create(CultureInfo.InvariantCulture, $"{indent}    public {element} e{index};")));
        var text = $$"""
            [StructLayout(LayoutKind.Sequential)]
            {{indent}}public partial struct {{nested.Identifier.Text}}
            {{indent}}{
            {{fields}}

            {{indent}}    public unsafe ref {{element}} this[int index]
            {{indent}}    {
            {{indent}}        get
            {{indent}}        {
            {{indent}}            fixed ({{element}}* pThis = &e0)
            {{indent}}            {
            {{indent}}                return ref pThis[index];
            {{indent}}            }
            {{indent}}        }
            {{indent}}    }
            {{indent}}}
            """;
        return SyntaxFactory.ParseMemberDeclaration(text)!.WithTriviaFrom(nested);
    }
}
