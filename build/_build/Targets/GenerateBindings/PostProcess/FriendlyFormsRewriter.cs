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
/// Gives a function with text or with pointers its forms without them, under the C name: <c>string</c> and <c>ReadOnlySpan&lt;byte&gt;</c> for
/// text, <c>in</c>, <c>ref</c> and <c>out</c> for one value, a span for many and a nullable value where C takes NULL. The pointer form
/// becomes <c>&lt;CName&gt;Ptr</c> where a <c>null</c> would fit both.
/// </summary>
internal sealed class FriendlyFormsRewriter(BindingGenerationConfig profile) : GeneratedCodeRewriter
{
    private const string Result = FriendlyFormKind.Result;

    /// <summary>A constant that is not text stops the generation in place of changing its bytes.</summary>
    private static readonly UTF8Encoding StrictUtf8 = new(encoderShouldEmitUTF8Identifier: false, throwOnInvalidBytes: true);

    private readonly HashSet<string> _raw = [with(StringComparer.Ordinal), .. profile.RawForms.Values.SelectMany(names => names)];
    private readonly HashSet<string> _seen = [with(StringComparer.Ordinal)];
    private readonly HashSet<string> _pointerForms = [with(StringComparer.Ordinal)];
    private readonly HashSet<string> _otherFunctions = [with(StringComparer.Ordinal)];
    private readonly SortedSet<string> _errors = [with(StringComparer.Ordinal)];
    private readonly HashSet<(string Function, string Parameter)> _releases = [];
    private readonly List<((string Function, string Parameter) Release, string Error)> _releasesNamed = [];

    public static async Task ApplyAsync(GeneratedSyntaxFiles files, DirectoryPath directory, BindingGenerationConfig profile)
    {
        var rewriter = new FriendlyFormsRewriter(profile);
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
        return InNullableContext(visited.WithMembers(SyntaxFactory.List(members)));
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
        _errors.UnionWith(profile.FriendlyForms.Keys
            .Concat(_raw)
            .Where(name => !_seen.Contains(name))
            .Select(name => $"no function with text or a pointer is named '{name}'"));
        _errors.UnionWith(profile.FriendlyForms.Keys.Where(_raw.Contains).Select(name => $"'{name}' stands in friendly_forms and in raw_forms"));
        _errors.UnionWith(_pointerForms
            .Where(name => _seen.Contains(name) || _otherFunctions.Contains(name))
            .Select(name => $"the pointer form '{name}' has the name of a function"));

        _errors.UnionWith(_releasesNamed.Where(named => !_releases.Contains(named.Release)).Select(named => named.Error));

        if (_errors.Count > 0)
        {
            throw new InvalidOperationException($"friendly-forms: {profile.FamilyId}: {string.Join("; ", _errors)}.");
        }
    }

    private IEnumerable<MemberDeclarationSyntax> Expand(MethodDeclarationSyntax method)
    {
        var name = method.Identifier.ValueText;
        var slots = PointerSlots(method).ToList();

        NoteRelease(method);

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

        if (!profile.FriendlyForms.TryGetValue(name, out var kinds) || !kinds.Keys.ToHashSet(StringComparer.Ordinal).SetEquals(slots))
        {
            _errors.Add($"'{name}' has text or a pointer in {string.Join(" and ", slots)}: describe it in friendly_forms or name it in raw_forms");
            return [method];
        }

        var form = kinds.ToDictionary(slot => slot.Key, slot => FriendlyFormKind.Parse(slot.Value), StringComparer.Ordinal);

        if (slots.Find(slot => !Fits(method, slot, form)) is { } misfit)
        {
            _errors.Add($"'{name}' takes no '{kinds[misfit]}' for {misfit}");
            return [method];
        }

        // Only the end of the run knows every function of the family. SDL_free belongs to Core and always fits.
        _releasesNamed.AddRange(form.Where(slot => slot.Value.Free.Length > 0).Select(slot => NamedRelease(name, slot.Key, slot.Value, kinds[slot.Key])));

        // A keyword, a missing count or a span for a typed pointer tells two forms apart. Without one, a null fits both the pointer and what stands for it.
        var isDistinct = form.Values.Any(kind => kind.Name is FriendlyFormKind.Ref or FriendlyFormKind.Out || kind is { Length.Length: > 0, HasFixedLength: false }) ||
            method.ParameterList.Parameters.Any(parameter => parameter.Type is PointerTypeSyntax && form[parameter.Identifier.ValueText].IsPixels);
        var takesNull = form.Values.Any(kind => kind is { Name: FriendlyFormKind.In, TakesNull: true } || kind.HasFixedLength);
        var isRenamed = form.Values.Any(kind => kind.IsText || kind.Name == FriendlyFormKind.Value) || (takesNull && !isDistinct);
        var pointerName = isRenamed ? name + "Ptr" : name;
        var friendly = FriendlyForms(method, form, pointerName);

        // A file can be too large for a copy, and its address is a number that needs no unsafe.
        if (form.GetValueOrDefault(Result)?.Name == FriendlyFormKind.Bytes)
        {
            friendly = FriendlyForms(method, form.Where(slot => slot.Key != Result).ToDictionary(StringComparer.Ordinal), pointerName).Concat(friendly);
        }

        if (form.Values.Any(kind => kind is { Name: FriendlyFormKind.Ref, TakesNull: true }))
        {
            friendly = friendly.Append(FriendlyForm(method, form, pointerName, byteSpans: false, leavesOutLast: true));
        }

        // Pixels behind an address keep a form of their own, because the address may come from SDL_LockTexture.
        if (isRenamed && form.Values.Any(kind => kind.IsPixels))
        {
            var addresses = form.ToDictionary(slot => slot.Key, slot => slot.Value.IsPixels ? new FriendlyFormKind(FriendlyFormKind.Pointer) : slot.Value, StringComparer.Ordinal);
            friendly = friendly.Prepend(FriendlyForm(method, addresses, pointerName, byteSpans: false));
        }

        var pointerForm = isRenamed ? PointerForm(method, pointerName) : method;
        var forms = ClongDualDispatchRewriter.AttachReplacementTrivia(method, friendly.Prepend(pointerForm).Select(member => member.NormalizeWhitespace()));

        if (isRenamed)
        {
            _pointerForms.Add(pointerName);
        }

        return WithPlatform(method, forms);
    }

    /// <summary>The platform of a function stands above it in a conditional block, and it holds for every form.</summary>
    internal static IEnumerable<MemberDeclarationSyntax> WithPlatform(MethodDeclarationSyntax method, IEnumerable<MemberDeclarationSyntax> forms) =>
        method.GetLeadingTrivia().Any(SyntaxKind.IfDirectiveTrivia)
            ? forms.Select((member, index) => index == 0 ? member : member.WithLeadingTrivia(method.GetLeadingTrivia().Insert(0, SyntaxFactory.EndOfLine("\n"))))
            : forms;

    /// <summary>What can take memory back: a function that returns nothing and takes nothing else.</summary>
    private void NoteRelease(MethodDeclarationSyntax method)
    {
        if (method is { ParameterList.Parameters: [var memory] } && method.ReturnType.ToString() == "void" && method.Modifiers.Any(SyntaxKind.PublicKeyword))
        {
            _releases.Add((method.Identifier.ValueText, memory.Type!.ToString()));
        }
    }

    private static ((string Function, string Parameter) Release, string Error) NamedRelease(string name, string slot, FriendlyFormKind kind, string spelling) =>
        ((kind.Free, slot == Result ? "nint" : "byte*"), $"'{name}' takes no '{spelling}' for {slot}");

    private static IEnumerable<string> PointerSlots(MethodDeclarationSyntax method)
    {
        var parameters = method.ParameterList.Parameters;

        foreach (var parameter in parameters.Where(parameter => parameter.Type is PointerTypeSyntax || IsBuffer(parameter, parameters)))
        {
            yield return parameter.Identifier.ValueText;
        }

        if (method.ReturnType is PointerTypeSyntax || IsResultWithLength(method))
        {
            yield return Result;
        }
    }

    /// <summary>A returned <c>void *</c> and an output that says how long it is.</summary>
    private static bool IsResultWithLength(MethodDeclarationSyntax method) =>
        NativeType(method.AttributeLists.Where(list => list.Target?.Identifier.ValueText == Result)).Replace(" ", string.Empty, StringComparison.Ordinal) == "void*" &&
        method.ParameterList.Parameters.Any(parameter => IsLengthOfBytes(parameter.Type));

    private static bool IsLengthOfBytes(TypeSyntax? type) => type?.ToString() is "nuint*" or "uint*";

    /// <summary>
    /// A <c>void *</c> with a number or the address of one beside it, which can say how long it is. Without that, it is a value that SDL only hands on.
    /// The address of a byte is a text or data, and no number.
    /// </summary>
    private static bool IsBuffer(ParameterSyntax parameter, SeparatedSyntaxList<ParameterSyntax> parameters) =>
        NativeType(parameter.AttributeLists).Replace(" ", string.Empty, StringComparison.Ordinal) is "void*" or "constvoid*" &&
        parameters.Any(other => other.Type?.ToString() is "byte" or "sbyte" ||
            other.Type?.ToString().TrimEnd('*') is "int" or "uint" or "nuint" or "long" or "ulong" or "short" or "ushort");

    /// <summary>The header decides which kinds can stand for a slot. A wrong one would hide a write or invent a text.</summary>
    private static bool Fits(MethodDeclarationSyntax method, string slot, Dictionary<string, FriendlyFormKind> form)
    {
        var kind = form[slot];
        var parameters = method.ParameterList.Parameters;
        var parameter = parameters.FirstOrDefault(parameter => parameter.Identifier.ValueText == slot);
        var type = parameter?.Type ?? method.ReturnType;
        var nativeType = NativeType(parameter?.AttributeLists ?? method.AttributeLists.Where(list => list.Target?.Identifier.ValueText == Result));
        var isText = type.ToString() == "byte*" && nativeType is "const char *" or "char *";
        var isConstant = nativeType.StartsWith("const ", StringComparison.Ordinal);
        var isValue = !isText && type is PointerTypeSyntax { ElementType: not (PointerTypeSyntax or FunctionPointerTypeSyntax) };
        var length = parameters.FirstOrDefault(parameter => parameter.Identifier.ValueText == kind.Length)?.Type?.ToString();
        var names = parameters.Select(parameter => parameter.Identifier.ValueText);
        var isArray = IsCounted(kind, parameters) && (isText ? !isConstant : isValue || type is not PointerTypeSyntax);

        return kind switch
        {
            { Name: FriendlyFormKind.Bytes } => FitsBytes(method, parameter, kind, form),
            { IsPixels: true, TakesNull: false } => IsAddressOfPixels(nativeType) && kind.Arguments.Split(',').All(names.Contains),
            { Name: not (FriendlyFormKind.ReadOnlySpan or FriendlyFormKind.Span), Length.Length: > 0 } => false,
            { Name: FriendlyFormKind.Pointer, TakesNull: false } => !isText,
            { Name: FriendlyFormKind.Utf8 } when parameter is null => isText,
            { Name: FriendlyFormKind.Freed } when parameter is null => isText && !isConstant,
            { Name: FriendlyFormKind.Value } when parameter is null => isValue,
            { Name: FriendlyFormKind.ReadOnlySpan, TakesNull: false } when parameter is null => isValue && length is "int*" && form[kind.Length].Name == FriendlyFormKind.Out,
            _ when parameter is null => false,
            { Name: FriendlyFormKind.Freed, TakesNull: true } => nativeType == "char **",
            { Name: FriendlyFormKind.Utf8 } or { Name: FriendlyFormKind.Latin1, TakesNull: false } => isText && isConstant,
            { Name: FriendlyFormKind.Utf16, TakesNull: false } => isConstant && type.ToString() == "ushort*",
            { Name: FriendlyFormKind.In } => isValue && isConstant,
            { Name: FriendlyFormKind.Ref, TakesNull: true } => isValue && !isConstant && parameter == parameters.Last(),
            { Name: FriendlyFormKind.Ref or FriendlyFormKind.Out, TakesNull: false, FitsOneValue: true } => isValue && !isConstant,
            { Name: FriendlyFormKind.ReadOnlySpan or FriendlyFormKind.Span } => isArray && isConstant == (kind.Name == FriendlyFormKind.ReadOnlySpan),
            _ => false,
        };
    }

    /// <summary>Behind an output, the result of the function has to say whether it failed.</summary>
    private static bool FitsBytes(MethodDeclarationSyntax method, ParameterSyntax? parameter, FriendlyFormKind kind, Dictionary<string, FriendlyFormKind> form)
    {
        var length = method.ParameterList.Parameters.FirstOrDefault(other => other.Identifier.ValueText == kind.Length);
        var saysWhetherItFailed = method.ReturnType.ToString() == "SDL_bool" || form.GetValueOrDefault(Result) is { Name: FriendlyFormKind.Value, TakesNull: true };
        return kind is { TakesNull: false, Unit.Length: 0 } && IsLengthOfBytes(length?.Type) && form[kind.Length].Name == FriendlyFormKind.Out &&
            (parameter is null ? IsResultWithLength(method) : saysWhetherItFailed && NativeType(parameter.AttributeLists) == "Uint8 **");
    }

    private static bool IsAddressOfPixels(string nativeType) =>
        nativeType.Replace(" ", string.Empty, StringComparison.Ordinal) is "constvoid*" or "void*" or "constUint8*" or "Uint8*";

    private static bool IsCounted(FriendlyFormKind kind, SeparatedSyntaxList<ParameterSyntax> parameters)
    {
        return (kind.HasFixedLength || IsCount(kind.Length)) && (kind.Unit.Length == 0 || IsCount(kind.Unit));

        bool IsCount(string name) =>
            parameters.FirstOrDefault(parameter => parameter.Identifier.ValueText == name)?.Type?.ToString() is "int" or "uint" or "nuint";
    }

    /// <summary>Generated code is outside the nullable context unless it enters it itself.</summary>
    internal static T InNullableContext<T>(T node)
        where T : TypeDeclarationSyntax
    {
        // The end of another context can stand above this one.
        var directive = node.GetLeadingTrivia().LastOrDefault(trivia => trivia.IsKind(SyntaxKind.NullableDirectiveTrivia)).GetStructure();

        if (directive is NullableDirectiveTriviaSyntax { SettingToken.RawKind: (int)SyntaxKind.EnableKeyword })
        {
            return node;
        }

        var indentation = node.GetLeadingTrivia().LastOrDefault(trivia => trivia.IsKind(SyntaxKind.WhitespaceTrivia)).ToString();
        return node
            .WithLeadingTrivia(node.GetLeadingTrivia().AddRange(SyntaxFactory.ParseLeadingTrivia($"#nullable enable\n{indentation}")))
            .WithTrailingTrivia(node.GetTrailingTrivia().AddRange(SyntaxFactory.ParseLeadingTrivia($"{indentation}#nullable restore\n")));
    }

    /// <summary>The name in C, also where a pointer form has another one.</summary>
    internal static string NativeName(MethodDeclarationSyntax method)
    {
        var entryPoint = method.AttributeLists
            .SelectMany(list => list.Attributes)
            .SelectMany(attribute => attribute.ArgumentList?.Arguments ?? default)
            .FirstOrDefault(argument => argument.NameEquals?.Name.Identifier.ValueText == "EntryPoint");
        return entryPoint?.Expression is LiteralExpressionSyntax literal ? literal.Token.ValueText : method.Identifier.ValueText;
    }

    /// <summary>The type as the header spells it, or nothing when C# spells it the same.</summary>
    internal static string NativeType(IEnumerable<AttributeListSyntax> attributes)
    {
        var literal = attributes
            .SelectMany(list => list.Attributes)
            .Select(attribute => attribute.ArgumentList?.Arguments[0].Expression)
            .OfType<LiteralExpressionSyntax>()
            .FirstOrDefault();
        return literal?.Token.ValueText ?? string.Empty;
    }

    internal static MethodDeclarationSyntax PointerForm(MethodDeclarationSyntax method, string pointerName)
    {
        var import = method.AttributeLists
            .SelectMany(list => list.Attributes)
            .FirstOrDefault(attribute => attribute.Name.ToString() is "DllImport" or "LibraryImport");
        var renamed = import is null
            ? method
            : method.ReplaceNode(import, import.AddArgumentListArguments(SyntaxFactory
                .AttributeArgument(SyntaxFactory.LiteralExpression(SyntaxKind.StringLiteralExpression, SyntaxFactory.Literal(method.Identifier.ValueText)))
                .WithNameEquals(SyntaxFactory.NameEquals("EntryPoint"))));
        return renamed.WithIdentifier(SyntaxFactory.Identifier(pointerName));
    }

    private static IEnumerable<MethodDeclarationSyntax> FriendlyForms(MethodDeclarationSyntax method, Dictionary<string, FriendlyFormKind> form, string pointerName)
    {
        var hasByteSpans = form.Any(slot => slot is { Key: not Result, Value: { Name: FriendlyFormKind.Utf8, TakesNull: false } });
        return hasByteSpans
            ? [FriendlyForm(method, form, pointerName, byteSpans: false).AddAttributeLists(Priority()), FriendlyForm(method, form, pointerName, byteSpans: true)]
            : [FriendlyForm(method, form, pointerName, byteSpans: false)];
    }

    /// <summary>A <c>ref</c> cannot be null. The form that leaves out the last parameter passes NULL for it.</summary>
    private static MethodDeclarationSyntax FriendlyForm(
        MethodDeclarationSyntax method, Dictionary<string, FriendlyFormKind> form, string pointerName, bool byteSpans, bool leavesOutLast = false)
    {
        var parts = new FriendlyFormParts();
        var parameters = method.ParameterList.Parameters;
        var local = parameters.Any(parameter => parameter.Identifier.ValueText == "result") ? "returned" : "result";

        foreach (var parameter in parameters)
        {
            var name = parameter.Identifier.ValueText;

            if (leavesOutLast && parameter == parameters.Last())
            {
                parts.LeaveOut();
            }
            else if (form.Values.Any(kind => kind.Unit == name))
            {
                parts.AddUnit();
            }
            else if (form.GetValueOrDefault(name) is { IsPixels: true } pixels)
            {
                // The rectangle goes on to SDL as the part that lies in the texture or the viewport.
                var arguments = pixels.Arguments.Split(',').Select(argument => form.ContainsKey(argument) ? $"ref {argument}" : argument);
                parts.AddPixels(parameter, pixels, string.Join(", ", arguments));
            }
            else if (form.GetValueOrDefault(name) is { Name: FriendlyFormKind.Bytes } bytes)
            {
                parts.AddBytes(parameter, bytes, method.ReturnType.ToString() == "SDL_bool" ? local : $"{local} != 0");
            }
            else if (form.Values.Any(kind => kind.Length == name))
            {
                var spans = parameters.Where(span => form.GetValueOrDefault(span.Identifier.ValueText)?.Length == name);
                parts.AddLength(parameter, [.. spans.Select(span => span.Identifier.Text)]);
            }
            else
            {
                parts.Add(parameter, form.GetValueOrDefault(name) ?? new FriendlyFormKind(FriendlyFormKind.Pointer), byteSpans);
            }
        }

        var call = $"{pointerName}({parts.Arguments})";
        var returnType = method.ReturnType.ToString();
        var ending = returnType == "void" ? null : $"return {local};";

        // The tests for null stand here and not in a helper. On x86, .NET 11.0.0 and 11.0.1 pass the argument of the
        // native call on instead of its result when nothing else uses the result (dotnet/runtime#137821).
        if (form.GetValueOrDefault(Result) is { Name: FriendlyFormKind.Utf8 or FriendlyFormKind.Freed } text)
        {
            returnType = text.TakesNull ? "string?" : "string";
            call = $"(nint){call}";
            var read = text.Name == FriendlyFormKind.Freed ? "ReadAndFree" : "Read";
            ending = $"return {local} == 0 ? {(text.TakesNull ? "null" : "string.Empty")} : NativeText.{read}({local});";
        }
        else if (form.GetValueOrDefault(Result) is { Name: FriendlyFormKind.ReadOnlySpan } span)
        {
            var element = ((PointerTypeSyntax)method.ReturnType).ElementType.ToString();
            returnType = $"ReadOnlySpan<{element}>";
            call = $"(nint){call}";
            ending = $"return {local} == 0 ? default : new {returnType}((void*){local}, {span.Length});";
        }
        else if (form.GetValueOrDefault(Result) is { Name: FriendlyFormKind.Value } value)
        {
            var element = ((PointerTypeSyntax)method.ReturnType).ElementType.ToString();
            returnType = value.TakesNull ? $"{element}?" : element;
            call = $"(nint){call}";
            ending = $"return {local} == 0 ? {(value.TakesNull ? "null" : "default")} : *({element}*){local};";
        }
        else if (form.GetValueOrDefault(Result) is { Name: FriendlyFormKind.Bytes } bytes)
        {
            returnType = "byte[]?";
            ending = $"if ({local} == 0)\n{{\nreturn null;\n}}\n{FriendlyFormParts.CopyAndFree(bytes, local, "return")}";
        }

        return (MethodDeclarationSyntax)SyntaxFactory.ParseMemberDeclaration(
            $"public static {returnType} {method.Identifier.ValueText}({parts.Parameters})\n{{\n{parts.Body(call, local, ending)}\n}}")!;
    }

    private static AttributeListSyntax Priority() => ((MethodDeclarationSyntax)SyntaxFactory
        .ParseMemberDeclaration("[System.Runtime.CompilerServices.OverloadResolutionPriority(1)] void M();")!)
        .AttributeLists[0];
}
