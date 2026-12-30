using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Build.Targets.GenerateBindings.PostProcess;

/// <summary>
/// Replaces the native SDL_bool enum with an int-sized struct whose every nonzero value is true and whose
/// equality compares that meaning. The struct-layout pass adds its sequential layout.
/// The emitted Equals(object obj) deliberately has no nullable annotation: generated files have no nullable
/// directive, and adding the annotation would produce CS8669.
/// </summary>
internal sealed class SdlBoolStructRewriter : GeneratedCodeRewriter
{
    private const string NativeName = "SDL_bool";

    private const string StructText = """
        public readonly partial struct SDL_bool : System.IEquatable<SDL_bool>
            {
                private readonly int _value;
                public SDL_bool(int value) { _value = value; }
                public static SDL_bool SDL_FALSE => default;
                public static SDL_bool SDL_TRUE => new(1);
                public bool Equals(SDL_bool other) => (_value != 0) == (other._value != 0);
                public override bool Equals(object obj) => obj is SDL_bool other && Equals(other);
                public override int GetHashCode() => _value != 0 ? 1 : 0;
                public override string ToString() => _value != 0 ? nameof(SDL_TRUE) : nameof(SDL_FALSE);
                public static bool operator ==(SDL_bool left, SDL_bool right) => left.Equals(right);
                public static bool operator !=(SDL_bool left, SDL_bool right) => !left.Equals(right);
                public static implicit operator bool(SDL_bool value) => value._value != 0;
                public static implicit operator SDL_bool(bool value) => value ? SDL_TRUE : SDL_FALSE;
            }
        """;

    public override SyntaxNode? VisitEnumDeclaration(EnumDeclarationSyntax node)
    {
        if (node.Identifier.ValueText != NativeName)
        {
            return node;
        }

        if (!HasNativeShape(node))
        {
            var found = string.Join(' ', node.ToString().Split(default(char[]), StringSplitOptions.RemoveEmptyEntries));
            throw new InvalidOperationException(
                $"bool-struct: {NativeName} must be an int enum with exactly SDL_FALSE = 0 and SDL_TRUE = 1; found '{found}'.");
        }

        AnyChanges = true;
        return SyntaxFactory.ParseMemberDeclaration(StructText)!
            .WithLeadingTrivia(node.GetLeadingTrivia())
            .WithTrailingTrivia(node.GetTrailingTrivia());
    }

    private static bool HasNativeShape(EnumDeclarationSyntax node)
    {
        var members = node.Members
            .Select(member => member.Identifier.ValueText + "=" + member.EqualsValue?.Value.ToString())
            .ToArray();

        return node.BaseList is null
            && node.AttributeLists.Count == 0
            && members.SequenceEqual(["SDL_FALSE=0", "SDL_TRUE=1"], StringComparer.Ordinal);
    }
}
