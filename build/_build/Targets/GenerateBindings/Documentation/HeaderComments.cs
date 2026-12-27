using System.Text.RegularExpressions;
using Build.Data.BindingGeneration.Models;
using Build.Host;
using Build.Host.Cake;
using Build.Tools.ClangSharp;
using Cake.Core.IO;

namespace Build.Targets.GenerateBindings.Documentation;

/// <summary>Collects the comments in the headers of a family by the C name that they describe.</summary>
internal sealed partial class HeaderComments(BuildContext context, GenerationPlan plan, IClangSharpNativeReader reader, ICollection<string> diagnostics)
{
    public async Task<IReadOnlyDictionary<string, NativeComment>> ReadAsync(BindingGenerationConfig family, DirectoryPath staging)
    {
        var comments = new Dictionary<string, NativeComment>(StringComparer.Ordinal);
        var headers = family.HeaderSet!.Headers.Select(header => header.Name).Append(family.RequiredSurfaceHeader).OfType<string>();

        foreach (var header in headers)
        {
            var isSensitive = family.PlatformSensitiveHeaders.Contains(header, StringComparer.Ordinal);
            var views = isSensitive ? plan.Settings.PlatformViews.Prepend(null) : [null];

            foreach (var view in views)
            {
                var invocation = plan.Invocation(family, GenerationPlan.Codegens[^1], header, GenerationPlan.StagedRoot(staging, family), view);
                Add(await reader.ReadCommentsAsync(invocation, diagnostics, context.CancellationToken));
            }

            Add(ReadMacros(header, await context.ReadAllTextAsync(plan.HeaderFile(family, header))));
        }

        return comments;

        void Add(IEnumerable<NativeComment> found)
        {
            foreach (var comment in found.Where(comment => !CommentParser.IsAboutGroup(comment.Text)))
            {
                comments.TryAdd(comment.Name, comment);
            }
        }
    }

    /// <summary>Clang keeps no comment for a macro. It stands directly above it, or behind it on its last line.</summary>
    internal static IEnumerable<NativeComment> ReadMacros(string header, string text)
    {
        text = text.ReplaceLineEndings("\n");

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

    [GeneratedRegex(
        @"((?<above>/\*[*!](?!<)([^*]|\*(?!/))*\*/)[ \t]*\n[ \t]*)?^?[ \t]*#[ \t]*define[ \t]+(?<name>\w+)([^\n]*\\\n)*[^\n]*?(?<behind>/\*[*!]<([^*]|\*(?!/))*\*/)?[ \t]*$",
        RegexOptions.ExplicitCapture | RegexOptions.Multiline, 5000)]
    private static partial Regex Macro();
}
