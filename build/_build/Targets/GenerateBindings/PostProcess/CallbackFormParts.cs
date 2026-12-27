using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Build.Targets.GenerateBindings.PostProcess;

/// <summary>Writes the C# of the forms that take a delegate, and of the method that SDL calls for them.</summary>
internal static class CallbackFormParts
{
    private const string UserData = "userdata";

    /// <summary>The parameter for a callback that C takes in a record.</summary>
    private const string CallbackName = "callback";

    /// <summary>The form that takes a delegate and gives SDL the entry point in its place.</summary>
    public static MethodDeclarationSyntax Registration(MethodDeclarationSyntax method, CallbackParameter callback, CallbackLifetime lifetime, string pointerName)
    {
        var type = callback.Signature.Delegate.Identifier.Text;
        var argument = callback.Field.Length > 0 ? CallbackName : callback.Syntax.Identifier.Text;
        var owner = Owner(method.Identifier.Text);

        if (lifetime is { IsSlot: true, Owner.Length: 0 })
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

        var replaced = lifetime.IsOnce ? $"{lifetime.Remover}({string.Join(", ", OtherArguments(method, callback.Syntax).Append(argument))});\n" : string.Empty;
        var last = callback.Last is null ? string.Empty : $", last: {lifetime.Last}";
        var refusal = lifetime.IsSlot ? string.Empty : $" ?? throw new ArgumentNullException(nameof({argument}))";
        var add = $"{replaced}var number = {owner}.Table.Add({argument}{refusal}{Key(method, refusesNull: true)}{last});\n";
        var call = Call($"{owner}.Pointer", "number");
        var result = $"var result = {call};\n";
        var hook = $"{lifetime.Remover}_Owners ??= {owner}.Table;\n";

        if (lifetime.IsSlot)
        {
            // SDL answers zero when it took the callback, and only then the one before is over.
            return Form(method, callback, $"{type}?", $$"""
                if ({{argument}} is null)
                {
                    var removed = {{Call("null", "0")}};
                    {{owner}}.Table.Remove(removed == 0 ? {{owner}}.Table.NumberOf((nint){{lifetime.Owner}}) : 0);
                    return removed;
                }
                {{add}}{{hook}}{{result}}{{owner}}.Table.SetOwner(number, result == 0 ? (nint){{lifetime.Owner}} : 0);
                return result;
                """);
        }

        var record = callback.Field.Length == 0
            ? string.Empty
            : $"var record = {callback.Syntax.Identifier.Text};\nrecord.{callback.Field} = {owner}.Pointer;\nrecord.{UserData} = number;\n";

        return Form(method, callback, type, (method.ReturnType.ToString(), lifetime) switch
        {
            ("void", { IsCall: true }) => $"{add}{call};\n{owner}.Table.Remove(number);",
            ("void", _) => $"{add}{call};",
            (_, { IsCall: true }) => $"{add}{result}{owner}.Table.Remove(number);\nreturn result;",
            (_, { Last.Length: > 0 }) => $"{add}{result}if (result == 0)\n{{\n{owner}.Table.Remove(number);\n}}\nreturn result;",
            _ => $"{add}{hook}{record}{result}{Clean(method, callback)}{owner}.Table.SetOwner(number, (nint)result);\nreturn result;",
        });

        string Call(string pointer, string userData) => $"{pointerName}({Arguments(method, callback, pointer, userData)})";
    }

    public static MethodDeclarationSyntax Removal(MethodDeclarationSyntax method, CallbackParameter callback, string registration)
    {
        var owner = Owner(registration);
        return Form(method, callback, callback.Signature.Delegate.Identifier.Text, $$"""
            var number = {{owner}}.Table.Take({{callback.Syntax.Identifier.Text}}{{Key(method, refusesNull: false)}});
            if (number != 0)
            {
                {{method.Identifier.Text}}({{Arguments(method, callback, $"{owner}.Pointer", "number")}});
            }
            """);
    }

    /// <summary>SDL can give the number to another device as soon as it is back, so the entry is looked up before the call.</summary>
    public static MemberDeclarationSyntax RemovalByOwner(MethodDeclarationSyntax method, string name)
    {
        var owner = method.ParameterList.Parameters[0].Identifier.Text;
        var returnType = method.ReturnType.ToString();
        var parameters = method.ParameterList.ToString();
        var (assignment, result) = returnType == "void" ? (string.Empty, string.Empty) : ("var result = ", "return result;");
        return SyntaxFactory.ParseMemberDeclaration($$"""
            public static {{returnType}} {{name}}{{parameters}}
            {
                var owners = {{name}}_Owners;
                var number = owners?.NumberOf((nint){{owner}}) ?? 0;
                {{assignment}}{{name}}_Import({{owner}});
                owners?.Remove(number);
                {{result}}
            }
            """)!;
    }

    /// <summary>The state of one function and the methods that SDL calls.</summary>
    public static MemberDeclarationSyntax Entry(string name, CallbackParameter callback, CallbackLifetime lifetime, bool isModern)
    {
        var type = callback.Signature.Delegate.Identifier.ValueText;
        var hasSlot = lifetime is { IsSlot: true, Owner.Length: 0 };
        var state = hasSlot
            ? $"internal static volatile {type}? Current;"
            : $"internal static readonly CallbackTable<{type}> Table = new CallbackTable<{type}>();";
        var first = EntryPoint(name, callback.Signature, string.Empty, callback.Signature.Call(hasSlot ? "Current" : "Table.Find(userdata)", lifetime.EndsWithZero), isModern);
        var last = callback.Last is { } end
            ? EntryPoint(name, end, "Last", end.Call($"(({end.Delegate.Identifier.ValueText}?)Table.TakeLast(userdata))", endsWithZero: false), isModern)
            : string.Empty;
        return SyntaxFactory.ParseMemberDeclaration($"private static class {Owner(name)}\n{{\n{state}\n{first}{last}}}")!;
    }

    /// <summary>The backends differ only in how a method becomes a pointer.</summary>
    private static string EntryPoint(string name, CallbackSignature signature, string prefix, string call, bool isModern)
    {
        var pointer = isModern ? $"&Run{prefix}" : $"({signature.Pointer})Marshal.GetFunctionPointerForDelegate(Rooted{prefix})";
        var rooted = isModern
            ? string.Empty
            : $"[UnmanagedFunctionPointer(CallingConvention.Cdecl)]\nprivate delegate {signature.ReturnType} Native{prefix}({signature.Parameters});\n" +
                $"private static readonly Native{prefix} Rooted{prefix} = Run{prefix};\n";
        var attribute = isModern ? "[UnmanagedCallersOnly(CallConvs = new[] { typeof(CallConvCdecl) })]\n" : string.Empty;

        return $$"""
            {{rooted}}
            internal static {{signature.Pointer}} {{prefix}}Pointer => {{pointer}};

            {{attribute}}
            private static {{signature.ReturnType}} Run{{prefix}}({{signature.Parameters}})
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

            """;
    }

    private static string Owner(string registration) => $"{registration}Callbacks";

    /// <summary>A form keeps the other parameters. The user data goes, because a delegate brings its own.</summary>
    private static MethodDeclarationSyntax Form(MethodDeclarationSyntax method, CallbackParameter callback, string type, string body)
    {
        var parameters = method.ParameterList.Parameters
            .Where(parameter => !IsUserData(parameter))
            .Select(parameter => parameter switch
            {
                { Type: not FunctionPointerTypeSyntax } => parameter.WithAttributeLists(default).ToString(),
                _ when parameter == callback.Syntax => $"{type} {parameter.Identifier.Text}",
                _ => $"{callback.Last!.Delegate.Identifier.Text}? {parameter.Identifier.Text} = null",
            })
            .Concat(callback.Field.Length > 0 ? [$"{type} {CallbackName}"] : []);

        // A form with text carries the priority that lets a null pick the string. An import carries what only an import needs.
        var attributes = method.Body is null ? string.Empty : method.AttributeLists.ToString();
        return (MethodDeclarationSyntax)SyntaxFactory.ParseMemberDeclaration(
            $"{attributes} public static {string.Join(' ', method.ReturnType, FriendlyFormsRewriter.NativeName(method))}({string.Join(", ", parameters)})\n{{\n{body}\n}}")!;
    }

    private static string Arguments(MethodDeclarationSyntax method, CallbackParameter callback, string pointer, string userData) =>
        string.Join(", ", method.ParameterList.Parameters.Select(parameter => parameter switch
        {
            { Type: FunctionPointerTypeSyntax } => parameter == callback.Syntax ? pointer : pointer.Replace(".Pointer", ".LastPointer", StringComparison.Ordinal),
            _ when parameter == callback.Syntax => "record",
            _ when IsUserData(parameter) => userData,
            _ => string.Join(' ', parameter.Modifiers.Select(modifier => modifier.Text).Append(parameter.Identifier.Text)),
        }));

    /// <summary>SDL copies the callback into the record that it fills. Whoever passes that on would give SDL an entry that is gone.</summary>
    private static string Clean(MethodDeclarationSyntax method, CallbackParameter callback) => string.Concat(method.ParameterList.Parameters
        .Where(parameter => callback.Field.Length > 0 && parameter != callback.Syntax && parameter.Type!.ToString() == callback.Syntax.Type!.ToString())
        .Select(parameter => $"{parameter.Identifier.Text}.{callback.Field} = default;\n{parameter.Identifier.Text}.{UserData} = 0;\n"));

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
