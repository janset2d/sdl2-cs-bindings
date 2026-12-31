using System.Text;
using Build.Data.Manifest;
using Build.Data.PackageFeed;
using Build.Data.Versions;
using Build.Host;
using Build.Targets.PublishPublic.Services;
using Build.Validation.Conventions;
using Build.Validation.Packaging;
using Cake.Common;
using Cake.Common.Build;
using Cake.Common.Diagnostics;
using Cake.Common.Security;
using Cake.Core;
using Cake.Core.IO;
using Cake.Frosting;
using NuGet.Configuration;
using NuGet.Versioning;

namespace Build.Targets.PublishPublic;

/// <summary>
/// Uploads every packed family into one private staging group on nuget.org. Nothing is public until a person
/// promotes the group on the website, so a failed run publishes nothing and uses up no version.
/// </summary>
[TaskName("PublishPublic")]
[TaskDescription("Uploads the packed families into a private staging group on nuget.org; promoting the group there publishes them.")]
public sealed class PublishPublicTask(
    INuGetFeedClient feedClient,
    PackedPackageLocator locator,
    IManifestRepository manifestRepository,
    IVersionFileRepository versionFileRepository) : AsyncFrostingTask<BuildContext>
{
    private const string FeedUrl = NuGetConstants.V3FeedUrl;
    private const string ApiKeyVariable = "NUGET_API_KEY";

    private readonly INuGetFeedClient _feedClient = feedClient ?? throw new ArgumentNullException(nameof(feedClient));
    private readonly PackedPackageLocator _locator = locator ?? throw new ArgumentNullException(nameof(locator));
    private readonly IManifestRepository _manifestRepository = manifestRepository ?? throw new ArgumentNullException(nameof(manifestRepository));
    private readonly IVersionFileRepository _versionFileRepository = versionFileRepository ?? throw new ArgumentNullException(nameof(versionFileRepository));

    public override async Task RunAsync(BuildContext context)
    {
        ArgumentNullException.ThrowIfNull(context);

        var versionsFile = context.VersionsFilePath ?? throw new CakeException("PublishPublic requires --versions-file <path>.");
        var versions = _versionFileRepository.Load(versionsFile);

        if (versions.Count == 0)
        {
            throw new CakeException("PublishPublic requires a non-empty version mapping.");
        }

        var apiKey = context.EnvironmentVariable(ApiKeyVariable);

        if (string.IsNullOrWhiteSpace(apiKey))
        {
            throw new CakeException($"PublishPublic requires {ApiKeyVariable}. The NuGet login step of release.yml sets it.");
        }

        var manifest = _manifestRepository.Load();
        var selection = FamilyTopologyHelpers.ResolveFamilies(manifest, versions);
        var families = selection.IsSuccess ? selection.Value : throw new CakeException($"PublishPublic: {selection.Error}");
        var packages = families.SelectMany(family => FindPackages(family.Name, versions.RequireVersion(new PackageFamilyId(family.Name)))).ToArray();
        var groupId = $"{families[0].Name}-{packages[0].Version.ToNormalizedString()}-{HashOf(versions)}";

        await EnsurePublicVersionsAsync(packages, context.CancellationToken);
        await StageAsync(context, packages, groupId, apiKey);

        context.Information("Staging group '{0}' holds {1} files. Promote it on nuget.org to publish them.", groupId, packages.Length);

        if (context.GitHubActions().IsRunningOnGitHubActions)
        {
            context.GitHubActions().Commands.SetStepSummary(ComposeSummary(context, packages, groupId));
        }
    }

    /// <summary>The same versions find their group again, and a changed one gets a group without the old files.</summary>
    private static string HashOf(PackageFamilyVersionSet versions)
    {
        var mapping = string.Join(',', versions.Select(entry => $"{entry.Family.Value}={entry.Version.ToNormalizedString()}"));
        return Convert.ToHexStringLower(System.Security.Cryptography.SHA256.HashData(Encoding.UTF8.GetBytes(mapping)))[..8];
    }

    /// <summary>The native package goes first, because the managed one depends on it; symbols need their package.</summary>
    private IEnumerable<PackedFile> FindPackages(string familyName, NuGetVersion version)
    {
        var managedId = FamilyIdentifierConventions.ManagedPackageId(familyName);
        var nativeId = FamilyIdentifierConventions.NativePackageId(familyName);

        yield return new PackedFile(nativeId, version, _locator.Require(nativeId, version));
        yield return new PackedFile(managedId, version, _locator.Require(managedId, version));
        yield return new PackedFile(managedId, version, _locator.Require(managedId, version, "snupkg"));
    }

    private async Task EnsurePublicVersionsAsync(IReadOnlyList<PackedFile> packages, CancellationToken ct)
    {
        var errors = new List<string>();

        foreach (var package in packages.DistinctBy(package => package.Id, StringComparer.Ordinal))
        {
            var published = await _feedClient.GetVersionsAsync(FeedUrl, package.Id, ct);
            errors.AddRange(PublicVersionPolicy.Validate(package.Id, package.Version, published).Errors.Select(error => $"[{error.Code}] {error.Message}"));
        }

        if (errors.Count > 0)
        {
            throw new CakeException("PublishPublic uploaded nothing:\n" + string.Join('\n', errors));
        }
    }

    private async Task StageAsync(BuildContext context, IReadOnlyList<PackedFile> packages, string groupId, string apiKey)
    {
        for (var index = 0; index < packages.Count; index++)
        {
            var name = packages[index].File.GetFilename().FullPath;

            try
            {
                await _feedClient.StageAsync(FeedUrl, apiKey, groupId, packages[index].File, context.CancellationToken);
            }
            catch (Exception ex)
            {
                var staged = index == 0 ? "none" : string.Join(", ", packages.Take(index).Select(package => package.File.GetFilename().FullPath));
                var message =
                    $"nuget.org did not confirm '{name}': {ex.Message} " +
                    $"Confirmed uploads to staging group '{groupId}': {staged}. Nothing is public. Do not promote the group; look whether " +
                    "the last file arrived, then re-run the failed job, or fix the cause and dispatch again with the same versions.";

                throw ex is OperationCanceledException && context.CancellationToken.IsCancellationRequested
                    ? new OperationCanceledException(message, ex, context.CancellationToken)
                    : new CakeException(message, ex);
            }

            context.Information("Staged '{0}' ({1} of {2}).", name, index + 1, packages.Count);
        }
    }

    private static string ComposeSummary(BuildContext context, IReadOnlyList<PackedFile> packages, string groupId)
    {
        var workflow = context.GitHubActions().Environment.Workflow;
        var rows = packages.Select(package =>
            $"| {package.File.GetFilename().FullPath} | {package.Version.ToNormalizedString()} | `{context.CalculateFileHash(package.File, HashAlgorithm.SHA512).ToHex()}` |");

        return $"""
            ## Staging group `{groupId}`

            Commit {workflow.Sha}, started by {workflow.Actor}. Nothing is public yet: compare the group with this list, then promote it
            under [Manage Packages](https://www.nuget.org/account/Packages).

            | File | Version | SHA-512 |
            |---|---|---|
            {string.Join('\n', rows)}
            """;
    }

    private sealed record PackedFile(string Id, NuGetVersion Version, FilePath File);
}
