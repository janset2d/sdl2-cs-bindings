using System.Globalization;
using System.Text.RegularExpressions;
using Microsoft.CodeAnalysis;

namespace Build.Tests.Fixtures.QualityGates;

/// <summary>
/// Checks how suppressions reach files: one rule goes through one channel in each file, and a section of an
/// <c>.editorconfig</c> is declared once and still matches something. Roslyn's own matcher reads the globs, as in the build.
/// A reach that is not exact errs wide, so it can report an overlap that is not there but hides none.
/// </summary>
internal static partial class SuppressionShape
{
    private const string Root = "/repo/";
    private const string EditorConfig = "editorconfig";
    private const string GlobalConfig = "globalconfig";
    private static readonly char[] Wildcards = ['*', '?', '[', '{'];

    public static IReadOnlyList<string> FindOverlaps(IReadOnlyCollection<(string Path, string Content)> files)
    {
        var configs = AnalyzerConfigSet.Create(EditorConfigs(files).Select(config => AnalyzerConfig.Parse(config.Content, Root + config.Path)).ToList());
        var channels = SuppressionLedger.Read(files)
            .Select(entry => LedgerEntry().Match(entry))
            .Where(entry => entry.Success && entry.Groups["rule"].Value != "*")
            .SelectMany(entry => Reach(entry, files).Select(file => (File: file, Rule: Normalize(entry.Groups["rule"].Value), Channel: entry.Groups["channel"].Value)))
            .ToHashSet();

        foreach (var (file, rule) in channels.Select(use => (use.File, use.Rule)).ToHashSet())
        {
            if (!configs.GetOptionsForSourcePath(Root + file).TreeOptions.TryGetValue(rule, out var severity))
            {
                continue;
            }

            if (severity is ReportDiagnostic.Suppress or ReportDiagnostic.Hidden or ReportDiagnostic.Info)
            {
                channels.Add((file, rule, EditorConfig));
            }
            else
            {
                // The setting of a file wins over a global one.
                channels.Remove((file, rule, GlobalConfig));
            }
        }

        return
        [
            .. channels
                .GroupBy(use => $"{use.File}: {use.Rule}", use => use.Channel, StringComparer.Ordinal)
                .Where(group => group.Count() > 1)
                .Select(group => $"{group.Key} is suppressed through {string.Join(", ", group.Order(StringComparer.Ordinal))}")
                .Order(StringComparer.Ordinal),
        ];
    }

    public static IReadOnlyList<string> FindIdleSections(IReadOnlyCollection<(string Path, string Content)> files)
    {
        var found = new List<string>();

        foreach (var (path, content) in EditorConfigs(files))
        {
            var sections = ConfigSection().Matches(content.ReplaceLineEndings("\n")).Select(match => match.Groups["glob"].Value).ToArray();
            found.AddRange(sections
                .CountBy(glob => glob, StringComparer.Ordinal)
                .Where(section => section.Value > 1)
                .Select(section => $"{path}: [{section.Key}] is declared twice"));

            // A glob without a folder and with a wildcard names a kind of file, which may have no instance today.
            var probes = sections
                .Distinct(StringComparer.Ordinal)
                .Where(glob => glob.Contains('/', StringComparison.Ordinal) || glob.IndexOfAny(Wildcards) < 0)
                .SelectMany(glob => ExpandAlternatives(glob).Select(alternative => (Glob: glob, Alternative: alternative)))
                .ToArray();
            var text = string.Join('\n', probes.Select((probe, index) => $"[{Anchor(probe.Glob, probe.Alternative)}]\n{Probe(index)} = true"));
            var matcher = AnalyzerConfigSet.Create(new[] { AnalyzerConfig.Parse(text, Root + path) });
            var matched = files.SelectMany(file => matcher.GetOptionsForSourcePath(Root + file.Path).AnalyzerOptions.Keys).ToHashSet(StringComparer.Ordinal);
            found.AddRange(probes
                .Where((_, index) => !matched.Contains(Probe(index)))
                .Select(probe => $"{path}: [{probe.Glob}] matches no file" + (probe.Glob == probe.Alternative ? "" : $" through '{probe.Alternative}'")));
        }

        return found;
    }

    /// <summary>Every glob that a brace group with comma-separated alternatives stands for, from the inside out.</summary>
    public static IReadOnlyList<string> ExpandAlternatives(string glob)
    {
        var group = glob.Contains('[', StringComparison.Ordinal) ? Match.Empty : AlternativeGroup().Match(glob);

        if (!group.Success)
        {
            return [glob];
        }

        var before = glob[..group.Index];
        var after = glob[(group.Index + group.Length)..];
        return [.. group.Groups["body"].Value.Split(',').SelectMany(body => ExpandAlternatives(before + body + after)).Distinct(StringComparer.Ordinal)];
    }

    private static string Probe(int index) => "probe_" + index.ToString(CultureInfo.InvariantCulture);

    private static IEnumerable<(string Path, string Content)> EditorConfigs(IEnumerable<(string Path, string Content)> files) =>
        files.Where(file => file.Path.EndsWith(".editorconfig", StringComparison.Ordinal));

    /// <summary>An alternative without a folder keeps the anchor that the whole glob has through another one.</summary>
    private static string Anchor(string glob, string alternative) =>
        glob.Contains('/', StringComparison.Ordinal) && !alternative.Contains('/', StringComparison.Ordinal) ? "/" + alternative : alternative;

    private static IEnumerable<string> Reach(Match entry, IReadOnlyCollection<(string Path, string Content)> files)
    {
        var path = entry.Groups["path"].Value;
        var sources = files.Select(file => file.Path).Where(file => file.EndsWith(".cs", StringComparison.Ordinal));

        return entry.Groups["channel"].Value switch
        {
            "pragma" or "suppress-message" or "slopwatch-suppress" or "slopwatch-ignore" => [path],
            "slopwatch-baseline" => [entry.Groups["scope"].Value],
            GlobalConfig => sources,
            "no-warn" or "no-error" or "warnings-not-as-errors" or "msbuild-warnings-as-messages" => path.EndsWith(".cs", StringComparison.Ordinal)
                ? [path]
                : sources.Where(file => file.StartsWith(WarningListFolder(path, files), StringComparison.Ordinal)),
            _ => [],
        };
    }

    /// <summary>A project or a <c>Directory.Build</c> file reaches its folder; a project that links files, and any other file, the whole repository.</summary>
    private static string WarningListFolder(string path, IEnumerable<(string Path, string Content)> files)
    {
        var name = path[(path.LastIndexOf('/', StringComparison.Ordinal) + 1)..];
        var staysInFolder = name.StartsWith("Directory.Build.", StringComparison.Ordinal)
            || (name.EndsWith(".csproj", StringComparison.Ordinal) && !files.Single(file => file.Path == path).Content.Contains("Compile Include=\"..", StringComparison.Ordinal));

        return staysInFolder ? path[..^name.Length] : string.Empty;
    }

    /// <summary>A pragma may leave out the prefix of a compiler rule, and an analyzer configuration names the rule inside its key.</summary>
    private static string Normalize(string rule)
    {
        var name = rule.Split('.') is ["dotnet_diagnostic", var id, "severity"] ? id.ToUpperInvariant() : rule;

        return name.All(char.IsAsciiDigit) ? "CS" + name.PadLeft(4, '0') : name;
    }

    [GeneratedRegex(@"^(?<channel>\S+) (?<path>.+?) \[(?<scope>.*?)\] (?<rule>\S+)", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: Timeout.Infinite)]
    private static partial Regex LedgerEntry();

    [GeneratedRegex(@"^[ \t]*\[(?<glob>.+)\][ \t]*$", RegexOptions.CultureInvariant | RegexOptions.Multiline, matchTimeoutMilliseconds: Timeout.Infinite)]
    private static partial Regex ConfigSection();

    [GeneratedRegex(@"(?<!\\)\{(?<body>[^{}]*,[^{}]*)\}", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: Timeout.Infinite)]
    private static partial Regex AlternativeGroup();
}
