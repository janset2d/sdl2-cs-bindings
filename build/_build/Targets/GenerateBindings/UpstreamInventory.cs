using System.Text.RegularExpressions;
using Build.Data.BindingGeneration;
using Build.Data.BindingGeneration.Models;
using Build.Host;
using Build.Host.Cake;
using Build.Tools.ClangSharp;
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
            var folder = plan.IncludeDirectory(family);
            var installed = context.FileSystem.GetDirectory(folder).GetFiles("*.h", SearchScope.Recursive);
            undecided.AddRange(CheckHeaders([.. installed.Select(file => folder.GetRelativePath(file.Path).FullPath)], [.. families[family.HeaderSet!.IncludeDir]]));
        }

        if (undecided.Count > 0)
        {
            throw new CakeException(string.Join('\n', undecided));
        }
    }

    /// <param name="family">The family whose code stands in <paramref name="generated"/>.</param>
    /// <param name="imported">The native names that the generated code imports.</param>
    /// <param name="generated">The folder with the generated code of all backends.</param>
    /// <returns>The family with the exclusions of its response files, and what nobody has decided about.</returns>
    public async Task<(BindingGenerationConfig Complete, IReadOnlyList<string> Undecided)> CheckDeclarationsAsync(
        BindingGenerationConfig family, IReadOnlySet<string> imported, DirectoryPath generated)
    {
        var headers = GenerationPlan.Headers(family)
            .Append(family.RequiredSurfaceHeader)
            .OfType<string>()
            .Select(header => plan.IncludeDirectory(family).CombineWithFilePath(header));
        var excluded = new HashSet<string>(family.ExcludedFunctions, StringComparer.Ordinal);

        foreach (var file in GenerationPlan.Headers(family).SelectMany(header => plan.ResponseFiles(family, header)).DistinctBy(file => file.FullPath, StringComparer.Ordinal))
        {
            var options = await ClangSharpFrontend.ReadOptionsAsync(context, file, context.Paths.RepoRoot);
            excluded.UnionWith(options.Where(option => option.Key == "--exclude").Select(option => option.Value));
        }

        // A list that is missing stops the run in the validator of the exports.
        IReadOnlyCollection<string> exports = family.Dynapi is not null && (await exportLists.LoadAsync(context.CancellationToken)).TryGetValue(out var list)
            ? list.PublicSymbols
            : [];
        var source = Comment().Replace(await ReadAsync(headers), " ");
        var code = await ReadAsync(context.FileSystem.GetDirectory(generated).GetFiles("*.cs", SearchScope.Recursive).Select(file => file.Path));
        var project = context.Paths.RepoRoot.CombineWithFilePath(family.GenerationProject).GetDirectory();
        var byHand = await ReadAsync(context.FileSystem.GetDirectory(project).GetFiles("*.cs", SearchScope.Current).Select(file => file.Path));
        string[] undecided =
        [
            .. CheckFunctions(source, exports, imported, excluded),
            .. CheckTypes(source, code, excluded, [.. family.LeftOutTypes.Values.SelectMany(names => names)]),
            .. CheckMacros(source, code + '\n' + byHand, [.. family.LeftOutMacros.Values.SelectMany(names => names)]),
            .. CheckHandles(source, family.OpaqueHandles.AutoDetectWellKnown.Select(handle => handle.Name)),
        ];

        foreach (var declaration in undecided)
        {
            context.Error("{0}: {1}", family.FamilyId, declaration);
        }

        return (family with { ExcludedFunctions = [with(StringComparer.Ordinal), .. excluded] }, undecided);
    }

    /// <param name="installed">The headers below one include folder.</param>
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

    /// <param name="headers">The headers that the family generates from, without comments.</param>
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

        var words = Words(headers);
        words.UnionWith(exports);

        // VK_DEFINE_HANDLE makes the name of a struct from the name of the handle and _T.
        foreach (var name in excluded.Where(name => !words.Contains(name) && !(name.EndsWith("_T", StringComparison.Ordinal) && words.Contains(name[..^2]))))
        {
            yield return $"'{name}' is excluded, and neither a header nor the list of exports names it.";
        }
    }

    /// <summary>A type that the parse reaches is generated by itself. This finds one behind a condition that no platform view opens.</summary>
    public static IEnumerable<string> CheckTypes(string headers, string code, IReadOnlyCollection<string> excluded, IReadOnlyCollection<string> leftOut)
    {
        var declared = TypeDeclaration().Matches(headers).Select(match => match.Groups["name"].Value).ToHashSet(StringComparer.Ordinal);

        var decided = Words(code);
        decided.UnionWith([.. excluded, .. leftOut]);

        foreach (var type in declared.Except(decided, StringComparer.Ordinal).Order(StringComparer.Ordinal))
        {
            yield return $"The type '{type}' is new or no longer generated: generate it, or name it in left_out_types with the reason.";
        }

        foreach (var type in leftOut.Except(declared, StringComparer.Ordinal).Order(StringComparer.Ordinal))
        {
            yield return $"left_out_types names '{type}', and no header declares it.";
        }
    }

    /// <param name="headers">The headers that the family generates from, without comments.</param>
    /// <param name="code">The generated code and the hand-written files beside it.</param>
    /// <param name="leftOut">The macros that the family leaves out.</param>
    public static IEnumerable<string> CheckMacros(string headers, string code, IReadOnlyCollection<string> leftOut)
    {
        var defined = MacroDefinition().Matches(headers).Select(match => match.Groups["name"].Value).ToHashSet(StringComparer.Ordinal);
        var methods = PublicMethod().Matches(code).Select(match => match.Groups["name"].Value);

        foreach (var macro in defined.Except(methods, StringComparer.Ordinal).Except(leftOut, StringComparer.Ordinal).Order(StringComparer.Ordinal))
        {
            yield return $"The macro '{macro}' is new or no longer there: wrap it in the header of macro_header, write it in C#, or name it in left_out_macros with the reason.";
        }

        foreach (var macro in leftOut.Except(defined, StringComparer.Ordinal).Order(StringComparer.Ordinal))
        {
            yield return $"left_out_macros names '{macro}', and no header defines it.";
        }
    }

    /// <summary>The generator would drop the fields and go on with the handle.</summary>
    public static IEnumerable<string> CheckHandles(string headers, IEnumerable<string> handles) => handles
        .Where(handle => Regex.IsMatch(headers, $@"\bstruct\s+_?{handle}\s*\{{", RegexOptions.None, TimeSpan.FromSeconds(1)))
        .Select(handle => $"The handle '{handle}' has fields now: decide in opaque_handles whether it stays one.");

    private async Task<string> ReadAsync(IEnumerable<FilePath> files)
    {
        var texts = new List<string>();

        foreach (var file in files)
        {
            texts.Add(await context.ReadAllTextAsync(file));
        }

        return string.Join('\n', texts);
    }

    private static HashSet<string> Words(string text) => Word().Matches(text).Select(match => match.Value).ToHashSet(StringComparer.Ordinal);

    [GeneratedRegex(@"/\*.*?\*/|//[^\n]*", RegexOptions.Singleline, 1000)]
    private static partial Regex Comment();

    /// <summary>The name stands behind SDLCALL, because an annotation with brackets can stand before it. SDL2_gfx has no SDLCALL.</summary>
    [GeneratedRegex(
        @"^[\w \t]*(DECLSPEC\b[^;{#]*?\bSDLCALL[\s*]+|(DECLSPEC|SCOPE)\b(?![^;{#]*\bSDLCALL\b)[^;{(#]*?\b)(?<name>\w+)\s*\(",
        RegexOptions.ExplicitCapture | RegexOptions.Multiline, 1000)]
    private static partial Regex Declaration();

    /// <summary>A name behind a brace counts at the start of a line only, because the unions inside a record end the same way.</summary>
    [GeneratedRegex(
        @"^\s*typedef\s+(struct|union|enum)\b[^;{]*(\{([^\n]*|[^{}]*)\}\s*|\b)(?<name>\w+)\s*;" +
        @"|^\}\s*(?<name>\w+)\s*;" +
        @"|^\s*(struct|union|enum)\s+(?<name>\w+)\s*\{" +
        @"|\btypedef\b[^;{(]*\(\s*(\w+\s*)?\*\s*(?<name>\w+)\s*\)\s*\(",
        RegexOptions.ExplicitCapture | RegexOptions.Multiline, 1000)]
    private static partial Regex TypeDeclaration();

    [GeneratedRegex(@"^[ \t]*#[ \t]*define[ \t]+(?<name>\w+)\(", RegexOptions.ExplicitCapture | RegexOptions.Multiline, 1000)]
    private static partial Regex MacroDefinition();

    [GeneratedRegex(@"^\s*public static [^=;{(]*?\b(?<name>\w+)\(", RegexOptions.ExplicitCapture | RegexOptions.Multiline, 1000)]
    private static partial Regex PublicMethod();

    [GeneratedRegex(@"\w+", RegexOptions.None, 1000)]
    private static partial Regex Word();
}
