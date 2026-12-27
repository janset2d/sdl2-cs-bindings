using System.Text.RegularExpressions;
using Cake.Core.IO;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Build.Targets.GenerateBindings.PostProcess;

/// <summary>
/// Writes the updated memory-safety rules of C# into the Modern sources: a member is unsafe to call when the caller hands over an address, or
/// when the call ends what a handle stands for. Everything else that the compiler asks about is safe.
/// </summary>
internal sealed partial class MemorySafetyRewriter(IReadOnlySet<string> unsafeNames, IReadOnlySet<string> handles) : GeneratedCodeRewriter
{
    private static readonly string[] LayoutArguments = ["LayoutKind.Explicit", "Size = ", "Pack = "];
    private static readonly SyntaxToken UnsafeToken = SyntaxFactory.Token(SyntaxKind.UnsafeKeyword).WithTrailingTrivia(SyntaxFactory.Space);
    private static readonly SyntaxToken SafeToken = SyntaxFactory.Identifier("safe").WithTrailingTrivia(SyntaxFactory.Space);

    public static async Task ApplyAsync(GeneratedSyntaxFiles files, DirectoryPath directory, IEnumerable<string> foreignHandles)
    {
        var roots = new List<SyntaxNode>();

        foreach (var file in files.Enumerate(directory))
        {
            roots.Add(await CSharpSyntaxTree.ParseText(await files.ReadAsync(file.Path)).GetRootAsync());
        }

        var handles = roots
            .SelectMany(root => root.DescendantNodes().OfType<StructDeclarationSyntax>())
            .Where(type => type.BaseList is not null && type.Modifiers.Any(SyntaxKind.ReadOnlyKeyword))
            .Select(type => type.Identifier.ValueText)
            .Concat(foreignHandles)
            .ToHashSet(StringComparer.Ordinal);
        var names = roots
            .SelectMany(root => root.DescendantNodes().OfType<MemberDeclarationSyntax>())
            .Where(member => IsUnsafe(member, handles) || MentionsPointer(member))
            .SelectMany(NamesOf)
            .ToHashSet(StringComparer.Ordinal);

        await files.RewriteAsync(directory, directory, new MemorySafetyRewriter(names, handles));
    }

    public override SyntaxNode? VisitClassDeclaration(ClassDeclarationSyntax node) => WithoutUnsafe((ClassDeclarationSyntax)base.VisitClassDeclaration(node)!);

    public override SyntaxNode? VisitStructDeclaration(StructDeclarationSyntax node)
    {
        var result = (StructDeclarationSyntax)base.VisitStructDeclaration(node)!;
        return WithoutUnsafe(HasExplicitLayout(node) ? result.WithMembers([.. result.Members.Select(MarkSafe)]) : result);
    }

    public override SyntaxNode? VisitDelegateDeclaration(DelegateDeclarationSyntax node) => WithoutUnsafe(node);

    public override SyntaxNode? VisitFieldDeclaration(FieldDeclarationSyntax node) => Mark(node);

    public override SyntaxNode? VisitConversionOperatorDeclaration(ConversionOperatorDeclarationSyntax node) => Rewrite(node);

    public override SyntaxNode? VisitConstructorDeclaration(ConstructorDeclarationSyntax node) => Rewrite(node);

    public override SyntaxNode? VisitMethodDeclaration(MethodDeclarationSyntax node)
    {
        var isImport = node.Body is null && node.ExpressionBody is null;
        return isImport && !IsUnsafe(node, handles) ? AddModifier(node, SafeToken) : Rewrite(node);
    }

    public override SyntaxNode? VisitPropertyDeclaration(PropertyDeclarationSyntax node)
    {
        var result = node.ExpressionBody is { } body && NeedsContext(body)
            ? node
                .WithIdentifier(node.Identifier.WithTrailingTrivia())
                .WithExpressionBody(null)
                .WithSemicolonToken(default)
                .WithAccessorList(Getter(body.Expression, IndentationOf(node)))
            : node.WithAccessorList(Accessors(node.AccessorList, IsAddress(node.Type, node.AttributeLists, node.Identifier.ValueText)));
        AnyChanges |= result != node;
        return result;
    }

    public override SyntaxNode? VisitIndexerDeclaration(IndexerDeclarationSyntax node)
    {
        var result = node.WithAccessorList(Accessors(node.AccessorList, isAddress: false));
        AnyChanges |= result != node;
        return result;
    }

    /// <summary>What the caller hands over points into memory. SDL only gives back what the header calls userdata, so any number is good there.</summary>
    private static bool IsAddress(TypeSyntax type, SyntaxList<AttributeListSyntax> attributes, string name)
    {
        if (IsPointer(type))
        {
            return true;
        }

        var native = attributes.SelectMany(list => list.Attributes).FirstOrDefault(attribute => attribute.Name.ToString() == "NativeTypeName")?.ArgumentList?.ToString();
        return type.ToString() == "nint" && name != "userdata" && native?.Contains('*', StringComparison.Ordinal) != false;
    }

    private static bool IsAddress(ParameterSyntax parameter) =>
        !parameter.Modifiers.Any(SyntaxKind.OutKeyword) && IsAddress(parameter.Type!, parameter.AttributeLists, parameter.Identifier.ValueText);

    private static bool IsUnsafe(MemberDeclarationSyntax member, IReadOnlySet<string> handles) => member switch
    {
        // SDL alone calls it.
        MethodDeclarationSyntax method when method.AttributeLists.ToString().Contains("UnmanagedCallersOnly", StringComparison.Ordinal) => false,
        MethodDeclarationSyntax method => method.ParameterList.Parameters.Any(IsAddress) || EndsHandle(method, handles),
        BaseMethodDeclarationSyntax method => method.ParameterList.Parameters.Any(IsAddress),
        FieldDeclarationSyntax field => !field.Modifiers.Any(modifier => modifier.Kind() is SyntaxKind.PrivateKeyword or SyntaxKind.StaticKeyword or SyntaxKind.FixedKeyword) &&
            IsAddress(field.Declaration.Type, field.AttributeLists, field.Declaration.Variables[0].Identifier.ValueText),
        _ => false,
    };

    /// <summary>The handle is all that the function takes and its name says that it goes, or a parameter says so.</summary>
    private static bool EndsHandle(MethodDeclarationSyntax method, IReadOnlySet<string> handles)
    {
        var parameters = method.ParameterList.Parameters.Where(parameter => !parameter.Modifiers.Any(SyntaxKind.OutKeyword)).ToArray();
        return parameters.Any(parameter => handles.Contains(parameter.Type!.ToString())) &&
            ((parameters.Length == 1 && EndOfHandle().IsMatch(method.Identifier.ValueText)) ||
                parameters.Any(parameter => parameter.Identifier.ValueText.StartsWith("free", StringComparison.Ordinal)));
    }

    /// <summary>The preview of the language without the rules, which .NET 10 compiles with, asks for a context for every pointer in a signature.</summary>
    private static bool MentionsPointer(MemberDeclarationSyntax member) => member switch
    {
        MethodDeclarationSyntax method => IsPointer(method.ReturnType) || method.ParameterList.Parameters.Any(parameter => IsPointer(parameter.Type!)),
        PropertyDeclarationSyntax property => IsPointer(property.Type),
        FieldDeclarationSyntax field => IsPointer(field.Declaration.Type),
        _ => false,
    };

    private static bool IsPointer(TypeSyntax type) => type.DescendantNodesAndSelf().Any(node => node is PointerTypeSyntax or FunctionPointerTypeSyntax);

    private static IEnumerable<string> NamesOf(MemberDeclarationSyntax member) => member switch
    {
        MethodDeclarationSyntax method => [method.Identifier.ValueText],
        ConstructorDeclarationSyntax constructor => [constructor.Identifier.ValueText],
        ConversionOperatorDeclarationSyntax { Type: IdentifierNameSyntax type } => [type.Identifier.ValueText],
        PropertyDeclarationSyntax property => [property.Identifier.ValueText],
        FieldDeclarationSyntax field => field.Declaration.Variables.Select(variable => variable.Identifier.ValueText),
        _ => [],
    };

    private static bool HasExplicitLayout(StructDeclarationSyntax node) =>
        node.AttributeLists.ToString() is var attributes &&
        LayoutArguments.Any(part => attributes.Contains(part, StringComparison.Ordinal));

    private MemberDeclarationSyntax MarkSafe(MemberDeclarationSyntax member) =>
        member is FieldDeclarationSyntax && !member.Modifiers.Any(modifier => modifier.Kind() is SyntaxKind.StaticKeyword or SyntaxKind.ConstKeyword or SyntaxKind.UnsafeKeyword)
            ? AddModifier(member, SafeToken)
            : member;

    private MemberDeclarationSyntax Mark(MemberDeclarationSyntax member) =>
        IsUnsafe(member, handles) && !member.Modifiers.Any(SyntaxKind.UnsafeKeyword) ? AddModifier(member, UnsafeToken) : member;

    private MemberDeclarationSyntax AddModifier(MemberDeclarationSyntax member, SyntaxToken modifier)
    {
        AnyChanges = true;
        var beforePartial = member.Modifiers.IndexOf(SyntaxKind.PartialKeyword) is var partial and >= 0 ? partial : member.Modifiers.Count;
        var beforeFixed = member.Modifiers.IndexOf(SyntaxKind.FixedKeyword) is var buffer and >= 0 ? buffer : beforePartial;
        return member.WithModifiers(member.Modifiers.Insert(beforeFixed, modifier));
    }

    private T WithoutUnsafe<T>(T type)
        where T : MemberDeclarationSyntax
    {
        var index = type.Modifiers.IndexOf(SyntaxKind.UnsafeKeyword);

        if (index < 0)
        {
            return type;
        }

        AnyChanges = true;
        return (T)type.WithModifiers(type.Modifiers.RemoveAt(index));
    }

    private MemberDeclarationSyntax Rewrite(BaseMethodDeclarationSyntax method)
    {
        var result = method;

        if (method.Body is { } block && NeedsContext(block))
        {
            result = method.WithBody(InContext(block));
        }
        else if (method.ExpressionBody is { } body && NeedsContext(body))
        {
            var returnsNothing = method is ConstructorDeclarationSyntax || (method is MethodDeclarationSyntax { ReturnType: var type } && type.ToString() == "void");
            result = method
                .WithExpressionBody(null)
                .WithSemicolonToken(default)
                .WithParameterList(method.ParameterList.WithTrailingTrivia())
                .WithBody(InContext(body.Expression, IndentationOf(method), returnsNothing ? string.Empty : "return "));
        }

        AnyChanges |= result != method;
        return Mark(result);
    }

    private AccessorListSyntax? Accessors(AccessorListSyntax? accessors, bool isAddress) =>
        accessors?.WithAccessors([.. accessors.Accessors.Select(accessor =>
        {
            var isSetter = accessor.IsKind(SyntaxKind.SetAccessorDeclaration);
            var result = accessor switch
            {
                { ExpressionBody: { } body } when NeedsContext(body) => accessor
                    .WithExpressionBody(null)
                    .WithSemicolonToken(default)
                    .WithKeyword(accessor.Keyword.WithTrailingTrivia())
                    .WithBody(InContext(body.Expression, IndentationOf(accessor), isSetter ? string.Empty : "return ")),
                { Body: { } block } when NeedsContext(block) => accessor.WithBody(InContext(block)),
                _ => accessor,
            };
            return isSetter && isAddress
                ? result.WithoutLeadingTrivia().WithModifiers([UnsafeToken]).WithLeadingTrivia(result.GetLeadingTrivia())
                : result;
        })]);

    private bool NeedsContext(SyntaxNode body) =>
        body.DescendantNodes().Any(node => node switch
        {
            PointerTypeSyntax or FunctionPointerTypeSyntax or ImplicitObjectCreationExpressionSyntax => true,
            _ when node.Kind() is SyntaxKind.PointerIndirectionExpression or SyntaxKind.PointerMemberAccessExpression => true,
            IdentifierNameSyntax name => name.Identifier.ValueText is "Unsafe" or "MemoryMarshal" || unsafeNames.Contains(name.Identifier.ValueText),
            _ => false,
        });

    private static BlockSyntax InContext(BlockSyntax block)
    {
        var indentation = IndentationOf(block);
        var statements = string.Concat(block.Statements.Select(statement => statement.ToFullString()));
        var inner = statements.Split('\n').Select(line => line.Length == 0 ? line : "    " + line);
        return Block(string.Join('\n', inner), indentation, block);
    }

    private static BlockSyntax InContext(ExpressionSyntax expression, string indentation, string keyword) =>
        Block($"{indentation}        {keyword}{expression.WithoutTrivia().ToFullString()};\n", indentation, null)
            .WithLeadingTrivia(SyntaxFactory.LineFeed, SyntaxFactory.Whitespace(indentation))
            .WithTrailingTrivia(SyntaxFactory.LineFeed);

    private static AccessorListSyntax Getter(ExpressionSyntax expression, string indentation)
    {
        var body = InContext(expression, indentation + "    ", "return ").ToFullString();
        var type = (TypeDeclarationSyntax)SyntaxFactory.ParseMemberDeclaration($"class C {{ int P\n{indentation}{{\n{indentation}    get{body}{indentation}}}\n}}")!;
        return ((PropertyDeclarationSyntax)type.Members[0]).AccessorList!.WithLeadingTrivia(SyntaxFactory.LineFeed, SyntaxFactory.Whitespace(indentation));
    }

    private static BlockSyntax Block(string statements, string indentation, BlockSyntax? original)
    {
        var text = $"{{\n{indentation}    unsafe\n{indentation}    {{\n{statements}{indentation}    }}\n{indentation}}}";
        var block = (BlockSyntax)SyntaxFactory.ParseStatement(text);
        return original is null ? block : block.WithTriviaFrom(original);
    }

    private static string IndentationOf(SyntaxNode node)
    {
        var depth = node.Ancestors().Count(parent => parent is BaseNamespaceDeclarationSyntax or BaseTypeDeclarationSyntax or BasePropertyDeclarationSyntax);
        return new string(' ', 4 * depth);
    }

    [GeneratedRegex("Destroy|Free|Close|Delete|Detach|WaitThread|_free_|_close$", RegexOptions.ExplicitCapture | RegexOptions.CultureInvariant, 1000)]
    private static partial Regex EndOfHandle();
}
