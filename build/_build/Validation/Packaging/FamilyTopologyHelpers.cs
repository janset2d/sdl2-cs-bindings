using Build.Data.Manifest.Models;
using Build.Data.Versions;
using Build.Results;

namespace Build.Validation.Packaging;

/// <summary>
/// Topologically orders a selected set of <see cref="PackageFamilyConfig"/> entries by
/// their <c>depends_on</c> relations so consumers invoke families in dependency-safe order.
/// Dependencies outside the selected set are ignored rather than pulled in automatically,
/// and cycles surface an actionable error instead of looping silently.
/// </summary>
public static class FamilyTopologyHelpers
{
    internal static Result<IReadOnlyList<PackageFamilyConfig>, string> ResolveFamilies(ManifestConfig manifest, PackageFamilyVersionSet versions)
    {
        var selected = new List<PackageFamilyConfig>(versions.Count);

        foreach (var name in versions.Families.Select(id => id.Value))
        {
            var family = manifest.PackageFamilies.SingleOrDefault(candidate => string.Equals(candidate.Name, name, StringComparison.OrdinalIgnoreCase));

            if (family is null || string.IsNullOrWhiteSpace(family.ManagedProject) || string.IsNullOrWhiteSpace(family.NativeProject))
            {
                var message = family is null
                    ? $"Unknown family '{name}'. Add it to build/manifest.json package_families[] or correct the --versions-file mapping."
                    : $"Family '{family.Name}' is a placeholder. Declare both managed_project and native_project in build/manifest.json.";
                return Result<IReadOnlyList<PackageFamilyConfig>, string>.Failure(message);
            }

            selected.Add(family);
        }

        return TryOrderByDependencies(selected, out var ordered, out var error)
            ? Result<IReadOnlyList<PackageFamilyConfig>, string>.Success(ordered)
            : Result<IReadOnlyList<PackageFamilyConfig>, string>.Failure(error);
    }

    public static bool TryOrderByDependencies(IReadOnlyList<PackageFamilyConfig> selected, out IReadOnlyList<PackageFamilyConfig> ordered, out string errorMessage)
    {
        ArgumentNullException.ThrowIfNull(selected);

        var selectedNames = selected
            .Select(family => family.Name)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        // Count only dependencies inside the selected set. Out-of-scope dependencies do not
        // expand the selection automatically.
        var remainingInDegree = selected.ToDictionary(
            family => family.Name,
            family => family.DependsOn.Count(dep => selectedNames.Contains(dep)),
            StringComparer.OrdinalIgnoreCase);

        // Ties break alphabetically by family name so repeated invocations with the same
        // selection produce identical ordering — stabilises CI log diffs and license
        // payload layout for bit-reproducible pack outputs.
        var ready = new PriorityQueue<PackageFamilyConfig, string>(StringComparer.OrdinalIgnoreCase);

        foreach (var family in selected.Where(family => remainingInDegree[family.Name] == 0))
        {
            ready.Enqueue(family, family.Name);
        }

        var result = new List<PackageFamilyConfig>(selected.Count);

        while (ready.Count > 0)
        {
            var current = ready.Dequeue();
            result.Add(current);

            foreach (var candidate in selected)
            {
                if (!candidate.DependsOn.Any(dep => string.Equals(dep, current.Name, StringComparison.OrdinalIgnoreCase)))
                {
                    continue;
                }

                remainingInDegree[candidate.Name]--;

                if (remainingInDegree[candidate.Name] == 0)
                {
                    ready.Enqueue(candidate, candidate.Name);
                }
            }
        }

        if (result.Count != selected.Count)
        {
            var unordered = selected
                .Where(family => !result.Any(r => string.Equals(r.Name, family.Name, StringComparison.OrdinalIgnoreCase)))
                .Select(family => family.Name)
                .OrderBy(name => name, StringComparer.OrdinalIgnoreCase);

            ordered = [];
            errorMessage =
                $"Cannot topologically order selected families: dependency cycle among [{string.Join(", ", unordered)}]. " +
                "Inspect manifest.json package_families[].depends_on for the cycle.";
            return false;
        }

        ordered = result;
        errorMessage = string.Empty;
        return true;
    }
}
