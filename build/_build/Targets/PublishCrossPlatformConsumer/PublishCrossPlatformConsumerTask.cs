using Build.Data.Manifest;
using Build.Host;
using Build.Targets.GenerateMatrix.Models;
using Build.Targets.PackageConsumerSmoke.Services;
using Cake.Frosting;

namespace Build.Targets.PublishCrossPlatformConsumer;

[TaskName("PublishCrossPlatformConsumer")]
[TaskDescription("Publishes portable and runtime-specific consumers for Linux and macOS")]
public sealed class PublishCrossPlatformConsumerTask(IManifestRepository manifest, ConsumerSelector selector, DotNetSmokeRunner runner) : FrostingTask<BuildContext>
{
    public override void Run(BuildContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        context.CancellationToken.ThrowIfCancellationRequested();
        var destinations = manifest.Load().Runtimes.Select(entry => entry.Rid).Where(MatrixOutput.IsDestination);
        var root = context.Paths.ArtifactsDir.Combine("cross-publish");
        var consumer = selector.Select(context, nameof(PublishCrossPlatformConsumer), latest: true);
        runner.PublishConsumer(context, root, [null, .. destinations], consumer, selfContained: false);
    }
}
