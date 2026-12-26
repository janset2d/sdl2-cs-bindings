using System.Globalization;

namespace Build.Targets.VerifyClones.Models;

public sealed record CloneScopeResult(
    CloneScope Scope,
    int ExitCode,
    int Clones,
    double Percentage,
    IReadOnlyList<string> NewClones,
    IReadOnlyList<string> StaleFingerprints)
{
    public bool IsClean => ExitCode == 0 && StaleFingerprints.Count == 0 && (NewClones.Count == 0 || !Scope.IsGated);

    public string Summary => string.Create(CultureInfo.InvariantCulture, $"{Scope.Name}: {Clones} clones, {Percentage:0.00}% of the lines")
        + (Scope.IsGated ? string.Empty : ", reported only");
}
