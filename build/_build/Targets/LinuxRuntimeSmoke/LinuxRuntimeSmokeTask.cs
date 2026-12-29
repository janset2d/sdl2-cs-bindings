using System.Globalization;
using Build.Data.Versions;
using Build.Host;
using Build.Tools.Docker;
using Build.Validation.Conventions;
using Cake.Common.Diagnostics;
using Cake.Common.IO;
using Cake.Common.Tools.DotNet;
using Cake.Common.Tools.DotNet.MSBuild;
using Cake.Common.Tools.DotNet.Publish;
using Cake.Core;
using Cake.Core.IO;
using Cake.Frosting;

namespace Build.Targets.LinuxRuntimeSmoke;

[TaskName("LinuxRuntimeSmoke")]
[TaskDescription("Publishes the package consumer once and runs it in Linux and Steam runtime containers")]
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

        var images = LinuxImage.For(includeSteam: rid == "linux-x64", pullRequest: context.Environment.GetEnvironmentVariable("GITHUB_EVENT_NAME") == "pull_request");
        var wave = versions.Load(context.VersionsFilePath ?? throw new CakeException("LinuxRuntimeSmoke requires --versions-file <path>."));
        var root = context.Paths.ArtifactsDir.Combine("linux-runtime-smoke").Combine(rid);
        var output = root.Combine("publish");
        var source = context.Paths.SmokeTestsRoot.Combine("package-smoke");
        var project = root.CombineWithFilePath("consumer/Consumer.csproj");
        context.CleanDirectory(root);
        context.EnsureDirectoryExists(project.GetDirectory());
        context.CopyFile(source.CombineWithFilePath("Consumer.csproj.in"), project);

        // Restore the run's packages even if the same version is already in the user's cache.
        var properties = new DotNetMSBuildSettings()
            .WithProperty("ImportDirectoryBuildProps", "false")
            .WithProperty("ImportDirectoryBuildTargets", "false")
            .WithProperty("ImportDirectoryPackagesProps", "false")
            .WithProperty("ConsumerFramework", "net10.0")
            .WithProperty("ConsumerSource", source.FullPath)
            .WithProperty("ConsumerFeed", context.Paths.PackagesOutput.FullPath)
            .WithProperty("RestorePackagesPath", root.Combine("cache").FullPath);
        var packages = new List<string>();

        foreach (var (family, version) in wave)
        {
            var number = version.ToNormalizedString();
            properties.WithProperty(FamilyIdentifierConventions.VersionPropertyName(family.Value), number);
            packages.Add($"/packages/{FamilyIdentifierConventions.NativePackageId(family.Value)}.{number}.nupkg");
        }

        context.DotNetPublish(project.FullPath, new DotNetPublishSettings
        {
            Configuration = context.BuildConfiguration,
            Runtime = rid,
            SelfContained = true,
            OutputDirectory = output,
            MSBuildSettings = properties,
        });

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
