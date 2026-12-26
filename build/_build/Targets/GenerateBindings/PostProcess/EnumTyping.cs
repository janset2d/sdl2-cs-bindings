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
        var edits = FindEdits(declarations, profile);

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

    private static Dictionary<TypeSyntax, SyntaxToken> FindEdits(List<SyntaxNode> declarations, BindingGenerationConfig profile)
    {
        var edits = new Dictionary<TypeSyntax, SyntaxToken>();
        var errors = new List<string>();
        var symbols = new HashSet<string>(StringComparer.Ordinal);

        foreach (var entry in profile.EnumTyping)
        {
            if (entry is null)
            {
                errors.Add($"enum-typing: {profile.FamilyId}: roster entry is required.");
                continue;
            }

            var label = $"enum-typing: {profile.FamilyId} {entry.Symbol}";

            if (!symbols.Add(entry.Symbol))
            {
                errors.Add($"{label}: symbol is listed twice.");
                continue;
            }

            if (entry.Slots is not { Count: > 0 })
            {
                errors.Add($"{label}: at least one slot is required.");
                continue;
            }

            var owners = declarations
                .Where(node => MatchesOwner(node, profile, entry.Symbol) && HeaderMatches(node, entry.SourceHeader))
                .ToList();

            if (owners.Count != 1)
            {
                errors.Add($"{label}: expected one generated symbol in '{entry.SourceHeader}'.");
                continue;
            }

            CollectSlotEdits(declarations, profile.ManagedNamespace, entry, owners[0], label, edits, errors);
        }

        if (errors.Count != 0)
        {
            throw new InvalidOperationException(string.Join('\n', errors));
        }

        return edits;
    }

    private static void CollectSlotEdits(
        List<SyntaxNode> declarations,
        string managedNamespace,
        EnumTypingEntry entry,
        SyntaxNode owner,
        string label,
        Dictionary<TypeSyntax, SyntaxToken> edits,
        List<string> errors)
    {
        var slots = new HashSet<string>(StringComparer.Ordinal);

        foreach (var slot in entry.Slots)
        {
            if (slot is null)
            {
                errors.Add($"{label}: slot entry is required.");
                continue;
            }

            var slotLabel = $"{label}.{slot.Slot}";

            if (!slots.Add(slot.Slot))
            {
                errors.Add($"{slotLabel}: slot is listed twice.");
                continue;
            }

            if (string.IsNullOrWhiteSpace(slot.Enum))
            {
                errors.Add($"{slotLabel}: enum is required.");
                continue;
            }

            var enums = declarations
                .OfType<EnumDeclarationSyntax>()
                .Where(node => node.Identifier.ValueText == slot.Enum && node.Modifiers.Any(SyntaxKind.PublicKeyword) && !node.ContainsDiagnostics &&
                    IsInNamespace(node, managedNamespace) && HeaderMatches(node, slot.EnumHeader))
                .ToList();

            if (enums.Count != 1)
            {
                errors.Add($"{slotLabel}: expected one generated enum '{slot.Enum}' in '{slot.EnumHeader}'.");
                continue;
            }

            var type = FindType(owner, slot.Slot);

            if (type is null)
            {
                errors.Add($"{slotLabel}: generated slot was not found.");
                continue;
            }

            var targetEnum = enums[0];

            if (type is IdentifierNameSyntax name && name.Identifier.ValueText == targetEnum.Identifier.ValueText)
            {
                errors.Add($"{slotLabel}: slot already has type '{slot.Enum}'.");
                continue;
            }

            var nativeType = GetNativeTypeName(type);

            if (nativeType is not null && nativeType.IndexOfAny(['*', '&', '[', '(']) < 0 &&
                nativeType
                    .Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries)
                    .Where(token => token is not ("const" or "volatile" or "signed" or "unsigned" or "int"))
                    .ToArray() is ["long"])
            {
                errors.Add($"{slotLabel}: native type '{nativeType}' has a platform-dependent width.");
                continue;
            }

            var basis = ResolveUnderlyingType(targetEnum).ToString();

            var oldType = type.ToString();

            if (Width(oldType) is not int width || width != Width(basis))
            {
                errors.Add($"{slotLabel}: '{oldType}' and enum '{slot.Enum}' with underlying type '{basis}' do not have the same ABI width.");
                continue;
            }

            edits.Add(type, targetEnum.Identifier.WithoutTrivia());
        }
    }

    private static bool HeaderMatches(SyntaxNode node, string? header) =>
        header is not null && header.EndsWith(".h", StringComparison.Ordinal) &&
        string.Equals(new FilePath(node.SyntaxTree.FilePath).GetFilename().FullPath, header[..^2] + ".g.cs", StringComparison.Ordinal);

    private static bool IsInNamespace(SyntaxNode node, string managedNamespace) =>
        node.Parent is BaseNamespaceDeclarationSyntax { Parent: CompilationUnitSyntax } scope && scope.Name.ToString() == managedNamespace;

    private static bool MatchesOwner(SyntaxNode node, BindingGenerationConfig profile, string symbol) => !node.ContainsDiagnostics && node switch
    {
        MethodDeclarationSyntax method => method.Identifier.ValueText == symbol &&
            method.Parent is ClassDeclarationSyntax container &&
            container.Identifier.ValueText == profile.PrimaryClassName &&
            IsInNamespace(container, profile.ManagedNamespace) &&
            method.Modifiers.Any(SyntaxKind.PublicKeyword) &&
            method.Modifiers.Any(SyntaxKind.StaticKeyword) &&
            IsImport(method),
        StructDeclarationSyntax structure => structure.Identifier.ValueText == symbol &&
            structure.Modifiers.Any(SyntaxKind.PublicKeyword) && IsInNamespace(structure, profile.ManagedNamespace),
        _ => false,
    };

    private static bool IsImport(MethodDeclarationSyntax method) =>
        method.AttributeLists
            .SelectMany(list => list.Attributes)
            .Any(attribute => attribute.Name.ToString() is "DllImport" or "LibraryImport");

    private static TypeSyntax? FindType(SyntaxNode owner, string slot) => owner switch
    {
        MethodDeclarationSyntax method when slot == "$return" => method.ReturnType is RefTypeSyntax ? null : method.ReturnType,
        MethodDeclarationSyntax method => method.ParameterList.Parameters
            .Where(parameter => parameter.Modifiers.Count == 0 && parameter.Identifier.ValueText == slot)
            .Take(2)
            .ToList() is [var parameter] ? parameter.Type : null,
        StructDeclarationSyntax structure => structure.Members
            .OfType<FieldDeclarationSyntax>()
            .Where(field => field.Modifiers.Any(SyntaxKind.PublicKeyword) && !field.Modifiers.Any(SyntaxKind.StaticKeyword) &&
                !field.Modifiers.Any(SyntaxKind.FixedKeyword) && !field.Modifiers.Any(SyntaxKind.ConstKeyword) &&
                field.Declaration.Type is not RefTypeSyntax && field.Declaration.Variables.Count == 1 &&
                field.Declaration.Variables[0].Identifier.ValueText == slot)
            .Select(field => field.Declaration.Type)
            .Take(2)
            .ToList() is [var type] ? type : null,
        _ => null,
    };

    private static string? GetNativeTypeName(TypeSyntax type)
    {
        var lists = type.Parent switch
        {
            ParameterSyntax parameter => parameter.AttributeLists,
            MethodDeclarationSyntax method => method.AttributeLists.Where(list => list.Target?.Identifier.ValueText == "return"),
            VariableDeclarationSyntax { Parent: FieldDeclarationSyntax field } => field.AttributeLists,
            _ => [],
        };

        var native = lists
            .SelectMany(list => list.Attributes)
            .FirstOrDefault(attribute => attribute.Name.ToString() == "NativeTypeName");

        return native?.ArgumentList?.Arguments.FirstOrDefault()?.Expression is LiteralExpressionSyntax literal ? literal.Token.ValueText : null;
    }

    private static int? Width(string type) => type switch
    {
        "sbyte" or "byte" => 8,
        "short" or "ushort" => 16,
        "int" or "uint" => 32,
        "long" or "ulong" => 64,
        _ => null,
    };
}
