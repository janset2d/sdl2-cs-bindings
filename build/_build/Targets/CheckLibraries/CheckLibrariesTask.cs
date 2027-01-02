using System.IO.Compression;
using Build.Data.Manifest;
using Build.Data.Manifest.Models;
using Build.Host;
using Build.Targets.ValidateBindingLayouts;
using Build.Validation.Conventions;
using Cake.Common;
using Cake.Common.IO;
using Cake.Common.Tools.DotNet;
using Cake.Common.Tools.DotNet.MSBuild;
using Cake.Core;
using Cake.Core.IO;
using Cake.Frosting;

namespace Build.Targets.CheckLibraries;

[TaskName("CheckLibraries")]
[TaskDescription("Builds every library and its managed tests, packs each library and compares the frameworks in the package with the declared ones")]
public sealed class CheckLibrariesTask(IManifestRepository manifests) : AsyncFrostingTask<BuildContext>
{
    public override async Task RunAsync(BuildContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        var families = manifests.Load().PackageFamilies;

        if (families.Count == 0)
        {
            throw new CakeException("CheckLibraries has nothing to check: manifest.json package_families[] is empty.");
        }

        var frameworks = SupportedFrameworks.Read(context);
        var failures = new List<string>();

        foreach (var family in families)
        {
            await CheckAsync(family.Name, async () =>
            {
                await Build(context, Project(context, family));
                await PackAsync(context, family, frameworks);
            });
        }

        foreach (var project in new[] { context.Paths.RepoRoot.CombineWithFilePath("tests/api-snapshot/ApiSnapshot.csproj"), context.Paths.LayoutProofProject })
        {
            await CheckAsync(project.GetFilename().FullPath, () => Build(context, project));
        }

        // The release consumer smoke builds .NET Framework with this global property, which reaches every project reference.
        foreach (var framework in frameworks.Where(framework => context.IsRunningOnWindows() && framework.StartsWith("net4", StringComparison.Ordinal)))
        {
            foreach (var family in families)
            {
                var x86 = new DotNetMSBuildSettings().WithProperty("Platform", "x86");
                await CheckAsync($"{family.Name} {framework} x86", () => Build(context, Project(context, family), framework, x86));
            }
        }

        if (failures.Count > 0)
        {
            throw new CakeException(string.Join('\n', failures));
        }

        // One run names every failure.
        async Task CheckAsync(string name, Func<Task> check)
        {
            context.CancellationToken.ThrowIfCancellationRequested();

            try
            {
                await check();
            }
            catch (Exception ex) when (ex is CakeException or InvalidDataException or IOException)
            {
                failures.Add($"{name}: {ex.Message}");
            }
        }
    }

    private static FilePath Project(BuildContext context, PackageFamilyConfig family) =>
        context.Paths.RepoRoot.CombineWithFilePath(family.ManagedProject ?? throw new CakeException("build/manifest.json names no managed_project."));

    private static Task Build(BuildContext context, FilePath project, string? framework = null, DotNetMSBuildSettings? properties = null)
    {
        context.DotNetBuild(project.FullPath, new() { Configuration = context.BuildConfiguration, Framework = framework, MSBuildSettings = properties });
        return Task.CompletedTask;
    }

    private static async Task PackAsync(BuildContext context, PackageFamilyConfig family, string[] frameworks)
    {
        var output = context.Paths.ArtifactsDir.Combine("generated-packages").Combine(family.Name);
        context.CleanDirectory(output);
        var project = Project(context, family).FullPath;
        context.DotNetPack(project, new() { Configuration = context.BuildConfiguration, NoBuild = true, OutputDirectory = output });
        var packages = context.GetFiles($"{output}/*.nupkg");
        var package = packages.Count == 1 ? packages.Single() : throw new CakeException($"the pack wrote {packages.Count} packages, expected one.");
        await using var stream = context.FileSystem.GetFile(package).OpenRead();
        await using var content = new ZipArchive(stream, ZipArchiveMode.Read);
        var id = FamilyIdentifierConventions.ManagedPackageId(family.Name);
        var expected = Join(frameworks.Select(framework => $"lib/{framework}/{id}.dll"));
        var actual = Join(content.Entries
            .Select(entry => entry.FullName)
            .Where(name => name.StartsWith("lib/", StringComparison.OrdinalIgnoreCase) && name.EndsWith(".dll", StringComparison.OrdinalIgnoreCase)));

        if (actual != expected)
        {
            throw new CakeException($"the package holds '{actual}', expected '{expected}'.");
        }
    }

    private static string Join(IEnumerable<string> assemblies) => string.Join(' ', assemblies.Order(StringComparer.Ordinal));
}
