using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Build.Targets.GenerateBindings.PostProcess;

/// <summary>
/// A callback type twice: the delegate that the roster describes and the function pointer that SDL calls. It knows how the arguments of the
/// one become those of the other.
/// </summary>
/// <param name="Delegate">The type that a caller sees.</param>
/// <param name="Pointer">The type that SDL calls.</param>
/// <param name="ReturnType">What SDL gets back.</param>
/// <param name="Parameters">What SDL passes.</param>
/// <param name="Arguments">The same for the delegate.</param>
/// <param name="HasUserData">SDL hands a value of the caller back, and the number of the table entry travels in it.</param>
internal sealed record CallbackSignature(DelegateDeclarationSyntax Delegate, string Pointer, string ReturnType, string Parameters, string Arguments, bool HasUserData)
{
    private const string UserData = "userdata";

    /// <summary>
    /// Pairs the two, or says nothing when the roster describes another callback than the header. One of the <paramref name="enums"/> can stand
    /// for a number.
    /// </summary>
    public static CallbackSignature? Match(string name, string roster, FunctionPointerTypeSyntax pointer, IEnumerable<string> enums)
    {
        var declaration = SyntaxFactory.ParseMemberDeclaration($"public delegate {roster.Replace("(", $"{name}(", StringComparison.Ordinal)};");

        if (declaration is not DelegateDeclarationSyntax { ContainsDiagnostics: false } type)
        {
            return null;
        }

        var native = new List<(string Type, string Name)>();
        var arguments = new List<string>();
        var types = new Queue<string>(pointer.ParameterList.Parameters.SkipLast(1).Select(parameter => parameter.Type.ToString()));

        foreach (var parameter in type.ParameterList.Parameters)
        {
            // A buffer that C calls void * is a nint as well, and the length behind it tells the two apart.
            if (parameter.Type!.ToString() != "Span<byte>" || types.ElementAtOrDefault(1) != "int")
            {
                TakeUserData(types, native);
            }

            if (Argument(parameter, types, native, enums) is not { } argument)
            {
                return null;
            }

            arguments.Add(argument);
        }

        TakeUserData(types, native);

        var returnType = pointer.ParameterList.Parameters[^1].Type.ToString();
        var isSame = type.ReturnType.ToString() == returnType || (AnswersYesOrNo(type) && returnType == "int");
        return types.Count == 0 && isSame
            ? new CallbackSignature((DelegateDeclarationSyntax)((MemberDeclarationSyntax)type).NormalizeWhitespace(), pointer.ToString(), returnType,
                string.Join(", ", native.Select(parameter => $"{parameter.Type} {parameter.Name}")), string.Join(", ", arguments),
                native.Exists(parameter => parameter.Name == UserData))
            : null;
    }

    /// <summary>
    /// What the entry point does with the delegate that <paramref name="callback"/> finds. In a late call the event passes and a timer ends. Zero
    /// is also the harmless answer of an enum: SDL asks the assertion again, and a point of a window is an ordinary one.
    /// </summary>
    public string Call(string callback, bool endsWithZero)
    {
        if (ReturnType == "void")
        {
            return $"{callback}?.Invoke({Arguments});";
        }

        if (AnswersYesOrNo(Delegate))
        {
            return $"return {callback}?.Invoke({Arguments}) == false ? 0 : 1;";
        }

        if (!endsWithZero)
        {
            return $"return {callback}?.Invoke({Arguments}) ?? default;";
        }

        return $"var next = {callback}?.Invoke({Arguments}) ?? default;\nif (next == 0)\n{{\nTable.Remove({UserData});\n}}\nreturn next;";
    }

    /// <summary>The callback gives a number, and zero ends it.</summary>
    public bool GivesNumber => ReturnType is "int" or "uint" && !AnswersYesOrNo(Delegate);

    private static bool AnswersYesOrNo(DelegateDeclarationSyntax type) => type.ReturnType.ToString() == "bool";

    private static void TakeUserData(Queue<string> types, List<(string Type, string Name)> native)
    {
        if (types.TryPeek(out var type) && type == "nint" && !native.Exists(parameter => parameter.Name == UserData))
        {
            native.Add((types.Dequeue(), UserData));
        }
    }

    private static string? Argument(ParameterSyntax parameter, Queue<string> types, List<(string Type, string Name)> native, IEnumerable<string> enums)
    {
        if (!types.TryDequeue(out var type))
        {
            return null;
        }

        var name = parameter.Identifier.Text;
        native.Add((type, name));

        switch (parameter.Type!.ToString())
        {
            case "string" when type == "byte*":
                return $"NativeText.Read((nint){name})";
            case "string?" when type == "byte*":
                return $"{name} == null ? null : NativeText.Read((nint){name})";
            case "Span<byte>" when type is "byte*" or "nint" && types.TryDequeue(out var length) && length == "int":
                native.Add((length, $"{parameter.Identifier.ValueText}Length"));
                return $"new Span<byte>((void*){name}, {parameter.Identifier.ValueText}Length)";
            case var managed when parameter.Modifiers is [{ Text: "ref" or "in" } modifier] && type == $"{managed}*":
                return $"{modifier.Text} *{name}";
            case var managed when managed.EndsWith("Ptr", StringComparison.Ordinal) && type == $"{managed[..^3]}*":
                return name;
            case var managed when managed == type && parameter.Modifiers.Count == 0:
                return name;
            case var managed when type is "int" or "uint" && parameter.Modifiers.Count == 0 && enums.Contains(managed, StringComparer.Ordinal):
                return $"({managed}){name}";
            default:
                return null;
        }
    }
}
