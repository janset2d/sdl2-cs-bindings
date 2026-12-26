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
        var edits = new EnumSlotEdits(declarations, profile).Find();

        foreach (var (path, root) in roots)
        {
            var types = root.DescendantNodes().OfType<TypeSyntax>().Where(edits.ContainsKey).ToList();

            if (types.Count == 0)
            {
                continue;
            }

            var updated = root.ReplaceNodes(types, (type, _) => SyntaxFactory.IdentifierName(edits[type]).WithTriviaFrom(type));
            await files.WriteAllTextLfAsync(path, updated.ToFullString());
        }
    }
}
