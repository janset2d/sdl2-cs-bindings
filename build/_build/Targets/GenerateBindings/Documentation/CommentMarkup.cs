using System.Text.RegularExpressions;

namespace Build.Targets.GenerateBindings.Documentation;

/// <summary>
/// Turns the Markdown of SDL into the tags of XML documentation: paragraphs, lists, code, emphasis and links. The lines stay as SDL breaks
/// them, so a new text of SDL gives a small diff.
/// </summary>
/// <param name="link">The <c>cref</c> of a C name, or nothing when the family has no such name.</param>
internal sealed partial class CommentMarkup(Func<string, string?> link)
{
    /// <summary>A single paragraph stands in its tag without another tag around it.</summary>
    public string Text(string markdown) => MarkdownBlock.Split(markdown) is [{ IsCode: false, IsItem: false } single]
        ? Paragraph(single.Text)
        : string.Join('\n', Blocks(markdown));

    public IEnumerable<string> Blocks(string markdown)
    {
        var rest = MarkdownBlock.Split(markdown);

        while (rest is [var block, ..])
        {
            var items = rest.TakeWhile(item => item.IsItem).ToArray();
            rest = [.. rest.Skip(Math.Max(items.Length, 1))];

            if (items.Length > 0)
            {
                var lines = items.Select(item => $"<item><description>{Inline(item.Text)}</description></item>");
                yield return $"<list type=\"{(block.IsNumbered ? "number" : "bullet")}\">\n{string.Join('\n', lines)}\n</list>";
            }
            else
            {
                var text = block.IsCode ? Code(block.Text) : Paragraph(block.Text);
                yield return text.StartsWith("<code>", StringComparison.Ordinal) ? text : $"<para>{text}</para>";
            }
        }
    }

    /// <summary>A table or a drawing keeps its shape.</summary>
    private string Paragraph(string text) => Drawing().IsMatch(text) ? Code(text) : Inline(text);

    private string Inline(string text) => string.Concat(CodeSpan()
        .Split(LineIndentation().Replace(text, string.Empty))
        .Select((part, index) => index % 2 == 1 ? Span(part) : Prose(part)));

    private string Span(string code) => Name().Match(code) is { Success: true } name && name.Length == code.Length && Link(name) is { } linked
        ? linked
        : $"<c>{Escape(code.Replace(@"\\", @"\", StringComparison.Ordinal))}</c>";

    private string Prose(string text)
    {
        if (InlineCommand().Match(text) is { Success: true } unknown)
        {
            throw new InvalidDataException($"the command '{unknown.Value}' has no translation inside a text");
        }

        var emphasized = Italic().Replace(Bold().Replace(Escape(text), "<b>${text}</b>"), "<i>${text}</i>");
        return Name().Replace(emphasized, name => Link(name) ?? name.Value);
    }

    private string? Link(Match name) => link(name.Groups["name"].Value) is { } target ? $"<see cref=\"{target}\">{name.Value}</see>" : null;

    private static string Code(string code) => $"<code>\n{Escape(code.TrimEnd())}\n</code>";

    private static string Escape(string text) => text
        .Replace("&", "&amp;", StringComparison.Ordinal)
        .Replace("<", "&lt;", StringComparison.Ordinal)
        .Replace(">", "&gt;", StringComparison.Ordinal);

    [GeneratedRegex(@"^\s*[|+]|^ {4,}\S|--\+|\+--", RegexOptions.Multiline, 1000)]
    private static partial Regex Drawing();

    [GeneratedRegex(@"^[ \t]+", RegexOptions.Multiline, 1000)]
    private static partial Regex LineIndentation();

    [GeneratedRegex(@"(?<!`)`(?<code>[^`\n]+)`(?!`)", RegexOptions.ExplicitCapture, 1000)]
    private static partial Regex CodeSpan();

    [GeneratedRegex(@"\b(?<name>[A-Za-z_]\w*)(\(\))?", RegexOptions.ExplicitCapture, 1000)]
    private static partial Regex Name();

    [GeneratedRegex(@"(?<![\w\\])\\[a-z]{2,}\b", RegexOptions.None, 1000)]
    private static partial Regex InlineCommand();

    [GeneratedRegex(@"\*\*(?<text>[^*\n]+)\*\*", RegexOptions.ExplicitCapture, 1000)]
    private static partial Regex Bold();

    [GeneratedRegex(@"(?<![\w*])(?<mark>[*_])(?<text>[A-Za-z][^*_\n]*)\k<mark>(?![\w*])", RegexOptions.ExplicitCapture, 1000)]
    private static partial Regex Italic();
}
