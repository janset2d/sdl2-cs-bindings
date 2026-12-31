using Build.Data.Manifest;
using Build.Data.ProjectMetadata;
using Build.Data.Versions;
using Build.Host;
using Build.Targets.Harvest.Models;
using Build.Targets.PackageConsumerSmoke;
using Build.Targets.PackageConsumerSmoke.Services;
using Build.Tools.Docker;
using Cake.Common.Diagnostics;
using Cake.Core;
using Cake.Core.IO;
using Cake.Frosting;

namespace Build.Targets.LinuxRuntimeSmoke;

[TaskName("LinuxRuntimeSmoke")]
[TaskDescription("Publishes the package consumer once and runs it in containers with the oldest and the newest glibc")]
public sealed class LinuxRuntimeSmokeTask(IManifestRepository manifest, IVersionFileRepository versions, IProjectMetadataReader metadata) : FrostingTask<BuildContext>
{
    private const string Current = "mcr.microsoft.com/dotnet/runtime-deps:10.0-resolute@sha256:2b1fed5a2d335585554b335d47631beb36b5348c798f2b96c68a7d9035322385";

    public override void Run(BuildContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        context.CancellationToken.ThrowIfCancellationRequested();
        var rid = context.RuntimeIdentifier;

        var floor = rid switch
        {
            Rids.LinuxX64 => "mcr.microsoft.com/dotnet/runtime-deps:3.1-bionic@sha256:fc43093b68919db33f48f07ee423c5986fb1267d9c09f55769b04a1dbefb502c",
            Rids.LinuxArm64 => "mcr.microsoft.com/dotnet/runtime-deps:3.1-bionic-arm64v8@sha256:c076f286d432bbfef38f9c3985f8ecea73fd54728b1310bf72ca3d8a8a1f4d26",
            _ => throw new CakeException($"LinuxRuntimeSmoke has no floor image for {rid}."),
        };
        var pullRequest = context.Environment.GetEnvironmentVariable("GITHUB_EVENT_NAME") == "pull_request";
        var options = pullRequest ? "--results-directory /results --timeout 8m --hangdump --hangdump-timeout 5m --hangdump-type Mini" : "--results-directory /tmp/results";
        string[] images = pullRequest ? [Current] : [Current, floor];
        var root = context.Paths.ArtifactsDir.Combine("linux-runtime-smoke").Combine(rid);
        var wave = versions.Load(context.VersionsFilePath ?? throw new CakeException("LinuxRuntimeSmoke requires --versions-file <path>."));
        PackageConsumerSmokeTask.RequireCompleteWave(manifest.Load(), wave);
        var info = metadata.Read(context.Paths.PackageConsumerSmokeProject);
        var primary = info.IsSuccess ? info.Value.DefaultTargetFramework : throw new CakeException(info.Error.Message);
        var frameworks = PublishedConsumer.PublishFrameworks(info.Value);
        var framework = PublishedConsumer.RequireFramework(frameworks, nameof(info.Value.DefaultTargetFramework), primary);
        DotNetSmokeRunner.PublishConsumer(context, root, [rid], wave, framework, selfContained: true, hangDump: pullRequest);
        var docker = new DockerRunTool(context, root.Combine("publish").Combine(rid), context.Paths.PackagesOutput);
        var program = $"/game/{context.Paths.PackageConsumerSmokeProject.GetFilenameWithoutExtension()}";

        foreach (var image in images)
        {
            context.CancellationToken.ThrowIfCancellationRequested();
            context.Information("{0} on {1}", image, rid);
            docker.RunContainer(image, $"{rid} (glibc)", new ProcessArgumentBuilder().Append("getconf GNU_LIBC_VERSION"));
            DotNetSmokeRunner.RunOrders(context, program, "/packages", (order, args) =>
                docker.RunContainer(image, $"{rid} ({order} first)", args.Append(options), pullRequest ? root.Combine(order).Combine("TestResults") : null));
        }
    }
}
