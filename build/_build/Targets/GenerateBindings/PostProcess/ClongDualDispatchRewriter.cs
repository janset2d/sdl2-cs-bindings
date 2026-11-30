using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Build.Targets.GenerateBindings.PostProcess;

/// <summary>
/// Emits C long signatures as a Compat dispatcher with two imports or one Modern LibraryImport.
/// Preserves member boundary trivia when a method expands to multiple declarations.
/// </summary>
internal sealed class ClongDualDispatchRewriter : CSharpSyntaxRewriter
{
    internal enum Mode
    {
        Compat,
        Modern,
    }

    private readonly HashSet<string> _affectedMethodNames;
    private readonly Mode _mode;

    public ClongDualDispatchRewriter(Mode mode, IEnumerable<string> affectedMethodNames)
    {
        _mode = mode;
        _affectedMethodNames = new HashSet<string>(affectedMethodNames, StringComparer.Ordinal);
    }

    public bool AnyChanges { get; private set; }

    public void Reset()
    {
        ResetState();
    }

    private void ResetState()
    {
        AnyChanges = false;
    }

    /// <summary>Requires an explicit backend path segment to avoid selecting an incorrect ABI shape.</summary>
    public static Mode DetectMode(string inputDir)
    {
        var parts = inputDir.Split([Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar], StringSplitOptions.None);

        for (var i = parts.Length - 1; i >= 0; i--)
        {
            if (string.Equals(parts[i], "Compat", StringComparison.Ordinal))
            {
                return Mode.Compat;
            }

            if (string.Equals(parts[i], "Modern", StringComparison.Ordinal))
            {
                return Mode.Modern;
            }
        }

        throw new InvalidOperationException(
            $"clong-dispatch: input directory must contain a 'Compat' or 'Modern' path segment to select emit mode: {inputDir}");
    }

    public override SyntaxNode? VisitClassDeclaration(ClassDeclarationSyntax node)
    {
        var newMembers = new List<MemberDeclarationSyntax>();
        var changed = false;

        foreach (var member in node.Members)
        {
            if (member is MethodDeclarationSyntax method && IsAffectedMethod(method))
            {
                var replacement = _mode == Mode.Modern
                    ? BuildModernMembers(method)
                    : BuildCompatMembers(method);
                newMembers.AddRange(AttachReplacementTrivia(method, replacement));
                changed = true;
            }
            else
            {
                newMembers.Add(member);
            }
        }

        if (!changed)
        {
            return base.VisitClassDeclaration(node);
        }

        AnyChanges = true;
        return node.WithMembers(SyntaxFactory.List(newMembers));
    }

    private bool IsAffectedMethod(MethodDeclarationSyntax method)
    {
        if (method.Body is not null)
        {
            return false;
        }

        if (!_affectedMethodNames.Contains(method.Identifier.ValueText))
        {
            return false;
        }

        var returnNativeType = ExtractReturnNativeTypeName(method);

        if (returnNativeType is "SDL_threadID" or "unsigned long" or "long")
        {
            return true;
        }

        return method.ParameterList.Parameters.Any(HasClongAnnotation);
    }

    private static IEnumerable<MemberDeclarationSyntax> BuildModernMembers(MethodDeclarationSyntax method)
    {
        var libPath = ExtractLibraryPath(method);
        var name = method.Identifier.ValueText;
        var returnNativeType = ExtractReturnNativeTypeName(method);
        var clongReturnType = GetClongManagedTypeName(returnNativeType);
        var importParameters = SyntaxFactory.ParameterList(SyntaxFactory.SeparatedList(method.ParameterList.Parameters.Select(p =>
            GetClongManagedTypeName(GetNativeTypeName(p)) is { } parameterType
                ? p.WithType(SyntaxFactory.IdentifierName(parameterType))
                : p)));
        var importReturnType = clongReturnType is null ? method.ReturnType : SyntaxFactory.IdentifierName(clongReturnType);
        var arguments = string.Join(", ", method.ParameterList.Parameters.Select(p => GetNativeTypeName(p) switch
        {
            "SDL_threadID" or "unsigned long" => $"new CULong((nuint){p.Identifier.ValueText})",
            "long" => $"new CLong((nint){p.Identifier.ValueText})",
            _ => p.Identifier.ValueText,
        }));
        var call = $"{name}_CLong({arguments})";
        var returnStatement = (IsVoid(method.ReturnType), clongReturnType) switch
        {
            (true, _) => $"{call};",
            (false, null) => $"return {call};",
            _ => $"return {call}.Value;",
        };

        var importAttributes = SyntaxFactory.List(
        [
            SyntaxFactory.AttributeList(SyntaxFactory.SingletonSeparatedList(
                SyntaxFactory.Attribute(SyntaxFactory.ParseName("LibraryImport"))
                    .WithArgumentList(SyntaxFactory.ParseAttributeArgumentList(
                        $"(\"{libPath}\", EntryPoint = \"{name}\")")))),
            SyntaxFactory.AttributeList(SyntaxFactory.SingletonSeparatedList(
                SyntaxFactory.Attribute(SyntaxFactory.ParseName("UnmanagedCallConv"))
                    .WithArgumentList(SyntaxFactory.ParseAttributeArgumentList(
                        "(CallConvs = new[] { typeof(CallConvCdecl) })")))),
        ]);
        importAttributes = importAttributes.AddRange(BuildReturnAttributeList(returnNativeType));

        yield return BuildManagedMethod(method, $$"""
            {
            {{string.Join('\n', BuildWindowsRangeGuards(method, "System.OperatingSystem.IsWindows()"))}}
                {{returnStatement}}
            }
            """);
        yield return SyntaxFactory.MethodDeclaration(importReturnType, $"{name}_CLong")
            .WithAttributeLists(importAttributes)
            .WithModifiers(SyntaxFactory.TokenList(
                SyntaxFactory.Token(SyntaxKind.PrivateKeyword),
                SyntaxFactory.Token(SyntaxKind.StaticKeyword),
                SyntaxFactory.Token(SyntaxKind.PartialKeyword)))
            .WithParameterList(importParameters)
            .WithSemicolonToken(SyntaxFactory.Token(SyntaxKind.SemicolonToken))
            .NormalizeWhitespace();
    }

    private static IEnumerable<MemberDeclarationSyntax> BuildCompatMembers(MethodDeclarationSyntax method)
    {
        var libPath = ExtractLibraryPath(method);
        var name = method.Identifier.ValueText;
        var returnNativeType = ExtractReturnNativeTypeName(method);
        var returnIsUnsignedLong = returnNativeType is "SDL_threadID" or "unsigned long";
        var returnIsClong = returnIsUnsignedLong || returnNativeType is "long";
        var originalReturnType = method.ReturnType.ToString();
        var winReturnType = ClongWidthType(returnIsClong, returnIsUnsignedLong, "int", "uint", originalReturnType);
        var unixReturnType = ClongWidthType(returnIsClong, returnIsUnsignedLong, "nint", "nuint", originalReturnType);
        var managedReturnType = ClongWidthType(returnIsClong, returnIsUnsignedLong, "long", "ulong", originalReturnType);
        var returnCast = returnIsClong ? $"({managedReturnType})" : string.Empty;

        ParameterListSyntax BuildHelperParams(string signedLongType, string unsignedLongType) =>
            SyntaxFactory.ParameterList(SyntaxFactory.SeparatedList(
                method.ParameterList.Parameters.Select(p => GetNativeTypeName(p) switch
                {
                    "SDL_threadID" or "unsigned long" => p.WithType(SyntaxFactory.IdentifierName(unsignedLongType)),
                    "long" => p.WithType(SyntaxFactory.IdentifierName(signedLongType)),
                    _ => p,
                })));

        var winCall = $"{name}_Win32({BuildCallArgumentList("int", "uint")})";
        var unixCall = $"{name}_Unix64({BuildCallArgumentList("nint", "nuint")})";
        var dispatch = IsVoid(method.ReturnType)
            ? $"if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))\n        {winCall};\n    else\n        {unixCall};"
            : $"if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))\n        return {winCall};\n    return {returnCast}{unixCall};";

        yield return BuildManagedMethod(method, $$"""
            {
            {{string.Join('\n', BuildWindowsRangeGuards(method, "RuntimeInformation.IsOSPlatform(OSPlatform.Windows)"))}}
                {{dispatch}}
            }
            """, managedReturnType);
        yield return BuildHelperDllImport("Win32", winReturnType, BuildHelperParams("int", "uint"));
        yield return BuildHelperDllImport("Unix64", unixReturnType, BuildHelperParams("nint", "nuint"));

        string BuildCallArgumentList(string signedLongType, string unsignedLongType) =>
            string.Join(", ", method.ParameterList.Parameters.Select(p => GetNativeTypeName(p) switch
            {
                "SDL_threadID" or "unsigned long" => $"({unsignedLongType}){p.Identifier.ValueText}",
                "long" => $"({signedLongType}){p.Identifier.ValueText}",
                _ => p.Identifier.ValueText,
            }));

        MemberDeclarationSyntax BuildHelperDllImport(string suffix, string ridReturnType, ParameterListSyntax parameterList)
        {
            var dllImportAttr = SyntaxFactory.AttributeList(SyntaxFactory.SingletonSeparatedList(
                SyntaxFactory.Attribute(SyntaxFactory.ParseName("DllImport"))
                    .WithArgumentList(SyntaxFactory.ParseAttributeArgumentList(
                        $"(\"{libPath}\", EntryPoint = \"{name}\", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)"))));

            return SyntaxFactory.MethodDeclaration(SyntaxFactory.ParseTypeName(ridReturnType), $"{name}_{suffix}")
                .WithAttributeLists(SyntaxFactory.SingletonList(dllImportAttr).AddRange(BuildReturnAttributeList(returnNativeType)))
                .WithModifiers(SyntaxFactory.TokenList(
                    SyntaxFactory.Token(SyntaxKind.PrivateKeyword),
                    SyntaxFactory.Token(SyntaxKind.StaticKeyword),
                    SyntaxFactory.Token(SyntaxKind.ExternKeyword)))
                .WithParameterList(parameterList)
                .WithSemicolonToken(SyntaxFactory.Token(SyntaxKind.SemicolonToken))
                .NormalizeWhitespace();
        }
    }

    private static MethodDeclarationSyntax BuildManagedMethod(MethodDeclarationSyntax method, string body, string? managedReturnType = null)
    {
        var returnNativeType = ExtractReturnNativeTypeName(method);
        var publicReturn = GetClongPublicTypeName(returnNativeType) ?? managedReturnType;
        var returnType = publicReturn is null ? method.ReturnType : SyntaxFactory.ParseTypeName(publicReturn);
        var parameters = SyntaxFactory.ParameterList(SyntaxFactory.SeparatedList(method.ParameterList.Parameters.Select(p =>
            GetClongPublicTypeName(GetNativeTypeName(p)) is { } publicType
                ? p.WithType(SyntaxFactory.IdentifierName(publicType))
                : p)));
        var modifiers = SyntaxFactory.TokenList(method.Modifiers.Where(m =>
            !m.IsKind(SyntaxKind.ExternKeyword) && !m.IsKind(SyntaxKind.PartialKeyword)));

        return SyntaxFactory.MethodDeclaration(returnType, method.Identifier.ValueText)
            .WithAttributeLists(BuildReturnAttributeList(returnNativeType))
            .WithModifiers(modifiers)
            .WithParameterList(parameters)
            .WithBody((BlockSyntax)SyntaxFactory.ParseStatement(body))
            .NormalizeWhitespace();
    }

    private static IEnumerable<string> BuildWindowsRangeGuards(MethodDeclarationSyntax method, string isWindows)
    {
        foreach (var parameter in method.ParameterList.Parameters)
        {
            var value = parameter.Identifier.ValueText;
            var outOfRange = GetNativeTypeName(parameter) switch
            {
                "SDL_threadID" or "unsigned long" => $"{value} > uint.MaxValue",
                "long" => $"({value} < int.MinValue || {value} > int.MaxValue)",
                _ => null,
            };

            if (outOfRange is not null)
            {
                yield return $"    if ({isWindows} && {outOfRange})\n" +
                    $"        throw new System.ArgumentOutOfRangeException(nameof({value}), {value}, \"C long is 32 bits on Windows.\");";
            }
        }
    }

    private static string ClongWidthType(bool isClong, bool isUnsigned, string signedType, string unsignedType, string originalType)
    {
        if (!isClong)
        {
            return originalType;
        }

        return isUnsigned ? unsignedType : signedType;
    }

    private static bool IsVoid(TypeSyntax type) => type is PredefinedTypeSyntax predefined && predefined.Keyword.IsKind(SyntaxKind.VoidKeyword);

    private static string? GetClongPublicTypeName(string? nativeType) => nativeType switch
    {
        "SDL_threadID" or "unsigned long" => "ulong",
        "long" => "long",
        _ => null,
    };

    private static SyntaxList<AttributeListSyntax> BuildReturnAttributeList(string? returnNativeType)
    {
        if (returnNativeType is not { Length: > 0 })
        {
            return default;
        }

        return SyntaxFactory.SingletonList(SyntaxFactory.AttributeList(
                SyntaxFactory.SingletonSeparatedList(
                    SyntaxFactory.Attribute(SyntaxFactory.ParseName("NativeTypeName"))
                        .WithArgumentList(SyntaxFactory.ParseAttributeArgumentList($"(\"{returnNativeType}\")"))))
            .WithTarget(SyntaxFactory.AttributeTargetSpecifier(SyntaxFactory.Token(SyntaxKind.ReturnKeyword))));
    }

    internal static IEnumerable<MemberDeclarationSyntax> AttachReplacementTrivia(
        MethodDeclarationSyntax originalMethod,
        IEnumerable<MemberDeclarationSyntax> replacementMembers)
    {
        var members = replacementMembers.ToList();
        var indentation = ExtractMemberIndentation(originalMethod);

        for (var i = 0; i < members.Count; i++)
        {
            var member = IndentMemberLines(members[i], indentation);
            var leadingTrivia = i == 0
                ? originalMethod.GetLeadingTrivia()
                : SyntaxFactory.TriviaList(
                    SyntaxFactory.EndOfLine("\n"),
                    SyntaxFactory.EndOfLine("\n"),
                    SyntaxFactory.Whitespace(indentation));

            if (i == members.Count - 1)
            {
                member = member.WithTrailingTrivia(originalMethod.GetTrailingTrivia());
            }

            yield return member.WithLeadingTrivia(leadingTrivia);
        }
    }

    private static string ExtractMemberIndentation(MethodDeclarationSyntax method)
    {
        var leadingText = method.GetLeadingTrivia().ToFullString();
        var lastNewline = leadingText.LastIndexOf('\n', StringComparison.Ordinal);
        var indentation = lastNewline >= 0 ? leadingText[(lastNewline + 1)..] : leadingText;
        return indentation.All(char.IsWhiteSpace) && indentation.Length > 0 ? indentation : "        ";
    }

    private static MemberDeclarationSyntax IndentMemberLines(MemberDeclarationSyntax member, string indentation)
    {
        return (MemberDeclarationSyntax)new MemberLineIndentationRewriter(indentation).Visit(member);
    }

    private sealed class MemberLineIndentationRewriter(string indentation) : CSharpSyntaxRewriter
    {
        public override SyntaxToken VisitToken(SyntaxToken token)
        {
            return token
                .WithLeadingTrivia(IndentAfterLineFeeds(token.LeadingTrivia))
                .WithTrailingTrivia(IndentAfterLineFeeds(token.TrailingTrivia));
        }

        private SyntaxTriviaList IndentAfterLineFeeds(SyntaxTriviaList trivia)
        {
            if (!trivia.Any(t => t.IsKind(SyntaxKind.EndOfLineTrivia)))
            {
                return trivia;
            }

            var adjusted = new List<SyntaxTrivia>(trivia.Count + 2);

            foreach (var item in trivia)
            {
                adjusted.Add(item);

                if (item.IsKind(SyntaxKind.EndOfLineTrivia))
                {
                    adjusted.Add(SyntaxFactory.Whitespace(indentation));
                }
            }

            return SyntaxFactory.TriviaList(adjusted);
        }
    }

    private static bool HasClongAnnotation(ParameterSyntax param) =>
        GetNativeTypeName(param) is "long" or "unsigned long" or "SDL_threadID";

    private static string? GetNativeTypeName(ParameterSyntax param)
    {
        foreach (var al in param.AttributeLists)
        {
            foreach (var attr in al.Attributes)
            {
                if (attr.Name.ToString() != "NativeTypeName")
                {
                    continue;
                }

                var arg = attr.ArgumentList?.Arguments.FirstOrDefault();

                if (arg?.Expression is LiteralExpressionSyntax lit)
                {
                    return lit.Token.ValueText;
                }
            }
        }

        return null;
    }

    private static string? GetClongManagedTypeName(string? nativeType) => nativeType switch
    {
        "SDL_threadID" or "unsigned long" => "CULong",
        "long" => "CLong",
        _ => null,
    };

    private static string? ExtractReturnNativeTypeName(MethodDeclarationSyntax method)
    {
        foreach (var al in method.AttributeLists)
        {
            if (al.Target?.Identifier.ValueText != "return")
            {
                continue;
            }

            foreach (var attr in al.Attributes)
            {
                if (attr.Name.ToString() != "NativeTypeName")
                {
                    continue;
                }

                var arg = attr.ArgumentList?.Arguments.FirstOrDefault();

                if (arg?.Expression is LiteralExpressionSyntax lit)
                {
                    return lit.Token.ValueText;
                }
            }
        }

        return null;
    }

    private static string ExtractLibraryPath(MethodDeclarationSyntax method)
    {
        foreach (var al in method.AttributeLists)
        {
            foreach (var attr in al.Attributes)
            {
                var name = attr.Name.ToString();

                if (name is "DllImport" or "LibraryImport")
                {
                    var firstArg = attr.ArgumentList?.Arguments.FirstOrDefault();

                    if (firstArg?.Expression is LiteralExpressionSyntax lit && !string.IsNullOrWhiteSpace(lit.Token.ValueText))
                    {
                        return lit.Token.ValueText;
                    }
                }
            }
        }

        var type = method.Ancestors().OfType<TypeDeclarationSyntax>().First().Identifier.ValueText;
        throw new InvalidOperationException($"clong-dispatch: method '{type}.{method.Identifier.ValueText}' has no import library path.");
    }
}
