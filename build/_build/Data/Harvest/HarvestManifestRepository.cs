using System.Text.Json;
using Build.Host.Cake;
using Build.Host.Paths;
using Cake.Common.IO;
using Cake.Core;
using Cake.Core.IO;

namespace Build.Data.Harvest;

/// <inheritdoc />
public sealed class HarvestManifestRepository(ICakeContext cakeContext, IPathService pathService) : IHarvestManifestRepository
{
    private readonly ICakeContext _cakeContext = cakeContext ?? throw new ArgumentNullException(nameof(cakeContext));
    private readonly IPathService _pathService = pathService ?? throw new ArgumentNullException(nameof(pathService));

    /// <summary>
    /// Returns parsed RID status records for <paramref name="libraryName"/>, or
    /// <see langword="null"/> when the directory is missing, contains no JSON files, or all
    /// status files deserialize to <see langword="null"/>.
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
                var jsonContent = await _cakeContext.ReadAllTextAsync(statusFile);
                var ridStatus = CakeJsonExtensions.DeserializeJson<RidHarvestStatus>(jsonContent);

                if (ridStatus != null)
                {
                    if (ridStatus.LibraryName != libraryName || statusFile.GetFilename().FullPath != $"{ridStatus.Rid}.json" ||
                        ridStatuses.Any(other => other.Rid == ridStatus.Rid || other.Triplet == ridStatus.Triplet))
                    {
                        throw new CakeException($"Duplicate or contradictory receipt for {ridStatus.LibraryName}/{ridStatus.Rid} ({ridStatus.Triplet}).");
                    }

                    ridStatuses.Add(ridStatus);
                }
            }
            catch (JsonException ex)
            {
                invalidStatusFiles.Add(FormatInvalidStatusFile(statusFile, ex.Message));
            }
            catch (IOException ex)
            {
                invalidStatusFiles.Add(FormatInvalidStatusFile(statusFile, ex.Message));
            }
            catch (CakeException ex)
            {
                invalidStatusFiles.Add(FormatInvalidStatusFile(statusFile, ex.Message));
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

        return ridStatuses.Count == 0 ? null : ridStatuses;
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

    private static string FormatInvalidStatusFile(FilePath statusFile, string message)
    {
        return $"{statusFile.GetFilename().FullPath}: {message}";
    }
}
