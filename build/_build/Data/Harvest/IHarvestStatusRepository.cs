using Build.Targets.Harvest.Models;

namespace Build.Data.Harvest;

/// <summary>
/// Invalidates stale payloads and consolidated receipts, records each harvest outcome and
/// reads the successful harvest for the selected runtime.
/// </summary>
public interface IHarvestStatusRepository
{
    public Task<HarvestStatistics> LoadSuccessfulAsync(string libraryName, CancellationToken ct = default);

    public void Invalidate(string libraryName, CancellationToken ct = default);

    public Task WriteSuccessAsync(string libraryName, DeploymentStatistics statistics, CancellationToken ct = default);

    public Task WriteErrorAsync(string libraryName, string errorMessage, CancellationToken ct = default);
}
