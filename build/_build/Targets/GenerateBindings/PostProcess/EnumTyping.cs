using System.Globalization;
using Build.Data.BindingGeneration.Models;
using Cake.Core.IO;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Build.Targets.GenerateBindings.PostProcess;

internal static class EnumTyping
{
    internal static TypeSyntax ResolveUnderlyingType(EnumDeclarationSyntax declaration) =>
        declaration.BaseList?.Types[0].Type ?? SyntaxFactory.PredefinedType(SyntaxFactory.Token(SyntaxKind.IntKeyword));

    public static async Task ApplyAsync(GeneratedSyntaxFiles files, DirectoryPath directory, BindingGenerationConfig profile)
    {
        var roster = profile.EnumTyping ?? throw new InvalidOperationException($"enum-typing: {profile.FamilyId}: roster is required.");

        if (roster.Count == 0)
        {
            return;
        }

        var roots = new List<(FilePath Path, CompilationUnitSyntax Root)>();

        foreach (var path in files
            .Enumerate(directory)
            .Select(file => file.Path)
            .OrderBy(path => directory.GetRelativePath(path).FullPath, StringComparer.Ordinal))
        {
            var source = await files.ReadAsync(path);
            roots.Add((path, CSharpSyntaxTree.ParseText(source, path: path.FullPath).GetCompilationUnitRoot()));
        }

        var declarations = roots.SelectMany(file => file.Root.DescendantNodes()).ToList();
        var slots = new EnumSlotEdits(declarations, profile);
        var edits = slots.Find();

        foreach (var (path, root) in roots)
        {
            var rewriter = new SlotRewriter(edits, slots.Fields);
            var updated = rewriter.Visit(root)!;

            if (!rewriter.AnyChanges)
            {
                continue;
            }

            await files.WriteAllTextLfAsync(path, updated.ToFullString());
        }
    }

    private sealed class SlotRewriter(
        IReadOnlyDictionary<TypeSyntax, SyntaxToken> types, IReadOnlyDictionary<FieldDeclarationSyntax, SyntaxToken> fields) : GeneratedCodeRewriter
    {
        public override SyntaxNode? Visit(SyntaxNode? node)
        {
            if (node is not TypeSyntax type || !types.TryGetValue(type, out var name))
            {
                return base.Visit(node);
            }

            AnyChanges = true;
            return SyntaxFactory.IdentifierName(name).WithTriviaFrom(type);
        }

        public override SyntaxNode? VisitStructDeclaration(StructDeclarationSyntax node)
        {
            var members = new List<MemberDeclarationSyntax>();

            foreach (var member in node.Members)
            {
                if (member is FieldDeclarationSyntax field && fields.TryGetValue(field, out var type))
                {
                    members.AddRange(Split(field, type.Text));
                    AnyChanges = true;
                }
                else
                {
                    members.Add((MemberDeclarationSyntax)Visit(member)!);
                }
            }

            return node.WithMembers(SyntaxFactory.List(members));
        }

        /// <summary>The number of C stays where it is, and the enum stands in front of it.</summary>
        private static IEnumerable<MemberDeclarationSyntax> Split(FieldDeclarationSyntax field, string type)
        {
            var variable = field.Declaration.Variables.Single();
            var (identifier, name, stored) = (variable.Identifier.Text, variable.Identifier.ValueText, field.Declaration.Type.ToString());
            var indent = field.GetLeadingTrivia().Last(trivia => trivia.IsKind(SyntaxKind.WhitespaceTrivia)).ToString();
            MemberDeclarationSyntax enumMember;

            if (variable.ArgumentList is { Arguments: [var length] })
            {
                var array = $"_{name}_e__FixedBuffer";
                var count = int.Parse(length.ToString(), CultureInfo.InvariantCulture);
                enumMember = (MemberDeclarationSyntax)new ElementIndexerRewriter().Visit(FixedBufferRewriter.Wrapper(array, type, count, indent));
                yield return SyntaxFactory.ParseMemberDeclaration($"{indent}public {array} {identifier};")!.WithAttributeLists(field.AttributeLists).WithTriviaFrom(field);
            }
            else
            {
                var text = $$"""
                    {{indent}}public {{type}} {{identifier}}
                    {{indent}}{
                    {{indent}}    readonly get => ({{type}})_{{name}};
                    {{indent}}    set => _{{name}} = unchecked(({{stored}})value);
                    {{indent}}}
                    """;
                enumMember = SyntaxFactory.ParseMemberDeclaration(text)!.WithAttributeLists(field.AttributeLists);
                yield return SyntaxFactory.ParseMemberDeclaration($"private {stored} _{name};")!.WithTriviaFrom(field);
            }

            yield return enumMember.WithLeadingTrivia(SyntaxFactory.ParseLeadingTrivia("\n" + indent)).WithTrailingTrivia(field.GetTrailingTrivia());
        }
    }
}
