using Build.Host.Runtime;
using Build.Results;
using Build.Targets.Harvest.Models;
using Build.Targets.Harvest.Services;
using Build.Tests.Fixtures;
using Build.Tests.Fixtures.Seeders;
using Cake.Core.IO;
using TUnit.Assertions.Enums;

namespace Build.Tests.Unit.Targets.Harvest.Services;

public sealed class ArtifactPlannerTests
{
    private const string CorePackageName = "sdl2";

    private readonly RuntimeProfile _windowsProfile;
    private readonly RuntimeProfile _linuxProfile;

    public ArtifactPlannerTests()
    {
        _windowsProfile = RuntimeProfileFixture.CreateWindows();
        _linuxProfile = RuntimeProfileFixture.CreateLinux();
    }

    [Test]
    public async Task CreatePlanAsync_Should_Create_FileCopyActions_On_Windows()
    {
        var world = CreateWindowsWorld();
        SeedPackageInfo(world, "sdl2-image", "x64-windows-hybrid", [], []);

        var plan = (await PlanImageAsync(world)).Value;

        var copied = plan.Actions.OfType<FileCopyAction>().Single(action => action.Origin == ArtifactOrigin.Primary);
        await Assert.That(copied.TargetPath.FullPath).IsEqualTo("/output/SDL2_image/runtimes/win-x64/native/SDL2_image.dll");
        await Assert.That(plan.Statistics.DeploymentStrategy).IsEqualTo(DeploymentStrategy.DirectCopy);
    }

    [Test]
    public async Task CreatePlanAsync_Should_Create_ArchiveAction_On_Linux()
    {
        var manifest = ManifestFixture.CreateTestSatelliteLibrary();
        var closure = new BinaryClosureBuilder()
            .AddPrimaryFile("/vcpkg/lib/libSDL2_image.so", "sdl2-image")
            .Build();

        var world = CreateLinuxWorld();
        var planner = CreatePlanner(world, _linuxProfile);

        SeedPackageInfo(world, "sdl2-image", "x64-linux-hybrid", [], []);

        var result = await planner.CreatePlanAsync(manifest, closure, new DirectoryPath("/output"), CorePackageName);

        await Assert.That(result.IsSuccess).IsTrue();

        var plan = result.Value;
        var archiveActions = plan.Actions.OfType<ArchiveCreationAction>().ToList();
        await Assert.That(archiveActions.Count).IsGreaterThan(0);
        await Assert.That(plan.Statistics.DeploymentStrategy).IsEqualTo(DeploymentStrategy.Archive);
    }

    [Test]
    public async Task CreatePlanAsync_Should_Exclude_Core_Deps_From_Satellite_Plans()
    {
        var manifest = ManifestFixture.CreateTestSatelliteLibrary();

        var closure = new BinaryClosureBuilder()
            .AddPrimaryFile("C:/vcpkg/bin/SDL2_image.dll", "sdl2-image")
            .AddRuntimeDependency("C:/vcpkg/bin/SDL2.dll", "sdl2", "sdl2-image")
            .AddRuntimeDependency("C:/vcpkg/bin/zlib1.dll", "zlib", "sdl2-image")
            .Build();

        var world = CreateWindowsWorld();
        var planner = CreatePlanner(world, _windowsProfile);

        SeedPackageInfo(world, "sdl2-image", "x64-windows-hybrid", [], []);
        SeedPackageInfo(world, "zlib", "x64-windows-hybrid", [], []);

        var result = await planner.CreatePlanAsync(manifest, closure, new DirectoryPath("/output"), CorePackageName);

        await Assert.That(result.IsSuccess).IsTrue();

        var plan = result.Value;
        var deployedFiles = plan.Actions
            .OfType<FileCopyAction>()
            .Where(a => a.Origin != ArtifactOrigin.License)
            .Select(a => a.SourcePath.GetFilename().FullPath)
            .ToList();

        await Assert.That(deployedFiles).DoesNotContain("SDL2.dll");
        await Assert.That(deployedFiles).Contains("SDL2_image.dll");
    }

    [Test]
    public async Task CreatePlanAsync_Should_Include_All_Deps_For_Core_Library()
    {
        var manifest = ManifestFixture.CreateTestCoreLibrary();

        var closure = new BinaryClosureBuilder()
            .AddPrimaryFile("C:/vcpkg/bin/SDL2.dll", "sdl2")
            .Build();

        var world = CreateWindowsWorld();
        var planner = CreatePlanner(world, _windowsProfile);

        SeedPackageInfo(world, "sdl2", "x64-windows-hybrid", [], []);

        var result = await planner.CreatePlanAsync(manifest, closure, new DirectoryPath("/output"), CorePackageName);

        await Assert.That(result.IsSuccess).IsTrue();

        var plan = result.Value;
        var deployedFiles = plan.Actions
            .OfType<FileCopyAction>()
            .Where(a => a.Origin != ArtifactOrigin.License)
            .Select(a => a.SourcePath.GetFilename().FullPath)
            .ToList();

        await Assert.That(deployedFiles).Contains("SDL2.dll");
    }

    [Test]
    public async Task CreatePlanAsync_Should_Calculate_Correct_Statistics()
    {
        var manifest = ManifestFixture.CreateTestSatelliteLibrary();

        var closure = new BinaryClosureBuilder()
            .AddPrimaryFile("C:/vcpkg/bin/SDL2_image.dll", "sdl2-image")
            .AddRuntimeDependency("C:/vcpkg/bin/zlib1.dll", "zlib", "sdl2-image")
            .Build();

        var world = CreateWindowsWorld();
        var planner = CreatePlanner(world, _windowsProfile);

        SeedPackageInfo(world, "sdl2-image", "x64-windows-hybrid", [], []);
        SeedPackageInfo(world, "zlib", "x64-windows-hybrid", [], []);

        var result = await planner.CreatePlanAsync(manifest, closure, new DirectoryPath("/output"), CorePackageName);

        await Assert.That(result.IsSuccess).IsTrue();

        var stats = result.Value.Statistics;
        await Assert.That(stats.LibraryName).IsEqualTo("SDL2_image");
        await Assert.That(stats.PrimaryFiles.Count).IsEqualTo(1);
        await Assert.That(stats.RuntimeFiles.Count).IsEqualTo(1);
        await Assert.That(stats.DeployedPackages).Contains("sdl2-image");
        await Assert.That(stats.DeployedPackages).Contains("zlib");
    }

    [Test]
    public async Task CreatePlanAsync_Should_Take_The_License_Of_Every_Linked_Library()
    {
        var world = CreateWindowsWorld();
        SeedPackageInfo(world, "sdl2-image", "x64-windows-hybrid", [],
            ["libpng:x64-windows-hybrid", "sdl2:x64-windows-hybrid", "vcpkg-cmake:x64-windows"]);
        SeedPackageInfo(world, "libpng", "x64-windows-hybrid", [], ["zlib:x64-windows-hybrid"]);
        SeedPackageInfo(world, "zlib", "x64-windows-hybrid", [], []);

        var result = await PlanImageAsync(world);

        var statistics = result.Value.Statistics;
        await Assert.That(statistics.LicenseFiles.Select(file => file.PackageName)).IsEquivalentTo(["sdl2-image", "libpng", "zlib"], CollectionOrdering.Matching);
        await Assert.That(statistics.DeployedPackages).IsEquivalentTo(["sdl2-image"], CollectionOrdering.Matching);
    }

    [Test]
    public async Task CreatePlanAsync_Should_Fail_When_A_Linked_Library_Has_No_License()
    {
        var world = CreateWindowsWorld();
        SeedPackageInfo(world, "sdl2-image", "x64-windows-hybrid", [], ["libpng:x64-windows-hybrid"]);
        world.WithVcpkgPackageInfo("libpng", "x64-windows-hybrid", ["lib/libpng.lib"], []);

        var result = await PlanImageAsync(world);

        await Assert.That(result.Error.Message).Contains("no copyright file for 'libpng'");
    }

    private Task<Result<DeploymentPlan, ArtifactPlannerError>> PlanImageAsync(FakeCakeWorld world)
    {
        var closure = new BinaryClosureBuilder()
            .AddPrimaryFile("C:/vcpkg/bin/SDL2_image.dll", "sdl2-image")
            .Build();
        return CreatePlanner(world, _windowsProfile).CreatePlanAsync(ManifestFixture.CreateTestSatelliteLibrary(), closure, new DirectoryPath("/output"), CorePackageName);
    }

    private static FakeCakeWorld CreateWindowsWorld()
    {
        var world = FakeCakeWorld.CreateWindows();
        world.WithToolPath("vcpkg.exe", world.RepoRoot.CombineWithFilePath("external/vcpkg/vcpkg.exe"));
        return world;
    }

    private static FakeCakeWorld CreateLinuxWorld()
    {
        var world = FakeCakeWorld.CreateLinux();
        world.WithToolPath("vcpkg", world.RepoRoot.CombineWithFilePath("external/vcpkg/vcpkg"));
        return world;
    }

    private static ArtifactPlanner CreatePlanner(
        FakeCakeWorld world,
        RuntimeProfile profile)
    {
        return new ArtifactPlanner(profile, world.CreateBuildContext().Paths, world.CakeContext);
    }

    private static void SeedPackageInfo(
        FakeCakeWorld world,
        string name,
        string triplet,
        string[] ownedFiles,
        string[] dependencies)
    {
        world.WithVcpkgPackageInfo(name, triplet, [.. ownedFiles, $"share/{name}/copyright"], dependencies);
    }
}
