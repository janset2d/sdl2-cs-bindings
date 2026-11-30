using System.Globalization;
using System.Text;

namespace Build.Targets.ValidateBindingPackages;

/// <summary>Collects each family's validation result and composes the Markdown report.</summary>
internal sealed class PackageValidationReport
{
    private readonly List<string> _rows = [];
    private readonly StringBuilder _sections = new();
    private int _total;
    private int _permitted;

    public void Add(string family, int exitCode, IReadOnlyList<string> frameworks, PackageValidationLog log, int permitted, IReadOnlyList<string> uncovered)
    {
        ArgumentNullException.ThrowIfNull(frameworks);
        ArgumentNullException.ThrowIfNull(log);
        ArgumentNullException.ThrowIfNull(uncovered);
        var pairs = log.Diagnostics.GroupBy(diagnostic => (diagnostic.LeftAsset, diagnostic.RightAsset)).ToArray();
        var counts = log.Diagnostics
            .GroupBy(diagnostic => diagnostic.Id, StringComparer.Ordinal)
            .OrderBy(group => group.Key, StringComparer.Ordinal)
            .Select(group => string.Create(CultureInfo.InvariantCulture, $"`{group.Key}` {group.Count()}"));
        var compared = CompatibleFrameworkPairs.Derive(frameworks).Select(pair => $"`{pair.Left}` ↔ `{pair.Right}`");

        _total += log.Diagnostics.Count;
        _permitted += permitted;
        _rows.Add(string.Create(CultureInfo.InvariantCulture, $"| {family} | {exitCode} | {log.Diagnostics.Count} | {permitted} | {log.Diagnostics.Count - permitted} |"));
        _sections
            .Append(CultureInfo.InvariantCulture, $"\n## {family}\n\n")
            .Append(CultureInfo.InvariantCulture, $"- Exit code: {exitCode}\n")
            .Append(CultureInfo.InvariantCulture, $"- Assets: {List(frameworks.Select(framework => $"`lib/{framework}`"))}\n")
            .Append(CultureInfo.InvariantCulture, $"- Compared pairs: {List(compared)}\n")
            .Append(CultureInfo.InvariantCulture, $"- Failing pairs: {List(pairs.Select(pair => Pair(pair.Key)))}\n")
            .Append(CultureInfo.InvariantCulture, $"- Diagnostics by ID: {List(counts)}\n")
            .Append(CultureInfo.InvariantCulture, $"- Permitted: {permitted}\n");

        foreach (var name in uncovered)
        {
            _sections.Append(CultureInfo.InvariantCulture, $"- Missing permitted diagnostic for enum `{name}`\n");
        }

        foreach (var pair in pairs)
        {
            _sections.Append(CultureInfo.InvariantCulture, $"\n### {Pair(pair.Key)}\n\n");

            foreach (var diagnostic in pair)
            {
                _sections.Append(CultureInfo.InvariantCulture, $"- `{diagnostic.Id}` {diagnostic.Message}\n");
            }
        }
    }

    public string Compose()
    {
        var report = new StringBuilder()
            .Append("# Binding package validation\n\n")
            .Append("Strict package validation of every enabled generated binding family. " +
                "Any diagnostic other than the permitted framework-inherited difference fails the target.\n\n")
            .Append("| Family | Exit code | Diagnostics | Permitted | Unexpected |\n")
            .Append("|---|---|---|---|---|\n");

        foreach (var row in _rows)
        {
            report.Append(row).Append('\n');
        }

        return report.Append(CultureInfo.InvariantCulture, $"| Total | | {_total} | {_permitted} | {_total - _permitted} |\n").Append(_sections).ToString();
    }

    private static string List(IEnumerable<string> items)
    {
        var text = string.Join(", ", items);
        return text.Length == 0 ? "none" : text;
    }

    private static string Pair((string Left, string Right) pair) => $"`{pair.Left}` ↔ `{pair.Right}`";
}
