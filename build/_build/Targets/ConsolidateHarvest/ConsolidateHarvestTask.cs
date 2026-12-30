// File-scope CA1031 suppression: the per-library catch is intentionally broad to aggregate
// every failure into a single end-of-run CakeException rather than aborting the whole
// consolidation run on the first non-operational exception. Each caught Exception's message
// funnels into the failures list; the operator gets a complete picture across all libraries.

using Build.Data.Harvest;
using Build.Data.Manifest;
using Build.Data.Manifest.Models;
using Build.Host;
using Build.Host.Paths;
using Build.Targets.ConsolidateHarvest.Reporting;
using Build.Targets.ConsolidateHarvest.Services;
using Build.Validation.Packaging;
using Cake.Common.IO;
using Cake.Core;
using Cake.Frosting;

namespace Build.Targets.ConsolidateHarvest;

/// <summary>
/// Cake target that merges the per-RID harvest receipts produced by Harvest into a single
/// per-library <c>harvest-manifest.json</c> + <c>licenses/_consolidated/</c> tree. Owns the
/// staged-replace orchestration directly: precondition gate (harvest output present), then
/// per-library walk through status load → license union → manifest write → staged replacement. Failures
/// aggregate across libraries so the operator sees the full picture in one report. Direct
/// successor to the retired pre-migration ConsolidateHarvestPipeline.
/// </summary>
[TaskName("ConsolidateHarvest")]
[TaskDescription("Merges per-RID harvest receipts into per-library harvest-manifest.json + consolidated license tree")]
public sealed class ConsolidateHarvestTask(
    IHarvestManifestRepository harvestManifestRepository,
    LicenseUnionWriter licenseWriter,
    StagedArtifactSwapper swapper,
    ConsolidateHarvestReporter reporter,
    ICakeContext cakeContext,
    IPathService pathService,
    IManifestRepository manifestRepository,
    TimeProvider timeProvider) : AsyncFrostingTask<BuildContext>
{
    private readonly IHarvestManifestRepository _harvestManifestRepository = harvestManifestRepository ?? throw new ArgumentNullException(nameof(harvestManifestRepository));
    private readonly LicenseUnionWriter _licenseWriter = licenseWriter ?? throw new ArgumentNullException(nameof(licenseWriter));
    private readonly StagedArtifactSwapper _swapper = swapper ?? throw new ArgumentNullException(nameof(swapper));
    private readonly ConsolidateHarvestReporter _reporter = reporter ?? throw new ArgumentNullException(nameof(reporter));
    private readonly ICakeContext _cakeContext = cakeContext ?? throw new ArgumentNullException(nameof(cakeContext));
    private readonly IPathService _pathService = pathService ?? throw new ArgumentNullException(nameof(pathService));
    private readonly IManifestRepository _manifestRepository = manifestRepository ?? throw new ArgumentNullException(nameof(manifestRepository));
    private readonly TimeProvider _timeProvider = timeProvider ?? throw new ArgumentNullException(nameof(timeProvider));

    public override async Task RunAsync(BuildContext context)
    {
        ArgumentNullException.ThrowIfNull(context);

        var harvestOutputBase = _pathService.HarvestOutput;

        if (!_cakeContext.DirectoryExists(harvestOutputBase))
        {
            throw new CakeException(
                $"ConsolidateHarvest precondition failed: harvest output root '{harvestOutputBase.FullPath}' is missing. " +
                "Run '--target Harvest' first, or fetch the per-RID harvest artifacts into this path when consolidating in a multi-runner CI pipeline.");
        }

        var libraryDirs = _cakeContext.GetDirectories($"{harvestOutputBase}/*");

        if (libraryDirs.Count == 0)
        {
            throw new CakeException(
                $"ConsolidateHarvest precondition failed: '{harvestOutputBase.FullPath}' contains no library directories. " +
                "Run '--target Harvest' first, or fetch the per-RID harvest artifacts into this path when consolidating in a multi-runner CI pipeline.");
        }

        _reporter.LogStarting(harvestOutputBase.FullPath);

        var manifest = _manifestRepository.Load();
        var failures = new List<(string Library, string Message)>();

        foreach (var libraryDir in libraryDirs)
        {
            var libraryName = libraryDir.GetDirectoryName();
            var failureMessage = await TryConsolidateLibraryAsync(libraryName, manifest);

            if (failureMessage is not null)
            {
                failures.Add((libraryName, failureMessage));
            }
        }

        if (failures.Count > 0)
        {
            var summary = string.Join("; ", failures.Select(failure => $"{failure.Library}: {failure.Message}"));
            throw new CakeException(
                $"ConsolidateHarvest failed for {failures.Count} library/libraries — {summary}. Re-run " +
                "Harvest + ConsolidateHarvest after resolving the underlying errors.");
        }

        _reporter.LogCompleted();
    }

    private async Task<string?> TryConsolidateLibraryAsync(string libraryName, ManifestConfig config)
    {
        _reporter.StartLibrary(libraryName);

        try
        {
            var ridStatuses = await _harvestManifestRepository.LoadRidStatusesAsync(libraryName);

            if (ridStatuses is null)
            {
                _reporter.SkipLibraryNoRidStatus(libraryName, "No RID status files found");
                return null;
            }

            NativeFingerprintPolicy.CheckReceipts(libraryName, ridStatuses, config);
            _reporter.LogLoadedRidStatuses(libraryName, ridStatuses.Count);

            var consolidationState = await _licenseWriter.WriteUnionAsync(libraryName, ridStatuses);
            var manifest = BuildManifest(libraryName, ridStatuses, consolidationState);
            await _harvestManifestRepository.WriteManifestTempAsync(libraryName, manifest);

            // A failure restores only the artifact being replaced. Earlier replacements stand.
            _swapper.Replace(
                _pathService.GetHarvestLibraryConsolidatedLicensesDir(libraryName),
                _pathService.GetHarvestLibraryConsolidatedLicensesTempDir(libraryName));
            _swapper.Replace(
                _pathService.GetHarvestLibraryManifestFile(libraryName),
                _pathService.GetHarvestLibraryManifestTempFile(libraryName));
            _swapper.Replace(
                _pathService.GetHarvestLibrarySummaryFile(libraryName),
                _pathService.GetHarvestLibrarySummaryTempFile(libraryName));

            _reporter.FinishLibrary(libraryName);
            return null;
        }
        catch (Exception ex)
        {
            _reporter.ReportLibraryFailure(libraryName, ex.Message, ex);
            CleanupTempArtifacts(libraryName);
            return ex.Message;
        }
    }

    private HarvestManifest BuildManifest(string libraryName, IReadOnlyList<RidHarvestStatus> ridStatuses, ConsolidationState consolidationState)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(libraryName);
        ArgumentNullException.ThrowIfNull(ridStatuses);
        ArgumentNullException.ThrowIfNull(consolidationState);

        var successfulRids = ridStatuses.Count(r => r.Success);
        var failedRids = ridStatuses.Count - successfulRids;

        return new HarvestManifest
        {
            LibraryName = libraryName,
            GeneratedTimestamp = _timeProvider.GetUtcNow(),
            Rids = ridStatuses,
            Summary = new HarvestSummary
            {
                TotalRids = ridStatuses.Count,
                SuccessfulRids = successfulRids,
                FailedRids = failedRids,
                SuccessRate = ridStatuses.Count > 0 ? (double)successfulRids / ridStatuses.Count : 0.0,
            },
            Consolidation = consolidationState,
        };
    }

    /// <summary>
    /// Best-effort cleanup of the <c>.tmp</c> artifacts after a library consolidation failure.
    /// Keeps the workspace from accumulating orphan temp state between runs. Failures here are
    /// non-fatal — the next HarvestStatusRepository invalidation pass will retry cleanup at
    /// the start of a fresh harvest.
    /// </summary>
    private void CleanupTempArtifacts(string libraryName)
    {
        try
        {
            var consolidatedTemp = _pathService.GetHarvestLibraryConsolidatedLicensesTempDir(libraryName);

            if (_cakeContext.DirectoryExists(consolidatedTemp))
            {
                _cakeContext.DeleteDirectory(consolidatedTemp, new DeleteDirectorySettings { Recursive = true, Force = true });
            }

            var manifestTemp = _pathService.GetHarvestLibraryManifestTempFile(libraryName);

            if (_cakeContext.FileExists(manifestTemp))
            {
                _cakeContext.DeleteFile(manifestTemp);
            }

            var summaryTemp = _pathService.GetHarvestLibrarySummaryTempFile(libraryName);

            if (_cakeContext.FileExists(summaryTemp))
            {
                _cakeContext.DeleteFile(summaryTemp);
            }
        }
        catch (Exception ex)
        {
            _reporter.WarnCleanupFailure(libraryName, ex.Message);
        }
    }
}
