using System.Globalization;
using Build.Results;
using NuGet.Versioning;

namespace Build.Targets.PublishPublic.Services;

/// <summary>Decides whether a version may go to nuget.org, where it can never be replaced.</summary>
public static class PublicVersionPolicy
{
    public static ValidationReport Validate(string packageId, NuGetVersion version, IReadOnlyList<NuGetVersion> published)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(packageId);
        ArgumentNullException.ThrowIfNull(version);
        ArgumentNullException.ThrowIfNull(published);

        var checks = new List<ValidationCheck>();

        if (!HasPublicLabel(version))
        {
            checks.Add(new ValidationCheck(
                "Public version label",
                ValidationSeverity.Error,
                $"{packageId} {version.ToNormalizedString()} cannot go to nuget.org: label '{version.Release}' is internal. " +
                "A public version has preview.N, rc.N or no label.",
                "G65"));
        }

        var highest = published.Where(other => other.Major == version.Major && other.Minor == version.Minor).Max();

        if (highest >= version)
        {
            checks.Add(new ValidationCheck(
                "New and highest version of its line",
                ValidationSeverity.Error,
                $"nuget.org already holds {packageId} {highest.ToNormalizedString()}; this run has {version.ToNormalizedString()}.",
                "G66"));
        }

        return new ValidationReport(checks);
    }

    private static bool HasPublicLabel(NuGetVersion version) => version.ReleaseLabels.ToArray() switch
    {
        [] => true,
        ["preview" or "rc", var number] => int.TryParse(number, NumberStyles.None, CultureInfo.InvariantCulture, out _),
        _ => false,
    };
}
