using Cake.Core.IO;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Build.Targets.GenerateBindings.PostProcess;

/// <summary>Maps each variadic import to a public preformatted UTF-8 method over a private fixed-prefix import.</summary>
internal sealed class StripVarargsRewriter(IEnumerable<string> preformattedFunctions) : CSharpSyntaxRewriter
{
    private readonly HashSet<string> _preformatted = new(preformattedFunctions, StringComparer.Ordinal);

    public bool AnyChanges { get; private set; }

    public ISet<string> Mapped { get; } = new HashSet<string>(StringComparer.Ordinal);

    public void Reset() => AnyChanges = false;

    public static async Task ApplyAsync(GeneratedSyntaxFiles files, DirectoryPath directory, IReadOnlyList<string> preformattedFunctions)
    {
        var rewriter = new StripVarargsRewriter(preformattedFunctions);
        await files.RewriteAsync(directory, directory, rewriter, () => rewriter.AnyChanges, rewriter.Reset);

        if (preformattedFunctions.Except(rewriter.Mapped, StringComparer.Ordinal).Order(StringComparer.Ordinal).ToList() is { Count: > 0 } missing)
        {
            throw new InvalidOperationException($"strip-varargs: preformatted_functions not found as variadics: {string.Join(", ", missing)}.");
        }
    }

    public override SyntaxNode? VisitClassDeclaration(ClassDeclarationSyntax node)
    {
        var members = new List<MemberDeclarationSyntax>();
        var changed = false;

        foreach (var member in node.Members)
        {
            if (member is MethodDeclarationSyntax method && ArgListIndex(method) >= 0)
            {
                members.AddRange(ClongDualDispatchRewriter.AttachReplacementTrivia(method, Map(method)));
                changed = true;
            }
            else
            {
                members.Add(member);
            }
        }

        if (!changed)
        {
            return node;
        }

        AnyChanges = true;
        return node.WithMembers(SyntaxFactory.List(members));
    }

    private IEnumerable<MemberDeclarationSyntax> Map(MethodDeclarationSyntax method)
    {
        var name = method.Identifier.ValueText;

        if (!_preformatted.Contains(name))
        {
            throw new InvalidOperationException($"strip-varargs: variadic '{name}' has no preformatted contract; exclude it or add it to preformatted_functions.");
        }

        var parameters = method.ParameterList.Parameters.RemoveAt(ArgListIndex(method));

        if (parameters.Count == 0 || parameters[^1].Type?.ToString() != "byte*")
        {
            throw new InvalidOperationException($"strip-varargs: '{name}' must end its fixed prefix with a byte* format.");
        }

        var format = parameters[^1].Identifier.ValueText;
        var prefix = parameters.RemoveAt(parameters.Count - 1);
        var managedParameters = string.Join(", ", prefix.Select(p => p.WithAttributeLists(default).ToString()).Append("string message"));
        var arguments = string.Join(", ", prefix.Select(p => p.Identifier.ValueText).Append(format));
        var isVoid = method.ReturnType is PredefinedTypeSyntax predefined && predefined.Keyword.IsKind(SyntaxKind.VoidKeyword);
        var call = isVoid ? $"{name}_FixedPrefix({arguments});" : $"return {name}_FixedPrefix({arguments});";
        Mapped.Add(name);

        var returnType = method.ReturnType.ToString();

        yield return SyntaxFactory.ParseMemberDeclaration($$"""
            public static {{returnType}} {{name}}({{managedParameters}})
            {
                if (message is null)
                    throw new System.ArgumentNullException(nameof(message));
                if (message.IndexOf('\0') >= 0)
                    throw new System.ArgumentException("The message contains an embedded NUL character.", nameof(message));
                byte[] text = System.Text.Encoding.UTF8.GetBytes(message.Replace("%", "%%") + "\0");
                fixed (byte* {{format}} = text)
                {
                    {{call}}
                }
            }
            """)!
            .NormalizeWhitespace();

        var library = method.AttributeLists
            .SelectMany(list => list.Attributes)
            .First(attribute => attribute.Name.ToString() == "DllImport")
            .ArgumentList!
            .Arguments[0]
            .ToString();
        var importAttribute = SyntaxFactory.AttributeList(SyntaxFactory.SingletonSeparatedList(SyntaxFactory
            .Attribute(SyntaxFactory.ParseName("DllImport"))
            .WithArgumentList(SyntaxFactory.ParseAttributeArgumentList(
                $"({library}, EntryPoint = \"{name}\", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)"))));
        var attributes = method.AttributeLists.Select(list => list.Attributes.Any(a => a.Name.ToString() == "DllImport") ? importAttribute : list);
        var import = method
            .WithIdentifier(SyntaxFactory.Identifier(name + "_FixedPrefix"))
            .WithModifiers(SyntaxFactory.TokenList(
                SyntaxFactory.Token(SyntaxKind.PrivateKeyword),
                SyntaxFactory.Token(SyntaxKind.StaticKeyword),
                SyntaxFactory.Token(SyntaxKind.ExternKeyword)))
            .WithParameterList(method.ParameterList.WithParameters(parameters))
            .WithAttributeLists(SyntaxFactory.List(attributes));
        yield return import.NormalizeWhitespace();
    }

    private static int ArgListIndex(MethodDeclarationSyntax method)
    {
        var parameters = method.ParameterList.Parameters;

        for (var i = 0; i < parameters.Count; i++)
        {
            if (parameters[i].Identifier.IsKind(SyntaxKind.ArgListKeyword) || parameters[i].Identifier.Text == "__arglist")
            {
                return i;
            }
        }

        return -1;
    }
}
