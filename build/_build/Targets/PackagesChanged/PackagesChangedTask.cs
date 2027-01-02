using System.Globalization;
using Build.Data.Manifest;
using Build.Data.PackageFeed;
using Build.Host;
using Build.Targets.PublishStaging;
using Build.Tools.Git;
using Build.Validation.Conventions;
using Cake.Common.Build;
using Cake.Common.Diagnostics;
using Cake.Frosting;
using NuGet.Versioning;

namespace Build.Targets.PackagesChanged;

[TaskName("PackagesChanged")]
[TaskDescription("Says whether the packages of HEAD differ from the newest complete internal set on GitHub Packages")]
public sealed class PackagesChangedTask(IManifestRepository manifest, INuGetFeedClient feed, GitCheckout checkout) : AsyncFrostingTask<BuildContext>
{
    /// <summary>What a package holds or is compiled from. What the build host or a new builder image changes in a package goes along with the next set.</summary>
    private static readonly string[] Contents =
    [
        "src/", "vcpkg", "external/vcpkg", "build/manifest.json", "Directory.", "global.json", "nuget.config",
        "README.md", "LICENSE", "THIRD-PARTY-NOTICES.txt", "assets/janset2d-sdl-128.png",
    ];

    /// <summary>Below the paths above, but in no package.</summary>
    private static readonly string[] NotPacked = ["/.generated-stamp", "/CompatibilitySuppressions.xml", "-ports/README.md", "-triplets/README.md"];

    public override async Task RunAsync(BuildContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        var reason = await WhyAsync(context, PublishStagingTask.ResolveAuthToken(context, nameof(PackagesChanged)));
        context.Information("Packages changed: {0}", reason.Length == 0 ? "no" : reason);

        if (context.GitHubActions().IsRunningOnGitHubActions)
        {
            context.GitHubActions().Commands.SetOutputParameter("changed", reason.Length == 0 ? "false" : "true");
        }
    }

    private async Task<string> WhyAsync(BuildContext context, string token)
    {
        var ct = context.CancellationToken;
        const string url = PublishStagingTask.GitHubPackagesFeedUrl;
        var families = manifest.Load().PackageFamilies.Select(family => family.Name).ToArray();
        string[] ids = [.. families.Select(FamilyIdentifierConventions.ManagedPackageId), .. families.Select(FamilyIdentifierConventions.NativePackageId)];
        var published = new List<IReadOnlyList<NuGetVersion>>();

        foreach (var id in ids)
        {
            published.Add(await feed.GetVersionsAsync(url, id, token, ct));
        }

        // The packages of one run share the label. An upload that stopped halfway left some without it.
        var complete = published[0].Where(version => published.TrueForAll(all => all.Any(other => other.Release == version.Release)));
        // NuGet compares a run number above 2147483647 as text, and a run with a lower Core version can still be the newest.
        var byNumber = StringComparer.Create(CultureInfo.InvariantCulture, CompareOptions.NumericOrdering);
        var set = complete.Where(version => version.Release.StartsWith("ci.", StringComparison.Ordinal)).MaxBy(version => version.Release, byNumber);
        var commit = set is null ? null : await feed.GetCommitAsync(url, ids[0], set, token, ct);
        context.Information("Newest complete set: {0} from {1}", set?.ToString() ?? "none", commit ?? "no commit");

        return commit is null || !checkout.Contains(commit)
            ? "the history of HEAD has no such commit"
            : string.Join(", ", checkout.ChangedSince(commit).Where(IsPacked));
    }

    private static bool IsPacked(string path) =>
        Array.Exists(Contents, content => path.StartsWith(content, StringComparison.Ordinal)) && !Array.Exists(NotPacked, end => path.EndsWith(end, StringComparison.Ordinal));
}
