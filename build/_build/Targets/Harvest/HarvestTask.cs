using System.Text.Json;
using Build.Data.Harvest;
using Build.Data.Manifest;
using Build.Data.Manifest.Models;
using Build.Host;
using Build.Targets.GenerateBindings.Oracle;
using Build.Targets.Harvest.Models;
using Build.Targets.Harvest.Reporting;
using Build.Targets.Harvest.Services;
using Build.Validation.Harvesting;
using Build.Validation.Manifest;
using Cake.Common.IO;
using Cake.Core;
using Cake.Core.Diagnostics;
using Cake.Core.IO;
using Cake.Frosting;

namespace Build.Targets.Harvest;

/// <summary>
/// Cake target that produces the per-RID native payload + license attribution from the
/// vcpkg-installed binary closure. Owns top-level orchestration directly: validates target
/// inputs, runs cohort preconditions, resolves the library set, and threads each library
/// through walker → leak validator → export check → planner → deployer → status repo with reporter-mediated
/// console + log surface. Direct successor to the retired pre-migration HarvestPipeline.
/// </summary>
[TaskName("Harvest")]
[TaskDescription("Harvests vcpkg-installed binaries + transitive deps into per-RID native payload and license attribution")]
public sealed class HarvestTask(
    IHarvestPreconditionsValidator preconditions,
    IBinaryClosureWalker walker,
    IHybridStaticLeakValidator leakValidator,
    IArtifactPlanner planner,
    IArtifactDeployer deployer,
    IHarvestStatusRepository statusRepo,
    HarvestReporter reporter,
    NativeFingerprintBuilder fingerprints,
    IRuntimeScanner scanner,
    IManifestRepository manifestRepository) : AsyncFrostingTask<BuildContext>
{
    private readonly IHarvestPreconditionsValidator _preconditions = preconditions ?? throw new ArgumentNullException(nameof(preconditions));
    private readonly IBinaryClosureWalker _walker = walker ?? throw new ArgumentNullException(nameof(walker));
    private readonly IHybridStaticLeakValidator _leakValidator = leakValidator ?? throw new ArgumentNullException(nameof(leakValidator));
    private readonly IArtifactPlanner _planner = planner ?? throw new ArgumentNullException(nameof(planner));
    private readonly IArtifactDeployer _deployer = deployer ?? throw new ArgumentNullException(nameof(deployer));
    private readonly IHarvestStatusRepository _statusRepo = statusRepo ?? throw new ArgumentNullException(nameof(statusRepo));
    private readonly HarvestReporter _reporter = reporter ?? throw new ArgumentNullException(nameof(reporter));
    private readonly IManifestRepository _manifestRepository = manifestRepository ?? throw new ArgumentNullException(nameof(manifestRepository));

    public override async Task RunAsync(BuildContext context)
    {
        ArgumentNullException.ThrowIfNull(context);

        if (string.IsNullOrWhiteSpace(context.Runtime.Rid))
        {
            throw new CakeException(
                "Harvest requires --rid <rid>. Example: --target Harvest --rid win-x64");
        }

        var preReport = _preconditions.Validate();

        if (!preReport.IsValid)
        {
            foreach (var error in preReport.Errors)
            {
                context.Log.Error(error.Message);
            }

            throw new CakeException(preReport.Errors[0].Message);
        }

        var outputBase = context.Paths.HarvestOutput;
        context.EnsureDirectoryExists(outputBase);

        var manifest = _manifestRepository.Load();
        var libraries = LibrarySelection.Resolve(manifest, context.Libraries);

        if (libraries.Count == 0)
        {
            context.Log.Warning("No libraries found to harvest (either specified or in manifest).");
            return;
        }

        _reporter.LogStarting([.. libraries.Select(l => l.Name)]);

        foreach (var library in libraries)
        {
            await ProcessLibraryAsync(context, library, manifest);
        }

        _reporter.LogCompleted();
    }

    private async Task ProcessLibraryAsync(BuildContext context, LibraryManifest library, ManifestConfig manifest)
    {
        _reporter.StartLibrary(library.Name);

        try
        {
            _statusRepo.Invalidate(library.Name, context.CancellationToken);

            var closure = await BuildClosureOrFailHarvestAsync(library, context.CancellationToken);

            var leakReport = _leakValidator.Validate(closure, library, manifest.CoreLibrary.VcpkgName, manifest.PackagingConfig.ValidationMode);

            if (!leakReport.IsValid)
            {
                _reporter.ReportLeakReport(library.Name, leakReport);
                throw await CreateLibraryFailureAsync(
                    library.Name,
                    "Hybrid-static leak validation",
                    $"{leakReport.Errors.Count} violation(s) detected.",
                    exception: null);
            }

            if (leakReport.HasWarnings)
            {
                _reporter.ReportLeakReport(library.Name, leakReport);
            }

            await CheckExportsAsync(context, library, closure);
            await DeployLibraryAsync(context, library, closure, manifest);
        }
        catch (OperationCanceledException)
        {
            _reporter.CancelLibrary(library.Name);
            throw;
        }
        catch (CakeException)
        {
            // CreateLibraryFailureAsync already reported + persisted error rid-status; re-throw to surface to the Cake host.
            throw;
        }
        catch (Exception ex) when (IsOperationalHarvestException(ex))
        {
            throw await CreateLibraryFailureAsync(
                library.Name,
                "Harvest",
                $"Unexpected operational error during harvest of {library.Name}: {ex.Message}",
                ex);
        }
    }

    private async Task CheckExportsAsync(BuildContext context, LibraryManifest library, BinaryClosure closure)
    {
        var file = new FilePath(closure.PrimaryFiles.First());
        var generated = context.Paths.RepoRoot.Combine(library.BindingGeneration.GeneratedRoot);
        var bindings = await CSharpEvidenceLoader.LoadPathAsync(context, generated, [["NET5_0_OR_GREATER"], []]);
        var functions = bindings.Evidence.Functions.Select(f => f with { SourcePath = context.Paths.RepoRoot.GetRelativePath(new FilePath(f.SourcePath)).FullPath });
        IReadOnlyList<string> exports;

        try
        {
            exports = scanner.ReadExports(file);
        }
        catch (CakeException error)
        {
            throw await CreateLibraryFailureAsync(library.Name, "Export check", error.Message, error);
        }

        var report = LibraryExportPolicy.Check(
            library, context.Runtime.Family, $"{file.GetFilename()} on {context.Runtime.Rid}", exports, [.. functions]);

        foreach (var error in report.Errors)
        {
            context.Log.Error("{0}", error.Message);
        }

        if (!report.IsValid)
        {
            throw await CreateLibraryFailureAsync(library.Name, "Export check", $"{report.Errors.Count} violation(s), the first: {report.Errors[0].Message}", exception: null);
        }
    }

    private async Task DeployLibraryAsync(BuildContext context, LibraryManifest library, BinaryClosure closure, ManifestConfig manifest)
    {
        var plannerResult = await _planner.CreatePlanAsync(library, closure, manifest, context.CancellationToken);

        if (plannerResult.IsFailure)
        {
            throw await CreateLibraryFailureAsync(library.Name, "Artifact planning", plannerResult.Error.Message, plannerResult.Error.Exception);
        }

        var deploymentPlan = plannerResult.Value;
        var deployerResult = await _deployer.DeployArtifactsAsync(deploymentPlan, context.CancellationToken);

        if (deployerResult.IsFailure)
        {
            throw await CreateLibraryFailureAsync(library.Name, "Artifact copying", deployerResult.Error.Message, deployerResult.Error.Exception);
        }

        var statistics = deployerResult.Value;

        // A success receipt must never describe an empty primary payload.
        if (statistics.PrimaryFiles.Count == 0)
        {
            throw await CreateLibraryFailureAsync(
                library.Name,
                "Harvest",
                $"Harvest produced zero primary binaries for '{library.Name}'. Closure walker and planner returned success but no primary files were deployed. " +
                "Inspect vcpkg install output and manifest primary_binaries patterns.",
                exception: null);
        }

        statistics = statistics with { Fingerprint = await fingerprints.CaptureAsync(closure, statistics, context.CancellationToken) };
        await _statusRepo.WriteSuccessAsync(library.Name, statistics, context.CancellationToken);
        _reporter.FinishLibrary(library.Name, statistics);
    }

    private async Task<BinaryClosure> BuildClosureOrFailHarvestAsync(LibraryManifest library, CancellationToken ct)
    {
        var result = await _walker.BuildClosureAsync(library, ct);

        if (result.IsFailure)
        {
            throw await CreateLibraryFailureAsync(library.Name, "Binary closure", result.Error.Message, result.Error.Exception);
        }

        return result.Value;
    }

    private async Task<CakeException> CreateLibraryFailureAsync(string libraryName, string phase, string message, Exception? exception)
    {
        _reporter.ReportPhaseFailure(libraryName, phase, message, exception);
        await _statusRepo.WriteErrorAsync(libraryName, message);
        return new CakeException($"{phase} failed for '{libraryName}'.");
    }

    private static bool IsOperationalHarvestException(Exception ex) =>
        ex is IOException or InvalidDataException or UnauthorizedAccessException or InvalidOperationException or NotSupportedException or JsonException;
}
