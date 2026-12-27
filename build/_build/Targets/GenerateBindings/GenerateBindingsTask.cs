using System.Globalization;
using Build.Data.BindingGeneration;
using Build.Data.BindingGeneration.Models;
using Build.Host;
using Build.Host.Cake;
using Build.Host.Paths;
using Build.Host.Processes;
using Build.Targets.GenerateBindings.HeaderSet;
using Build.Targets.GenerateBindings.Oracle;
using Build.Tools.ClangSharp;
using Build.Validation.BindingGeneration;
using Cake.Common.Diagnostics;
using Cake.Common.IO;
using Cake.Core;
using Cake.Core.IO;
using Cake.Frosting;
using NuGet.Frameworks;

namespace Build.Targets.GenerateBindings;

[TaskName("GenerateBindings")]
[TaskDescription("Plans or generates binding families and optionally writes oracle evidence")]
public sealed class GenerateBindingsTask(
    IBindingGenerationConfigRepository configurations,
    IDynapiManifestRepository dynapiRepository,
    IEnumerable<IBindingFamilyValidator> validators,
    IHostProcessRunner processRunner,
    IClangSharpNativeReader? nativeReader = null) : AsyncFrostingTask<BuildContext>
{
    private static readonly string[] HostIncludeVariables = ["CPATH", "C_INCLUDE_PATH", "CPLUS_INCLUDE_PATH"];

    public override async Task RunAsync(BuildContext context)
    {
        ArgumentNullException.ThrowIfNull(context);

        if (context.GenerateBindingsCheck && (context.GenerateBindingsExecute || context.GenerateBindingsEvidence))
        {
            throw new CakeException("--check cannot be combined with --execute or --evidence.");
        }

        var requested = context.ResolveVersionsScope.ToHashSet(StringComparer.Ordinal);
        var enabled = configurations.EnumerateEnabledFamilies();
        var profiles = new Dictionary<string, BindingGenerationConfig>(StringComparer.Ordinal);

        IEnumerable<string> selection = requested.Count == 0 ? enabled : requested;

        foreach (var family in selection)
        {
            var result = configurations.Load(family);

            if (result.TryGetError(out var error))
            {
                throw new CakeException(error.Reason);
            }

            profiles.Add(family, result.Value);
        }

        var selected = enabled.Where(profiles.ContainsKey).Select(family => profiles[family]).ToArray();
        ValidateRequiredFunctionExclusions(selected);

        foreach (var family in selected)
        {
            ValidatorIdIntegrityCheck.AssertKnown(family, validators.Select(validator => validator.ValidatorId));
        }

        if (context.GenerateBindingsCheck)
        {
            await CheckStampsAsync(context, selected);
            return;
        }

        if (context.GenerateBindingsExecute || !context.GenerateBindingsEvidence)
        {
            var plan = new GenerationPlan(context, configurations.LoadGlobalSettings(), selected);
            var description = plan.Describe().ToList();

            foreach (var line in description)
            {
                context.Information("{0}", line);
            }

            if (context.GenerateBindingsExecute)
            {
                await GenerateAsync(context, plan, description);
            }

            if (!context.GenerateBindingsEvidence)
            {
                return;
            }
        }

        var collector = new OracleEvidenceCollector(context, context.Paths, dynapiRepository);
        var reportResult = await collector.BuildReportAsync(selected, context.CancellationToken);

        if (reportResult.TryGetError(out var resolutionError))
        {
            throw new CakeException(resolutionError.Reason);
        }

        var report = reportResult.Value;
        await collector.WriteReportAsync(report);

        foreach (var family in report.Families)
        {
            context.Information("Evidence family: {0}", family.Config.FamilyId);
            context.Information("Raw ABI findings: {0}; ownership warnings: {1}; required-surface findings: {2}",
                family.RawAbiChecks.Count, family.Ownership?.Count ?? 0, family.RequiredAudit?.Findings.Count ?? 0);
        }

        context.Information("Report: {0}", context.Paths.GetRepoRelativePath(context.Paths.GetOracleEvidenceFile()));
    }

    private static void ValidateRequiredFunctionExclusions(IEnumerable<BindingGenerationConfig> families)
    {
        var conflicts = families
            .SelectMany(family => family.RequiredFunctions
                .Select(function => function.Name)
                .Intersect(family.ExcludedFunctions, StringComparer.Ordinal)
                .Order(StringComparer.Ordinal)
                .Select(name => $"library_manifests[{family.LibraryName}].binding_generation lists '{name}' as both required and excluded."))
            .ToArray();

        if (conflicts.Length > 0)
        {
            throw new CakeException(string.Join('\n', conflicts));
        }
    }

    private async Task GenerateAsync(BuildContext context, GenerationPlan plan, List<string> diagnostics)
    {
        RefuseHostIncludePaths(context);
        var resolver = new HeaderSetResolver(context);

        foreach (var family in plan.Families)
        {
            resolver.Resolve(family, context.Paths.GetVcpkgInstalledDir, plan.ShimRoot, context.Runtime.Triplet);

            if (family.RequiredSurfaceHeader is { } surfaceHeader && !context.FileExists(plan.IncludeDirectory(family).CombineWithFilePath(surfaceHeader)))
            {
                throw new CakeException($"Family '{family.FamilyId}' required header was not found at '{plan.IncludeDirectory(family).FullPath}/{surfaceHeader}'.");
            }
        }

        RefuseUndecidedHeaders(context, plan);

        var staging = new DirectoryPath(System.IO.Path.Combine(System.IO.Path.GetTempPath(), "janset-binding-generation", Guid.NewGuid().ToString("N")));
        var clangSharp = new ClangSharpHeaderGeneration(context, diagnostics, nativeReader ?? new ClangSharpNativeReader(context, processRunner));

        try
        {
            plan.StageHeaders(staging.Combine("headers"));
            await clangSharp.CheckSignaturesAsync(plan, staging);

            if (clangSharp.HasNativeFailure)
            {
                diagnostics.Add("Generation exit code: 1");
                throw GenerationFailure(context, 1);
            }

            await clangSharp.GenerateNeutralAsync(plan, staging);
            var requiredFailed = await GenerateRequiredSurfaceAsync(context, plan, staging, diagnostics);
            await clangSharp.GeneratePlatformViewsAsync(plan, staging);
            var postprocessFailed = await ApplyPostProcessAsync(context, plan, staging, diagnostics);
            var validationFailed = await ValidateStagedAsync(context, plan, staging, diagnostics);
            var exitCode = ClangSharpOutputClassifier.ExitCode(clangSharp.HasFailure, requiredFailed || postprocessFailed, clangSharp.HasEmptyOutput);

            if (exitCode == 0 && (validationFailed || clangSharp.HasNativeFailure))
            {
                exitCode = 1;
            }

            diagnostics.Add("Generation exit code: " + exitCode.ToString(CultureInfo.InvariantCulture));

            if (exitCode != 0)
            {
                throw GenerationFailure(context, exitCode);
            }

            var snapshots = new List<GeneratedFamilySnapshot>();

            foreach (var family in plan.Families)
            {
                var root = GenerationPlan.StagedRoot(staging, family);
                var files = new List<GeneratedFile>();

                foreach (var file in context.FileSystem.GetDirectory(root).GetFiles("*", SearchScope.Recursive).Select(file => file.Path))
                {
                    files.Add(new GeneratedFile(root.GetRelativePath(file).FullPath, await context.ReadAllTextAsync(file)));
                }

                var destination = context.Paths.RepoRoot.Combine(family.GeneratedRoot);
                var inputs = new GeneratedStampInputs(context, context.Paths);
                var stamp = await inputs.CaptureAsync(family, files, context.CancellationToken);
                stamp = await inputs.CaptureHeadersAsync(stamp, family, plan.IncludeDirectory(family), context.CancellationToken)
                    ?? throw new CakeException($"{family.FamilyId}: staged headers disappeared before stamping.");
                snapshots.Add(new GeneratedFamilySnapshot(destination.GetParent(), destination, files, stamp));
            }

            var backups = new DirectoryPath(staging.FullPath + "-backups");
            await new GeneratedFamilyPublisher(context).PublishAsync(snapshots, backups, context.CancellationToken);
        }
        finally
        {
            var reportPath = context.Paths.GetGenerationRunReportFile();
            await context.WriteAllTextAsync(reportPath, string.Join('\n', diagnostics) + "\n");

            if (context.DirectoryExists(staging))
            {
                context.DeleteDirectory(staging, new DeleteDirectorySettings { Recursive = true, Force = true });
            }
        }
    }

    /// <summary>A family outside this run still owns its headers, because all of them stand in one folder.</summary>
    private void RefuseUndecidedHeaders(BuildContext context, GenerationPlan plan)
    {
        var families = configurations
            .EnumerateEnabledFamilies()
            .Select(family => configurations.Load(family).Value)
            .ToLookup(family => family.HeaderSet!.IncludeDir, StringComparer.Ordinal);
        var undecided = plan.Families
            .DistinctBy(family => family.HeaderSet!.IncludeDir, StringComparer.Ordinal)
            .SelectMany(family => UpstreamInventory.CheckHeaders(
                [.. context.FileSystem.GetDirectory(plan.IncludeDirectory(family)).GetFiles("*.h", SearchScope.Current).Select(file => file.Path.GetFilename().FullPath)],
                [.. families[family.HeaderSet!.IncludeDir]]))
            .ToArray();

        if (undecided.Length > 0)
        {
            throw new CakeException(string.Join('\n', undecided));
        }
    }

    /// <summary>
    /// Clang adds the folders in these variables even with -nostdinc, so the headers of the host would reach the output.
    /// </summary>
    private static void RefuseHostIncludePaths(BuildContext context)
    {
        var variables = HostIncludeVariables
            .Where(name => !string.IsNullOrEmpty(context.Environment.GetEnvironmentVariable(name)))
            .ToArray();

        if (variables.Length > 0)
        {
            throw new CakeException($"Unset {string.Join(", ", variables)}: Clang would read headers of this machine.");
        }
    }

    private static CakeException GenerationFailure(BuildContext context, int exitCode)
    {
        var report = context.Paths.GetRepoRelativePath(context.Paths.GetGenerationRunReportFile());
        return new CakeException(exitCode, $"Binding generation failed; see {report}.");
    }

    private static async Task CheckStampsAsync(BuildContext context, BindingGenerationConfig[] selected)
    {
        var report = await GeneratedStampValidator.ValidateAsync(context, selected, context.GenerateBindingsRequireHeaders);

        foreach (var check in report)
        {
            context.Information("{0}", check.Message);
        }

        if (!report.IsValid)
        {
            throw new CakeException(string.Join('\n', report.Errors.Select(check => check.Message)));
        }
    }

    private static async Task<bool> GenerateRequiredSurfaceAsync(BuildContext context, GenerationPlan plan, DirectoryPath staging, List<string> diagnostics)
    {
        var failed = false;

        foreach (var family in plan.Families)
        {
            if (family.RequiredSurfaceHeader is not { } headerName)
            {
                continue;
            }

            var header = new FilePath(headerName);
            var source = await context.ReadAllTextAsync(plan.IncludeDirectory(family).CombineWithFilePath(header));
            var rendered = RequiredSdlHeader.Render(source, family);

            if (rendered.TryGetError(out var error))
            {
                diagnostics.Add(error);
                failed = true;
                continue;
            }

            foreach (var codegen in GenerationPlan.Codegens)
            {
                var output = $"{header.GetFilenameWithoutExtension().FullPath}_required.g.cs";
                await context.WriteAllTextAsync(GenerationPlan.StagedRoot(staging, family).Combine(codegen).CombineWithFilePath(output), rendered.Value);
            }
        }

        return failed;
    }

    private async Task<bool> ApplyPostProcessAsync(BuildContext context, GenerationPlan plan, DirectoryPath staging, List<string> diagnostics)
    {
        var config = new PostProcess.Config.FamilyConfig(configurations);
        var failed = false;

        foreach (var (mode, codegen, family) in BindingPostProcess.Invocations(plan.Families))
        {
            context.CancellationToken.ThrowIfCancellationRequested();
            diagnostics.Add($"Postprocess: {mode} {family.FamilyId} {codegen}; owner: {family.OwnerMode}; handles namespace: {family.ManagedNamespace}");

            try
            {
                await BindingPostProcess.ApplyAsync(context, config, family, GenerationPlan.StagedRoot(staging, family).Combine(codegen), mode);
            }
            catch (Exception error) when (error is not OperationCanceledException)
            {
                failed = true;
                diagnostics.Add($"Postprocess failure: {mode}: {error.Message}");
            }
        }

        return failed;
    }

    private async Task<bool> ValidateStagedAsync(BuildContext context, GenerationPlan plan, DirectoryPath staging, List<string> diagnostics)
    {
        var failed = false;

        foreach (var family in plan.Families)
        {
            var root = GenerationPlan.StagedRoot(staging, family);
            var evidence = new CSharpEvidence([], [], []);
            var symbols = await ReadFrameworkSymbolsAsync(context, family);

            foreach (var backend in GenerationPlan.Codegens)
            {
                var backendRoot = root.Combine(backend);
                var invalidImports = new SortedSet<string>(StringComparer.Ordinal);
                var source = await CSharpEvidenceLoader.LoadPathAsync(context, backendRoot, symbols[backend == "Modern"], (path, method, expression) =>
                {
                    var location = $"{family.FamilyId} {backend} {backendRoot.GetRelativePath(new FilePath(path)).FullPath}; managed: {method}";
                    invalidImports.Add(expression is null
                        ? $"Unclassified native declaration: {location}"
                        : $"Unreadable entry point: {location}; expression: {expression}");
                });
                diagnostics.AddRange(invalidImports);
                failed |= invalidImports.Count > 0;
                evidence = CSharpEvidenceLoader.Combine(evidence, source.Evidence);
                var exclusions = family.ExcludedFunctions;
                var offenders = source.Evidence.Functions
                    .Where(function => function.IsNativeImportDeclaration
                        ? exclusions.Contains(function.NativeEntryPoint) || exclusions.Contains(function.ManagedName)
                        : function.Accessibility == "public" && exclusions.Contains(function.ManagedName))
                    .Select(function => (function.SourcePath, function.NativeEntryPoint, function.ManagedName))
                    .Distinct()
                    .OrderBy(function => function.SourcePath, StringComparer.Ordinal)
                    .ThenBy(function => function.NativeEntryPoint, StringComparer.Ordinal)
                    .ThenBy(function => function.ManagedName, StringComparer.Ordinal);

                foreach (var (path, entryPoint, managedName) in offenders)
                {
                    failed = true;
                    var relative = backendRoot.GetRelativePath(new FilePath(path)).FullPath;
                    diagnostics.Add($"Excluded function: {family.FamilyId} {backend} {relative}; native: {entryPoint}; managed: {managedName}");
                }
            }

            foreach (var macro in evidence.Constants.Distinct().Where(constant => constant.NativeTypeName.StartsWith("#define ", StringComparison.Ordinal)))
            {
                diagnostics.Add($"Emitted macro: {family.FamilyId} {macro.Name} = {macro.Initializer}; {macro.SourcePath}");
            }

            var entryPoints = evidence.Functions
                .Where(function => function.IsNativeImportDeclaration && function.NativeEntryPoint.Length > 0)
                .Select(function => function.NativeEntryPoint)
                .ToHashSet(StringComparer.Ordinal);
            var complete = family with { ExcludedFunctions = family.ExcludedFunctions.Union(await ReadResponseFileExclusionsAsync(context, plan, family)) };
            var undecided = await FindUndecidedFunctionsAsync(context, plan, complete, entryPoints);
            diagnostics.AddRange(undecided);
            failed |= undecided.Count > 0;

            foreach (var function in undecided)
            {
                context.Error("{0}: {1}", family.FamilyId, function);
            }

            foreach (var validator in validators.Where(validator => family.Validators.TryGetValue(validator.ValidatorId, out var enabled) && enabled))
            {
                try
                {
                    var report = await validator.ValidateAsync(entryPoints, complete, context.CancellationToken);
                    diagnostics.Add(string.Create(CultureInfo.InvariantCulture,
                        $"Validator {validator.ValidatorId}: {family.FamilyId}; errors: {report.Errors.Count}; warnings: {report.Warnings.Count}"));
                    failed |= !report.IsValid;

                    foreach (var check in report)
                    {
                        diagnostics.Add($"{check.Severity}: {check.Message}");
                        context.Information("{0}: {1}", check.Severity, check.Message);
                    }
                }
                catch (CakeException error)
                {
                    failed = true;
                    diagnostics.Add($"Validator {validator.ValidatorId}: {family.FamilyId}: {error.Message}");
                }
            }
        }

        return failed;
    }

    private static async Task<IEnumerable<string>> ReadResponseFileExclusionsAsync(BuildContext context, GenerationPlan plan, BindingGenerationConfig family)
    {
        var names = new List<string>();

        foreach (var file in GenerationPlan.Headers(family).SelectMany(header => plan.ResponseFiles(family, header)).DistinctBy(file => file.FullPath, StringComparer.Ordinal))
        {
            names.AddRange(UpstreamInventory.ExcludedNames(await context.ReadAllTextAsync(file)));
        }

        return names;
    }

    private async Task<List<string>> FindUndecidedFunctionsAsync(
        BuildContext context, GenerationPlan plan, BindingGenerationConfig family, IReadOnlySet<string> entryPoints)
    {
        var headers = new List<string>();

        foreach (var header in GenerationPlan.Headers(family).Append(family.RequiredSurfaceHeader).OfType<string>())
        {
            headers.Add(await context.ReadAllTextAsync(plan.IncludeDirectory(family).CombineWithFilePath(header)));
        }

        // A list that is missing stops the run in the validator of the exports.
        var exports = family.Dynapi is not null && (await dynapiRepository.LoadAsync(context.CancellationToken)).TryGetValue(out var manifest)
            ? manifest.PublicSymbols
            : [];
        return [.. UpstreamInventory.CheckFunctions(string.Join('\n', headers), exports, entryPoints, family.ExcludedFunctions)];
    }

    private async Task<ILookup<bool, string[]>> ReadFrameworkSymbolsAsync(BuildContext context, BindingGenerationConfig family)
    {
        var project = context.Paths.RepoRoot.CombineWithFilePath(family.GenerationProject);
        var frameworks = await QueryAsync("-getProperty:TargetFrameworks");
        var symbols = new List<(bool Modern, string[] Symbols)>();

        foreach (var framework in frameworks)
        {
            var constants = await QueryAsync("-t:AddImplicitDefineConstants", "-getProperty:DefineConstants", $"-p:TargetFramework={framework}");
            symbols.Add((NuGetFramework.ParseFolder(framework).Framework == FrameworkConstants.FrameworkIdentifiers.NetCoreApp, constants));
        }

        if (symbols.All(item => item.Modern) || symbols.All(item => !item.Modern))
        {
            throw new CakeException($"Both staged backends require target frameworks in {family.GenerationProject}.");
        }

        return symbols.ToLookup(item => item.Modern, item => item.Symbols);

        async Task<string[]> QueryAsync(params string[] arguments)
        {
            var result = await processRunner.RunAsync(new HostProcessRequest("dotnet",
                ["msbuild", project.FullPath, "-nologo", "-p:Configuration=Release", .. arguments], context.Paths.RepoRoot.FullPath), context.CancellationToken);
            return result.ExitCode == 0 && !string.IsNullOrWhiteSpace(result.StandardOutput)
                ? result.StandardOutput.Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                : throw new CakeException($"Could not read framework symbols for {family.GenerationProject}: {result.StandardOutput}{result.StandardError}");
        }
    }
}
