using Cake.Core.IO;
using NuGet.Versioning;

namespace Build.Data.PackageFeed;

public interface INuGetFeedClient
{
    /// <summary>Signals the handoff to NuGet after discovery. Only a successful return confirms the upload.</summary>
    public Task PushAsync(string feedUrl, string authToken, FilePath nupkgPath, Action? onDispatch = null, CancellationToken ct = default);

    /// <summary>Every version that a feed holds of a package, the unlisted ones included. GitHub Packages asks for a token even for public ones.</summary>
    public Task<IReadOnlyList<NuGetVersion>> GetVersionsAsync(string feedUrl, string packageId, string? authToken = null, CancellationToken ct = default);

    /// <summary>The commit that a published package names, or null when it names none.</summary>
    public Task<string?> GetCommitAsync(string feedUrl, string packageId, NuGetVersion version, string authToken, CancellationToken ct = default);

    /// <summary>Uploads a package or a symbol package into a private staging group, which the feed creates when it is new.</summary>
    public Task StageAsync(string feedUrl, string apiKey, string groupId, FilePath packagePath, CancellationToken ct = default);
}
