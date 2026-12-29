using Build.Host;
using Build.Host.Runtime;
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
public sealed class OtoolAnalyzeTask(OtoolReporter reporter) : AsyncFrostingTask<BuildContext>
{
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
        var missing = context.Dlls.Where(path => !context.FileExists(path)).ToArray();

        if (missing.Length > 0)
        {
            throw new CakeException($"Libraries not found: {string.Join(", ", missing)}");
        }

        foreach (var libraryPath in context.Dlls)
        {
            await AnalyzeOneAsync(context, context.File(libraryPath));
        }
    }

    private async Task AnalyzeVcpkgLibrariesAsync(BuildContext context)
    {
        if (context.Runtime.Family != RuntimeFamily.OSX)
        {
            throw new CakeException($"Otool-Analyze needs a macOS runtime, got '{context.Runtime.Rid}'.");
        }

        var triplet = context.Runtime.Triplet;
        var vcpkgLibDir = context.Paths.GetVcpkgInstalledLibDir(triplet);

        if (!context.DirectoryExists(vcpkgLibDir))
        {
            throw new CakeException($"Vcpkg lib directory not found: {vcpkgLibDir}");
        }

        _reporter.WriteVcpkgFoundForTriplet(triplet);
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
