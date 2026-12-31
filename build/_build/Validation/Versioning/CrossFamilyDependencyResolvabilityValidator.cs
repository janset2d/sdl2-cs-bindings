using Build.Data.Manifest.Models;
using Build.Data.Versions;
using Build.Validation.Models;

namespace Build.Validation.Versioning;

/// <inheritdoc />
public sealed class CrossFamilyDependencyResolvabilityValidator : ICrossFamilyDependencyResolvabilityValidator
{
    /// <inheritdoc />
    public CrossFamilyDependencyValidation Validate(PackageFamilyVersionSet versions, ManifestConfig manifest)
    {
        ArgumentNullException.ThrowIfNull(versions);
        ArgumentNullException.ThrowIfNull(manifest);

        var checks = new List<CrossFamilyDependencyCheck>();

        foreach (var entry in versions)
        {
            var dependentFamilyName = entry.Family.Value;

            var dependentFamily = manifest.PackageFamilies.SingleOrDefault(family =>
                string.Equals(family.Name, dependentFamilyName, StringComparison.OrdinalIgnoreCase));

            if (dependentFamily is null)
            {
                checks.Add(new CrossFamilyDependencyCheck(
                    DependentFamily: dependentFamilyName,
                    DependencyFamily: dependentFamilyName,
                    ExpectedMinVersion: null,
                    Status: CrossFamilyDependencyCheckStatus.Missing,
                    ErrorMessage:
                    $"[G58] family '{dependentFamilyName}' is in the resolved version set but not declared in manifest.json package_families[]. " +
                    "Either the set is malformed (rerun ResolveVersionsFromManifest or ResolveVersionsFromExplicit) or the manifest is missing this family."));
                continue;
            }

            if (dependentFamily.DependsOn is null || dependentFamily.DependsOn.Count == 0)
            {
                continue;
            }

            foreach (var dependencyName in dependentFamily.DependsOn)
            {
                checks.Add(EvaluateDependency(
                    dependentFamilyName: dependentFamily.Name,
                    dependencyFamilyName: dependencyName,
                    versions: versions));
            }
        }

        return new CrossFamilyDependencyValidation(checks);
    }

    private static CrossFamilyDependencyCheck EvaluateDependency(
        string dependentFamilyName,
        string dependencyFamilyName,
        PackageFamilyVersionSet versions)
    {
        var dependencyFamilyId = new PackageFamilyId(dependencyFamilyName);

        if (versions.TryGetVersion(dependencyFamilyId, out var dependencyVersion))
        {
            return new CrossFamilyDependencyCheck(
                DependentFamily: dependentFamilyName,
                DependencyFamily: dependencyFamilyName,
                ExpectedMinVersion: dependencyVersion.ToNormalizedString(),
                Status: CrossFamilyDependencyCheckStatus.InScope,
                ErrorMessage: null);
        }

        return new CrossFamilyDependencyCheck(
            DependentFamily: dependentFamilyName,
            DependencyFamily: dependencyFamilyName,
            ExpectedMinVersion: null,
            Status: CrossFamilyDependencyCheckStatus.Missing,
            ErrorMessage:
            $"[G58] family '{dependentFamilyName}' declares cross-family dependency on '{dependencyFamilyName}', " +
            $"but '{dependencyFamilyName}' is not in the resolved version set (scope). " +
            $"Include it with --scope {dependencyFamilyName} when resolving from the manifest or --explicit-version {dependencyFamilyName}=<version> for explicit versions.");
    }
}
