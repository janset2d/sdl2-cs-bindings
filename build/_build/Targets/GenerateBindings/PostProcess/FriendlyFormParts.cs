using System.Globalization;
using System.Text;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Build.Targets.GenerateBindings.PostProcess;

/// <summary>Collects the parameters of one friendly form and what turns them into the arguments of the pointer form.</summary>
internal sealed class FriendlyFormParts
{
    private readonly List<(string Text, bool HasDefault)> _parameters = [];
    private readonly List<string> _arguments = [];
    private readonly StringBuilder _checks = new();
    private readonly StringBuilder _locals = new();
    private readonly StringBuilder _pins = new();
    private readonly StringBuilder _outputs = new();

    public string Arguments => string.Join(", ", _arguments);

    /// <summary>C# allows a default only when every parameter behind it has one.</summary>
    public string Parameters
    {
        get
        {
            var firstDefault = _parameters.FindLastIndex(parameter => !parameter.HasDefault) + 1;
            return string.Join(", ", _parameters.Select((parameter, index) => index < firstDefault ? parameter.Text : $"{parameter.Text} = null"));
        }
    }

    /// <summary>The body that calls the pointer form.</summary>
    /// <param name="call">The call.</param>
    /// <param name="local">The local that holds its result.</param>
    /// <param name="ending">The statements that return something made of the local, or nothing.</param>
    public string Body(string call, string local, string? ending)
    {
        var statements = ending is null
            ? $"{call};\n{_outputs}"
            : $"var {local} = {call};\n{_outputs}{ending}\n";

        if (_outputs.Length == 0 && ending == $"return {local};")
        {
            statements = $"return {call};\n";
        }

        return _pins.Length == 0 ? $"{_checks}{_locals}{statements}" : $"{_checks}{_locals}{_pins}{{\n{statements}}}";
    }

    public void Add(ParameterSyntax parameter, FriendlyFormKind kind, bool byteSpans)
    {
        var identifier = parameter.Identifier.Text;
        var local = parameter.Identifier.ValueText;
        var element = (parameter.Type as PointerTypeSyntax)?.ElementType.ToString();
        var isBuffer = element is null;

        switch (kind.Name)
        {
            case FriendlyFormKind.Utf8 or FriendlyFormKind.Latin1:
                AddText(identifier, local, kind, isSpan: byteSpans && kind is { Name: FriendlyFormKind.Utf8, TakesNull: false });
                break;
            case FriendlyFormKind.Utf16:
                Add($"string {identifier}", $"(ushort*){local}Pointer");
                Pin($"char* {local}Pointer = {identifier} ?? throw new ArgumentNullException(nameof({identifier}))");
                break;
            case FriendlyFormKind.Freed:
                Add($"out string? {identifier}", $"&{local}Value");
                Line(_locals, $"byte* {local}Value = null;");
                Line(_outputs, $"{identifier} = {local}Value == null ? null : NativeText.ReadAndFree((nint){local}Value);");
                break;
            case FriendlyFormKind.In when kind.TakesNull:
                Add($"{element}? {identifier}", $"{identifier}.HasValue ? &{local}Value : null", hasDefault: true);
                Line(_locals, $"var {local}Value = {identifier}.GetValueOrDefault();");
                break;
            case FriendlyFormKind.In or FriendlyFormKind.Ref:
                Add($"{kind.Name} {element} {identifier}", $"{local}Pointer");
                Pin($"{element}* {local}Pointer = &{identifier}");
                break;
            case FriendlyFormKind.Out:
                // SDL leaves the value alone when it fails, and C# promises the caller one. It cannot be cleared in place, because the
                // caller may pass the same variable as an input.
                Add($"out {element} {identifier}", $"&{local}Value");
                Line(_locals, $"{element} {local}Value = default;");

                // SDL reads one field first, as in out(version,SDL_VERSION), and the function behind it fills that field.
                if (kind.Arguments.Split(',') is [var field, var filledBy])
                {
                    Line(_locals, $"{filledBy}(out {local}Value.{field});");
                }

                Line(_outputs, $"{identifier} = {local}Value;");
                break;
            case FriendlyFormKind.ReadOnlySpan or FriendlyFormKind.Span:
                AddSpan(identifier, local, kind, element ?? "byte", isBuffer ? "(nint)" : string.Empty);
                break;
            default:
                Add(parameter.WithAttributeLists(default).ToString(), identifier);
                break;
        }
    }

    /// <summary>The header decides whether SDL reads the pixels or writes them.</summary>
    public void AddPixels(ParameterSyntax parameter, FriendlyFormKind kind, string arguments)
    {
        var identifier = parameter.Identifier.Text;
        var isConstant = FriendlyFormsRewriter.NativeType(parameter.AttributeLists).StartsWith("const ", StringComparison.Ordinal);
        Line(_checks, $"PixelBuffer.Require({identifier}.Length, PixelBuffer.{kind.Name}({arguments}), nameof({identifier}));");
        Add(parameter, new FriendlyFormKind(isConstant ? FriendlyFormKind.ReadOnlySpan : FriendlyFormKind.Span), byteSpans: false);
    }

    /// <summary>
    /// SDL has given back the memory itself when it failed. No bytes are no failure, although their address can be NULL, so
    /// <paramref name="succeeded"/> tells the two apart.
    /// </summary>
    public void AddBytes(ParameterSyntax parameter, FriendlyFormKind kind, string succeeded)
    {
        var (identifier, memory) = (parameter.Identifier.Text, $"{parameter.Identifier.ValueText}Value");
        Add($"out byte[]? {identifier}", $"&{memory}");
        Line(_locals, $"byte* {memory} = null;");
        Line(_outputs, $"{identifier} = null;\nif ({succeeded})\n{{\n{CopyAndFree(kind, memory, $"{identifier} =")}\n}}");
    }

    /// <summary>The memory goes back as well when .NET has no array of that length.</summary>
    public static string CopyAndFree(FriendlyFormKind kind, string memory, string target)
    {
        var free = kind.Free.Length > 0 ? $"{kind.Free}({memory})" : $"SDL.SDL_free((nint){memory})";
        return $"try\n{{\n{target} new ReadOnlySpan<byte>((void*){memory}, checked((int){kind.Length})).ToArray();\n}}\nfinally\n{{\n{free};\n}}";
    }

    public void LeaveOut() => _arguments.Add("null");

    /// <summary>The span counts bytes.</summary>
    public void AddUnit() => _arguments.Add("1");

    /// <summary>The spans know their length, so its parameter goes.</summary>
    public void AddLength(ParameterSyntax parameter, IReadOnlyList<string> spans)
    {
        var name = parameter.Identifier.Text;

        if (parameter.Type is PointerTypeSyntax pointer)
        {
            var element = pointer.ElementType.ToString();
            Line(_locals, $"{element} {name} = default;");
            _arguments.Add($"&{name}");
            return;
        }

        var type = parameter.Type!.ToString();
        _arguments.Add(type == "int" ? $"{spans[0]}.Length" : $"({type}){spans[0]}.Length");

        foreach (var span in spans.Skip(1))
        {
            Check($"{span}.Length != {spans[0]}.Length", $"It needs as many elements as '{spans[0]}'.", span);
        }
    }

    private void AddText(string identifier, string local, FriendlyFormKind kind, bool isSpan)
    {
        var stringType = kind.TakesNull ? "string?" : "string";
        var type = isSpan ? "ReadOnlySpan<byte>" : stringType;
        var text = isSpan || kind.TakesNull ? identifier : $"{identifier} ?? throw new ArgumentNullException(nameof({identifier}))";
        var encoding = kind.Name == FriendlyFormKind.Latin1 ? ", latin1: true" : string.Empty;
        Add($"{type} {identifier}", $"{local}Pointer");
        Line(_locals, $"using var {local}Text = new NativeText({text}, stackalloc byte[NativeText.StackSize]{encoding});");
        Pin($"byte* {local}Pointer = {local}Text");
    }

    private void AddSpan(string identifier, string local, FriendlyFormKind kind, string element, string cast)
    {
        // An empty span has no address. Where NULL is an error in C, it stands on a value of its own: nothing to draw is no error.
        var needsAddress = !kind.TakesNull && !kind.HasFixedLength;
        var address = needsAddress ? $"{local}Pointer != null ? {local}Pointer : &{local}Empty" : $"{local}Pointer";
        Add($"{kind.Name}<{element}> {identifier}", cast.Length > 0 ? $"{cast}({address})" : address);
        Pin($"{element}* {local}Pointer = {identifier}");

        if (needsAddress)
        {
            Line(_locals, $"{element} {local}Empty = default;");
        }

        if (kind.HasFixedLength)
        {
            var isShort = $"{identifier}.Length < {kind.Length}";
            Check(kind.TakesNull ? $"{identifier}.Length != 0 && {isShort}" : isShort, $"It needs {kind.Length} elements.", identifier);
        }
    }

    private void Add(string parameter, string argument, bool hasDefault = false)
    {
        _parameters.Add((parameter, hasDefault));
        _arguments.Add(argument);
    }

    private void Pin(string declaration) => Line(_pins, $"fixed ({declaration})");

    private void Check(string condition, string message, string parameter) =>
        Line(_checks, $"if ({condition})\n{{\nthrow new ArgumentException(\"{message}\", nameof({parameter}));\n}}");

    private static void Line(StringBuilder target, string line) => target.Append(CultureInfo.InvariantCulture, $"{line}\n");
}
