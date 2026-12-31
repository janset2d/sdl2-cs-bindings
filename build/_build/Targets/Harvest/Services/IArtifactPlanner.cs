using Build.Data.Manifest.Models;
using Build.Results;
using Build.Targets.Harvest.Models;

namespace Build.Targets.Harvest.Services;

public interface IArtifactPlanner
{
    public Task<Result<DeploymentPlan, ArtifactPlannerError>> CreatePlanAsync(
        LibraryManifest current,
        BinaryClosure closure,
        ManifestConfig manifest,
        CancellationToken ct = default);
}
