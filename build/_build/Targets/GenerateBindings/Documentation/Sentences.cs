using System.Text.RegularExpressions;

namespace Build.Targets.GenerateBindings.Documentation;

/// <summary>Walks over the sentences of a text of SDL. A block of code counts as one sentence.</summary>
internal static partial class Sentences
{
    /// <summary>One form for a sentence, wherever SDL breaks its lines.</summary>
    public static string Normalize(string sentence) => WhiteSpace().Replace(sentence, " ").Trim();

    /// <param name="text">The text in Markdown.</param>
    /// <param name="change">Gives what stands for a sentence. An empty text drops it.</param>
    public static string Change(string text, Func<string, string> change) => MarkdownBlock.Join(MarkdownBlock
        .Split(text)
        .Select(block => block with { Text = block.IsCode ? change(block.Text) : ChangeProse(block.Text, change) })
        .Where(block => block.Text.Length > 0));

    private static string ChangeProse(string text, Func<string, string> change) => Sentence()
        .Replace(text, match => change(match.Groups["sentence"].Value) is { Length: > 0 } kept ? kept + match.Groups["space"].Value : string.Empty)
        .TrimEnd();

    [GeneratedRegex(@"\s+", RegexOptions.None, 1000)]
    private static partial Regex WhiteSpace();

    [GeneratedRegex(@"(?<sentence>\S.*?([.!?]\)?(?=\s+[A-Z`""*(])|\z))(?<space>\s*)", RegexOptions.ExplicitCapture | RegexOptions.Singleline, 1000)]
    private static partial Regex Sentence();
}
