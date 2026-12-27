using System.Globalization;
using System.Text.RegularExpressions;

namespace Build.Targets.GenerateBindings.PostProcess;

/// <summary>What stands for one pointer in a friendly form, as the roster spells it: <c>utf8?</c>, <c>out</c> or <c>ReadOnlySpan(count)</c>.</summary>
/// <param name="Name">The kind without the mark for NULL and without a length.</param>
/// <param name="TakesNull">C gives NULL a meaning here.</param>
/// <param name="Length">The parameter that holds the length of a span, or its number of elements.</param>
/// <param name="Unit">The parameter that says how many bytes one of them has, as in <c>Span(maxnum*size)</c>. The form passes 1.</param>
/// <param name="Arguments">What the length of pixels follows from, as in <c>Pixels(src_format,width,height,src_pitch)</c>. <c>PixelBuffer</c> computes it.</param>
/// <param name="Free">The function that takes the memory back, as in <c>bytes(audio_len,SDL_FreeWAV)</c>.</param>
internal sealed partial record FriendlyFormKind(string Name, bool TakesNull = false, string Length = "", string Unit = "", string Arguments = "", string Free = "")
{
    public const string Utf8 = "utf8";
    public const string Latin1 = "latin1";
    public const string Utf16 = "utf16";

    /// <summary>A UTF-8 text that SDL allocates for the caller. The form copies it and frees it.</summary>
    public const string Freed = "freed";

    /// <summary>
    /// Bytes that SDL allocates for the caller, as the result or behind an output, with the parameter that holds their length. The form copies
    /// them into an array and frees them with <c>SDL_free</c>, or with the function that stands behind the length.
    /// </summary>
    public const string Bytes = "bytes";

    public const string In = "in";
    public const string Ref = "ref";
    public const string Out = "out";
    public const string ReadOnlySpan = "ReadOnlySpan";
    public const string Span = "Span";

    /// <summary>A copy of the one value that the result points to.</summary>
    public const string Value = "value";

    /// <summary>The slot keeps its pointer, although another slot of the function has a form.</summary>
    public const string Pointer = "pointer";

    /// <summary>A delegate in the place of a function pointer. No roster names this kind; the type of the parameter does.</summary>
    public const string Callback = "callback";

    /// <summary>A callback that answers with a <c>bool</c>, where C returns 1 or 0.</summary>
    public const string Predicate = "predicate";

    /// <summary>What C hands to a callback again. A delegate holds that itself, so the form has no such parameter.</summary>
    public const string UserData = "userdata";

    public bool IsCallback => Name is Callback or Predicate;

    /// <summary>A span of pixels. The name is that of the method of <c>PixelBuffer</c> that computes how many bytes SDL reads or writes.</summary>
    public bool IsPixels => Arguments.Length > 0 && Name is "Pixels" or "LumaPlane" or "ChromaPlane" or "ChromaPairs";

    /// <summary>One value takes no arguments, or an output two: the field that SDL reads first, and the function that fills it.</summary>
    public bool FitsOneValue => Arguments.Length == 0 || (Name == Out && Arguments.Split(',').Length == 2);

    /// <summary>The key of the result among the parameters of a form.</summary>
    public const string Result = "return";

    /// <summary>The list of the kinds that the text of SDL has a rule for. A new kind stops the generation until it has one.</summary>
    public bool IsKnown => IsText || Name is In or Ref or Out or ReadOnlySpan or Span or Value or Bytes or Pointer or UserData || IsPixels || IsCallback;

    /// <summary>The function that takes back the bytes that SDL allocated.</summary>
    public string Release => Free.Length > 0 ? Free : "SDL_free";

    public bool IsText => Name is Utf8 or Latin1 or Utf16 or Freed;

    public bool HasFixedLength => Length is [>= '1' and <= '9', ..] && int.TryParse(Length, NumberStyles.None, CultureInfo.InvariantCulture, out _);

    public static FriendlyFormKind Parse(string text) => Shape().Match(text) is { Success: true } kind
        ? new FriendlyFormKind(kind.Groups["name"].Value, kind.Groups["null"].Success, kind.Groups["length"].Value, kind.Groups["unit"].Value)
        {
            Arguments = kind.Groups["arguments"].Value,
            Free = kind.Groups["free"].Value,
        }
        : new FriendlyFormKind(text);

    [GeneratedRegex(
        @"^(?<name>bytes)\((?<length>\w+)(,(?<free>\w+))?\)$|^(?<name>\w+)(?<null>\?)?(\((?<length>\w+)(\*(?<unit>\w+))?\)|\((?<arguments>\w+,[\w,]+)\))?$",
        RegexOptions.ExplicitCapture)]
    private static partial Regex Shape();
}
