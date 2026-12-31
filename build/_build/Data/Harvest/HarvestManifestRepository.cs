using Build.Host.Cake;
using Build.Host.Paths;
using Cake.Common.IO;
using Cake.Core;

namespace Build.Data.Harvest;

/// <inheritdoc />
public sealed class HarvestManifestRepository(ICakeContext cakeContext, IPathService pathService) : IHarvestManifestRepository
{
    private readonly ICakeContext _cakeContext = cakeContext ?? throw new ArgumentNullException(nameof(cakeContext));
    private readonly IPathService _pathService = pathService ?? throw new ArgumentNullException(nameof(pathService));

    /// <summary>
    /// Returns parsed RID status records for <paramref name="libraryName"/>, or
    /// <see langword="null"/> only when the directory is missing or contains no JSON files.
    /// </summary>
    public async Task<IReadOnlyList<RidHarvestStatus>?> LoadRidStatusesAsync(string libraryName, CancellationToken ct = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(libraryName);
        ct.ThrowIfCancellationRequested();

        var ridStatusDir = _pathService.GetHarvestLibraryRidStatusDir(libraryName);

        if (!_cakeContext.DirectoryExists(ridStatusDir))
        {
            return null;
        }

        var ridStatusFiles = _cakeContext.GetFiles($"{ridStatusDir}/*.json");

        if (ridStatusFiles.Count == 0)
        {
            return null;
        }

        var ridStatuses = new List<RidHarvestStatus>();
        var invalidStatusFiles = new List<string>();

        foreach (var statusFile in ridStatusFiles.OrderBy(file => file.FullPath, StringComparer.OrdinalIgnoreCase))
        {
            ct.ThrowIfCancellationRequested();

            try
            {
                var status = await _cakeContext.ToJsonAsync<RidHarvestStatus>(statusFile);

                if (status.LibraryName != libraryName)
                {
                    throw new CakeException($"Receipt names library '{status.LibraryName}', expected '{libraryName}'.");
                }

                if (statusFile.GetFilename().FullPath != $"{status.Rid}.json")
                {
                    throw new CakeException($"Receipt names RID '{status.Rid}'; expected filename '{status.Rid}.json'.");
                }

                if (ridStatuses.FirstOrDefault(other => other.Triplet == status.Triplet) is { } previous)
                {
                    throw new CakeException($"Duplicate triplet '{status.Triplet}' for {previous.Rid} and {status.Rid}.");
                }

                ridStatuses.Add(status);
            }
            catch (Exception ex) when (ex is CakeException or IOException)
            {
                invalidStatusFiles.Add($"{statusFile.GetFilename().FullPath}: {ex.Message}");
            }
        }

        if (invalidStatusFiles.Count > 0)
        {
            throw new CakeException(
                $"RID status directory '{ridStatusDir.FullPath}' for library '{libraryName}' contains {invalidStatusFiles.Count} unreadable or invalid file(s): " +
                $"{string.Join("; ", invalidStatusFiles)}. " +
                "ConsolidateHarvest refuses to continue because silently dropping a RID status can shrink the consolidated license set and produce a " +
                "false-green compliance surface.");
        }

        return ridStatuses;
    }

    public async Task<HarvestManifest> LoadManifestAsync(string libraryName, CancellationToken ct = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(libraryName);
        ct.ThrowIfCancellationRequested();

        var manifestPath = _pathService.GetHarvestLibraryManifestFile(libraryName);
        var manifest = await _cakeContext.ToJsonAsync<HarvestManifest>(manifestPath);
        ct.ThrowIfCancellationRequested();
        return manifest;
    }

    public async Task WriteManifestTempAsync(string libraryName, HarvestManifest manifest, CancellationToken ct = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(libraryName);
        ArgumentNullException.ThrowIfNull(manifest);
        ct.ThrowIfCancellationRequested();

        var manifestTempPath = _pathService.GetHarvestLibraryManifestTempFile(libraryName);
        await _cakeContext.WriteJsonAsync(manifestTempPath, manifest);

        ct.ThrowIfCancellationRequested();
        var summaryTempPath = _pathService.GetHarvestLibrarySummaryTempFile(libraryName);
        await _cakeContext.WriteJsonAsync(summaryTempPath, manifest.Summary);
    }
}
