using System.Text.RegularExpressions;

namespace Build.Targets.GenerateBindings.Documentation;

/// <summary>Takes a Doxygen comment apart at its commands. A command that it does not know is an error, so no text of SDL is lost in silence.</summary>
internal static partial class CommentParser
{
    private const string Fence = "```";
    private static readonly string[] GroupCommands = ["name", "file", "defgroup"];

    /// <summary>The last two say again which declaration follows.</summary>
    private static readonly string[] Known = ["brief", "param", "return", "returns", "since", "threadsafety", "deprecated", "sa", .. GroupCommands, "typedef", "struct"];

    public static CommentSections Parse(string comment)
    {
        var sections = new List<(string Command, List<string> Lines)> { ("brief", []) };
        var isCode = false;

        foreach (var line in Lines(comment))
        {
            isCode ^= line.TrimStart().StartsWith(Fence, StringComparison.Ordinal);

            if (!isCode && Command().Match(line) is { Success: true } start)
            {
                sections.Add((start.Groups["name"].Value, [start.Groups["text"].Value]));
            }
            else if (sections[^1].Command == "sa" && line.Length == 0)
            {
                // What follows the names after an empty line is a part of the description.
                sections.Add(("brief", []));
            }
            else
            {
                sections[^1].Lines.Add(line);
            }
        }

        if (isCode)
        {
            throw new InvalidDataException("a block of code has no end");
        }

        var texts = sections.ConvertAll(section => (section.Command, Text: Dedent(section.Lines).Trim('\n')));

        if (texts.Find(section => !Known.Contains(section.Command, StringComparer.Ordinal)).Command is { } unknown)
        {
            throw new InvalidDataException($"the command '\\{unknown}' has no translation");
        }

        return new CommentSections(
            Join("brief"),
            texts
                .Where(section => section.Command == "param")
                .Select(section => ParameterText().Match(section.Text))
                .ToDictionary(match => match.Groups["name"].Value, match => match.Groups["text"].Value, StringComparer.Ordinal),
            Join("return", "returns"),
            [.. texts
                .Where(section => section.Command is "since" or "threadsafety" or "deprecated")
                .Select(section => section.Command == "deprecated" ? $"Deprecated: {section.Text}" : section.Text)],
            [.. texts
                .Where(section => section.Command == "sa")
                .SelectMany(section => section.Text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries))
                .Select(name => name.TrimEnd('(', ')'))],
            texts.Exists(section => GroupCommands.Contains(section.Command, StringComparer.Ordinal)));

        string Join(params string[] commands) =>
            string.Join("\n\n", texts.Where(section => commands.Contains(section.Command, StringComparer.Ordinal)).Select(section => section.Text)).Trim('\n');
    }

    private static string[] Lines(string comment)
    {
        var lines = Marks().Replace(comment.ReplaceLineEndings("\n"), string.Empty).Split('\n');
        return Dedent([.. lines.Select((line, index) => index == 0 ? line : Star().Replace(line, string.Empty))]).Split('\n');
    }

    /// <summary>The first line stands behind a mark or a command. The indentation that all others share has no meaning.</summary>
    private static string Dedent(List<string> lines)
    {
        var further = lines.Skip(1).Select(line => line.TrimEnd()).ToArray();
        var indentation = further.Where(line => line.Length > 0).Select(line => line.Length - line.TrimStart().Length).DefaultIfEmpty(0).Min();
        return string.Join('\n', further.Select(line => line.Length == 0 ? line : line[indentation..]).Prepend(lines.Count == 0 ? string.Empty : lines[0].Trim()));
    }

    [GeneratedRegex(@"^/\*[*!]<?|\*/$", RegexOptions.None, 1000)]
    private static partial Regex Marks();

    [GeneratedRegex(@"^[ \t]*\*?", RegexOptions.None, 1000)]
    private static partial Regex Star();

    [GeneratedRegex(@"^\s*[\\@](?<name>[a-z]+)\b[ \t]*(?<text>.*)$", RegexOptions.ExplicitCapture, 1000)]
    private static partial Regex Command();

    [GeneratedRegex(@"^(?<name>\S+)\s*(?<text>.*)$", RegexOptions.ExplicitCapture | RegexOptions.Singleline, 1000)]
    private static partial Regex ParameterText();
}
