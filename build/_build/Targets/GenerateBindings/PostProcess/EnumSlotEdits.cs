using Build.Data.BindingGeneration.Models;
using Cake.Core.IO;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Build.Targets.GenerateBindings.PostProcess;

/// <summary>Finds the scalar slots that a family's roster gives an enum, and refuses a roster that no longer fits the output.</summary>
internal sealed class EnumSlotEdits(IReadOnlyList<SyntaxNode> declarations, BindingGenerationConfig profile)
{
    private readonly Dictionary<TypeSyntax, SyntaxToken> _edits = [];
    private readonly Dictionary<FieldDeclarationSyntax, SyntaxToken> _fields = [];
    private readonly List<string> _errors = [];

    /// <summary>Fields that cannot take the enum themselves: C stores a smaller integer, or an array.</summary>
    public IReadOnlyDictionary<FieldDeclarationSyntax, SyntaxToken> Fields => _fields;

    public IReadOnlyDictionary<TypeSyntax, SyntaxToken> Find()
    {
        var symbols = new HashSet<string>(StringComparer.Ordinal);

        foreach (var entry in profile.EnumTyping)
        {
            if (entry is null)
            {
                _errors.Add($"enum-typing: {profile.FamilyId}: roster entry is required.");
                continue;
            }

            var label = $"enum-typing: {profile.FamilyId} {entry.Symbol}";

            if (!symbols.Add(entry.Symbol))
            {
                _errors.Add($"{label}: symbol is listed twice.");
                continue;
            }

            if (entry.Slots is not { Count: > 0 })
            {
                _errors.Add($"{label}: at least one slot is required.");
                continue;
            }

            var owners = declarations
                .Where(node => MatchesOwner(node, entry.Symbol) && HeaderMatches(node, entry.SourceHeader))
                .ToList();

            if (owners.Count != 1)
            {
                _errors.Add($"{label}: expected one generated symbol in '{entry.SourceHeader}'.");
                continue;
            }

            FindSlots(entry, owners[0], label);

            // A variadic function has a public method over a private import, and the number goes from one to the other.
            var import = entry.Symbol + StripVarargsRewriter.ImportSuffix;

            foreach (var method in declarations.OfType<MethodDeclarationSyntax>().Where(method => method.Identifier.ValueText == import))
            {
                FindSlots(entry, method, label);
            }
        }

        if (_errors.Count != 0)
        {
            throw new InvalidOperationException(string.Join('\n', _errors));
        }

        return _edits;
    }

    private void FindSlots(EnumTypingEntry entry, SyntaxNode owner, string label)
    {
        var slots = new HashSet<string>(StringComparer.Ordinal);

        foreach (var slot in entry.Slots)
        {
            if (slot is null)
            {
                _errors.Add($"{label}: slot entry is required.");
                continue;
            }

            var slotLabel = $"{label}.{slot.Slot}";

            if (!slots.Add(slot.Slot))
            {
                _errors.Add($"{slotLabel}: slot is listed twice.");
                continue;
            }

            if (string.IsNullOrWhiteSpace(slot.Enum))
            {
                _errors.Add($"{slotLabel}: enum is required.");
                continue;
            }

            var enums = declarations
                .OfType<EnumDeclarationSyntax>()
                .Where(node => node.Identifier.ValueText == slot.Enum && node.Modifiers.Any(SyntaxKind.PublicKeyword) && !node.ContainsDiagnostics &&
                    IsInNamespace(node) && HeaderMatches(node, slot.EnumHeader))
                .ToList();

            if (enums.Count != 1)
            {
                _errors.Add($"{slotLabel}: expected one generated enum '{slot.Enum}' in '{slot.EnumHeader}'.");
                continue;
            }

            var type = FindType(owner, slot.Slot);

            if (type is null)
            {
                _errors.Add($"{slotLabel}: generated slot was not found.");
                continue;
            }

            var targetEnum = enums[0];

            if (type is IdentifierNameSyntax name && name.Identifier.ValueText == targetEnum.Identifier.ValueText)
            {
                _errors.Add($"{slotLabel}: slot already has type '{slot.Enum}'.");
                continue;
            }

            var nativeType = GetNativeTypeName(type);
            // A pointer that C fills with one value: the value takes the enum. An array and a const pointer say so in the C type.
            type = type is PointerTypeSyntax { ElementType: PredefinedTypeSyntax value } && nativeType is null or "Uint32 *" ? value : type;

            if (HasTheWidthOfLong(nativeType))
            {
                _errors.Add($"{slotLabel}: native type '{nativeType}' has a platform-dependent width.");
                continue;
            }

            var basis = EnumTyping.ResolveUnderlyingType(targetEnum).ToString();
            var oldType = type.ToString();

            if (type.Parent?.Parent is FieldDeclarationSyntax field && KeepsItsNumber(field, oldType, basis))
            {
                _fields.Add(field, targetEnum.Identifier.WithoutTrivia());
                continue;
            }

            if (Width(oldType) is not int width || width != Width(basis))
            {
                _errors.Add($"{slotLabel}: '{oldType}' and enum '{slot.Enum}' with underlying type '{basis}' do not have the same ABI width.");
                continue;
            }

            _edits.Add(type, targetEnum.Identifier.WithoutTrivia());
        }
    }

    /// <summary>C keeps the value in a smaller integer or in an array, and the storage has to stay what it is.</summary>
    private static bool KeepsItsNumber(FieldDeclarationSyntax field, string stored, string basis) =>
        field.Modifiers.Any(SyntaxKind.FixedKeyword) ? Width(stored) == Width(basis) : Width(stored) < Width(basis);

    private static bool HasTheWidthOfLong(string? nativeType) =>
        nativeType is not null && nativeType.IndexOfAny(['*', '&', '[', '(']) < 0 &&
        nativeType
            .Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries)
            .Where(token => token is not ("const" or "volatile" or "signed" or "unsigned" or "int"))
            .ToArray() is ["long"];

    private static bool HeaderMatches(SyntaxNode node, string? header) =>
        header is not null && header.EndsWith(".h", StringComparison.Ordinal) &&
        string.Equals(new FilePath(node.SyntaxTree.FilePath).GetFilename().FullPath, header[..^2] + ".g.cs", StringComparison.Ordinal);

    private bool IsInNamespace(SyntaxNode node) =>
        node.Parent is BaseNamespaceDeclarationSyntax { Parent: CompilationUnitSyntax } scope && scope.Name.ToString() == profile.ManagedNamespace;

    private bool MatchesOwner(SyntaxNode node, string symbol) => !node.ContainsDiagnostics && node switch
    {
        MethodDeclarationSyntax method => method.Identifier.ValueText == symbol &&
            method.Parent is ClassDeclarationSyntax container &&
            container.Identifier.ValueText == profile.PrimaryClassName &&
            IsInNamespace(container) &&
            method.Modifiers.Any(SyntaxKind.PublicKeyword) &&
            method.Modifiers.Any(SyntaxKind.StaticKeyword),
        StructDeclarationSyntax structure => structure.Identifier.ValueText == symbol &&
            structure.Modifiers.Any(SyntaxKind.PublicKeyword) && IsInNamespace(structure),
        _ => false,
    };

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
                !field.Modifiers.Any(SyntaxKind.ConstKeyword) &&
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
