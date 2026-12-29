using Build.Data.Versions;
using Build.Host;
using Build.Targets.PackageConsumerSmoke.Services;
using Cake.Core;
using Cake.Frosting;

namespace Build.Targets.PublishCrossPlatformConsumer;

[TaskName("PublishCrossPlatformConsumer")]
[TaskDescription("Publishes portable and runtime-specific consumers for Linux and macOS")]
public sealed class PublishCrossPlatformConsumerTask(IVersionFileRepository versions) : FrostingTask<BuildContext>
{
    public override void Run(BuildContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        var wave = versions.Load(context.VersionsFilePath ?? throw new CakeException("PublishCrossPlatformConsumer requires --versions-file <path>."));
        var root = context.Paths.ArtifactsDir.Combine("cross-publish");
        var consumer = new PackageConsumerProject(context, root, wave, "net11.0");
        consumer.Publish(root.Combine("publish/portable"), rid: null, selfContained: false);

        foreach (var rid in new[] { "linux-x64", "linux-arm64", "osx-arm64" })
        {
            consumer.Publish(root.Combine($"publish/{rid}"), rid, selfContained: false);
        }
    }
}
