using System.Text.Json.Nodes;
using Build.Data;
using Build.Data.Harvest;
using Build.Data.Manifest.Models;
using Build.Host.Cake;
using Build.Results;
using Build.Targets.Harvest;
using Build.Targets.Harvest.Models;
using Build.Targets.Harvest.Services;
using Build.Tests.Fixtures;
using Build.Tests.Fixtures.Seeders;
using Build.Validation;
using Build.Validation.Harvesting;
using Cake.Core.Diagnostics;
using Cake.Core.IO;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;

namespace Build.Tests.Scenarios.Harvest;

/// <summary>
/// In-process behavior coverage for <c>HarvestTask</c>: exercises real task orchestration
/// against the fake Cake world. Focuses on the orchestration seams introduced by the
/// migration: task-entry validation, cohort precondition gate, and the failure-path
/// promise that <c>HarvestStatusRepository.WriteErrorAsync</c> persists a rid-status JSON
/// before <c>CakeException</c> propagates. Per-collaborator success/failure paths
/// (walker, planner, deployer) live in <c>Unit/Targets/Harvest/Services/</c>.
/// </summary>
public sealed class HarvestTaskScenarioTests
{
    private const string LibraryName = "sdl2-core";
    private const string Rid = "win-x64";
    private const string ReceiptPath = $"artifacts/harvest_output/{LibraryName}/rid-status/{Rid}.json";

    [Test]
    public async Task RunAsync_Should_Throw_When_Rid_Is_Missing()
    {
        var world = FakeCakeWorld.CreateWindows().WithRid("");
        var manifest = ManifestFixture.CreateTestManifestConfig();

        var result = await CreateHost(world, manifest).RunAsync();

        await Assert.That(result.Success).IsFalse();
        await Assert.That(result.Exception!.Message).Contains("Harvest requires --rid", StringComparison.Ordinal);
    }

    [Test]
    public async Task RunAsync_Should_Throw_When_Vcpkg_Triplet_Dir_Is_Missing()
    {
        // No vcpkg_installed dir seeded -> HarvestPreconditionsValidator fails before any
        // walker/planner/deployer work. Verifies cohort precondition gates the task body.
        var world = FakeCakeWorld.CreateWindows().WithRid(Rid);
        var manifest = ManifestFixture.CreateTestManifestConfig();

        var result = await CreateHost(world, manifest).RunAsync();

        await Assert.That(result.Success).IsFalse();
        await Assert.That(result.Exception!.Message).Contains("vcpkg triplet directory", StringComparison.Ordinal);
        await Assert.That(result.Log.HasMessage(LogLevel.Error, "vcpkg triplet directory")).IsTrue();
    }

    [Test]
    public async Task RunAsync_Should_Persist_Error_Rid_Status_When_Closure_Walker_Fails()
    {
        // Walker returns a ClosureNotFound error -> HarvestTask must:
        //   1. report the failure via the reporter (red rule + error log)
        //   2. write a failure-flagged rid-status JSON via HarvestStatusRepository
        //   3. surface a CakeException to the caller
        // This scenario asserts on (2) end-to-end + (3); (1) is covered in HarvestReporterTests.
        var manifest = CreateSingleLibraryManifest();
        var world = SeedVcpkgInstall();

        var walkerStub = Substitute.For<IBinaryClosureWalker>();
        walkerStub
            .BuildClosureAsync(Arg.Any<LibraryManifest>(), Arg.Any<CancellationToken>())
            .Returns(Result<BinaryClosure, ClosureError>.Failure(new ClosureNotFound("vcpkg cache miss for sdl2")));

        var result = await CreateHost(world, manifest, walkerOverride: walkerStub).RunAsync();

        await Assert.That(result.Success).IsFalse();
        await Assert.That(result.Exception!.Message).Contains("Binary closure failed", StringComparison.Ordinal);
        await AssertFailedReceiptAsync(world, "vcpkg cache miss for sdl2");
    }

    [Test]
    public async Task RunAsync_Should_Name_The_Port_And_Null_Dependencies_In_The_Failed_Receipt()
    {
        const string key = "sdl2:x64-windows-hybrid";
        var port = JsonNode.Parse(VcpkgPackageInfoFixture.OtherPackageWindows)?["results"]?["other-package:x64-windows-hybrid"] ?? throw new InvalidDataException(key);
        port["dependencies"] = null;
        var output = new JsonObject { ["results"] = new JsonObject { [key] = port.DeepClone() } };
        var world = SeedVcpkgInstall();
        world.WithToolPath("vcpkg.exe", world.CreateBuildContext().Paths.VcpkgWindowsExecutableFile).WithProcessResult("vcpkg.exe", 0, output.ToJsonString());

        var result = await CreateHost(world, CreateSingleLibraryManifest()).RunAsync();

        await Assert.That(result.Success).IsFalse();
        await AssertFailedReceiptAsync(world, $"null dependencies for {key}");
    }

    [Test]
    [Arguments("matching", false)]
    [Arguments("missing", false)]
    [Arguments("stale", false)]
    [Arguments("matching", true)]
    public async Task RunAsync_Should_Require_Compiler_Evidence_For_The_Installed_Port(string compiler, bool cancelAfterAbiRead)
    {
        var manifest = CreateSingleLibraryManifest();
        var world = SeedVcpkgInstall();

        const string triplet = "x64-windows-hybrid";
        const string abi = "512f734b6c1bb7b21b4f17fab05e1463f6fec6a2e6d9648be5036fa51ddbca04";
        var dependencyAbi = new string('a', 64);
        var record = $"libsamplerate {dependencyAbi}\nfeatures core;vulkan\ntriplet_abi x-y-" + new string('c', 40);
        world
            .WithToolPath("vcpkg.exe", world.CreateBuildContext().Paths.VcpkgWindowsExecutableFile)
            .WithVcpkgPackageInfo("sdl2", triplet, ["bin/SDL2.dll", "share/sdl2/copyright"], [$"libsamplerate:{triplet}"], abi: abi)
            .WithVcpkgPackageInfo("libsamplerate", triplet, ["share/libsamplerate/copyright"], [])
            .WithTextFile($"vcpkg_installed/{triplet}/share/sdl2/vcpkg_abi_info.txt", record)
            .WithTextFile($"vcpkg_installed/{triplet}/bin/SDL2.dll", "win-x64-dll")
            .WithTextFile($"vcpkg_installed/{triplet}/share/sdl2/copyright", "SDL2")
            .WithTextFile($"vcpkg_installed/{triplet}/share/libsamplerate/copyright", "libsamplerate");

        if (compiler != "missing")
        {
            world.WithTextFile($"external/vcpkg/buildtrees/detect_compiler/stdout-{triplet}.log",
                "#COMPILER_HASH#" + new string(compiler == "matching" ? 'c' : 'd', 40) + "\n#COMPILER_C_ID#MSVC\n#COMPILER_C_VERSION#19.52");
        }

        var host = CreateHost(world, manifest);

        if (cancelAfterAbiRead)
        {
            using var cancellation = new CancellationTokenSource();
            world.WithCancellationToken(cancellation.Token);
            var callbacks = Task.CompletedTask;
            host.WithServices(services => services.AddSingleton(() =>
            {
                callbacks = cancellation.CancelAsync();
                return new string('b', 40);
            }));

            var cancelled = await host.RunAsync();
            await callbacks;

            await Assert.That((cancelled.Exception as OperationCanceledException)?.CancellationToken).IsEqualTo(cancellation.Token);
            await Assert.That(world.FileExists(ReceiptPath)).IsFalse();
            await Assert.That(world.AnsiConsole.Output).Contains("Canceled Harvest");
            return;
        }

        var result = await host.RunAsync();
        var status = await ReadReceiptAsync(world);

        if (compiler != "matching")
        {
            await Assert.That(result.Success).IsFalse();
            await Assert.That(status.Success).IsFalse();
            await Assert.That(status.ErrorMessage).Contains("compiler").And.Contains($"sdl2:{triplet}");
            return;
        }

        await Assert.That(result.Success).IsTrue();
        await Assert.That(result.Exception).IsNull();
        await Assert.That(status.Success).IsTrue();
        await Assert.That(status.Statistics).IsNotNull();
        await Assert.That(status.Fingerprint!.PackageAbi).IsEqualTo(abi);
        await Assert.That(status.Fingerprint.Compiler).IsEqualTo("MSVC");
        await Assert.That(status.Fingerprint.CompilerVersion).IsEqualTo("19.52");
        await Assert.That(status.Fingerprint.Dependencies[$"libsamplerate:{triplet}"]).IsEqualTo(dependencyAbi);
        await Assert.That(status.Fingerprint.Features).Contains("vulkan");
        await Assert.That(status.Fingerprint.Files.Single().Sha512).IsEqualTo(ManifestFixture.CoreHarvest.Rids.Single().Fingerprint!.Files.Single().Sha512);
        await Assert.That(status.Statistics!.PrimaryFilesCount).IsEqualTo(1);
        await Assert.That(world.AnsiConsole.Output).Contains("Harvest completed successfully", StringComparison.Ordinal);
    }

    [Test]
    [Arguments(true)]
    [Arguments(false)]
    public async Task RunAsync_Should_Preserve_Previous_Receipt_Only_When_Canceled_Before_Invalidation(bool cancelBeforeHarvest)
    {
        var manifest = CreateSingleLibraryManifest();
        var world = SeedVcpkgInstall();

        var walkerStub = Substitute.For<IBinaryClosureWalker>();
        walkerStub
            .BuildClosureAsync(Arg.Any<LibraryManifest>(), Arg.Any<CancellationToken>())
            .Returns<Task<Result<BinaryClosure, ClosureError>>>(_ => throw new OperationCanceledException());

        var token = new CancellationToken(cancelBeforeHarvest);
        var previous = FixtureLoader.Load("Harvest/rid-status-success-win-x64.json");
        world.WithTextFile(ReceiptPath, previous).WithCancellationToken(token);

        var result = await CreateHost(world, manifest, walkerOverride: cancelBeforeHarvest ? null : walkerStub).RunAsync();

        await TargetCancellationAssertions.AssertCancelledAsync(result, world, token);
        await Assert.That(world.HostProcessInvocations).IsEmpty();
        await Assert.That(result.Exception).IsTypeOf<OperationCanceledException>();
        var receipt = world.FileExists(ReceiptPath) ? world.ReadAllText(ReceiptPath) : null;
        await Assert.That(receipt).IsEqualTo(cancelBeforeHarvest ? previous : null);
        await Assert.That(world.AnsiConsole.Output).Contains("Canceled Harvest", StringComparison.Ordinal);
    }

    [Test]
    public async Task RunAsync_Should_Persist_Error_Rid_Status_When_Operational_Exception_Wrapped()
    {
        // IOException out of the walker is operational (matches IsOperationalHarvestException).
        // The task wraps it into a CakeException at the boundary and persists an error rid-status
        // before the throw escapes — the catch-block at the bottom of ProcessLibraryAsync.
        var manifest = CreateSingleLibraryManifest();
        var world = SeedVcpkgInstall();

        var walkerStub = Substitute.For<IBinaryClosureWalker>();
        walkerStub
            .BuildClosureAsync(Arg.Any<LibraryManifest>(), Arg.Any<CancellationToken>())
            .Returns<Task<Result<BinaryClosure, ClosureError>>>(_ => throw new IOException("disk full"));

        var result = await CreateHost(world, manifest, walkerOverride: walkerStub).RunAsync();

        await Assert.That(result.Success).IsFalse();
        await Assert.That(result.Exception!.Message).Contains("Harvest failed", StringComparison.Ordinal);
        await AssertFailedReceiptAsync(world, "disk full");
    }

    [Test]
    public async Task RunAsync_Should_Persist_Error_Rid_Status_When_Leak_Validation_Fails()
    {
        // Walker succeeds; leak validator returns an invalid report. HarvestTask invokes
        // ReportLeakReport BEFORE failing so the operator sees the leak details, then persists
        // an error rid-status with the violation count.
        var manifest = CreateSingleLibraryManifest();
        var world = SeedVcpkgInstall();

        var walkerStub = StubWalkerSuccess();
        var leakStub = Substitute.For<IHybridStaticLeakValidator>();
        leakStub
            .Validate(Arg.Any<BinaryClosure>(), Arg.Any<LibraryManifest>(), Arg.Any<string>(), Arg.Any<ValidationMode>())
            .Returns(new ValidationReport([
                new ValidationCheck("LeakCheck", ValidationSeverity.Error, "leak: zlib1.dll leaks transitive dep"),
            ]));

        var result = await CreateHost(world, manifest, walkerStub, leakStub).RunAsync();

        await Assert.That(result.Success).IsFalse();
        await Assert.That(result.Exception!.Message).Contains("Hybrid-static leak validation failed", StringComparison.Ordinal);
        await Assert.That(result.Log.HasMessage(LogLevel.Error, "zlib1.dll leaks")).IsTrue();
        await AssertFailedReceiptAsync(world, "violation(s) detected");
    }

    [Test]
    public async Task RunAsync_Should_Persist_Error_Rid_Status_When_Zero_Primary_Files_Deployed()
    {
        // [G1] post-harvest invariant: deployer reported success but produced zero primary
        // binaries. The task fails the library and persists an error rid-status so downstream
        // consumers don't ingest a success record with an empty payload.
        var manifest = CreateSingleLibraryManifest();
        var world = SeedVcpkgInstall();

        var emptyStats = CreateEmptyStatistics();
        var walkerStub = StubWalkerSuccess();
        var leakStub = StubLeakValidatorClean();
        var plannerStub = StubPlannerSuccess(emptyStats);
        var deployerStub = StubDeployerSuccess(emptyStats);

        var result = await CreateHost(world, manifest, walkerStub, leakStub, plannerStub, deployerStub).RunAsync();

        await Assert.That(result.Success).IsFalse();
        await Assert.That(result.Exception!.Message).Contains("Harvest failed", StringComparison.Ordinal);
        await AssertFailedReceiptAsync(world, "zero primary binaries");
    }

    private static async Task AssertFailedReceiptAsync(FakeCakeWorld world, string expectedMessage)
    {
        var status = await ReadReceiptAsync(world);
        await Assert.That(status.Success).IsFalse();
        await Assert.That(status.ErrorMessage).IsNotNull();
        await Assert.That(status.ErrorMessage!).Contains(expectedMessage, StringComparison.Ordinal);
    }

    private static async Task<RidHarvestStatus> ReadReceiptAsync(FakeCakeWorld world)
    {
        await Assert.That(world.FileExists(ReceiptPath)).IsTrue();
        return await world.CakeContext.ToJsonAsync<RidHarvestStatus>(world.RepoRoot.CombineWithFilePath(ReceiptPath));
    }

    private static FakeCakeWorld SeedVcpkgInstall() =>
        FakeCakeWorld.CreateWindows()
            .WithRid(Rid)
            .WithTextFile("vcpkg_installed/x64-windows-hybrid/.placeholder", string.Empty);

    private static IBinaryClosureWalker StubWalkerSuccess()
    {
        var walker = Substitute.For<IBinaryClosureWalker>();
        var closure = new BinaryClosure(
            new HashSet<string>(StringComparer.Ordinal) { "C:/vcpkg_installed/x64-windows-hybrid/bin/SDL2.dll" },
            [new BinaryNode("C:/vcpkg_installed/x64-windows-hybrid/bin/SDL2.dll", "sdl2", "sdl2")],
            new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "sdl2" });
        walker
            .BuildClosureAsync(Arg.Any<LibraryManifest>(), Arg.Any<CancellationToken>())
            .Returns(Result<BinaryClosure, ClosureError>.Success(closure));
        return walker;
    }

    private static IHybridStaticLeakValidator StubLeakValidatorClean()
    {
        var leak = Substitute.For<IHybridStaticLeakValidator>();
        leak
            .Validate(Arg.Any<BinaryClosure>(), Arg.Any<LibraryManifest>(), Arg.Any<string>(), Arg.Any<ValidationMode>())
            .Returns(ValidationReport.Empty);
        return leak;
    }

    private static IArtifactPlanner StubPlannerSuccess(DeploymentStatistics statistics)
    {
        var planner = Substitute.For<IArtifactPlanner>();
        var plan = new DeploymentPlan([], statistics);
        planner
            .CreatePlanAsync(
                Arg.Any<LibraryManifest>(), Arg.Any<BinaryClosure>(), Arg.Any<DirectoryPath>(), Arg.Any<ManifestConfig>(),
                Arg.Any<DeploymentStrategy>(), Arg.Any<CancellationToken>())
            .Returns(Result<DeploymentPlan, ArtifactPlannerError>.Success(plan));
        return planner;
    }

    private static IArtifactDeployer StubDeployerSuccess(DeploymentStatistics statistics)
    {
        var deployer = Substitute.For<IArtifactDeployer>();
        deployer
            .DeployArtifactsAsync(Arg.Any<DeploymentPlan>(), Arg.Any<CancellationToken>())
            .Returns(Result<DeploymentStatistics, CopierError>.Success(statistics));
        return deployer;
    }

    private static DeploymentStatistics CreateEmptyStatistics() =>
        new(
            LibraryName,
            [],
            [],
            [],
            new HashSet<string>(StringComparer.OrdinalIgnoreCase),
            new HashSet<string>(StringComparer.OrdinalIgnoreCase),
            DeploymentStrategy.DirectCopy);

    private static TargetTestHost<HarvestTask> CreateHost(
        FakeCakeWorld world,
        ManifestConfig? manifest = null,
        IBinaryClosureWalker? walkerOverride = null,
        IHybridStaticLeakValidator? leakValidatorOverride = null,
        IArtifactPlanner? plannerOverride = null,
        IArtifactDeployer? deployerOverride = null)
    {
        var host = new TargetTestHost<HarvestTask>(world);

        if (manifest is not null)
        {
            host.WithManifest(manifest);
        }

        return host.WithServices(services =>
        {
            services.AddData();
            services.AddValidators();
            services.AddHarvest();
            var scanner = Substitute.For<IRuntimeScanner>();
            scanner.ScanAsync(Arg.Any<FilePath>(), Arg.Any<CancellationToken>()).Returns(new HashSet<FilePath>());
            services.AddSingleton(scanner);
            services.AddSingleton(() => new string('b', 40));

            // Last-wins overrides: replace AddHarvest()/AddValidators()-registered collaborators
            // with scenario-specific stubs. Used by failure-path scenarios that mock the
            // collaborator outcome directly (avoids re-deriving full vcpkg-install / scanner
            // fixture surfaces).
            if (walkerOverride is not null)
            {
                services.AddSingleton(walkerOverride);
            }

            if (leakValidatorOverride is not null)
            {
                services.AddSingleton(leakValidatorOverride);
            }

            if (plannerOverride is not null)
            {
                services.AddSingleton(plannerOverride);
            }

            if (deployerOverride is not null)
            {
                services.AddSingleton(deployerOverride);
            }
        });
    }

    private static ManifestConfig CreateSingleLibraryManifest()
    {
        var baseline = ManifestFixture.CreateTestManifestConfig();
        var library = ManifestFixture.CreateTestCoreLibrary() with { Name = LibraryName };
        return baseline with
        {
            LibraryManifests = [library],
        };
    }
}
