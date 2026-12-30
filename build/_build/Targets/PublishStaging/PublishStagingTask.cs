using Build.Data.Manifest;
using Build.Data.PackageFeed;
using Build.Data.Versions;
using Build.Host;
using Build.Validation.Conventions;
using Build.Validation.Packaging;
using Cake.Common;
using Cake.Core;
using Cake.Core.Diagnostics;
using Cake.Core.IO;
using Cake.Frosting;
using NuGet.Versioning;

namespace Build.Targets.PublishStaging;

/// <summary>
/// Pushes a packed family pair (managed + native nupkg) to the GitHub Packages staging
/// feed. Re-inlined orchestration per ADR §5 — pre-migration <c>PublishPipeline</c> was a
/// thin wrapper around <see cref="INuGetFeedClient"/> with manifest scope filter and
/// local-suffix guard; folding it into the task surface clarifies the operator-visible
/// flow without losing testability (scenario tests consume <c>INuGetFeedClient</c> as a
/// substitute).
/// </summary>
[TaskName("PublishStaging")]
[TaskDescription("Pushes packed nupkgs to the GitHub Packages staging feed.")]

public sealed class PublishStagingTask : AsyncFrostingTask<BuildContext>
{
    internal const string GitHubPackagesFeedUrl = "https://nuget.pkg.github.com/janset2d/index.json";
    private const string LocalSuffixPrefix = "local.";

    private static readonly string[] AuthEnvVarChain = ["GH_TOKEN", "GITHUB_TOKEN"];

    private readonly ICakeContext _cakeContext;
    private readonly ICakeLog _log;
    private readonly INuGetFeedClient _feedClient;
    private readonly PackedPackageLocator _locator;
    private readonly IManifestRepository _manifestRepository;
    private readonly IVersionFileRepository _versionFileRepository;

    public PublishStagingTask(
        ICakeContext cakeContext,
        ICakeLog log,
        INuGetFeedClient feedClient,
        PackedPackageLocator locator,
        IManifestRepository manifestRepository,
        IVersionFileRepository versionFileRepository)
    {
        _cakeContext = cakeContext ?? throw new ArgumentNullException(nameof(cakeContext));
        _log = log ?? throw new ArgumentNullException(nameof(log));
        _feedClient = feedClient ?? throw new ArgumentNullException(nameof(feedClient));
        _locator = locator ?? throw new ArgumentNullException(nameof(locator));
        _manifestRepository = manifestRepository ?? throw new ArgumentNullException(nameof(manifestRepository));
        _versionFileRepository = versionFileRepository ?? throw new ArgumentNullException(nameof(versionFileRepository));
    }

    public override async Task RunAsync(BuildContext context)
    {
        ArgumentNullException.ThrowIfNull(context);

        if (context.VersionsFilePath is null)
        {
            throw new CakeException(
                "PublishStaging requires --versions-file <path>. " +
                "Run --target ResolveVersions first to produce a versions.json, " +
                "then re-run with --versions-file artifacts/resolve-versions/versions.json.");
        }

        var familyVersions = _versionFileRepository.Load(context.VersionsFilePath);

        if (familyVersions.Count == 0)
        {
            throw new CakeException(
                "PublishStaging requires a non-empty version mapping. " +
                "Re-run --target ResolveVersionsFromManifest or --target ResolveVersionsFromExplicit.");
        }

        var authToken = ResolveAuthToken();
        var manifest = _manifestRepository.Load();
        var selection = FamilyTopologyHelpers.ResolveFamilies(manifest, familyVersions);
        var concreteFamilies = selection.IsSuccess ? selection.Value : throw new CakeException($"PublishStaging: {selection.Error}");
        var packages = new List<FilePath>();

        foreach (var familyName in concreteFamilies.Select(family => family.Name))
        {
            var version = familyVersions.RequireVersion(new PackageFamilyId(familyName));
            EnsureNotLocalSuffix(familyName, version);

            packages.Add(_locator.Require(FamilyIdentifierConventions.NativePackageId(familyName), version));
            packages.Add(_locator.Require(FamilyIdentifierConventions.ManagedPackageId(familyName), version));
        }

        await PushAsync(packages, authToken, context.CancellationToken);

        _log.Information("PublishStaging pushed {0} family/families to '{1}'.", concreteFamilies.Count, GitHubPackagesFeedUrl);
    }

    private async Task PushAsync(List<FilePath> packages, string authToken, CancellationToken ct)
    {
        const string restart = "Start a new run with a new suffix for the whole wave.";
        var confirmed = new List<string>();

        while (confirmed.Count < packages.Count && !ct.IsCancellationRequested)
        {
            var package = packages[confirmed.Count];
            var name = package.GetFilename().FullPath;
            _log.Information("PublishStaging preparing '{0}'.", name);
            var dispatched = false;

            try
            {
                await _feedClient.PushAsync(GitHubPackagesFeedUrl, authToken, package, () => dispatched = true, ct);
            }
            catch (OperationCanceledException ex) when (!dispatched && ct.IsCancellationRequested)
            {
                throw Cancelled(ex);
            }
            catch (Exception ex)
            {
                var message = dispatched
                    ? $"GitHub Packages did not confirm '{name}': {ex.Message} Confirmed uploads: {Uploaded()}. Check whether the last file arrived. {restart}"
                    : $"GitHub Packages upload of '{name}' did not start: {ex.Message} Confirmed uploads: {Uploaded()}. {Advice()}";

                throw ex is OperationCanceledException && ct.IsCancellationRequested
                    ? new OperationCanceledException(message, ex, ct)
                    : new CakeException(message, ex);
            }

            confirmed.Add(name);
        }

        if (ct.IsCancellationRequested)
        {
            throw Cancelled();
        }

        OperationCanceledException Cancelled(Exception? cause = null) => new($"PublishStaging cancelled. Confirmed uploads: {Uploaded()}. {Advice()}", cause, ct);

        string Advice() => confirmed.Count switch
        {
            0 => "No upload started.",
            var count when count == packages.Count => "The wave is complete.",
            _ => restart,
        };

        string Uploaded() => confirmed.Count == 0 ? "none" : string.Join(", ", confirmed);
    }

    private string ResolveAuthToken()
    {
        foreach (var envVar in AuthEnvVarChain)
        {
            var value = _cakeContext.EnvironmentVariable(envVar);

            if (!string.IsNullOrWhiteSpace(value))
            {
                return value;
            }
        }

        throw new CakeException(
            $"PublishStaging requires a GitHub Packages auth token. Set one of: {string.Join(", ", AuthEnvVarChain)}. " +
            "CI: release.yml maps secrets.GITHUB_TOKEN into GH_TOKEN automatically. " +
            "Local escape hatch: 'gh auth token' produces a usable value (PAT with write:packages scope works too).");
    }

    private static void EnsureNotLocalSuffix(string familyName, NuGetVersion version)
    {
        // local.<timestamp> is the suffix shape ResolveVersions stamps onto local-pack
        // versions. Refusing to push these prevents an operator stumbling --target
        // PublishStaging after a local pack and shipping ephemeral local builds to the
        // staging feed.
        if (version.IsPrerelease && version.Release.StartsWith(LocalSuffixPrefix, StringComparison.OrdinalIgnoreCase))
        {
            throw new CakeException(
                $"PublishStaging refused to push '{familyName}' at version '{version.ToNormalizedString()}': prerelease label starts with 'local.'. " +
                "Local-pack output (--source=local) must never reach the staging feed. Run a fresh CI pack or re-pack with a non-local --explicit-version suffix.");
        }
    }
}
