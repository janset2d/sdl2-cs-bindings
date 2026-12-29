using Build.Data.Versions;
using Build.Host;
using Build.Validation.Conventions;
using Cake.Common.IO;
using Cake.Common.Tools.DotNet;
using Cake.Common.Tools.DotNet.MSBuild;
using Cake.Common.Tools.DotNet.Publish;
using Cake.Core.IO;

namespace Build.Targets.PackageConsumerSmoke.Services;

internal sealed class PackageConsumerProject
{
    private readonly BuildContext _context;
    private readonly FilePath _project;
    private readonly DotNetMSBuildSettings _properties;

    internal PackageConsumerProject(BuildContext context, DirectoryPath root, PackageFamilyVersionSet wave, string framework)
    {
        _context = context;
        _project = root.CombineWithFilePath("consumer/Consumer.csproj");
        var source = context.Paths.SmokeTestsRoot.Combine("package-smoke");
        context.CleanDirectory(root);
        context.EnsureDirectoryExists(_project.GetDirectory());
        context.CopyFile(source.CombineWithFilePath("Consumer.csproj.in"), _project);

        // Restore the run's packages even if the same version is already in the user's cache.
        _properties = new DotNetMSBuildSettings()
            .WithProperty("ImportDirectoryBuildProps", "false")
            .WithProperty("ImportDirectoryBuildTargets", "false")
            .WithProperty("ImportDirectoryPackagesProps", "false")
            .WithProperty("ConsumerFramework", framework)
            .WithProperty("ConsumerSource", source.FullPath)
            .WithProperty("ConsumerFeed", context.Paths.PackagesOutput.FullPath)
            .WithProperty("RestorePackagesPath", root.Combine("cache").FullPath);

        foreach (var (family, version) in wave)
        {
            _properties.WithProperty(FamilyIdentifierConventions.VersionPropertyName(family.Value), version.ToNormalizedString());
        }
    }

    internal void Publish(DirectoryPath output, string? rid, bool selfContained)
    {
        _context.CancellationToken.ThrowIfCancellationRequested();
        _context.DotNetPublish(_project.FullPath, new DotNetPublishSettings
        {
            Configuration = _context.BuildConfiguration,
            Runtime = rid,
            SelfContained = selfContained,
            OutputDirectory = output,
            MSBuildSettings = _properties,
        });
    }
}
