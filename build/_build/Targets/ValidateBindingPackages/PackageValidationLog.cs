using System.Text.RegularExpressions;

namespace Build.Targets.ValidateBindingPackages;

/// <summary>Package validation diagnostics and the other errors of one errors-only MSBuild log, in log order.</summary>
internal sealed partial record PackageValidationLog(IReadOnlyList<PackageValidationLog.Diagnostic> Diagnostics, IReadOnlyList<string> OtherErrors)
{
    private const string BreakingChangesSummary = "API breaking changes found.";

    public static PackageValidationLog Parse(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        var diagnostics = new List<Diagnostic>();
        var otherErrors = new List<string>();
        var left = string.Empty;
        var right = string.Empty;

        foreach (var line in text.Split('\n').Select(line => line.Trim()).Where(line => line.Length > 0))
        {
            var stripped = ProjectSuffix().Replace(NodePrefix().Replace(line, string.Empty), string.Empty);
            var error = ErrorLine().Match(stripped);
            var id = error.Groups["id"].Value;
            var message = error.Groups["message"].Value;
            var header = PairHeader().Match(message);

            if (error.Success && id.Length == 0 && header.Success)
            {
                left = header.Groups["left"].Value;
                right = header.Groups["right"].Value;
            }
            else if (error.Success && ValidationId().IsMatch(id))
            {
                diagnostics.Add(new Diagnostic(id, message, left, right));
            }
            else if (!error.Success || id.Length > 0 || !message.StartsWith(BreakingChangesSummary, StringComparison.Ordinal))
            {
                otherErrors.Add(stripped);
            }
        }

        return new PackageValidationLog(diagnostics, otherErrors);
    }

    [GeneratedRegex(@"^\d+(?::\d+)?>", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 500)]
    private static partial Regex NodePrefix();

    [GeneratedRegex(@" \[[^\]]+\]$", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 500)]
    private static partial Regex ProjectSuffix();

    [GeneratedRegex(@"^.*?:\s+error(?:\s+(?<id>[A-Za-z]+\d+))?\s*:\s(?<message>.*)$", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 500)]
    private static partial Regex ErrorLine();

    [GeneratedRegex(@"^API compatibility errors between '(?<left>[^']+)' \(left\) and '(?<right>[^']+)' \(right\):$", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 500)]
    private static partial Regex PairHeader();

    [GeneratedRegex(@"^(?:CP\d{4}|PKV\d+)$", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 500)]
    private static partial Regex ValidationId();

    /// <summary>One validation diagnostic and the asset pair named by the comparison header before it.</summary>
    internal sealed record Diagnostic(string Id, string Message, string LeftAsset, string RightAsset);
}
