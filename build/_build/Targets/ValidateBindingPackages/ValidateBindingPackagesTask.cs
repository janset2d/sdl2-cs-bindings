using System.Collections.Immutable;
using System.Globalization;
using System.IO.Compression;
using Build.Data.BindingGeneration;
using Build.Host;
using Build.Host.Cake;
using Build.Host.Paths;
using Cake.Common.Diagnostics;
using Cake.Common.IO;
using Cake.Common.Tools.DotNet;
using Cake.Common.Tools.DotNet.MSBuild;
using Cake.Common.Tools.DotNet.Pack;
using Cake.Core;
using Cake.Core.IO;
using Cake.Frosting;

namespace Build.Targets.ValidateBindingPackages;

[TaskName("ValidateBindingPackages")]
[TaskDescription("Packs every enabled generated binding family and enforces strict package validation")]
public sealed class ValidateBindingPackagesTask(IBindingGenerationConfigRepository configurations) : AsyncFrostingTask<BuildContext>
{
    public static IReadOnlyDictionary<string, string> ValidationProperties { get; } = ImmutableSortedDictionary.CreateRange(
        StringComparer.Ordinal,
        [
            KeyValuePair.Create("EnablePackageValidation", "true"),
            KeyValuePair.Create("EnableStrictModeForCompatibleFrameworksInPackage", "true"),
        ]);

    public override async Task RunAsync(BuildContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        var output = context.Paths.BindingPackageValidationOutput;
        var packages = output.Combine("packages");
        var logs = output.Combine("logs");
        context.EnsureDirectoryExists(output);
        context.CleanDirectory(output);
        context.EnsureDirectoryExists(packages);
        context.EnsureDirectoryExists(logs);
        var report = new PackageValidationReport();
        var failures = new List<string>();
        string[]? expectedFrameworks = null;

        foreach (var familyId in configurations.EnumerateEnabledFamilies())
        {
            var loaded = configurations.Load(familyId);

            if (loaded.TryGetError(out var error))
            {
                throw new CakeException(error.Reason);
            }

            var family = loaded.Value;
            var project = context.Paths.RepoRoot.CombineWithFilePath(family.GenerationProject);
            var logFile = logs.CombineWithFilePath($"{family.FamilyId}.log");
            var existing = Packages(context, packages);
            var exitCode = Pack(context, project, packages, logFile);
            var log = PackageValidationLog.Parse(context.FileExists(logFile) ? await context.ReadAllTextAsync(logFile) : string.Empty);

            if (log.OtherErrors.Count > 0)
            {
                throw new CakeException($"{family.FamilyId}: pack reported errors other than package validation:\n{string.Join('\n', log.OtherErrors)}");
            }

            if (exitCode != 0 && log.Diagnostics.Count == 0)
            {
                throw new CakeException(string.Create(CultureInfo.InvariantCulture,
                    $"{family.FamilyId}: pack exited with code {exitCode} without a package validation diagnostic; see {context.Paths.GetRepoRelativePath(logFile)}."));
            }

            var created = Packages(context, packages).Except(existing, StringComparer.Ordinal).ToArray();

            if (created.Length != 1)
            {
                throw new CakeException($"{family.FamilyId}: pack produced {created.Length} packages in {context.Paths.GetRepoRelativePath(packages)}; expected one.");
            }

            expectedFrameworks ??= ReadSupportedFrameworks(context);
            var assemblyName = project.GetFilenameWithoutExtension().FullPath + ".dll";
            var (frameworks, leftAsset, publicEnums) = await ReadAssetsAsync(context, created[0], family.FamilyId, assemblyName, expectedFrameworks);
            var (permitted, unexpected, uncovered) = PackageValidationGate.Classify(log.Diagnostics, publicEnums, leftAsset);
            report.Add(family.FamilyId, exitCode, frameworks, log, permitted.Count, uncovered);
            failures.AddRange(unexpected.Select(diagnostic => $"{family.FamilyId}: unexpected package validation diagnostic {diagnostic.Id}: {diagnostic.Message}"));
            failures.AddRange(uncovered.Select(name => $"{family.FamilyId}: missing permitted package validation diagnostic for enum '{name}'."));
            context.Information("{0}: exit code {1}, permitted {2}, unexpected {3}, uncovered {4}",
                family.FamilyId, exitCode, permitted.Count, unexpected.Count, uncovered.Count);
        }

        var reportFile = output.CombineWithFilePath("report.md");
        await context.WriteAllTextAsync(reportFile, report.Compose());
        context.Information("Report: {0}", context.Paths.GetRepoRelativePath(reportFile));

        if (failures.Count > 0)
        {
            throw new CakeException(string.Join('\n', failures));
        }
    }

    private static int Pack(BuildContext context, FilePath project, DirectoryPath packages, FilePath logFile)
    {
        var exitCode = 0;
        // The diagnostics go to the file log only; on the console they would read as build errors.
        var msbuild = new DotNetMSBuildSettings { DisableConsoleLogger = true };

        foreach (var (name, value) in ValidationProperties)
        {
            msbuild.WithProperty(name, value);
        }

        msbuild.AddFileLogger(new MSBuildFileLoggerSettings { LogFile = logFile.FullPath, SummaryOutputLevel = MSBuildLoggerOutputLevel.ErrorsOnly });
        context.DotNetPack(project.FullPath, new DotNetPackSettings
        {
            Configuration = context.BuildConfiguration,
            OutputDirectory = packages,
            MSBuildSettings = msbuild,
            HandleExitCode = code =>
            {
                exitCode = code;
                return true;
            },
        });
        return exitCode;
    }

    private static string[] Packages(BuildContext context, DirectoryPath packages) => [.. context.FileSystem
        .GetDirectory(packages)
        .GetFiles("*.nupkg", SearchScope.Current)
        .Select(file => file.Path.FullPath)
        .Where(path => path.EndsWith(".nupkg", StringComparison.OrdinalIgnoreCase))];

    private static string[] ReadSupportedFrameworks(BuildContext context)
    {
        var props = context.Paths.RepoRoot.CombineWithFilePath("Directory.Build.props");
        var settings = new DotNetMSBuildSettings { NoLogo = true };
        settings.GetProperties.Add("AllTargetFrameworks");
        var lines = new List<string>();
        context.DotNetMSBuild(props.FullPath, settings, lines.AddRange);
        var frameworks = string.Concat(lines).Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        return frameworks.Length > 0
            ? frameworks
            : throw new CakeException("Directory.Build.props: AllTargetFrameworks evaluated to an empty framework set.");
    }

    private static async Task<(string[] Frameworks, string LeftAsset, IReadOnlySet<string> PublicEnums)> ReadAssetsAsync(
        BuildContext context, string package, string family, string assemblyName, IReadOnlyList<string> expectedFrameworks)
    {
        await using var stream = context.FileSystem.GetFile(package).OpenRead();
        await using var archive = new ZipArchive(stream, ZipArchiveMode.Read, leaveOpen: false);
        var libraryAssemblies = archive.Entries
            .Where(entry => entry.Name.EndsWith(".dll", StringComparison.OrdinalIgnoreCase))
            .Select(entry => (Entry: entry, Segments: entry.FullName.Split('/')))
            .Where(asset => asset.Segments is ["lib", _, _])
            .ToLookup(asset => asset.Segments[1], asset => asset.Entry, StringComparer.Ordinal);
        string[] frameworks = [.. libraryAssemblies.Select(group => group.Key).Order(StringComparer.Ordinal)];
        ValidateFrameworks(family, expectedFrameworks, libraryAssemblies, frameworks, assemblyName);
        var leftFramework = PackageValidationGate.FrameworkInheritedEnumInterface.Left;
        var assets = libraryAssemblies[leftFramework].ToArray();

        if (assets.Length != 1)
        {
            throw new CakeException($"{context.Paths.GetRepoRelativePath(new FilePath(package))}: expected one assembly in lib/{leftFramework}/.");
        }

        await using var asset = await assets[0].OpenAsync(context.CancellationToken);
        using var assembly = new MemoryStream();
        await asset.CopyToAsync(assembly, context.CancellationToken);
        assembly.Position = 0;
        return (frameworks, assets[0].FullName, PackageValidationGate.ReadPublicEnums(assembly));
    }

    private static void ValidateFrameworks(string family, IReadOnlyList<string> expected, ILookup<string, ZipArchiveEntry> assemblies, string[] actual, string assemblyName)
    {
        var missing = expected
            .Except(actual, StringComparer.Ordinal)
            .Order(StringComparer.Ordinal)
            .Select(framework => $"{family}: missing library asset for framework '{framework}'.");
        var extra = actual
            .Except(expected, StringComparer.Ordinal)
            .Select(framework => $"{family}: unexpected library asset for framework '{framework}'.");
        var wrongAssemblies = expected
            .Intersect(actual, StringComparer.Ordinal)
            .Where(framework => assemblies[framework].Count(entry => entry.Name == assemblyName) != 1)
            .Order(StringComparer.Ordinal)
            .Select(framework => $"{family}: expected one library assembly '{assemblyName}' for framework '{framework}'.");
        var errors = missing.Concat(extra).Concat(wrongAssemblies).ToArray();

        if (errors.Length > 0)
        {
            throw new CakeException(string.Join('\n', errors));
        }
    }
}
