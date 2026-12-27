using System.Text.RegularExpressions;

namespace Build.Targets.GenerateBindings.Documentation;

/// <summary>A paragraph, one item of a list or a block of code in a text of SDL.</summary>
/// <param name="Mark">What stands before an item, as in <c>- </c> or <c>1. </c>. The fence before a block of code.</param>
/// <param name="Text">The text behind the mark, with the line breaks of SDL.</param>
internal sealed partial record MarkdownBlock(string Mark, string Text)
{
    private const string Fence = "```";

    public bool IsCode => Mark == Fence;

    public bool IsItem => Mark.Length > 0 && !IsCode;

    public bool IsNumbered => IsItem && char.IsDigit(Mark[0]);

    public static IReadOnlyList<MarkdownBlock> Split(string markdown)
    {
        var blocks = new List<MarkdownBlock>();
        var isOpen = false;

        foreach (var line in markdown.Split('\n'))
        {
            var isFence = line.TrimStart().StartsWith(Fence, StringComparison.Ordinal);

            if (isOpen && blocks[^1].IsCode)
            {
                isOpen = !isFence;
                Append(isFence ? string.Empty : $"{line}\n");
            }
            else if (isFence)
            {
                blocks.Add(new MarkdownBlock(Fence, string.Empty));
                isOpen = true;
            }
            else if (ItemStart().Match(line) is { Success: true } item)
            {
                blocks.Add(new MarkdownBlock(item.Groups["mark"].Value, item.Groups["text"].Value));
                isOpen = true;
            }
            else if (string.IsNullOrWhiteSpace(line))
            {
                isOpen = false;
            }
            else if (isOpen)
            {
                Append($"\n{line}");
            }
            else if (blocks is [.., { IsItem: true }] && char.IsWhiteSpace(line[0]))
            {
                // A further paragraph of the same item.
                Append($"\n\n{line}");
                isOpen = true;
            }
            else
            {
                blocks.Add(new MarkdownBlock(string.Empty, line));
                isOpen = true;
            }
        }

        return blocks;

        void Append(string text) => blocks[^1] = blocks[^1] with { Text = blocks[^1].Text + text };
    }

    public static string Join(IEnumerable<MarkdownBlock> blocks) =>
        string.Join("\n\n", blocks.Select(block => block.IsCode ? $"{Fence}\n{block.Text.TrimEnd()}\n{Fence}" : block.Mark + block.Text));

    [GeneratedRegex(@"^[ \t]*(?<mark>([-*]|\d+\.)[ \t]+)(?<text>\S.*)$", RegexOptions.ExplicitCapture, 1000)]
    private static partial Regex ItemStart();
}
