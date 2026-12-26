using NuGet.Frameworks;

namespace Build.Targets.ValidateBindingPackages;

/// <summary>The framework pairs package validation compares: each framework against its nearest compatible other framework.</summary>
internal static class CompatibleFrameworkPairs
{
    public static IReadOnlyList<(string Left, string Right)> Derive(IEnumerable<string> frameworks)
    {
        ArgumentNullException.ThrowIfNull(frameworks);
        var parsed = frameworks
            .Select(NuGetFramework.ParseFolder)
            .Distinct()
            .OrderBy(framework => framework.Version)
            .ThenBy(framework => framework, NuGetFrameworkSorter.Instance)
            .ToArray();
        var reducer = new FrameworkReducer();
        var pairs = new List<(string Left, string Right)>();

        foreach (var right in parsed)
        {
            if (reducer.GetNearest(right, parsed.Where(other => !other.Equals(right))) is { } left)
            {
                pairs.Add((left.GetShortFolderName(), right.GetShortFolderName()));
            }
        }

        return pairs;
    }
}
