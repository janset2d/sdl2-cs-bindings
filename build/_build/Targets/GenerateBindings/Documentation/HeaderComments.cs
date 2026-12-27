using System.Text.RegularExpressions;
using Build.Data.BindingGeneration.Models;
using Build.Host;
using Build.Host.Cake;
using Build.Tools.ClangSharp;
using Cake.Core.IO;

namespace Build.Targets.GenerateBindings.Documentation;

/// <summary>Collects the comments in the headers of a family, those that belong to nothing included.</summary>
internal sealed partial class HeaderComments(BuildContext context, GenerationPlan plan, IClangSharpNativeReader reader, ICollection<string> diagnostics)
{
    public async Task<IReadOnlyList<NativeComment>> ReadAsync(BindingGenerationConfig family, DirectoryPath staging)
    {
        var comments = new List<NativeComment>();
        var headers = family.HeaderSet!.Headers.Select(header => header.Name).Append(family.RequiredSurfaceHeader).OfType<string>();

        foreach (var header in headers)
        {
            var isSensitive = family.PlatformSensitiveHeaders.Contains(header, StringComparer.Ordinal);
            var views = isSensitive ? plan.Settings.PlatformViews.Prepend(null) : [null];
            var text = (await context.ReadAllTextAsync(plan.HeaderFile(family, header))).ReplaceLineEndings("\n");

            foreach (var view in views)
            {
                var invocation = plan.Invocation(family, GenerationPlan.Codegens[^1], header, GenerationPlan.StagedRoot(staging, family), view);
                comments.AddRange((await reader.ReadCommentsAsync(invocation, diagnostics, context.CancellationToken)).Select(comment => WithCommentAbove(comment, text)));
            }

            comments.AddRange(ReadMacros(header, text));
        }

        return comments;
    }

    /// <summary>Clang keeps the comment behind a field and drops the one above it, which says what the field is.</summary>
    /// <param name="comment">What Clang gives.</param>
    /// <param name="header">The text of its header.</param>
    internal static NativeComment WithCommentAbove(NativeComment comment, string header)
    {
        if (!comment.Text.StartsWith("/**<", StringComparison.Ordinal))
        {
            return comment;
        }

        var lines = string.Join('\n', header.Split('\n').Take((int)comment.Line - 1));
        return LastComment().Match(lines) is { Success: true } above
            ? comment with { Text = $"/**{above.Groups["text"].Value.TrimEnd()}\n *\n *{comment.Text["/**<".Length..]}" }
            : comment;
    }

    /// <summary>Clang keeps no comment for a macro. It stands directly above it, or behind it on its last line.</summary>
    internal static IEnumerable<NativeComment> ReadMacros(string header, string text)
    {
        foreach (var groups in Macro().Matches(text).Select(macro => macro.Groups))
        {
            var name = groups["name"];
            var comment = groups["above"].Success ? groups["above"] : groups["behind"];

            if (comment.Success)
            {
                yield return new NativeComment(name.Value, comment.Value, header, (uint)text.AsSpan(0, name.Index).Count('\n') + 1, []);
            }
        }
    }

    /// <summary>A comment that ends the line above a declaration.</summary>
    [GeneratedRegex(@"/\*\*(?<text>[^<*]([^*]|\*(?!/))*)\*/[ \t]*\z", RegexOptions.ExplicitCapture | RegexOptions.RightToLeft, 1000)]
    private static partial Regex LastComment();

    /// <summary>A comment can also stand above the condition that lets a program define the macro first.</summary>
    [GeneratedRegex(
        @"((?<above>/\*[*!](?!<)([^*]|\*(?!/))*\*/)[ \t]*\n([ \t]*#[ \t]*ifndef[ \t]+(?<guarded>\w+)[ \t]*\n(?=[ \t]*#[ \t]*define[ \t]+\k<guarded>\b))?[ \t]*)?"
        + @"^?[ \t]*#[ \t]*define[ \t]+(?<name>\w+)([^\n]*\\\n)*[^\n]*?(?<behind>/\*[*!]<([^*]|\*(?!/))*\*/)?[ \t]*$",
        RegexOptions.ExplicitCapture | RegexOptions.Multiline, 5000)]
    private static partial Regex Macro();
}
