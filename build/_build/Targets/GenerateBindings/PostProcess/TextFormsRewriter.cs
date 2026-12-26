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
/// Gives a function with text its managed forms under the C name: <c>string</c>, and <c>ReadOnlySpan&lt;byte&gt;</c> where C takes
/// UTF-8 and no NULL. The pointer form becomes <c>&lt;CName&gt;Ptr</c>.
/// </summary>
internal sealed class TextFormsRewriter(BindingGenerationConfig profile) : GeneratedCodeRewriter
{
    private const string Result = "return";
    private const string Utf8 = "utf8";
    private const string Utf8OrNull = "utf8?";
    private const string Latin1 = "latin1";

    /// <summary>A constant that is not text stops the generation in place of changing its bytes.</summary>
    private static readonly UTF8Encoding StrictUtf8 = new(encoderShouldEmitUTF8Identifier: false, throwOnInvalidBytes: true);

    private readonly HashSet<string> _raw = [with(StringComparer.Ordinal), .. profile.TextRaw.Values.SelectMany(names => names)];
    private readonly HashSet<string> _seen = [with(StringComparer.Ordinal)];
    private readonly HashSet<string> _pointerForms = [with(StringComparer.Ordinal)];
    private readonly HashSet<string> _otherFunctions = [with(StringComparer.Ordinal)];
    private readonly SortedSet<string> _errors = [with(StringComparer.Ordinal)];

    public static async Task ApplyAsync(GeneratedSyntaxFiles files, DirectoryPath directory, BindingGenerationConfig profile)
    {
        var rewriter = new TextFormsRewriter(profile);
        await files.RewriteAsync(directory, directory, rewriter);
        rewriter.ThrowOnErrors();
    }

    public override SyntaxNode? VisitClassDeclaration(ClassDeclarationSyntax node)
    {
        var visited = (ClassDeclarationSyntax)base.VisitClassDeclaration(node)!;
        var members = visited.Members.SelectMany(member => member is MethodDeclarationSyntax method ? Expand(method) : [member]).ToList();

        if (members.Count == visited.Members.Count)
        {
            return visited;
        }

        AnyChanges = true;

        // Generated code is outside the nullable context unless it enters it itself.
        var indentation = visited.GetLeadingTrivia().LastOrDefault(trivia => trivia.IsKind(SyntaxKind.WhitespaceTrivia)).ToString();
        return visited
            .WithMembers(SyntaxFactory.List(members))
            .WithLeadingTrivia(visited.GetLeadingTrivia().AddRange(SyntaxFactory.ParseLeadingTrivia($"#nullable enable\n{indentation}")))
            .WithTrailingTrivia(visited.GetTrailingTrivia().AddRange(SyntaxFactory.ParseLeadingTrivia($"{indentation}#nullable restore\n")));
    }

    /// <summary>A key is the same literal on every framework, so its bytes are the same too. The array form counted the zero at the end.</summary>
    public override SyntaxNode? VisitPropertyDeclaration(PropertyDeclarationSyntax node)
    {
        if (node.Type.ToString() != "ReadOnlySpan<byte>" || node.ExpressionBody?.Expression is not ArrayCreationExpressionSyntax { Initializer.Expressions: var elements })
        {
            return node;
        }

        var bytes = elements.Select(element => Convert.ToByte(((LiteralExpressionSyntax)element).Token.Value, CultureInfo.InvariantCulture)).ToArray();

        if (bytes is not [.. var text, 0])
        {
            return node;
        }

        AnyChanges = true;
        var literal = SyntaxFactory.ParseExpression(SymbolDisplay.FormatLiteral(StrictUtf8.GetString(text), quote: true) + "u8");
        return node.WithExpressionBody(node.ExpressionBody.WithExpression(literal));
    }

    /// <summary>A new function asks for a decision here, and an entry that no function matches is a leftover.</summary>
    public void ThrowOnErrors()
    {
        _errors.UnionWith(profile.TextForms.Keys
            .Concat(_raw)
            .Where(name => !_seen.Contains(name))
            .Select(name => $"no function with text is named '{name}'"));
        _errors.UnionWith(profile.TextForms.Keys.Where(_raw.Contains).Select(name => $"'{name}' stands in text_forms and in text_raw"));
        _errors.UnionWith(_pointerForms
            .Where(name => _seen.Contains(name) || _otherFunctions.Contains(name))
            .Select(name => $"the pointer form '{name}' has the name of a function"));

        if (_errors.Count > 0)
        {
            throw new InvalidOperationException($"text-forms: {profile.FamilyId}: {string.Join("; ", _errors)}.");
        }
    }

    private IEnumerable<MemberDeclarationSyntax> Expand(MethodDeclarationSyntax method)
    {
        var name = method.Identifier.ValueText;
        var slots = TextSlots(method).ToList();

        if (slots.Count == 0 || !method.Modifiers.Any(SyntaxKind.PublicKeyword))
        {
            _otherFunctions.Add(name);
            return [method];
        }

        _seen.Add(name);

        if (_raw.Contains(name))
        {
            return [method];
        }

        if (!profile.TextForms.TryGetValue(name, out var form) || !form.Keys.ToHashSet(StringComparer.Ordinal).SetEquals(slots))
        {
            _errors.Add($"'{name}' has text in {string.Join(" and ", slots)}: describe it in text_forms or name it in text_raw");
            return [method];
        }

        if (form.FirstOrDefault(slot => slot.Value is not (Utf8 or Utf8OrNull) && (slot.Value != Latin1 || slot.Key == Result)) is { Key: { } unknown } slot)
        {
            _errors.Add($"'{name}' has the unknown kind '{slot.Value}' for {unknown}");
            return [method];
        }

        if (method.ParameterList.Parameters.FirstOrDefault(parameter => IsText(parameter.Type, parameter.AttributeLists, "\"char *\"")) is { } writable)
        {
            _errors.Add($"'{name}' can write to {writable.Identifier.ValueText}, so it takes no text form");
            return [method];
        }

        _pointerForms.Add(name + "Ptr");
        var hasSpanForm = form.Any(entry => entry.Key != Result && entry.Value == Utf8);
        IEnumerable<MemberDeclarationSyntax> members = hasSpanForm
            ? [PointerForm(method), TextForm(method, form, spans: false).AddAttributeLists(Priority()), TextForm(method, form, spans: true)]
            : [PointerForm(method), TextForm(method, form, spans: false)];
        var forms = ClongDualDispatchRewriter.AttachReplacementTrivia(method, members.Select(member => member.NormalizeWhitespace()));

        // The platform of a function stands above it in a conditional block, and it holds for every form.
        return method.GetLeadingTrivia().Any(SyntaxKind.IfDirectiveTrivia)
            ? forms.Select((member, index) => index == 0 ? member : member.WithLeadingTrivia(method.GetLeadingTrivia().Insert(0, SyntaxFactory.EndOfLine("\n"))))
            : forms;
    }

    private static IEnumerable<string> TextSlots(MethodDeclarationSyntax method)
    {
        foreach (var parameter in method.ParameterList.Parameters.Where(parameter => IsText(parameter.Type, parameter.AttributeLists)))
        {
            yield return parameter.Identifier.ValueText;
        }

        if (IsText(method.ReturnType, method.AttributeLists.Where(list => list.Target?.Identifier.ValueText == Result)))
        {
            yield return Result;
        }
    }

    private static bool IsText(TypeSyntax? type, IEnumerable<AttributeListSyntax> attributes) =>
        IsText(type, attributes, "\"const char *\"") || IsText(type, attributes, "\"char *\"");

    private static bool IsText(TypeSyntax? type, IEnumerable<AttributeListSyntax> attributes, string nativeType) =>
        type?.ToString() == "byte*" && attributes
            .SelectMany(list => list.Attributes)
            .Any(attribute => attribute.ArgumentList?.Arguments[0].ToString() == nativeType);

    private static MethodDeclarationSyntax PointerForm(MethodDeclarationSyntax method)
    {
        var name = method.Identifier.ValueText;
        var import = method.AttributeLists
            .SelectMany(list => list.Attributes)
            .FirstOrDefault(attribute => attribute.Name.ToString() is "DllImport" or "LibraryImport");
        var renamed = import is null
            ? method
            : method.ReplaceNode(import, import.AddArgumentListArguments(SyntaxFactory
                .AttributeArgument(SyntaxFactory.LiteralExpression(SyntaxKind.StringLiteralExpression, SyntaxFactory.Literal(name)))
                .WithNameEquals(SyntaxFactory.NameEquals("EntryPoint"))));
        return renamed.WithIdentifier(SyntaxFactory.Identifier(name + "Ptr"));
    }

    private static MethodDeclarationSyntax TextForm(MethodDeclarationSyntax method, ImmutableDictionary<string, string> form, bool spans)
    {
        var name = method.Identifier.ValueText;
        var signature = new List<string>();
        var arguments = new List<string>();
        var locals = new StringBuilder();
        var pins = new StringBuilder();

        foreach (var parameter in method.ParameterList.Parameters)
        {
            var identifier = parameter.Identifier.Text;

            if (!form.TryGetValue(parameter.Identifier.ValueText, out var kind))
            {
                signature.Add(parameter.WithAttributeLists(default).ToString());
                arguments.Add(identifier);
                continue;
            }

            var local = parameter.Identifier.ValueText;
            var isSpan = spans && kind == Utf8;
            var text = isSpan || kind == Utf8OrNull ? identifier : $"{identifier} ?? throw new ArgumentNullException(nameof({identifier}))";
            signature.Add($"{ManagedType(kind, isSpan)} {identifier}");
            arguments.Add(local + "Pointer");
            locals.Append(CultureInfo.InvariantCulture,
                $"using var {local}Text = new NativeText({text}, stackalloc byte[NativeText.StackSize]{(kind == Latin1 ? ", latin1: true" : string.Empty)});\n");
            pins.Append(CultureInfo.InvariantCulture, $"fixed (byte* {local}Pointer = {local}Text)\n");
        }

        var call = $"{name}Ptr({string.Join(", ", arguments)})";
        var returnType = method.ReturnType.ToString();
        var statement = returnType == "void" ? $"{call};" : $"return {call};";

        if (form.TryGetValue(Result, out var resultKind))
        {
            // The test for null stands here and not in the helper. On x86, .NET 11.0.0 and 11.0.1 pass the argument of the
            // native call on instead of its result when nothing else uses the result (dotnet/runtime#137821).
            returnType = ManagedType(resultKind, isSpan: false);
            statement = $"var result = (nint){call};\nreturn result == 0 ? {(resultKind == Utf8 ? "string.Empty" : "null")} : NativeText.Read(result);";
        }

        var body = pins.Length == 0 ? statement : $"{locals}{pins}{{\n{statement}\n}}";
        return (MethodDeclarationSyntax)SyntaxFactory
            .ParseMemberDeclaration($"public static {returnType} {name}({string.Join(", ", signature)})\n{{\n{body}\n}}")!;
    }

    private static string ManagedType(string kind, bool isSpan) => (kind, isSpan) switch
    {
        (_, true) => "ReadOnlySpan<byte>",
        (Utf8OrNull, _) => "string?",
        _ => "string",
    };

    private static AttributeListSyntax Priority() => ((MethodDeclarationSyntax)SyntaxFactory
        .ParseMemberDeclaration("[System.Runtime.CompilerServices.OverloadResolutionPriority(1)] void M();")!)
        .AttributeLists[0];
}
