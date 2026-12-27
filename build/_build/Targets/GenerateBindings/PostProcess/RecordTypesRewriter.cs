using System.Collections.Immutable;
using System.Globalization;
using System.Text;
using Build.Data.BindingGeneration.Models;
using Cake.Core.IO;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Build.Targets.GenerateBindings.PostProcess;

/// <summary>
/// Gives each record that SDL owns a struct over its address, <c>&lt;Record&gt;Ptr</c>, and puts it in the place of the pointer in the
/// functions. It has the size of the pointer, reads the fields where they are and converts to and from the pointer. It holds the address as
/// a number, because a span on .NET Framework takes no type with a pointer in it.
/// </summary>
/// <param name="profile">Its family declares the records.</param>
/// <param name="recordNames">The records of the family and of Core.</param>
internal sealed class RecordTypesRewriter(BindingGenerationConfig profile, IReadOnlySet<string> recordNames) : GeneratedCodeRewriter
{
    private const string Hidden = "hidden";
    private const string Text = "text";
    private const string Writable = "set";
    private const string Buffer = "[]";

    private readonly HashSet<string> _seen = [with(StringComparer.Ordinal)];
    private readonly SortedSet<string> _errors = [with(StringComparer.Ordinal)];

    public static async Task ApplyAsync(GeneratedSyntaxFiles files, DirectoryPath directory, BindingGenerationConfig profile, IReadOnlySet<string> recordNames)
    {
        await files.RewriteAsync(directory, directory, new RecordTextsRewriter(profile));

        if (recordNames.Count == 0)
        {
            return;
        }

        var rewriter = new RecordTypesRewriter(profile, recordNames);
        await files.RewriteAsync(directory, directory, rewriter);
        rewriter.ThrowOnErrors();
    }

    public void ThrowOnErrors()
    {
        _errors.UnionWith(profile.Records.Keys.Where(name => !_seen.Contains(name)).Select(name => $"no record is named '{name}'"));

        if (_errors.Count > 0)
        {
            throw new InvalidOperationException($"record-types: {profile.FamilyId}: {string.Join("; ", _errors)}.");
        }
    }

    public override SyntaxNode? VisitNamespaceDeclaration(NamespaceDeclarationSyntax node)
    {
        var visited = (NamespaceDeclarationSyntax)base.VisitNamespaceDeclaration(node)!;
        var members = visited.Members
            .SelectMany(member => member is StructDeclarationSyntax record && profile.Records.TryGetValue(record.Identifier.ValueText, out var fields)
                ? [member, RecordType(record, fields)]
                : new[] { member })
            .ToList();

        if (members.Count == visited.Members.Count)
        {
            return visited;
        }

        AnyChanges = true;
        return visited.WithMembers(SyntaxFactory.List(members));
    }

    /// <summary>A record keeps its own pointers: its layout is the one of C, and its type reads them.</summary>
    public override SyntaxNode? VisitStructDeclaration(StructDeclarationSyntax node) => node;

    public override SyntaxNode? VisitMethodDeclaration(MethodDeclarationSyntax node)
    {
        var parameters = node.ParameterList.Parameters.Select(parameter => parameter.WithType(Replace(parameter.Type!)));
        var separators = node.ParameterList.Parameters.GetSeparators();
        return node
            .WithReturnType(Replace(node.ReturnType))
            .WithParameterList(node.ParameterList.WithParameters(SyntaxFactory.SeparatedList(parameters, separators)));
    }

    private TypeSyntax Replace(TypeSyntax type)
    {
        switch (type)
        {
            case PointerTypeSyntax { ElementType: IdentifierNameSyntax record } when recordNames.Contains(record.Identifier.ValueText):
                AnyChanges = true;
                return SyntaxFactory.IdentifierName(TypeName(record.Identifier.ValueText)).WithTriviaFrom(type);
            case PointerTypeSyntax { ElementType: PointerTypeSyntax inner } outer:
                return outer.WithElementType(Replace(inner));
            default:
                return type;
        }
    }

    /// <summary>The name of a field as a part of the name of a method, as in <c>GetFilename</c>.</summary>
    internal static string Capitalized(string field) =>
        string.Concat(field.TrimStart('@').Split('_').Select(word => char.ToUpperInvariant(word[0]) + word[1..]));

    private static string TypeName(string record) => record + "Ptr";

    private MemberDeclarationSyntax RecordType(StructDeclarationSyntax record, ImmutableDictionary<string, string> fields)
    {
        var name = record.Identifier.ValueText;
        var type = TypeName(name);
        var members = new StringBuilder();
        var declared = Fields(record).ToList();
        _seen.Add(name);

        foreach (var field in declared)
        {
            AppendMember(members, name, field, fields.GetValueOrDefault(field.Name.TrimStart('@')));
        }

        var lengths = fields.Values.Select(kind => FriendlyFormKind.Parse(kind).Length).Where(length => length.Length > 0);
        _errors.UnionWith(fields.Keys
            .Concat(lengths)
            .Except(declared.Select(field => field.Name.TrimStart('@')), StringComparer.Ordinal)
            .Select(field => $"'{name}' has no field '{field}'"));

        var source = $$"""
            [StructLayout(LayoutKind.Sequential)]
            public readonly unsafe partial struct {{type}} : IEquatable<{{type}}>
            {
                private readonly nint _value;

                public {{type}}({{name}}* value) => _value = (nint)value;

                public static {{type}} Null => default;

                public {{name}}* Value => ({{name}}*)_value;

                public bool IsNull => _value == 0;

                public bool IsNotNull => _value != 0;

            {{members}}    public bool Equals({{type}} other) => _value == other._value;

                public override bool Equals(object? obj) => obj is {{type}} other && Equals(other);

                public override int GetHashCode() => _value.GetHashCode();

                public static bool operator ==({{type}} left, {{type}} right) => left.Equals(right);

                public static bool operator !=({{type}} left, {{type}} right) => !left.Equals(right);

                public static implicit operator {{type}}({{name}}* value) => new {{type}}(value);

                public static implicit operator {{name}}*({{type}} value) => value.Value;

                public static explicit operator {{type}}(nint value) => new {{type}}(({{name}}*)value);

                public static explicit operator nint({{type}} value) => value._value;
            }
            """;
        var indented = string.Join('\n', source.ReplaceLineEndings("\n").Split('\n').Select(line => line.Length == 0 ? line : "    " + line));
        return SyntaxFactory.ParseMemberDeclaration(indented)!
            .WithLeadingTrivia(SyntaxFactory.ParseLeadingTrivia("\n    #nullable enable\n    "))
            .WithTrailingTrivia(SyntaxFactory.ParseTrailingTrivia("\n").AddRange(SyntaxFactory.ParseLeadingTrivia("    #nullable restore\n")));
    }

    private static IEnumerable<(string Name, TypeSyntax Type, string NativeType)> Fields(StructDeclarationSyntax record)
    {
        foreach (var member in record.Members.Where(member => member.Modifiers.Any(SyntaxKind.PublicKeyword)))
        {
            if (member is FieldDeclarationSyntax field)
            {
                var nativeType = field.Modifiers.Any(SyntaxKind.FixedKeyword) ? Buffer : FriendlyFormsRewriter.NativeType(field.AttributeLists);
                yield return (field.Declaration.Variables.Single().Identifier.Text, field.Declaration.Type, nativeType);
            }
            else if (member is PropertyDeclarationSyntax property)
            {
                yield return (property.Identifier.Text, property.Type, FriendlyFormsRewriter.NativeType(property.AttributeLists));
            }
        }
    }

    private void AppendMember(StringBuilder members, string record, (string Name, TypeSyntax Type, string NativeType) field, string? kind)
    {
        var value = $"Value->{field.Name}";
        var type = field.Type.ToString();
        var readType = Replace(field.Type);
        var span = FriendlyFormKind.Parse(kind ?? string.Empty);

        if (kind == Hidden)
        {
            return;
        }

        if (span is { Name: Text, Length.Length: 0 } && field.NativeType is "const char *" or "char *")
        {
            var reader = $"Get{Capitalized(field.Name)}()";
            Line(members, $"public ReadOnlySpan<byte> {field.Name} => new ReadOnlySpan<byte>({value}, NativeText.Length((nint){value}));");
            Line(members, span.TakesNull
                ? $"public string? {reader} => {value} == null ? null : NativeText.Read((nint){value});"
                : $"public string {reader} => {value} == null ? string.Empty : NativeText.Read((nint){value});");
        }
        else if (span.Name is FriendlyFormKind.ReadOnlySpan or FriendlyFormKind.Span && span.Length.Length > 0 && field.Type is PointerTypeSyntax many)
        {
            var element = Replace(many.ElementType).ToString();
            var length = $"checked((int)Value->{span.Length})";
            Line(members, $"public {span.Name}<{element}> {field.Name} => new {span.Name}<{element}>({value}, {length});");
        }
        else if (readType is PointerTypeSyntax || field.NativeType == Buffer || kind is not (null or Writable))
        {
            _errors.Add($"'{record}.{field.Name}' of type {type} takes no '{kind}': name it {Hidden}, {Text} or a span with its length");
        }
        else
        {
            var result = readType.ToString();
            var property = $"public {result} {field.Name}";
            Line(members, kind == Writable ? $"{property}\n    {{\n        get => {value};\n        set => {value} = value;\n    }}" : $"{property} => {value};");
        }
    }

    private static void Line(StringBuilder members, string member) => members.Append(CultureInfo.InvariantCulture, $"    {member}\n\n");
}
