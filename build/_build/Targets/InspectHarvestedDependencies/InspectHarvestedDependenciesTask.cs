using Build.Data.Manifest;
using Build.Host;
using Build.Targets.InspectHarvestedDependencies.Services;
using Build.Validation.Manifest;
using Cake.Core.Diagnostics;
using Cake.Frosting;

namespace Build.Targets.InspectHarvestedDependencies;

[TaskName("Inspect-HarvestedDependencies")]
[TaskDescription("Scans the harvested real libraries for a RID with dumpbin, ldd or otool")]
public sealed class InspectHarvestedDependenciesTask(IManifestRepository manifestRepository, HarvestPayloadInspector inspector) : AsyncFrostingTask<BuildContext>
{
    private readonly IManifestRepository _manifestRepository = manifestRepository ?? throw new ArgumentNullException(nameof(manifestRepository));
    private readonly HarvestPayloadInspector _inspector = inspector ?? throw new ArgumentNullException(nameof(inspector));

    public override async Task RunAsync(BuildContext context)
    {
        ArgumentNullException.ThrowIfNull(context);

        var manifest = _manifestRepository.Load();
        var libraries = LibrarySelection.Resolve(manifest, context.Libraries);

        foreach (var library in libraries)
        {
            await _inspector.InspectAsync(library, context.Runtime, context.CancellationToken);
        }

        context.Log.Information("Inspect-HarvestedDependencies completed for RID '{0}' ({1} libraries).", context.Runtime.Rid, libraries.Count);
    }
}
