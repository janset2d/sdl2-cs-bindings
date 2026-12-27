using System.Globalization;
using System.Text.RegularExpressions;

namespace Build.Targets.GenerateBindings.PostProcess;

/// <summary>What stands for one pointer in a friendly form, as the roster spells it: <c>utf8?</c>, <c>out</c> or <c>ReadOnlySpan(count)</c>.</summary>
/// <param name="Name">The kind without the mark for NULL and without a length.</param>
/// <param name="TakesNull">C gives NULL a meaning here.</param>
/// <param name="Length">The parameter that holds the length of a span, or its number of elements.</param>
/// <param name="Unit">The parameter that says how many bytes one of them has, as in <c>Span(maxnum*size)</c>. The form passes 1.</param>
internal sealed partial record FriendlyFormKind(string Name, bool TakesNull = false, string Length = "", string Unit = "")
{
    public const string Utf8 = "utf8";
    public const string Latin1 = "latin1";
    public const string Utf16 = "utf16";

    /// <summary>A UTF-8 text, or with a length an array of bytes, that SDL allocates for the caller. The form copies it and frees it.</summary>
    public const string Freed = "freed";

    public const string In = "in";
    public const string Ref = "ref";
    public const string Out = "out";
    public const string ReadOnlySpan = "ReadOnlySpan";
    public const string Span = "Span";

    /// <summary>A copy of the one value that the result points to.</summary>
    public const string Value = "value";

    /// <summary>The slot keeps its pointer, although another slot of the function has a form.</summary>
    public const string Pointer = "pointer";

    public bool IsText => Name is Utf8 or Latin1 or Utf16 || (Name == Freed && Length.Length == 0);

    public bool HasFixedLength => Length is [>= '1' and <= '9', ..] && int.TryParse(Length, NumberStyles.None, CultureInfo.InvariantCulture, out _);

    public static FriendlyFormKind Parse(string text) => Shape().Match(text) is { Success: true } kind
        ? new FriendlyFormKind(kind.Groups["name"].Value, kind.Groups["null"].Success, kind.Groups["length"].Value, kind.Groups["unit"].Value)
        : new FriendlyFormKind(text);

    [GeneratedRegex(@"^(?<name>\w+)(?<null>\?)?(\((?<length>\w+)(\*(?<unit>\w+))?\))?$", RegexOptions.ExplicitCapture)]
    private static partial Regex Shape();
}
