using Cake.Core.Diagnostics;
using Cake.Core.IO;
using NuGet.Common;
using NuGet.Configuration;
using NuGet.Packaging;
using NuGet.Protocol;
using NuGet.Protocol.Core.Types;
using NuGet.Versioning;

namespace Build.Data.PackageFeed;

public sealed class NuGetProtocolFeedClient(ICakeLog log,
    Func<SourceRepository, CancellationToken, Task<PackageUpdateResource>>? resolvePushResource = null) : INuGetFeedClient
{
    private readonly ICakeLog _log = log ?? throw new ArgumentNullException(nameof(log));

    public async Task PushAsync(
        string feedUrl,
        string authToken,
        FilePath nupkgPath,
        Action? onDispatch = null,
        CancellationToken ct = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(feedUrl);
        ArgumentException.ThrowIfNullOrWhiteSpace(authToken);
        ArgumentNullException.ThrowIfNull(nupkgPath);
        ct.ThrowIfCancellationRequested();

        var repository = CreateRepository(feedUrl, authToken);
        var resolve = resolvePushResource ?? NuGetResources.GetRequiredAsync<PackageUpdateResource>;
        var resource = await resolve(repository, ct);

        // skipDuplicate=false so a re-push at the same version fails loud — operators
        // must bump the prerelease counter rather than accidentally republishing.
        ct.ThrowIfCancellationRequested();
        onDispatch?.Invoke();
        await resource.Push(
            packagePaths: [nupkgPath.FullPath],
            symbolSource: string.Empty,
            timeoutInSecond: 60,
            disableBuffering: false,
            getApiKey: _ => authToken,
            getSymbolApiKey: _ => authToken,
            noServiceEndpoint: false,
            skipDuplicate: false,
            symbolPackageUpdateResource: null,
            log: NullLogger.Instance);

        _log.Verbose("NuGetProtocolFeedClient pushed '{0}' -> '{1}'.", nupkgPath.FullPath, feedUrl);
    }

    public async Task<IReadOnlyList<NuGetVersion>> GetVersionsAsync(string feedUrl, string packageId, string? authToken = null, CancellationToken ct = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(feedUrl);
        ArgumentException.ThrowIfNullOrWhiteSpace(packageId);

        var repository = authToken is null ? Repository.Factory.GetCoreV3(feedUrl) : CreateRepository(feedUrl, authToken);
        var resource = await NuGetResources.GetRequiredAsync<FindPackageByIdResource>(repository, ct);

        using var cache = new SourceCacheContext { NoCache = true };
        return [.. await resource.GetAllVersionsAsync(packageId, cache, NullLogger.Instance, ct)];
    }

    public async Task<string?> GetCommitAsync(string feedUrl, string packageId, NuGetVersion version, string authToken, CancellationToken ct = default)
    {
        var resource = await NuGetResources.GetRequiredAsync<FindPackageByIdResource>(CreateRepository(feedUrl, authToken), ct);
        using var cache = new SourceCacheContext { NoCache = true };
        await using var content = new MemoryStream();

        if (!await resource.CopyNupkgToStreamAsync(packageId, version, content, cache, NullLogger.Instance, ct))
        {
            throw new InvalidOperationException($"{feedUrl} lists {packageId} {version} and does not give it.");
        }

        using var package = new PackageArchiveReader(content);
        return (await package.GetNuspecReaderAsync(ct)).GetRepositoryMetadata()?.Commit;
    }

    public async Task StageAsync(string feedUrl, string apiKey, string groupId, FilePath packagePath, CancellationToken ct = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(feedUrl);
        ArgumentException.ThrowIfNullOrWhiteSpace(apiKey);
        ArgumentException.ThrowIfNullOrWhiteSpace(groupId);
        ArgumentNullException.ThrowIfNull(packagePath);

        var resource = await NuGetResources.GetRequiredAsync<PackageStagingResourceV3>(Repository.Factory.GetCoreV3(feedUrl), ct);
        var timeout = TimeSpan.FromMinutes(5);

        if (packagePath.GetExtension() == ".snupkg")
        {
            await resource.PushSymbolsAsync(packagePath.FullPath, apiKey, groupId, timeout, allowInsecureConnections: false, NullLogger.Instance, ct);
        }
        else
        {
            await resource.PushPackageAsync(packagePath.FullPath, apiKey, groupId, timeout, allowInsecureConnections: false, NullLogger.Instance, ct);
        }
    }

    private static SourceRepository CreateRepository(string feedUrl, string authToken)
    {
        var packageSource = new PackageSource(feedUrl)
        {
            // GitHub Packages NuGet ignores username when bearer tokens are supplied;
            // any non-empty value works.
            Credentials = new PackageSourceCredential(
                source: feedUrl,
                username: "anonymous",
                passwordText: authToken,
                isPasswordClearText: true,
                validAuthenticationTypesText: null),
        };

        return Repository.Factory.GetCoreV3(packageSource);
    }
}
