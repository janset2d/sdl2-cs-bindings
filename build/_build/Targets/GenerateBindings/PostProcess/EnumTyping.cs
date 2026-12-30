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
        if (profile.NamedGroups.Count != 0)
        {
            await NamedGroups.ApplyAsync(files, directory, profile);
        }

        if (profile.EnumTyping.Count == 0)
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

        foreach (var (path, root) in roots)
        {
            var rewriter = new SlotRewriter(slots.Types, slots.Fields);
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

        /// <summary>A translated macro has a body. Its arithmetic still produces the original integer.</summary>
        public override SyntaxNode? VisitReturnStatement(ReturnStatementSyntax node)
        {
            if (node.Expression is { } expression && node.FirstAncestorOrSelf<MethodDeclarationSyntax>() is { } method &&
                types.TryGetValue(method.ReturnType, out var name))
            {
                return node.WithExpression(SyntaxFactory.CastExpression(SyntaxFactory.IdentifierName(name), SyntaxFactory.ParenthesizedExpression(expression)));
            }

            return base.VisitReturnStatement(node);
        }

        public override SyntaxNode? VisitStructDeclaration(StructDeclarationSyntax node)
        {
            var members = new List<MemberDeclarationSyntax>();

            foreach (var member in node.Members)
            {
                if (member is FieldDeclarationSyntax field && fields.TryGetValue(field, out var type))
                {
                    members.AddRange(field.Modifiers.Any(SyntaxKind.FixedKeyword) ? FixedBufferRewriter.WithIndexer(field, type.Text) : Split(field, type.Text));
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
            var stored = field.Declaration.Type.ToString();
            return PointerAlignedFieldRewriter.BehindProperty(field, stored, type, storage => $"({type}){storage}", storage => $"{storage} = unchecked(({stored})value)");
        }
    }
}
