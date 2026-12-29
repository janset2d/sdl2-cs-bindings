using System.IO.Enumeration;
using Build.Data.BindingGeneration.Models;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Build.Targets.GenerateBindings.PostProcess;

/// <summary>Finds the numbers that a family's roster gives an enum, and refuses a roster that no longer fits the output.</summary>
internal sealed class EnumSlotEdits
{
    /// <summary>The slot of a result, as in <c>SDL_GetWindowFlags.return</c>.</summary>
    private const string Result = "return";

    private readonly BindingGenerationConfig _profile;
    private readonly List<(string Name, TypeSyntax Type)> _slots;
    private readonly Dictionary<TypeSyntax, SyntaxToken> _types = [];
    private readonly Dictionary<FieldDeclarationSyntax, SyntaxToken> _fields = [];
    private readonly List<string> _errors = [];

    public EnumSlotEdits(IReadOnlyList<SyntaxNode> declarations, BindingGenerationConfig profile)
    {
        _profile = profile;
        _slots = [.. declarations.Where(node => !node.ContainsDiagnostics).SelectMany(SlotsOf)];

        foreach (var (name, patterns) in profile.EnumTyping.OrderBy(entry => entry.Key, StringComparer.Ordinal))
        {
            if (patterns.Count == 0)
            {
                _errors.Add($"'{name}' names no parameter, result or field.");
                continue;
            }

            var enums = declarations
                .OfType<EnumDeclarationSyntax>()
                .Where(node => node.Identifier.ValueText == name && node.Modifiers.Any(SyntaxKind.PublicKeyword) && !node.ContainsDiagnostics && IsInNamespace(node))
                .ToList();

            if (enums.Count != 1)
            {
                _errors.Add($"expected one generated enum '{name}'.");
                continue;
            }

            foreach (var pattern in patterns)
            {
                GiveEnum(enums[0], pattern);
            }
        }

        if (_errors.Count != 0)
        {
            throw new InvalidOperationException(string.Join('\n', _errors.Select(error => $"enum-typing: {profile.FamilyId}: {error}")));
        }
    }

    /// <summary>The types that the enum replaces.</summary>
    public IReadOnlyDictionary<TypeSyntax, SyntaxToken> Types => _types;

    /// <summary>The fields that keep their number, because C stores a smaller one or an array.</summary>
    public IReadOnlyDictionary<FieldDeclarationSyntax, SyntaxToken> Fields => _fields;

    /// <summary>Whether an entry of the roster means this slot. A <c>*</c> stands for any part of the name.</summary>
    public static bool Fits(string pattern, string slot) => FileSystemName.MatchesSimpleExpression(pattern, slot, ignoreCase: false);

    private void GiveEnum(EnumDeclarationSyntax target, string pattern)
    {
        var fitting = _slots.Where(slot => Fits(pattern, slot.Name)).ToList();
        var open = fitting.Where(slot => slot.Type.ToString() != target.Identifier.ValueText).ToList();

        if (open.Count == 0)
        {
            _errors.Add(fitting.Count == 0
                ? $"'{pattern}' fits no parameter, result or field."
                : $"'{pattern}' already has the type '{target.Identifier.ValueText}'.");
        }

        foreach (var (name, type) in open)
        {
            GiveEnum(target, name, type);
        }
    }

    private void GiveEnum(EnumDeclarationSyntax target, string name, TypeSyntax type)
    {
        var nativeType = GetNativeTypeName(type);
        // A pointer that C fills with one value: the value takes the enum. An array and a const pointer say so in the C type.
        type = type is PointerTypeSyntax { ElementType: PredefinedTypeSyntax value } && nativeType is null or "Uint32 *" ? value : type;

        if (HasTheWidthOfLong(nativeType))
        {
            _errors.Add($"{name}: native type '{nativeType}' has a platform-dependent width.");
            return;
        }

        var token = target.Identifier.WithoutTrivia();
        var basis = EnumTyping.ResolveUnderlyingType(target).ToString();
        var stored = type.ToString();
        var field = type.Parent?.Parent as FieldDeclarationSyntax;
        var isArray = field is not null && field.Modifiers.Any(SyntaxKind.FixedKeyword);

        if (_profile.NamedGroups.ContainsKey(token.ValueText) && stored != basis)
        {
            _errors.Add($"{name}: '{stored}' must match the width and sign of '{token.ValueText}' ({basis}).");
        }
        else if (Width(stored) is not int width || width > Width(basis) || (width < Width(basis) && (field is null || isArray)))
        {
            _errors.Add($"{name}: '{stored}' and enum '{token.ValueText}' with underlying type '{basis}' do not have the same ABI width.");
        }
        else if (field is not null && (isArray || width < Width(basis)) ? !_fields.TryAdd(field, token) : !_types.TryAdd(type, token))
        {
            _errors.Add($"{name}: the roster names it twice.");
        }
    }

    private static bool HasTheWidthOfLong(string? nativeType) =>
        nativeType is not null && nativeType.IndexOfAny(['*', '&', '[', '(']) < 0 &&
        nativeType
            .Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries)
            .Where(token => token is not ("const" or "volatile" or "signed" or "unsigned" or "int"))
            .ToArray() is ["long"];

    private bool IsInNamespace(SyntaxNode node) =>
        node.Parent is BaseNamespaceDeclarationSyntax { Parent: CompilationUnitSyntax } scope && scope.Name.ToString() == _profile.ManagedNamespace;

    /// <summary>A private import counts as well, because the public method of a variadic function hands its number on to one.</summary>
    private IEnumerable<(string Name, TypeSyntax Type)> SlotsOf(SyntaxNode node) => node switch
    {
        MethodDeclarationSyntax { Parent: ClassDeclarationSyntax container } method when container.Identifier.ValueText == _profile.PrimaryClassName && IsInNamespace(container) =>
            method.ParameterList.Parameters
                .Where(parameter => parameter.Modifiers.Count == 0)
                .Select(parameter => ($"{method.Identifier.ValueText}.{parameter.Identifier.ValueText}", parameter.Type!))
                .Append(($"{method.Identifier.ValueText}.{Result}", method.ReturnType)),
        StructDeclarationSyntax record when record.Modifiers.Any(SyntaxKind.PublicKeyword) && IsInNamespace(record) =>
            record.Members
                .OfType<FieldDeclarationSyntax>()
                .Where(field => field.Modifiers.Any(SyntaxKind.PublicKeyword) && !field.Modifiers.Any(SyntaxKind.StaticKeyword) && !field.Modifiers.Any(SyntaxKind.ConstKeyword))
                .Select(field => ($"{record.Identifier.ValueText}.{field.Declaration.Variables[0].Identifier.ValueText}", field.Declaration.Type)),
        _ => [],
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
