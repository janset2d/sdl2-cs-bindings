using Build.Data.Manifest;
using Build.Data.Manifest.Models;
using Build.Data.ProjectMetadata;
using Build.Data.Versions;
using Build.Host;
using Build.Host.Cake;
using Build.Host.Paths;
using Build.Host.Processes;
using Build.Host.Runtime;
using Build.Targets.PackageConsumerSmoke.Reporting;
using Build.Targets.PackageConsumerSmoke.Services;
using Build.Validation.Conventions;
using Build.Validation.Packaging;
using Cake.Common.IO;
using Cake.Core;
using Cake.Core.IO;
using Cake.Frosting;

namespace Build.Targets.PackageConsumerSmoke;

[TaskName("PackageConsumerSmoke")]
[TaskDescription("Restores and runs the package consumer smoke app against artifacts/packages")]
public sealed class PackageConsumerSmokeTask : AsyncFrostingTask<BuildContext>
{
    private readonly IPackageConsumerSmokePreconditionsValidator _preconditionsValidator;
    private readonly DotNetSmokeRunner _runner;
    private readonly IPublishedConsumer _consumer;
    private readonly MonoAvailabilityProbe _monoProbe;
    private readonly PackageConsumerSmokeReporter _reporter;
    private readonly IProjectMetadataReader _projectMetadataReader;
    private readonly IDotNetRuntimeEnvironment _dotNetRuntimeEnvironment;
    private readonly IVersionFileRepository _versionFileRepository;
    private readonly IManifestRepository _manifestRepository;
    private readonly IRuntimeProfile _runtimeProfile;
    private readonly IPathService _pathService;

    public PackageConsumerSmokeTask(
        IPackageConsumerSmokePreconditionsValidator preconditionsValidator,
        DotNetSmokeRunner runner,
        IPublishedConsumer consumer,
        MonoAvailabilityProbe monoProbe,
        PackageConsumerSmokeReporter reporter,
        IProjectMetadataReader projectMetadataReader,
        IDotNetRuntimeEnvironment dotNetRuntimeEnvironment,
        IVersionFileRepository versionFileRepository,
        IManifestRepository manifestRepository,
        IRuntimeProfile runtimeProfile,
        IPathService pathService)
    {
        _preconditionsValidator = preconditionsValidator ?? throw new ArgumentNullException(nameof(preconditionsValidator));
        _consumer = consumer ?? throw new ArgumentNullException(nameof(consumer));
        _runner = runner ?? throw new ArgumentNullException(nameof(runner));
        _monoProbe = monoProbe ?? throw new ArgumentNullException(nameof(monoProbe));
        _reporter = reporter ?? throw new ArgumentNullException(nameof(reporter));
        _projectMetadataReader = projectMetadataReader ?? throw new ArgumentNullException(nameof(projectMetadataReader));
        _dotNetRuntimeEnvironment = dotNetRuntimeEnvironment ?? throw new ArgumentNullException(nameof(dotNetRuntimeEnvironment));
        _versionFileRepository = versionFileRepository ?? throw new ArgumentNullException(nameof(versionFileRepository));
        _manifestRepository = manifestRepository ?? throw new ArgumentNullException(nameof(manifestRepository));
        _runtimeProfile = runtimeProfile ?? throw new ArgumentNullException(nameof(runtimeProfile));
        _pathService = pathService ?? throw new ArgumentNullException(nameof(pathService));
    }

    private FilePath NativeAotProject =>
        _pathService.SmokeTestsRoot.CombineWithFilePath("package-smoke/Publish.NativeAot/Publish.NativeAot.csproj");

    private FilePath NetFrameworkProject =>
        _pathService.SmokeTestsRoot.CombineWithFilePath("package-smoke/Publish.NetFramework/Publish.NetFramework.csproj");

    private sealed record SmokePackage(string FamilyName, string ManagedPackageId, string NativePackageId, string VersionPropertyName)
    {
        public static SmokePackage FromFamily(PackageFamilyConfig family)
        {
            ArgumentNullException.ThrowIfNull(family);
            return new SmokePackage(
                FamilyName: family.Name,
                ManagedPackageId: FamilyIdentifierConventions.ManagedPackageId(family.Name),
                NativePackageId: FamilyIdentifierConventions.NativePackageId(family.Name),
                VersionPropertyName: FamilyIdentifierConventions.VersionPropertyName(family.Name));
        }
    }

    public override async Task RunAsync(BuildContext context)
    {
        ArgumentNullException.ThrowIfNull(context);

        if (context.VersionsFilePath is null)
        {
            throw new CakeException(
                "PackageConsumerSmoke requires --versions-file <path>. " +
                "Run --target ResolveVersions first to produce a versions.json, " +
                "then re-run with --versions-file artifacts/resolve-versions/versions.json.");
        }

        var familyVersions = _versionFileRepository.Load(context.VersionsFilePath);

        if (familyVersions.Count == 0)
        {
            throw new CakeException(
                "PackageConsumerSmoke requires a non-empty version mapping. " +
                "Re-run --target ResolveVersionsFromManifest or --target ResolveVersionsFromExplicit.");
        }

        var smokeProject = _pathService.PackageConsumerSmokeProject;
        var abiTestsProject = _pathService.AbiTestsProject;
        var compileSanityProject = _pathService.CompileSanityProject;
        var feedPath = _pathService.PackagesOutput;
        var manifest = _manifestRepository.Load();

        var preconditionReport = _preconditionsValidator.Validate(smokeProject, compileSanityProject, feedPath);

        if (!preconditionReport.IsValid)
        {
            throw new CakeException(
                $"PackageConsumerSmoke preconditions failed:{Environment.NewLine}" +
                string.Join(Environment.NewLine, preconditionReport.Errors.Select(e => $"  [{e.Code}] {e.Message}")));
        }

        var ct = context.CancellationToken;

        var smokePackages = ResolveSmokePackages(manifest);
        EnsureSelectionSupportsCurrentSmokeScope(smokePackages, familyVersions);
        await EnsureSmokeCsprojsMatchManifestScopeAsync(context, smokePackages, ct);
        EnsurePackageArtifactsExist(context, smokePackages, familyVersions, feedPath);

        _reporter.LogStarting(_runtimeProfile.Rid, [.. smokePackages.Select(p => p.FamilyName)]);

        // Kill any lingering build-server processes (VBCSCompiler, MSBuild worker nodes,
        // Razor) from prior invocations before we try to delete bin/obj — those servers
        // hold file handles on compiled assemblies and block Directory.Delete with Access
        // Denied on Windows. Linux/macOS show the same lingering /nodemode:1 dotnet
        // processes but usually don't lock filesystem paths; shutdown still keeps memory
        // usage in check.
        _runner.ShutdownBuildServers(_pathService.RepoRoot);

        var workingRoot = _pathService.ArtifactsDir.Combine("package-consumer-smoke");
        var packagesCache = workingRoot.Combine("packages-cache");

        DeleteDirectoryIfExists(context, workingRoot);

        foreach (var project in new[] { smokeProject, abiTestsProject, compileSanityProject, NativeAotProject, NetFrameworkProject })
        {
            DeleteDirectoryIfExists(context, project.GetDirectory().Combine("bin"));
            DeleteDirectoryIfExists(context, project.GetDirectory().Combine("obj"));
        }

        context.EnsureDirectoryExists(workingRoot);
        context.EnsureDirectoryExists(packagesCache);

        var metadataResult = _projectMetadataReader.Read(smokeProject);

        if (metadataResult.IsFailure)
        {
            throw new CakeException(
                $"PackageConsumerSmoke could not resolve TFMs for '{smokeProject.FullPath}'. Error: {metadataResult.Error.Message}");
        }

        var projectMetadata = metadataResult.Value;

        // Compile-only sanity for the netstandard2.0 consumer slice. netstandard2.0 is a
        // contract, not a runtime — if this library compiles against our package, the
        // netstandard2.0 consumer surface is validated.
        RunCompileSanity(compileSanityProject, smokePackages, familyVersions, packagesCache, feedPath, context.BuildConfiguration);

        var runtimeEnvironmentDelta = await _dotNetRuntimeEnvironment.ResolveAsync(
            _runtimeProfile.Rid,
            projectMetadata.TargetFrameworks,
            ct);

        var coreLibrary = manifest.CoreLibrary.Name;
        var core = manifest.PackageFamilies.Single(family => family.LibraryRef == coreLibrary).Name;
        await _consumer.RunAsync(workingRoot, projectMetadata, familyVersions, core, runtimeEnvironmentDelta, context.BuildConfiguration);

        var ranCount = 0;
        var skippedCount = 0;

        foreach (var tfm in projectMetadata.TargetFrameworks)
        {
            if (ShouldSkipTfm(tfm, out var skipReason))
            {
                _reporter.ReportSkippedTfm(tfm, skipReason);
                skippedCount++;
                continue;
            }

            // TUnit + Microsoft Testing Platform on Windows can leave enough CLI-side
            // state behind after one TFM run that the next TFM, especially net4x,
            // intermittently fails despite passing when invoked in isolation. Reset
            // build servers between TFMs to keep the multi-target sequence stable.
            _runner.ShutdownBuildServers(_pathService.RepoRoot);
            _reporter.StartTfm(tfm);

            var testProjects = new List<FilePath> { smokeProject };

            if (WhyAbiTestsStayOut(_runtimeProfile.Rid, tfm) is { } abiSkipReason)
            {
                _reporter.ReportSkippedTfm($"{tfm}, ABI tests", abiSkipReason);
            }
            else
            {
                testProjects.Add(abiTestsProject);
            }

            foreach (var testProject in testProjects)
            {
                RunSmokeForTfm(
                    testProject,
                    smokePackages,
                    familyVersions,
                    packagesCache,
                    feedPath,
                    _runtimeProfile.Rid,
                    tfm,
                    runtimeEnvironmentDelta,
                    context.BuildConfiguration);
            }

            if (WhyNativeAotStaysOut(_runtimeProfile.Rid, tfm) is { } nativeAotSkipReason)
            {
                _reporter.ReportSkippedTfm($"{tfm}, native AOT", nativeAotSkipReason);
            }
            else
            {
                var publishPath = workingRoot.Combine("native-aot").Combine(tfm);
                PublishAndRun(
                    NativeAotProject, $"-r {_runtimeProfile.Rid} -o \"{publishPath}\"", [publishPath], programArgument: string.Empty,
                    smokePackages, familyVersions, packagesCache, feedPath, tfm, context.BuildConfiguration);
            }

            if (_runtimeProfile.Family == RuntimeFamily.Windows && tfm.StartsWith("net4", StringComparison.OrdinalIgnoreCase))
            {
                var holdsX64 = context.GetFiles($"{packagesCache}/*/*/runtimes/win-x64/native/SDL2.dll").Count > 0;

                foreach (var (platformTarget, architecture) in FrameworkPrograms(_runtimeProfile.Rid, holdsX64))
                {
                    // Own folders: the compiler step does not see a changed PlatformTarget and would keep the program of the run before.
                    var artifacts = workingRoot.Combine("net-framework").Combine(platformTarget ?? "none");
                    var platform = platformTarget is null ? "-p:SmokeWithoutPlatformTarget=true" : $"-p:PlatformTarget={platformTarget}";
                    var output = $"{NetFrameworkProject.GetFilenameWithoutExtension()}/{context.BuildConfiguration.ToLowerInvariant()}";
                    PublishAndRun(
                        NetFrameworkProject,
                        $"{platform} --artifacts-path \"{artifacts}\"",
                        [artifacts.Combine($"bin/{output}"), artifacts.Combine($"publish/{output}")],
                        architecture,
                        smokePackages, familyVersions, packagesCache, feedPath, tfm, context.BuildConfiguration);
                }
            }

            _reporter.FinishTfm(tfm);
            ranCount++;
        }

        _reporter.LogCompleted(tfmsRun: ranCount, tfmsSkipped: skippedCount);
    }

    private static List<SmokePackage> ResolveSmokePackages(ManifestConfig manifestConfig)
    {
        var concreteFamilies = manifestConfig.PackageFamilies
            .Where(HasConcreteProjects)
            .OrderBy(family => family.Name, StringComparer.OrdinalIgnoreCase)
            .ToList();

        if (concreteFamilies.Count == 0)
        {
            throw new CakeException(
                "PackageConsumerSmoke cannot run: manifest.json declares no package families with both managed_project and native_project. Smoke " +
                "requires at least one concrete family.");
        }

        return [.. concreteFamilies.Select(SmokePackage.FromFamily)];
    }

    private static bool HasConcreteProjects(PackageFamilyConfig family) =>
        !string.IsNullOrWhiteSpace(family.ManagedProject) && !string.IsNullOrWhiteSpace(family.NativeProject);

    private static void EnsureSelectionSupportsCurrentSmokeScope(IReadOnlyList<SmokePackage> smokePackages, PackageFamilyVersionSet explicitVersions)
    {
        if (explicitVersions.Count == 0)
        {
            return;
        }

        var missingFamilies = smokePackages
            .Where(p => !explicitVersions.Contains(new PackageFamilyId(p.FamilyName)))
            .Select(p => p.FamilyName)
            .ToList();

        if (missingFamilies.Count != 0)
        {
            var scope = string.Join(", ", smokePackages.Select(p => $"'{p.FamilyName}'"));
            throw new CakeException(
                $"PackageConsumerSmoke validates the concrete package set {scope}. Either include the full smoke scope in --explicit-version, or use " +
                $"--versions-file <path>. Missing: {string.Join(", ", missingFamilies)}.");
        }
    }

    private async Task EnsureSmokeCsprojsMatchManifestScopeAsync(BuildContext context, IReadOnlyList<SmokePackage> smokePackages, CancellationToken ct)
    {
        var expectedManagedPackageIds = smokePackages.Select(p => p.ManagedPackageId).ToList();

        var consumerProjects = new (FilePath ProjectPath, string Description)[]
        {
            (_pathService.PackageConsumerSmokeProject, "PackageConsumer.Smoke"),
            (_pathService.CompileSanityProject, "Compile.NetStandard"),
            (NativeAotProject, "Publish.NativeAot"),
            (NetFrameworkProject, "Publish.NetFramework"),
            (_pathService.SmokeTestsRoot.CombineWithFilePath("package-smoke/Consumer.csproj.in"), "Consumer"),
        };

        foreach (var (projectPath, description) in consumerProjects)
        {
            ct.ThrowIfCancellationRequested();

            if (!context.FileExists(projectPath))
            {
                throw new CakeException(
                    $"PackageConsumerSmoke cannot find smoke csproj '{projectPath.FullPath}' ({description}).");
            }

            var csprojXml = await context.ReadAllTextAsync(projectPath);

            var comparison = SmokeScopeComparator.Compare(csprojXml, expectedManagedPackageIds);

            if (comparison.IsMatch)
            {
                continue;
            }

            var details = new List<string>();

            if (comparison.Missing.Count > 0)
            {
                details.Add($"missing PackageReference(s): {string.Join(", ", comparison.Missing)}");
            }

            if (comparison.Unexpected.Count > 0)
            {
                details.Add($"unexpected Janset.SDL.* PackageReference(s): {string.Join(", ", comparison.Unexpected)}");
            }

            throw new CakeException(
                $"PackageConsumerSmoke scope drift in '{description}' ({projectPath.FullPath}): {string.Join("; ", details)}.");
        }
    }

    private static void EnsurePackageArtifactsExist(BuildContext context, IReadOnlyList<SmokePackage> smokePackages, PackageFamilyVersionSet familyVersions, DirectoryPath feedPath)
    {
        foreach (var pkg in smokePackages)
        {
            var version = familyVersions.RequireVersion(new PackageFamilyId(pkg.FamilyName)).ToNormalizedString();
            EnsurePackageExists(context, pkg.ManagedPackageId, version, feedPath);
            EnsurePackageExists(context, pkg.NativePackageId, version, feedPath);
        }
    }

    private static void EnsurePackageExists(BuildContext context, string packageId, string version, DirectoryPath feedPath)
    {
        var packagePath = feedPath.CombineWithFilePath($"{packageId}.{version}.nupkg");

        if (!context.FileExists(packagePath))
        {
            throw new CakeException(
                $"PackageConsumerSmoke expected local feed package '{packagePath.GetFilename().FullPath}' in '{feedPath.FullPath}', but it was not " +
                "found. Run Package first or use a matching --explicit-version entry.");
        }
    }

    private void RunCompileSanity(
        FilePath projectPath,
        IReadOnlyList<SmokePackage> smokePackages,
        PackageFamilyVersionSet familyVersions,
        DirectoryPath packagesCache,
        DirectoryPath feedPath,
        string buildConfiguration)
    {
        var arguments = new ProcessArgumentBuilder()
            .Append("build")
            .AppendQuoted(projectPath.FullPath)
            .Append("-c")
            .Append(buildConfiguration);

        AppendFeedArguments(arguments, packagesCache, feedPath);
        AppendSmokePackageVersionProperties(arguments, smokePackages, familyVersions);

        _runner.RunCompileSanity("compile-sanity netstandard2.0 consumer", arguments, _pathService.RepoRoot);
    }

    private void RunSmokeForTfm(
        FilePath projectPath,
        IReadOnlyList<SmokePackage> smokePackages,
        PackageFamilyVersionSet familyVersions,
        DirectoryPath packagesCache,
        DirectoryPath feedPath,
        string rid,
        string tfm,
        IReadOnlyDictionary<string, string> runtimeEnvironment,
        string buildConfiguration)
    {
        var arguments = new ProcessArgumentBuilder()
            .Append("test")
            .Append("--project")
            .AppendQuoted(projectPath.FullPath)
            .Append("-c")
            .Append(buildConfiguration)
            .Append("-f")
            .Append(tfm)
            .Append("-r")
            .Append(rid)
            .Append("-p:UseSharedCompilation=false");

        // Without it a run in which every test is skipped counts as a success.
        arguments.Append("--zero-tests-policy").Append("strict");

        // .NET Framework + AnyCPU + native package presence triggers SDK's auto-x86
        // RuntimeIdentifierInference. Forwarding -p:Platform=<arch> alongside -r <rid>
        // makes the smoke runner's intent explicit. Only applies on Windows + net4x.
        AppendNet4xPlatformArgument(arguments, rid, tfm);

        AppendFeedArguments(arguments, packagesCache, feedPath);
        AppendSmokePackageVersionProperties(arguments, smokePackages, familyVersions);

        _runner.RunSmokeForTfm($"test {projectPath.GetFilenameWithoutExtension()} ({tfm})", arguments, _pathService.RepoRoot, runtimeEnvironment);
    }

    /// <summary>
    /// What a project names and the architecture that its process must have. A RID or a Platform would hide a wrong choice of the packages.
    /// Without a PlatformTarget it is x64, on Windows ARM64 too, but packages of a local run hold the libraries of one RID only.
    /// </summary>
    private static (string? PlatformTarget, string Architecture)[] FrameworkPrograms(string rid, bool holdsX64) =>
        rid switch
        {
            "win-x86" => [("x86", "X86")],
            "win-arm64" when holdsX64 => [("ARM64", "Arm64"), (null, "X64")],
            "win-arm64" => [("ARM64", "Arm64")],
            _ => [(null, "X64")],
        };

    private void PublishAndRun(
        FilePath project,
        string projectArguments,
        IReadOnlyList<DirectoryPath> startFrom,
        string programArgument,
        IReadOnlyList<SmokePackage> smokePackages,
        PackageFamilyVersionSet familyVersions,
        DirectoryPath packagesCache,
        DirectoryPath feedPath,
        string tfm,
        string buildConfiguration)
    {
        var name = project.GetFilenameWithoutExtension().FullPath;
        var file = _runtimeProfile.Family == RuntimeFamily.Windows ? $"{name}.exe" : name;

        var arguments = new ProcessArgumentBuilder()
            .Append("publish")
            .AppendQuoted(project.FullPath)
            .Append("-c")
            .Append(buildConfiguration)
            .Append("-f")
            .Append(tfm)
            .Append(projectArguments);

        AppendFeedArguments(arguments, packagesCache, feedPath);
        AppendSmokePackageVersionProperties(arguments, smokePackages, familyVersions);

        var programs = startFrom.Select(folder => folder.CombineWithFilePath(file)).ToList();
        _runner.PublishAndRun($"publish {name} ({tfm}) {programArgument}", arguments, programs, programArgument, _pathService.RepoRoot);
    }

    private static void AppendNet4xPlatformArgument(ProcessArgumentBuilder arguments, string rid, string tfm)
    {
        if (!tfm.StartsWith("net4", StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        var platform = rid switch
        {
            "win-x64" => "x64",
            "win-x86" => "x86",
            "win-arm64" => "ARM64",
            _ => null,
        };

        if (platform is null)
        {
            return;
        }

        arguments.Append($"-p:Platform={platform}");
    }

    private static void AppendFeedArguments(ProcessArgumentBuilder arguments, DirectoryPath packagesCache, DirectoryPath feedPath)
    {
        arguments
            .AppendQuoted($"-p:LocalPackageFeed={feedPath.FullPath}")
            .AppendQuoted($"-p:RestorePackagesPath={packagesCache.FullPath}");
    }

    private static void AppendSmokePackageVersionProperties(
        ProcessArgumentBuilder arguments,
        IReadOnlyList<SmokePackage> smokePackages,
        PackageFamilyVersionSet familyVersions)
    {
        foreach (var pkg in smokePackages)
        {
            if (familyVersions.TryGetVersion(new PackageFamilyId(pkg.FamilyName), out var version))
            {
                arguments.Append($"-p:{pkg.VersionPropertyName}={version.ToNormalizedString()}");
            }
        }
    }

    private bool ShouldSkipTfm(string tfm, out string reason)
    {
        reason = string.Empty;

        if (!tfm.StartsWith("net4", StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        if (OperatingSystem.IsWindows())
        {
            return false;
        }

        if (OperatingSystem.IsMacOS())
        {
            if (_monoProbe.IsMonoAvailable())
            {
                return false;
            }

            reason = $"TFM '{tfm}' runtime execution is skipped on macOS: `mono` binary not found in $PATH. " +
                     $"Install classic Mono to enable {tfm} runtime coverage.";
            return true;
        }

        reason = $"TFM '{tfm}' runtime execution is skipped on Linux: Mono 6.12 cannot host TUnit (MissingMethodException in Microsoft Testing Platform discovery).";
        return true;
    }

    private static string? WhyAbiTestsStayOut(string rid, string tfm)
    {
        if (rid == "win-x86" && tfm == "net11.0")
        {
            return ".NET 11.0.0 and 11.0.1 can pass on the argument of a native call in place of its result (dotnet/runtime#137821).";
        }

        return tfm.StartsWith("net4", StringComparison.OrdinalIgnoreCase) && !OperatingSystem.IsWindows()
            ? "Mono runs the consumer project only."
            : null;
    }

    /// <summary>The native AOT compiler generates its code with the JIT compiler of the runtime, so it shares that bug.</summary>
    private static string? WhyNativeAotStaysOut(string rid, string tfm) =>
        tfm.StartsWith("net4", StringComparison.OrdinalIgnoreCase)
            ? ".NET Framework has no native AOT."
            : WhyAbiTestsStayOut(rid, tfm);

    private static void DeleteDirectoryIfExists(BuildContext context, DirectoryPath directoryPath)
    {
        if (context.DirectoryExists(directoryPath))
        {
            context.DeleteDirectory(directoryPath, new DeleteDirectorySettings { Recursive = true, Force = true });
        }
    }
}
