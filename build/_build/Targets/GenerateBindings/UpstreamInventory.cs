using System.Text.RegularExpressions;
using Build.Data.BindingGeneration;
using Build.Data.BindingGeneration.Models;
using Build.Host;
using Build.Host.Cake;
using Cake.Common.Diagnostics;
using Cake.Core;
using Cake.Core.IO;

namespace Build.Targets.GenerateBindings;

/// <summary>Finds what SDL brings and nobody has decided about, and decisions about what SDL no longer brings.</summary>
internal sealed partial class UpstreamInventory(
    BuildContext context, GenerationPlan plan, IBindingGenerationConfigRepository configurations, IDynapiManifestRepository exportLists)
{
    /// <summary>A family outside this run still owns its headers, because all of them stand in one folder.</summary>
    public void RefuseUndecidedHeaders()
    {
        var families = configurations
            .EnumerateEnabledFamilies()
            .Select(family => configurations.Load(family).Value)
            .ToLookup(family => family.HeaderSet!.IncludeDir, StringComparer.Ordinal);
        var undecided = new List<string>();

        foreach (var family in plan.Families.DistinctBy(family => family.HeaderSet!.IncludeDir, StringComparer.Ordinal))
        {
            var installed = context.FileSystem.GetDirectory(plan.IncludeDirectory(family)).GetFiles("*.h", SearchScope.Current);
            undecided.AddRange(CheckHeaders([.. installed.Select(file => file.Path.GetFilename().FullPath)], [.. families[family.HeaderSet!.IncludeDir]]));
        }

        if (undecided.Count > 0)
        {
            throw new CakeException(string.Join('\n', undecided));
        }
    }

    /// <returns>The family with the exclusions of its response files, and what nobody has decided about.</returns>
    public async Task<(BindingGenerationConfig Complete, IReadOnlyList<string> Undecided)> CheckFunctionsAsync(
        BindingGenerationConfig family, IReadOnlySet<string> imported)
    {
        var headers = new List<string>();
        var excluded = new HashSet<string>(family.ExcludedFunctions, StringComparer.Ordinal);

        foreach (var header in GenerationPlan.Headers(family).Append(family.RequiredSurfaceHeader).OfType<string>())
        {
            headers.Add(await context.ReadAllTextAsync(plan.IncludeDirectory(family).CombineWithFilePath(header)));
        }

        foreach (var file in GenerationPlan.Headers(family).SelectMany(header => plan.ResponseFiles(family, header)).DistinctBy(file => file.FullPath, StringComparer.Ordinal))
        {
            excluded.UnionWith(ExcludedNames(await context.ReadAllTextAsync(file)));
        }

        // A list that is missing stops the run in the validator of the exports.
        IReadOnlyCollection<string> exports = family.Dynapi is not null && (await exportLists.LoadAsync(context.CancellationToken)).TryGetValue(out var list)
            ? list.PublicSymbols
            : [];
        string[] undecided = [.. CheckFunctions(string.Join('\n', headers), exports, imported, excluded)];

        foreach (var function in undecided)
        {
            context.Error("{0}: {1}", family.FamilyId, function);
        }

        return (family with { ExcludedFunctions = [with(StringComparer.Ordinal), .. excluded] }, undecided);
    }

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
