using Cake.Core.IO;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Build.Targets.GenerateBindings.PostProcess;

/// <param name="delegates">The callback types whose C name belongs to the delegate.</param>
internal sealed class CallbackFieldRewriter(IReadOnlyCollection<string> delegates) : CSharpSyntaxRewriter
{
    private readonly Dictionary<string, FunctionPointerTypeSyntax> _signatures = new([], StringComparer.Ordinal);
    private readonly List<StructDeclarationSyntax> _wrappers = [];

    public static async Task ApplyAsync(GeneratedSyntaxFiles files, DirectoryPath directory, IReadOnlyCollection<string> delegates)
    {
        var rewriter = new CallbackFieldRewriter(delegates);
        var declaredTypes = new HashSet<string>([], StringComparer.Ordinal);
        var rewrittenFiles = new List<(FilePath Path, SyntaxNode Root)>();

        foreach (var path in files.Enumerate(directory).Select(file => file.Path).OrderBy(path => path.FullPath, StringComparer.Ordinal))
        {
            var root = CSharpSyntaxTree.ParseText(await files.ReadAsync(path)).GetCompilationUnitRoot();
            declaredTypes.UnionWith(root.DescendantNodes().OfType<BaseTypeDeclarationSyntax>().Select(type => type.Identifier.ValueText));
            declaredTypes.UnionWith(root.DescendantNodes().OfType<DelegateDeclarationSyntax>().Select(type => type.Identifier.ValueText));
            var rewritten = rewriter.Visit(root);

            if (!ReferenceEquals(root, rewritten))
            {
                rewrittenFiles.Add((path, rewritten));
            }
        }

        if (rewriter._signatures.Keys.Order(StringComparer.Ordinal).FirstOrDefault(declaredTypes.Contains) is { } collision)
        {
            throw new InvalidOperationException($"callback-field: '{collision}' collides with a declared type.");
        }

        foreach (var (path, root) in rewrittenFiles)
        {
            await files.WriteAllTextLfAsync(path, root.ToFullString());
        }
    }

    public override SyntaxNode? VisitNamespaceDeclaration(NamespaceDeclarationSyntax node)
    {
        var visited = (NamespaceDeclarationSyntax)base.VisitNamespaceDeclaration(node)!;

        var result = _wrappers.Count == 0
            ? visited
            : visited.WithMembers(visited.Members.InsertRange(0, _wrappers.OrderBy(wrapper => wrapper.Identifier.ValueText, StringComparer.Ordinal)));
        _wrappers.Clear();
        return result;
    }

    public override SyntaxNode? VisitIndexerDeclaration(IndexerDeclarationSyntax node) =>
        BufferName(node) is { } name
            ? node.ReplaceNodes(node.DescendantNodes().OfType<FunctionPointerTypeSyntax>(),
                (original, _) => SyntaxFactory.IdentifierName(name).WithTriviaFrom(original))
            : node;

    public override SyntaxNode? VisitFieldDeclaration(FieldDeclarationSyntax node)
    {
        if (node.Parent is not StructDeclarationSyntax owner || node.Declaration.Type is not FunctionPointerTypeSyntax pointer)
        {
            return node;
        }

        var name = BufferName(node) ?? FieldName(owner, node);
        var signature = pointer.ToString();

        if (_signatures.TryGetValue(name, out var existing) && !existing.IsEquivalentTo(pointer))
        {
            var previous = existing.ToString();
            throw new InvalidOperationException($"callback-field: '{name}' has two signatures: {previous} and {signature}.");
        }

        if (_signatures.TryAdd(name, pointer))
        {
            var declaration = (StructDeclarationSyntax)SyntaxFactory.ParseMemberDeclaration(Wrapper(name, signature))!;
            _wrappers.Add(declaration.WithTrailingTrivia(SyntaxFactory.LineFeed, SyntaxFactory.LineFeed));
        }

        return node.WithDeclaration(node.Declaration.WithType(SyntaxFactory.IdentifierName(name).WithTriviaFrom(pointer)));
    }

    private string FieldName(StructDeclarationSyntax owner, FieldDeclarationSyntax field) =>
        NativeTypeName(field) is { } native && SyntaxFacts.IsValidIdentifier(native) && !delegates.Contains(native, StringComparer.Ordinal)
            ? native
            : $"{owner.Identifier.ValueText}_{field.Declaration.Variables.Single().Identifier.ValueText}";

    private static string? BufferName(SyntaxNode member)
    {
        if (member.Parent is not StructDeclarationSyntax { Parent: StructDeclarationSyntax owner } buffer)
        {
            return null;
        }

        var field = owner.Members.OfType<FieldDeclarationSyntax>().FirstOrDefault(candidate => candidate.Declaration.Type.ToString() == buffer.Identifier.ValueText);

        if (field is not null && NativeTypeName(field) is { } native && native.IndexOf('[', StringComparison.Ordinal) is > 0 and var bracket)
        {
            var typedef = native[..bracket];
            return SyntaxFacts.IsValidIdentifier(typedef) ? typedef : null;
        }

        return null;
    }

    private static string? NativeTypeName(FieldDeclarationSyntax field)
    {
        var native = field.AttributeLists
            .SelectMany(list => list.Attributes)
            .FirstOrDefault(attribute => attribute.Name.ToString() == "NativeTypeName");
        return native?.ArgumentList?.Arguments.FirstOrDefault()?.Expression is LiteralExpressionSyntax literal ? literal.Token.ValueText : null;
    }

    private static string Wrapper(string name, string pointer) => $$"""
            public readonly unsafe partial struct {{name}}
            {
                private readonly void* _value;

                public {{name}}({{pointer}} value) => _value = value;

                public {{pointer}} Value => ({{pointer}})_value;

                public static implicit operator {{name}}({{pointer}} value) => new {{name}}(value);

                public static implicit operator {{pointer}}({{name}} value) => value.Value;
            }
        """;
}
