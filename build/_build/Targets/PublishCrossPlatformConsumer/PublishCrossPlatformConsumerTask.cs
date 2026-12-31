using Build.Data.Manifest;
using Build.Data.ProjectMetadata;
using Build.Data.Versions;
using Build.Host;
using Build.Targets.GenerateMatrix.Models;
using Build.Targets.PackageConsumerSmoke;
using Build.Targets.PackageConsumerSmoke.Services;
using Cake.Core;
using Cake.Frosting;

namespace Build.Targets.PublishCrossPlatformConsumer;

[TaskName("PublishCrossPlatformConsumer")]
[TaskDescription("Publishes portable and runtime-specific consumers for Linux and macOS")]
public sealed class PublishCrossPlatformConsumerTask(IManifestRepository manifest, IVersionFileRepository versions, IProjectMetadataReader metadata) : FrostingTask<BuildContext>
{
    public override void Run(BuildContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        context.CancellationToken.ThrowIfCancellationRequested();
        var config = manifest.Load();
        var destinations = config.Runtimes.Select(entry => entry.Rid).Where(MatrixOutput.IsDestination);
        var root = context.Paths.ArtifactsDir.Combine("cross-publish");
        var wave = versions.Load(context.VersionsFilePath ?? throw new CakeException("PublishCrossPlatformConsumer requires --versions-file <path>."));
        PackageConsumerSmokeTask.RequireCompleteWave(config, wave);
        var info = metadata.Read(context.Paths.PackageConsumerSmokeProject);
        var latest = info.IsSuccess ? info.Value.LatestTargetFramework : throw new CakeException(info.Error.Message);
        var frameworks = PublishedConsumer.PublishFrameworks(info.Value);
        var framework = PublishedConsumer.RequireFramework(frameworks, nameof(info.Value.LatestTargetFramework), latest);
        DotNetSmokeRunner.PublishConsumer(context, root, [null, .. destinations], wave, framework, selfContained: false);
    }
}
