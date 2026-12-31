using System.Text.RegularExpressions;
using Build.Data.Manifest.Models;

namespace Build.Host.Runtime;

public sealed class RuntimeProfile : IRuntimeProfile
{
    private readonly IReadOnlyList<Regex> _systemRegexes;

    public RuntimeProfile(RuntimeInfo info, SystemArtefactsConfig artefacts)
    {
        ArgumentNullException.ThrowIfNull(info);
        ArgumentNullException.ThrowIfNull(artefacts);

        Rid = info.Rid;
        Triplet = info.Triplet;

        Family = FamilyOf(Rid);

        var rawPatterns = Family switch
        {
            RuntimeFamily.Windows => artefacts.Windows.SystemDlls,
            RuntimeFamily.Linux => artefacts.Linux.SystemLibraries,
            RuntimeFamily.OSX => artefacts.Osx.SystemLibraries,
            _ => artefacts.Osx.SystemLibraries,
        };

        _systemRegexes = [.. rawPatterns.Select(BuildRegex)];
    }

    public string Rid { get; }
    public string Triplet { get; }
    /// <inheritdoc />
    public RuntimeFamily Family { get; }

    internal static RuntimeFamily FamilyOf(string rid) => rid.Split('-')[0].ToUpperInvariant() switch
    {
        "WIN" => RuntimeFamily.Windows,
        "OSX" => RuntimeFamily.OSX,
        "LINUX" => RuntimeFamily.Linux,
        _ => throw new InvalidOperationException($"Unsupported rid {rid}"),
    };

    /// <inheritdoc />
    public bool IsSystemFile(string fileName)
    {
        ArgumentNullException.ThrowIfNull(fileName);
        return _systemRegexes.Any(rx => rx.IsMatch(fileName));
    }

    private static Regex BuildRegex(string pattern)
    {
        var regexString = $"^{Regex.Escape(pattern).Replace("\\*", ".*", StringComparison.Ordinal)}$";

        return new Regex(regexString, RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.Compiled, TimeSpan.FromMilliseconds(500));
    }
}
