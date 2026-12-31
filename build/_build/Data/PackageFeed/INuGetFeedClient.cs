using Cake.Core.IO;
using NuGet.Versioning;

namespace Build.Data.PackageFeed;

public interface INuGetFeedClient
{
    public Task<NuGetVersion?> GetLatestVersionAsync(string feedUrl, string authToken, string packageId, bool includePrerelease, CancellationToken ct = default);

    public Task<FilePath> DownloadAsync(string feedUrl, string authToken, string packageId, NuGetVersion version, DirectoryPath targetDir, CancellationToken ct = default);

    /// <summary>Signals the handoff to NuGet after discovery. Only a successful return confirms the upload.</summary>
    public Task PushAsync(string feedUrl, string authToken, FilePath nupkgPath, Action? onDispatch = null, CancellationToken ct = default);

    /// <summary>Every version that a public feed holds of a package, the unlisted ones included.</summary>
    public Task<IReadOnlyList<NuGetVersion>> GetVersionsAsync(string feedUrl, string packageId, CancellationToken ct = default);

    /// <summary>Uploads a package or a symbol package into a private staging group, which the feed creates when it is new.</summary>
    public Task StageAsync(string feedUrl, string apiKey, string groupId, FilePath packagePath, CancellationToken ct = default);
}
