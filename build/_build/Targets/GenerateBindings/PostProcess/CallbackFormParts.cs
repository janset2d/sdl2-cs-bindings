using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Build.Targets.GenerateBindings.PostProcess;

/// <summary>Writes the C# of the forms that take a delegate, and of the method that SDL calls for them.</summary>
internal static class CallbackFormParts
{
    /// <summary>The form that takes a delegate and gives SDL the entry point in its place.</summary>
    public static MethodDeclarationSyntax Registration(
        MethodDeclarationSyntax method, ParameterSyntax callback, CallbackSignature signature, CallbackLifetime lifetime, string pointerName)
    {
        var type = signature.Delegate.Identifier.Text;
        var argument = callback.Identifier.Text;
        var owner = Owner(method.Identifier.Text);

        if (lifetime.IsSlot)
        {
            return Form(method, callback, $"{type}?", $$"""
                if ({{argument}} is null)
                {
                    {{Call("null", "0")}};
                    {{owner}}.Current = null;
                    return;
                }
                {{owner}}.Current = {{argument}};
                {{Call($"{owner}.Pointer", "0")}};
                """);
        }

        var replaced = lifetime.IsOnce ? $"{lifetime.Remover}({string.Join(", ", OtherArguments(method, callback).Append(argument))});\n" : string.Empty;
        var add = $"{replaced}var number = {owner}.Table.Add({argument} ?? throw new ArgumentNullException(nameof({argument})){Key(method, refusesNull: true)});\n";
        var call = Call($"{owner}.Pointer", "number");
        return Form(method, callback, type, method.ReturnType.ToString() switch
        {
            "void" when lifetime.IsCall => $"{add}{call};\n{owner}.Table.Remove(number);",
            "void" => $"{add}{call};",
            _ => $"{add}{lifetime.Remover}_Removed ??= {owner}.Table.RemoveResult;\nvar result = {call};\n{owner}.Table.SetResult(number, result);\nreturn result;",
        });

        string Call(string pointer, string userData) => $"{pointerName}({Arguments(method, pointer, userData)})";
    }

    public static MethodDeclarationSyntax Removal(MethodDeclarationSyntax method, ParameterSyntax callback, CallbackSignature signature, string registration)
    {
        var owner = Owner(registration);
        return Form(method, callback, signature.Delegate.Identifier.Text, $$"""
            var number = {{owner}}.Table.Take({{callback.Identifier.Text}}{{Key(method, refusesNull: false)}});
            if (number != 0)
            {
                {{method.Identifier.Text}}({{Arguments(method, $"{owner}.Pointer", "number")}});
            }
            """);
    }

    public static MemberDeclarationSyntax RemovalByNumber(MethodDeclarationSyntax method, string name)
    {
        var number = method.ParameterList.Parameters[0].Identifier.Text;
        var returnType = method.ReturnType.ToString();
        var parameters = method.ParameterList.ToString();
        return SyntaxFactory.ParseMemberDeclaration($$"""
            public static {{returnType}} {{name}}{{parameters}}
            {
                var result = {{name}}_Import({{number}});
                {{name}}_Removed?.Invoke({{number}});
                return result;
            }
            """)!;
    }

    /// <summary>The state of one function and the method that SDL calls. The backends differ only in how that method becomes a pointer.</summary>
    public static MemberDeclarationSyntax Entry(string name, CallbackSignature signature, CallbackLifetime lifetime, bool isModern)
    {
        var type = signature.Delegate.Identifier.ValueText;
        var state = lifetime.IsSlot
            ? $"internal static volatile {type}? Current;"
            : $"internal static readonly CallbackTable<{type}> Table = new CallbackTable<{type}>();";
        var pointer = isModern ? "&Run" : $"({signature.Pointer})Marshal.GetFunctionPointerForDelegate(Rooted)";
        var rooted = isModern
            ? string.Empty
            : $"[UnmanagedFunctionPointer(CallingConvention.Cdecl)]\nprivate delegate {signature.ReturnType} Native({signature.Parameters});\n" +
                "private static readonly Native Rooted = Run;\n";
        var attribute = isModern ? "[UnmanagedCallersOnly(CallConvs = new[] { typeof(CallConvCdecl) })]\n" : string.Empty;
        var call = signature.Call(lifetime.IsSlot ? "Current" : "Table.Find(userdata)");

        return SyntaxFactory.ParseMemberDeclaration($$"""
            private static class {{Owner(name)}}
            {
                {{state}}
                {{rooted}}
                internal static {{signature.Pointer}} Pointer => {{pointer}};

                {{attribute}}
                private static {{signature.ReturnType}} Run({{signature.Parameters}})
                {
                    try
                    {
                        {{call}}
                    }
                    catch (Exception error)
                    {
                        CallbackFailure.End("{{name}}", error);
                        throw;
                    }
                }
            }
            """)!;
    }

    private static string Owner(string registration) => $"{registration}Callbacks";

    /// <summary>A form keeps the other parameters. The user data goes, because a delegate brings its own.</summary>
    private static MethodDeclarationSyntax Form(MethodDeclarationSyntax method, ParameterSyntax callback, string type, string body)
    {
        var parameters = method.ParameterList.Parameters
            .Where(parameter => !IsUserData(parameter))
            .Select(parameter => parameter == callback ? $"{type} {parameter.Identifier.Text}" : parameter.WithAttributeLists(default).ToString());

        // A form with text carries the priority that lets a null pick the string. An import carries what only an import needs.
        var attributes = method.Body is null ? string.Empty : method.AttributeLists.ToString();
        return (MethodDeclarationSyntax)SyntaxFactory.ParseMemberDeclaration(
            $"{attributes} public static {string.Join(' ', method.ReturnType, FriendlyFormsRewriter.NativeName(method))}({string.Join(", ", parameters)})\n{{\n{body}\n}}")!;
    }

    private static string Arguments(MethodDeclarationSyntax method, string pointer, string userData) =>
        string.Join(", ", method.ParameterList.Parameters.Select(parameter => parameter switch
        {
            { Type: FunctionPointerTypeSyntax } => pointer,
            _ when IsUserData(parameter) => userData,
            _ => parameter.Identifier.Text,
        }));

    private static IEnumerable<string> OtherArguments(MethodDeclarationSyntax method, ParameterSyntax callback) =>
        method.ParameterList.Parameters.Where(parameter => parameter != callback && !IsUserData(parameter)).Select(parameter => parameter.Identifier.Text);

    /// <summary>The text beside a callback belongs to what a removal looks for. A missing one is refused before the table has an entry.</summary>
    private static string Key(MethodDeclarationSyntax method, bool refusesNull) =>
        string.Concat(method.ParameterList.Parameters.Select(parameter => parameter.Type?.ToString() switch
        {
            "string" when refusesNull => $", {parameter.Identifier.Text} ?? throw new ArgumentNullException(nameof({parameter.Identifier.Text}))",
            "string" => $", {parameter.Identifier.Text}",
            "ReadOnlySpan<byte>" => $", NativeText.Read({parameter.Identifier.Text})",
            _ => string.Empty,
        }));

    private static bool IsUserData(ParameterSyntax parameter) =>
        parameter.Type?.ToString() == "nint" && parameter.Parent is ParameterListSyntax list && parameter == list.Parameters.Last();
}
