using Build.Data.Manifest;
using Build.Host;
using Build.Targets.OtoolAnalyze.Reporting;
using Build.Targets.OtoolAnalyze.Services;
using Build.Tools.Otool;
using Cake.Common.IO;
using Cake.Core;
using Cake.Core.Diagnostics;
using Cake.Core.IO;
using Cake.Frosting;

namespace Build.Targets.OtoolAnalyze;

[TaskName("Otool-Analyze")]
public sealed class OtoolAnalyzeTask(OtoolReporter reporter, IManifestRepository manifestRepository) : AsyncFrostingTask<BuildContext>
{
    private readonly IManifestRepository _manifestRepository = manifestRepository ?? throw new ArgumentNullException(nameof(manifestRepository));
    private readonly OtoolReporter _reporter = reporter ?? throw new ArgumentNullException(nameof(reporter));

    public override async Task RunAsync(BuildContext context)
    {
        ArgumentNullException.ThrowIfNull(context);

        _reporter.WriteAnalysisHeader();

        if (context.Dlls.Count > 0)
        {
            _reporter.WriteModeHeader("Specific Libraries");
            await AnalyzeSpecificLibrariesAsync(context);
        }
        else
        {
            _reporter.WriteModeHeader("Vcpkg Libraries");
            await AnalyzeVcpkgLibrariesAsync(context);
        }
    }

    private async Task AnalyzeSpecificLibrariesAsync(BuildContext context)
    {
        var found = false;

        foreach (var libraryPath in context.Dlls)
        {
            var file = context.File(libraryPath);

            if (!context.FileExists(file))
            {
                context.Log.Warning("File not found: {0}", file.Path);
                continue;
            }

            found = true;
            await AnalyzeOneAsync(context, file);
        }

        if (!found)
        {
            throw new CakeException($"No library found at the supplied paths: {string.Join(", ", context.Dlls)}");
        }
    }

    private async Task AnalyzeVcpkgLibrariesAsync(BuildContext context)
    {
        var manifest = _manifestRepository.Load();
        var directories = manifest.Runtimes
            .Where(runtime => runtime.Rid.StartsWith("osx-", StringComparison.Ordinal))
            .Select(runtime => new { runtime.Triplet, Path = context.Paths.GetVcpkgInstalledLibDir(runtime.Triplet) })
            .ToArray();
        var installed = directories.FirstOrDefault(directory => context.DirectoryExists(directory.Path));

        if (installed is null)
        {
            var attempted = directories.Length == 0 ? "no macOS runtimes in the manifest" : string.Join(", ", directories.Select(dir => dir.Path.FullPath));
            throw new CakeException($"Vcpkg lib directory not found: {attempted}");
        }

        _reporter.WriteVcpkgFoundForTriplet(installed.Triplet);
        var vcpkgLibDir = installed.Path;
        var dylibFiles = context.GetFiles($"{vcpkgLibDir}/*.dylib").ToList();

        if (dylibFiles.Count == 0)
        {
            _reporter.WriteNoDylibsWarning(vcpkgLibDir);
            return;
        }

        context.Log.Information("Found {0} dylib file(s) to analyze", dylibFiles.Count);

        foreach (var dylib in dylibFiles)
        {
            await AnalyzeOneAsync(context, dylib);
        }
    }

    private async Task AnalyzeOneAsync(BuildContext context, FilePath file)
    {
        try
        {
            var settings = new OtoolSettings(file);
            var rawDeps = await Task.Run(() => context.OtoolDependencies(settings), context.CancellationToken);
            var classified = rawDeps
                .Select(kv => LibraryClassifier.Classify(kv.Key, kv.Value))
                .ToList();

            _reporter.WriteAnalysisSection(file, classified);

            var systemCount = classified.Count(d => d.IsSystem);
            var userCount = classified.Count - systemCount;
            context.Log.Information(
                "Analysis complete for {0}: {1} total dependencies ({2} system, {3} user)",
                file.GetFilename(), classified.Count, systemCount, userCount);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            context.Log.Error("Failed to analyze {0}: {1}", file.GetFilename(), ex.Message);
        }
    }
}
