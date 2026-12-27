using Build.Data.BindingGeneration.Models;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Build.Targets.GenerateBindings.PostProcess;

/// <summary>
/// Lets a record that the caller owns, such as an event, read its texts and arrays without unsafe. The C type says what a field is: a
/// <c>char[]</c> lies in the record, a <c>const char *</c> belongs to somebody else, and a <c>char *</c> is for the caller to free.
/// </summary>
internal sealed class RecordTextsRewriter(BindingGenerationConfig profile) : GeneratedCodeRewriter
{
    public override SyntaxNode? VisitStructDeclaration(StructDeclarationSyntax node)
    {
        if (profile.Records.ContainsKey(node.Identifier.ValueText))
        {
            return node;
        }

        var members = node.Members.SelectMany(member => member is FieldDeclarationSyntax field ? Expand(field) : [member]).ToList();

        if (members.Count == node.Members.Count)
        {
            return node;
        }

        AnyChanges = true;
        return FriendlyFormsRewriter.InNullableContext(node.WithMembers(SyntaxFactory.List(members)));
    }

    private static IEnumerable<MemberDeclarationSyntax> Expand(FieldDeclarationSyntax field)
    {
        var nativeType = FriendlyFormsRewriter.NativeType(field.AttributeLists);
        var type = field.Declaration.Type.ToString();
        var variable = field.Declaration.Variables[0];

        if (nativeType is "char *" or "const char *")
        {
            return [field, .. TextBehindPointer(variable.Identifier.Text, isOwned: nativeType == "char *")];
        }

        if (nativeType.StartsWith("char[", StringComparison.Ordinal))
        {
            return [field, .. TextInRecord(variable.Identifier.Text, variable.ArgumentList!.Arguments[0].ToString())];
        }

        // Bytes that are no text are padding.
        return field.Modifiers.Any(SyntaxKind.FixedKeyword) && type != "byte" ? FixedBufferRewriter.WithIndexer(field, type) : [field];
    }

    private static IEnumerable<MemberDeclarationSyntax> TextBehindPointer(string field, bool isOwned)
    {
        var name = RecordTypesRewriter.Capitalized(field);
        yield return Member($"Copies <c>{field}</c> into a string. NULL stays <see langword=\"null\"/>.",
            $"public readonly string? Get{name}() => {field} == null ? null : NativeText.Read((nint){field});");
        yield return Member($"The UTF-8 bytes of <c>{field}</c> where they are, without a copy. That memory has to stay alive and in its place. NULL has none.",
            $"public readonly ReadOnlySpan<byte> Get{name}Bytes() => new ReadOnlySpan<byte>({field}, NativeText.Length((nint){field}));");

        if (isOwned)
        {
            yield return Member($"Frees <c>{field}</c> with <c>SDL_free</c> and sets it to NULL. Only the program that took the record from SDL may do this, once. " +
                "A copy and a readonly variable keep the old address.",
                $"public void Free{name}() {{ SDL.SDL_free((nint){field}); {field} = null; }}");
        }
    }

    /// <summary>The record can move, so its bytes are copied and not handed out as a span.</summary>
    private static IEnumerable<MemberDeclarationSyntax> TextInRecord(string field, string size)
    {
        var name = RecordTypesRewriter.Capitalized(field);
        var bytes = $"fixed (byte* first = {field}) {{ var length = NativeText.Length(new ReadOnlySpan<byte>(first, {size}));";
        yield return Member($"Copies <c>{field}</c> into a string.",
            $"public readonly string Get{name}() {{ {bytes} return System.Text.Encoding.UTF8.GetString(first, length); }} }}");
        yield return Member($"Copies the UTF-8 bytes of <c>{field}</c> and returns how many, at most {size}. A target without room for them is refused.",
            $"public readonly int Get{name}Bytes(Span<byte> target) {{ {bytes} new ReadOnlySpan<byte>(first, length).CopyTo(target); return length; }} }}");
    }

    private static MemberDeclarationSyntax Member(string summary, string source)
    {
        var code = SyntaxFactory.ParseMemberDeclaration(source)!.NormalizeWhitespace().ToFullString().ReplaceLineEndings("\n        ");
        return SyntaxFactory.ParseMemberDeclaration($"\n        /// <summary>{summary}</summary>\n        {code}\n")!;
    }
}
