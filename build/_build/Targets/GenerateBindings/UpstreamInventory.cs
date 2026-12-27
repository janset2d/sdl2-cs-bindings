using System.Text.RegularExpressions;
using Build.Data.BindingGeneration.Models;

namespace Build.Targets.GenerateBindings;

/// <summary>Finds what SDL brings and nobody has decided about, and decisions about what SDL no longer brings.</summary>
internal static partial class UpstreamInventory
{
    /// <param name="installed">The names of the headers in one include folder.</param>
    /// <param name="families">Every family that reads this folder, generated in this run or not.</param>
    public static IEnumerable<string> CheckHeaders(IReadOnlyCollection<string> installed, IReadOnlyCollection<BindingGenerationConfig> families)
    {
        var generated = families
            .SelectMany(family => family.HeaderSet!.Headers.Select(header => header.Name).Append(family.RequiredSurfaceHeader))
            .OfType<string>();
        var leftOut = families.SelectMany(family => family.HeaderSet!.LeftOut.Values.SelectMany(names => names)).ToHashSet(StringComparer.Ordinal);

        foreach (var header in installed.Except(generated, StringComparer.Ordinal).Except(leftOut, StringComparer.Ordinal).Order(StringComparer.Ordinal))
        {
            yield return $"The header '{header}' is new: name it in header_set.headers, or in header_set.left_out with the reason.";
        }

        foreach (var header in leftOut.Except(installed, StringComparer.Ordinal).Order(StringComparer.Ordinal))
        {
            yield return $"header_set.left_out names '{header}', and no such header is installed.";
        }
    }

    /// <summary>The names behind <c>--exclude</c> in a response file.</summary>
    public static IEnumerable<string> ExcludedNames(string responseFile)
    {
        var option = string.Empty;

        foreach (var line in responseFile.Split('\n').Select(line => line.Trim()).Where(line => line.Length > 0 && line[0] != '#'))
        {
            if (line.StartsWith("--", StringComparison.Ordinal))
            {
                option = line;
            }
            else if (option == "--exclude")
            {
                yield return line;
            }
        }
    }

    /// <param name="headers">The text of the headers that the family generates from.</param>
    /// <param name="exports">What the library exports, where SDL has a list of it.</param>
    /// <param name="imported">The native names that the generated code imports.</param>
    /// <param name="excluded">The names that the family leaves out.</param>
    public static IEnumerable<string> CheckFunctions(
        string headers, IReadOnlyCollection<string> exports, IReadOnlySet<string> imported, IReadOnlyCollection<string> excluded)
    {
        var declared = Declaration().Matches(headers).Select(match => match.Groups["name"].Value).Concat(exports);

        foreach (var function in declared.Except(imported, StringComparer.Ordinal).Except(excluded, StringComparer.Ordinal).Order(StringComparer.Ordinal))
        {
            yield return $"The function '{function}' is new or no longer generated: generate it, or exclude it in a response file with the reason.";
        }

        var words = Word().Matches(headers).Select(match => match.Value).Concat(exports).ToHashSet(StringComparer.Ordinal);

        // VK_DEFINE_HANDLE makes the name of a struct from the name of the handle and _T.
        foreach (var name in excluded.Where(name => !words.Contains(name) && !(name.EndsWith("_T", StringComparison.Ordinal) && words.Contains(name[..^2]))))
        {
            yield return $"'{name}' is excluded, and neither a header nor the list of exports names it.";
        }
    }

    [GeneratedRegex(@"^[ \t]*(extern\s+)?\w*(DECLSPEC|SCOPE)\b[^;{(#]*?\b(?<name>\w+)\s*\(", RegexOptions.ExplicitCapture | RegexOptions.Multiline, 1000)]
    private static partial Regex Declaration();

    [GeneratedRegex(@"\w+", RegexOptions.None, 1000)]
    private static partial Regex Word();
}
