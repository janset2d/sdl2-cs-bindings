using System.Collections.Immutable;
using System.Text.RegularExpressions;
using Build.Data.BindingGeneration;
using Build.Data.BindingGeneration.Models;
using Build.Host;
using Build.Host.Cake;
using Build.Targets.GenerateBindings.PostProcess;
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

    /// <summary>Read the headers before the response files or the constant filter can hide a new member.</summary>
    public async Task RefuseUndecidedConstantsAsync()
    {
        foreach (var family in plan.Families.Where(family => family.NamedGroups.Count != 0))
        {
            var headers = family.HeaderSet!.Headers.Select(header => header.Name).Append(family.RequiredSurfaceHeader).OfType<string>();
            var source = await ReadAsync(headers.Select(header => plan.HeaderFile(family, header)));
            var errors = CheckNamedGroups(source, family.NamedGroups).ToArray();

            if (errors.Length != 0)
            {
                throw new CakeException($"{family.FamilyId}: named_groups:\n{string.Join('\n', errors)}");
            }
        }
    }

    public static IEnumerable<string> CheckNamedGroups(string headers, IReadOnlyDictionary<string, NamedGroupConfig> groups)
    {
        // C splices physical lines before it recognizes comments or preprocessing directives.
        var source = headers.ReplaceLineEndings("\n").Replace("\\\n", string.Empty, StringComparison.Ordinal);
        var constants = ConstantDefinition().Matches(Comment().Replace(source, " ")).Select(match => match.Groups["name"].Value).ToHashSet(StringComparer.Ordinal);
        var owners = new Dictionary<string, string>(StringComparer.Ordinal);

        foreach (var (name, group) in groups.OrderBy(entry => entry.Key, StringComparer.Ordinal))
        {
            if (group.Members.Count == 0 || string.IsNullOrWhiteSpace(group.Sdl3Version) || group.LeftOut.Keys.Any(string.IsNullOrWhiteSpace))
            {
                yield return $"{name}: supply members, the SDL3 version and a reason for each exclusion.";
            }

            var declared = constants.Where(member => EnumSlotEdits.Fits(group.Pattern, member)).ToHashSet(StringComparer.Ordinal);
            var decided = group.Members.ToHashSet(StringComparer.Ordinal);

            var exclusions = group.LeftOut.Values.SelectMany(names => names);

            foreach (var member in exclusions.Where(member => !decided.Add(member)).Order(StringComparer.Ordinal))
            {
                yield return $"{name}: duplicate decision for '{member}'.";
            }

            foreach (var member in declared.Except(decided, StringComparer.Ordinal).Order(StringComparer.Ordinal))
            {
                yield return $"{name}: add '{member}' to members or leave it out with the reason.";
            }

            foreach (var member in decided.Except(declared, StringComparer.Ordinal).Order(StringComparer.Ordinal))
            {
                yield return $"{name}: no matching definition for '{member}' in the headers.";
            }

            foreach (var member in group.Members.Where(member => !owners.TryAdd(member, name)))
            {
                yield return $"'{member}' belongs to both {owners[member]} and {name}.";
            }
        }
    }

    [GeneratedRegex(@"^[ \t]*#[ \t]*define[ \t]+(?<name>\w+)\b(?!\()", RegexOptions.ExplicitCapture | RegexOptions.Multiline, Timeout.Infinite)]
    private static partial Regex ConstantDefinition();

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
            .Select(header => plan.HeaderFile(family, header));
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
        var commented = await ReadAsync(headers);
        var source = Comment().Replace(commented, " ");
        var code = await ReadAsync(context.FileSystem.GetDirectory(generated).GetFiles("*.cs", SearchScope.Recursive).Select(file => file.Path));
        var project = context.Paths.RepoRoot.CombineWithFilePath(family.GenerationProject).GetDirectory();
        var byHand = await ReadAsync(context.FileSystem.GetDirectory(project).GetFiles("*.cs", SearchScope.Current).Select(file => file.Path));
        string[] undecided =
        [
            .. CheckFunctions(source, exports, imported, excluded),
            .. CheckTypes(source, code, excluded, [.. family.LeftOutTypes.Values.SelectMany(names => names)]),
            .. CheckMacros(source, code + '\n' + byHand, [.. family.LeftOutMacros.Values.SelectMany(names => names)]),
            .. CheckHandles(source, family.OpaqueHandles.AutoDetectWellKnown.Select(handle => handle.Name)),
            .. CheckOwners(commented, code),
            .. CheckEnums(commented, family.EnumTyping),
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

    /// <summary>A method that frees a text needs the word of SDL for it. A declaration that this does not understand is no evidence, so it stops too.</summary>
    /// <param name="headers">The headers that the family generates from, with their comments.</param>
    /// <param name="code">The generated code.</param>
    public static IEnumerable<string> CheckOwners(string headers, string code)
    {
        var records = Record()
            .Matches(headers.ReplaceLineEndings("\n"))
            .ToLookup(record => record.Groups["name"].Value, record => record.Groups["fields"].Value, StringComparer.Ordinal);
        return Struct()
            .Matches(code.ReplaceLineEndings("\n"))
            .SelectMany(record => FreedText()
                .Matches(record.Groups["members"].Value)
                .Select(text => (Record: record.Groups["name"].Value, Field: text.Groups["name"].Value)))
            .Distinct()
            .Where(text => !records[text.Record].Any(fields => Regex.IsMatch(
                fields, $@"\bchar\s*\*\s*{text.Field}\s*;[ \t]*/\*((?!\*/).)*\bSDL_free\b", RegexOptions.Singleline | RegexOptions.ExplicitCapture, TimeSpan.FromSeconds(1))))
            .Select(text => $"'{text.Record}.{text.Field}' gets a method that frees it, and no comment behind the field names SDL_free.");
    }

    /// <summary>C keeps an enumerator in a plain integer and says in the comment of which enum it is.</summary>
    /// <param name="headers">The headers that the family generates from, with their comments.</param>
    /// <param name="roster">The enums and the numbers that have them, as <c>enum_typing</c> spells them.</param>
    public static IEnumerable<string> CheckEnums(string headers, IReadOnlyDictionary<string, ImmutableList<string>> roster)
    {
        var enums = EnumDeclaration().Matches(Comment().Replace(headers, " ")).Select(match => match.Groups["name"].Value).ToHashSet(StringComparer.Ordinal);

        foreach (var (slot, comment) in PlainIntegers(headers.ReplaceLineEndings("\n")).OrderBy(integer => integer.Slot, StringComparer.Ordinal))
        {
            var named = Word().Matches(comment).Select(word => word.Value).FirstOrDefault(enums.Contains);
            var given = roster.Where(entry => entry.Value.Any(pattern => EnumSlotEdits.Fits(pattern, slot))).Select(entry => entry.Key).ToList();

            if (named is not null && !given.Contains(named, StringComparer.Ordinal))
            {
                yield return given.Count == 0
                    ? $"'{slot}' is a plain integer, and its comment names '{named}': give it that enum in enum_typing."
                    : $"enum_typing gives '{slot}' the enum '{given[0]}', and its comment names '{named}'.";
            }
        }
    }

    private static IEnumerable<(string Slot, string Comment)> PlainIntegers(string headers)
    {
        var fields = Record().Matches(headers).SelectMany(record => IntegerField()
            .Matches(record.Groups["fields"].Value)
            .Select(field => ($"{record.Groups["name"].Value}.{field.Groups["name"].Value}", field.Groups["comment"].Value)));
        return fields.Concat(DocumentedFunction().Matches(headers).SelectMany(function =>
        {
            var signature = $"{function.Groups["result"].Value} return,{function.Groups["parameters"].Value}";
            var integers = Integer().Matches(signature).Select(integer => integer.Groups["name"].Value).ToHashSet(StringComparer.Ordinal);
            return SlotNote()
                .Matches(function.Groups["comment"].Value)
                .Where(note => integers.Contains(note.Groups["name"].Value))
                .Select(note => ($"{function.Groups["name"].Value}.{note.Groups["name"].Value}", note.Groups["text"].Value));
        }));
    }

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

    private const string PlainInteger = @"\b(Uint8|Uint16|Uint32|Sint8|Sint16|Sint32|int)[ \t]*\*?[ \t]*";

    [GeneratedRegex(@"\btypedef\s+enum\b[^;{]*\{[^}]*\}\s*(?<name>\w+)\s*;", RegexOptions.ExplicitCapture, 1000)]
    private static partial Regex EnumDeclaration();

    [GeneratedRegex(@"^typedef\s+struct\b[^;{]*\{(?<fields>.*?)^\}\s*(?<name>\w+)\s*;", RegexOptions.ExplicitCapture | RegexOptions.Multiline | RegexOptions.Singleline, 1000)]
    private static partial Regex Record();

    [GeneratedRegex(
        @"^    public unsafe partial struct (?<name>\w+)\n(?<members>.*?)^    \}",
        RegexOptions.ExplicitCapture | RegexOptions.Multiline | RegexOptions.Singleline, 1000)]
    private static partial Regex Struct();

    [GeneratedRegex(@"\bpublic void Free\w+\(\)\s*\{\s*SDL\.SDL_free\(\(nint\)@?(?<name>\w+)\)", RegexOptions.ExplicitCapture, 1000)]
    private static partial Regex FreedText();

    [GeneratedRegex(PlainInteger + @"(?<name>\w+)(\[\w+\])?;[ \t]*(?<comment>/\*.*?\*/)", RegexOptions.ExplicitCapture | RegexOptions.Singleline, 1000)]
    private static partial Regex IntegerField();

    [GeneratedRegex(
        @"/\*\*(?<comment>([^*]|\*(?!/))*)\*/\s*extern\s+DECLSPEC\s+(?<result>[^;(]*?)\s*SDLCALL\s+(?<name>\w+)\s*\((?<parameters>[^;]*);",
        RegexOptions.ExplicitCapture, 1000)]
    private static partial Regex DocumentedFunction();

    [GeneratedRegex(PlainInteger + @"(?<name>\w+)\s*(?=[,)])", RegexOptions.ExplicitCapture, 1000)]
    private static partial Regex Integer();

    /// <summary>What a comment says about one parameter or about the result, up to the next command.</summary>
    [GeneratedRegex(@"\\(param(\[[\w,]+\])?\s+(?<name>\w+)|(?<name>return)s?)\s(?<text>[^\\]*)", RegexOptions.ExplicitCapture, 1000)]
    private static partial Regex SlotNote();

    [GeneratedRegex(@"\w+", RegexOptions.None, 1000)]
    private static partial Regex Word();
}
