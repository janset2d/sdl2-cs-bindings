using Build.Data.BindingGeneration.Models;
using Cake.Core.IO;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Build.Targets.GenerateBindings.PostProcess;

/// <summary>
/// Lets a record that the caller owns, such as an event, read its texts and its arrays of numbers without unsafe. The fields stay: a text gets
/// a method for the string and one for the bytes, and an array of numbers an indexer.
/// </summary>
internal sealed class RecordTextsRewriter(BindingGenerationConfig profile) : GeneratedCodeRewriter
{
    private const string Text = "text";

    private readonly HashSet<string> _seen = [with(StringComparer.Ordinal)];
    private readonly SortedSet<string> _errors = [with(StringComparer.Ordinal)];

    public static async Task ApplyAsync(GeneratedSyntaxFiles files, DirectoryPath directory, BindingGenerationConfig profile)
    {
        var rewriter = new RecordTextsRewriter(profile);
        await files.RewriteAsync(directory, directory, rewriter);
        rewriter.ThrowOnErrors();
    }

    public override SyntaxNode? VisitStructDeclaration(StructDeclarationSyntax node)
    {
        var record = node.Identifier.ValueText;
        var members = new List<MemberDeclarationSyntax>();

        foreach (var member in node.Members)
        {
            if (member is not FieldDeclarationSyntax field || profile.Records.ContainsKey(record))
            {
                members.Add(member);
                continue;
            }

            var isArray = field.Modifiers.Any(SyntaxKind.FixedKeyword);

            if (isArray && field.Declaration.Type.ToString() != "byte")
            {
                members.AddRange(FixedBufferRewriter.WithIndexer(field, field.Declaration.Type.ToString()));
                continue;
            }

            members.Add(field);

            if (FriendlyFormsRewriter.NativeType(field.AttributeLists) is "char *" or "const char *" or ['c', 'h', 'a', 'r', '[', ..])
            {
                members.AddRange(Readers(record, field.Declaration.Variables.Single(), isArray));
            }
        }

        if (members.Count == node.Members.Count)
        {
            return node;
        }

        AnyChanges = true;
        return node.WithMembers(SyntaxFactory.List(members));
    }

    private void ThrowOnErrors()
    {
        _errors.UnionWith(profile.RecordTexts
            .SelectMany(record => record.Value.Keys.Select(field => $"{record.Key}.{field}"))
            .Where(slot => !_seen.Contains(slot))
            .Select(slot => $"no text is named '{slot}'"));

        if (_errors.Count > 0)
        {
            throw new InvalidOperationException($"record-texts: {profile.FamilyId}: {string.Join("; ", _errors)}.");
        }
    }

    private List<MemberDeclarationSyntax> Readers(string record, VariableDeclaratorSyntax field, bool isArray)
    {
        var name = field.Identifier.ValueText;
        var word = char.ToUpperInvariant(name[0]) + name[1..];
        var decision = profile.RecordTexts.GetValueOrDefault(record)?.GetValueOrDefault(name);
        var kind = FriendlyFormKind.Parse(decision ?? string.Empty);
        _seen.Add($"{record}.{name}");

        if (kind.Name is not (Text or FriendlyFormKind.Freed or FriendlyFormKind.Pointer) || (isArray && decision != Text))
        {
            _errors.Add($"'{record}.{name}' is a text and takes no '{decision}': describe it in record_texts");
            return [];
        }

        if (kind.Name == FriendlyFormKind.Pointer)
        {
            return [];
        }

        if (isArray)
        {
            var length = field.ArgumentList!.Arguments.Single().ToString();
            var bytes = $"var bytes = new ReadOnlySpan<byte>(first, {length}); var length = NativeText.Length(bytes);";
            var read = "return System.Text.Encoding.UTF8.GetString(first, length);";
            var copy = "bytes.Slice(0, length).CopyTo(target); return length;";
            return [
                Member($"public readonly string Get{word}() {{ fixed (byte* first = {name}) {{ {bytes} {read} }} }}"),
                Member($"public readonly int Get{word}Bytes(Span<byte> target) {{ fixed (byte* first = {name}) {{ {bytes} {copy} }} }}"),
            ];
        }

        var (type, none) = kind.TakesNull ? ("string?", "null") : ("string", "string.Empty");
        List<MemberDeclarationSyntax> readers = [
            Member($"public readonly {type} Get{word}() => {name} == null ? {none} : NativeText.Read((nint){name});"),
            Member($"public readonly ReadOnlySpan<byte> Get{word}Bytes() => new ReadOnlySpan<byte>({name}, NativeText.Length((nint){name}));"),
        ];

        if (kind.Name == FriendlyFormKind.Freed)
        {
            readers.Add(Member($"public void Free{word}() {{ SDL.SDL_free((nint){name}); {name} = null; }}"));
        }

        return readers;
    }

    private static MemberDeclarationSyntax Member(string source)
    {
        var text = SyntaxFactory.ParseMemberDeclaration(source)!.NormalizeWhitespace().ToFullString().ReplaceLineEndings("\n");
        var indented = string.Join('\n', text.Split('\n').Select(line => "        " + line));
        var nullable = source.Contains("string?", StringComparison.Ordinal);
        return SyntaxFactory.ParseMemberDeclaration(indented)!
            .WithLeadingTrivia(SyntaxFactory.ParseLeadingTrivia(nullable ? "\n        #nullable enable\n        " : "\n        "))
            .WithTrailingTrivia(SyntaxFactory.ParseTrailingTrivia("\n").AddRange(SyntaxFactory.ParseLeadingTrivia(nullable ? "        #nullable restore\n" : string.Empty)));
    }
}
