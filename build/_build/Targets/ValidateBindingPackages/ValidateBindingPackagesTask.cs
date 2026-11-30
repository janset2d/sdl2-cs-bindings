using System.Collections.Immutable;
using System.Globalization;
using System.IO.Compression;
using Build.Data.BindingGeneration;
using Build.Data.BindingGeneration.Models;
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

        foreach (var familyId in configurations.EnumerateEnabledFamilies())
        {
            var loaded = configurations.Load(familyId);

            if (loaded.TryGetError(out var error))
            {
                throw new CakeException(error.Reason);
            }

            var family = loaded.Value;
            var logFile = logs.CombineWithFilePath($"{family.FamilyId}.log");
            var existing = Packages(context, packages);
            var exitCode = Pack(context, family, packages, logFile);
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

            var (frameworks, publicEnums) = await ReadAssetsAsync(context, created[0]);
            var (permitted, unexpected, uncovered) = PackageValidationGate.Classify(log.Diagnostics, publicEnums);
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

    private static int Pack(BuildContext context, BindingGenerationConfig family, DirectoryPath packages, FilePath logFile)
    {
        var exitCode = 0;
        // The diagnostics go to the file log only; on the console they would read as build errors.
        var msbuild = new DotNetMSBuildSettings { DisableConsoleLogger = true };

        foreach (var (name, value) in ValidationProperties)
        {
            msbuild.WithProperty(name, value);
        }

        msbuild.AddFileLogger(new MSBuildFileLoggerSettings { LogFile = logFile.FullPath, SummaryOutputLevel = MSBuildLoggerOutputLevel.ErrorsOnly });
        context.DotNetPack(context.Paths.RepoRoot.CombineWithFilePath(family.GenerationProject).FullPath, new DotNetPackSettings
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

    private static async Task<(string[] Frameworks, IReadOnlySet<string> PublicEnums)> ReadAssetsAsync(BuildContext context, string package)
    {
        await using var stream = context.FileSystem.GetFile(package).OpenRead();
        await using var archive = new ZipArchive(stream, ZipArchiveMode.Read, leaveOpen: false);
        string[] frameworks = [.. archive.Entries
            .Select(entry => entry.FullName.Split('/'))
            .Where(segments => segments.Length > 2 && string.Equals(segments[0], "lib", StringComparison.Ordinal))
            .Select(segments => segments[1])
            .Distinct(StringComparer.Ordinal)
            .Order(StringComparer.Ordinal)];
        var prefix = $"lib/{PackageValidationGate.FrameworkInheritedEnumInterface.Left}/";
        var assets = archive.Entries
            .Where(entry => entry.FullName.StartsWith(prefix, StringComparison.Ordinal)
                && entry.FullName.Length == prefix.Length + entry.Name.Length && entry.Name.EndsWith(".dll", StringComparison.Ordinal))
            .ToArray();

        if (assets.Length != 1)
        {
            throw new CakeException($"{context.Paths.GetRepoRelativePath(new FilePath(package))}: expected one assembly in {prefix}.");
        }

        await using var asset = await assets[0].OpenAsync(context.CancellationToken);
        using var assembly = new MemoryStream();
        await asset.CopyToAsync(assembly, context.CancellationToken);
        assembly.Position = 0;
        return (frameworks, PackageValidationGate.ReadPublicEnums(assembly));
    }
}
