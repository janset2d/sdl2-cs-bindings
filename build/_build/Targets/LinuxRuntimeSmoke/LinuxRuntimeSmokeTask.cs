using System.Globalization;
using Build.Data.Versions;
using Build.Host;
using Build.Targets.PackageConsumerSmoke.Services;
using Build.Tools.Docker;
using Build.Validation.Conventions;
using Cake.Common.Diagnostics;
using Cake.Core;
using Cake.Core.IO;
using Cake.Frosting;

namespace Build.Targets.LinuxRuntimeSmoke;

[TaskName("LinuxRuntimeSmoke")]
[TaskDescription("Publishes the package consumer once and runs it in containers with the oldest and the newest glibc")]
public sealed class LinuxRuntimeSmokeTask(IVersionFileRepository versions, DockerRunTool docker) : FrostingTask<BuildContext>
{
    public override void Run(BuildContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        var rid = context.RuntimeIdentifier;

        if (rid is not ("linux-x64" or "linux-arm64"))
        {
            throw new CakeException("LinuxRuntimeSmoke requires --rid linux-x64 or linux-arm64.");
        }

        var images = LinuxImage.For(pullRequest: context.Environment.GetEnvironmentVariable("GITHUB_EVENT_NAME") == "pull_request");
        var wave = versions.Load(context.VersionsFilePath ?? throw new CakeException("LinuxRuntimeSmoke requires --versions-file <path>."));
        var root = context.Paths.ArtifactsDir.Combine("linux-runtime-smoke").Combine(rid);
        var output = root.Combine("publish");
        var consumer = new PackageConsumerProject(context, root, wave, "net10.0");
        consumer.Publish(output, rid, selfContained: true);
        var packages = wave.Select(item => $"/packages/{FamilyIdentifierConventions.NativePackageId(item.Family.Value)}.{item.Version.ToNormalizedString()}.nupkg");

        foreach (var image in images)
        {
            context.CancellationToken.ThrowIfCancellationRequested();
            context.Information("{0} ({1}) on {2}", image.Name, image.Reference, rid);
            docker.RunContainer(new DockerRunSettings
            {
                Image = image.Reference,
                ReadOnlyMounts = new Dictionary<string, DirectoryPath>(StringComparer.Ordinal)
                {
                    ["/game"] = output,
                    ["/packages"] = context.Paths.PackagesOutput,
                    ["/proof"] = context.Paths.BuildProjectDir.Combine("Targets/LinuxRuntimeSmoke"),
                },
                ContainerEnvironment = ["DOTNET_SYSTEM_GLOBALIZATION_INVARIANT=1", "DEBIAN_FRONTEND=noninteractive", "HOME=/tmp"],
                Command = ["sh", "/proof/run.sh", image.Name, .. packages],
                HandleExitCode = code => code == 0 ? true : throw new CakeException(
                    string.Create(CultureInfo.InvariantCulture, $"{image.Name} on {rid} exited with code {code}.")),
            });
        }
    }
}
