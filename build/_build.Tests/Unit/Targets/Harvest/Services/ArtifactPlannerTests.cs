using Build.Data.Manifest.Models;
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
    private readonly ManifestConfig _manifest = ManifestFixture.CreateTestManifestConfig();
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
    [Arguments("libSDL2_image.so.1", "libSDL2.so.0", "")]
    [Arguments("libSDL2_image.so.1", "libSDL2.so", "libSDL2.so.0")]
    [Arguments("libSDL2.so.0", "libSDL2.so.0", "SDL2_image")]
    public async Task CreatePlanAsync_Should_Check_The_Whole_Generation_For_A_Core_Only_Harvest(string image, string needed, string error)
    {
        var world = CreateLinuxWorld().WithToolPath("readelf", "/usr/bin/readelf");
        const string root = "/repo/vcpkg_installed/x64-linux-hybrid/lib";
        var elf = FixtureLoader.Load("NativeTools/readelf.txt");
        const string source = "libSDL2.so.0.123";
        SeedPackageInfo(world, "sdl2", _linuxProfile.Triplet, [$"lib/{source}", "lib/libSDL2.source"], []);
        SeedPackageInfo(world, "sdl2-image", _linuxProfile.Triplet, ["lib/libSDL2_image.so.1.2"], []);
        world
            .WithTextFile($"{root}/{source}", "core")
            .WithTextFile($"{root}/libSDL2.source", "not a library")
            .WithTextFile($"{root}/libSDL2_image.so.1.2", "satellite")
            .WithProcessResult("readelf", $"-d -lW \"{root}/{source}\"", 0, elf.Replace("libforward.so", "libSDL2.so.0", StringComparison.Ordinal))
            .WithProcessResult("readelf", $"-d -lW \"{root}/libSDL2_image.so.1.2\"", 0,
                elf.Replace("libforward.so", image, StringComparison.Ordinal).Replace("libreal.so.1", needed, StringComparison.Ordinal));
        var closure = new BinaryClosureBuilder().AddPrimaryFile($"{root}/{source}", "sdl2").Build();
        var planner = CreatePlanner(world, _linuxProfile);

        var result = await planner.CreatePlanAsync(ManifestFixture.CreateTestCoreLibrary(), closure, new DirectoryPath("/output"), _manifest, DeploymentStrategy.DirectCopy);

        if (!string.IsNullOrEmpty(error))
        {
            await Assert.That(result.Error.Message).Contains(error);
            return;
        }

        var copy = result.Value.Actions.OfType<FileCopyAction>().Single(action => action.Origin == ArtifactOrigin.Primary);
        await Assert.That(result.Value.Actions.OfType<ForwardingLibraryAction>().Single().Output.GetFilename().FullPath).IsEqualTo("libSDL2.so");
        await Assert.That(copy.SourcePath.GetFilename().FullPath).IsEqualTo(source);
        await Assert.That(copy.TargetPath.GetFilename().FullPath).IsEqualTo("libSDL2.so.0");
    }

    [Test]
    [Arguments("@loader_path/libSDL2.1.dylib", "libSDL2_image.dylib", "libSDL2_image.dylib", 0)]
    [Arguments("@rpath/libSDL2.1.dylib", "libSDL2_image.1.dylib", "libSDL2_image.1.dylib", 1)]
    [Arguments("@rpath/libSDL2.1.dylib", "libSDL2_image.1.dylib", "libexternal.dylib", 0)]
    [Arguments("/tmp/libSDL2.1.dylib", "libSDL2_image.dylib", "libexternal.dylib", -1)]
    public async Task CreatePlanAsync_Should_Keep_The_Identity_Only_When_Referenced(string link, string identity, string reference, int forwarders)
    {
        var world = FakeCakeWorld.CreateOsx().WithToolPath("/usr/bin/otool").WithToolPath("vcpkg", "/repo/external/vcpkg/vcpkg");
        var profile = RuntimeProfileFixture.CreateMacOS();
        const string root = "/repo/vcpkg_installed/x64-osx-hybrid/lib";
        const string real = "libSDL2_image.1.2.dylib";
        var input = FixtureLoader.Load("NativeTools/otool.txt");
        SeedPackageInfo(world, "sdl2", profile.Triplet, ["lib/libSDL2.1.dylib"], []);
        SeedPackageInfo(world, "sdl2-image", profile.Triplet, [$"lib/{real}"], []);
        world
            .WithTextFile($"{root}/libSDL2.1.dylib", "core")
            .WithTextFile($"{root}/{real}", "satellite")
            .WithProcessResult("otool", $"-l \"{root}/libSDL2.1.dylib\"", 0,
                input.Replace("libforward.dylib", "libSDL2.1.dylib", StringComparison.Ordinal).Replace("libreal.1.dylib", reference, StringComparison.Ordinal))
            .WithProcessResult("otool", $"-l \"{root}/{real}\"", 0,
                input.Replace("libforward.dylib", identity, StringComparison.Ordinal).Replace("@rpath/libreal.1.dylib", link, StringComparison.Ordinal));
        var closure = new BinaryClosureBuilder().AddPrimaryFile($"{root}/{real}", "sdl2-image").Build();
        var planner = CreatePlanner(world, profile);

        var result = await planner.CreatePlanAsync(ManifestFixture.CreateTestSatelliteLibrary(), closure, new DirectoryPath("/output"), _manifest, DeploymentStrategy.DirectCopy);

        if (forwarders < 0)
        {
            await Assert.That(result.Error.Message).Contains(link);
            return;
        }

        var copy = result.Value.Actions.OfType<FileCopyAction>().Single(action => action.Origin == ArtifactOrigin.Primary);
        await Assert.That(copy.TargetPath.GetFilename().FullPath).IsEqualTo(forwarders == 0 ? "libSDL2_image.dylib" : identity);
        await Assert.That(result.Value.Actions.OfType<ForwardingLibraryAction>().Count()).IsEqualTo(forwarders);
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

        var result = await planner.CreatePlanAsync(manifest, closure, new DirectoryPath("/output"), _manifest, DeploymentStrategy.Archive);

        await Assert.That(result.IsSuccess).IsTrue();

        var plan = result.Value;
        var archiveActions = plan.Actions.OfType<ArchiveCreationAction>().ToList();
        await Assert.That(archiveActions.Count).IsGreaterThan(0);
        await Assert.That(plan.Statistics.DeploymentStrategy).IsEqualTo(DeploymentStrategy.Archive);
    }

    [Test]
    public async Task CreatePlanAsync_Should_Exclude_Core_Deps_From_Satellite_Plans()
    {
        var closure = new BinaryClosureBuilder()
            .AddPrimaryFile("C:/vcpkg/bin/SDL2_image.dll", "sdl2-image")
            .AddRuntimeDependency("C:/vcpkg/bin/SDL2.dll", "sdl2", "sdl2-image")
            .AddRuntimeDependency("C:/vcpkg/bin/zlib1.dll", "zlib", "sdl2-image")
            .Build();

        var plan = await PlanWithZlibAsync(closure);

        var deployedFiles = DeployedFiles(plan);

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

        var result = await planner.CreatePlanAsync(manifest, closure, new DirectoryPath("/output"), _manifest, DeploymentStrategy.DirectCopy);

        await Assert.That(result.IsSuccess).IsTrue();

        var deployedFiles = DeployedFiles(result.Value);

        await Assert.That(deployedFiles).Contains("SDL2.dll");
    }

    [Test]
    public async Task CreatePlanAsync_Should_Calculate_Correct_Statistics()
    {
        var closure = new BinaryClosureBuilder()
            .AddPrimaryFile("C:/vcpkg/bin/SDL2_image.dll", "sdl2-image")
            .AddRuntimeDependency("C:/vcpkg/bin/zlib1.dll", "zlib", "sdl2-image")
            .Build();

        var plan = await PlanWithZlibAsync(closure);

        var stats = plan.Statistics;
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

    private static List<string> DeployedFiles(DeploymentPlan plan) =>
        [.. plan.Actions.OfType<FileCopyAction>().Where(action => action.Origin != ArtifactOrigin.License).Select(action => action.SourcePath.GetFilename().FullPath)];

    private async Task<DeploymentPlan> PlanWithZlibAsync(BinaryClosure closure)
    {
        var manifest = ManifestFixture.CreateTestSatelliteLibrary();
        var world = CreateWindowsWorld();
        var planner = CreatePlanner(world, _windowsProfile);

        SeedPackageInfo(world, "sdl2-image", "x64-windows-hybrid", [], []);
        SeedPackageInfo(world, "zlib", "x64-windows-hybrid", [], []);

        var result = await planner.CreatePlanAsync(manifest, closure, new DirectoryPath("/output"), _manifest, DeploymentStrategy.DirectCopy);

        await Assert.That(result.IsSuccess).IsTrue();
        return result.Value;
    }

    private Task<Result<DeploymentPlan, ArtifactPlannerError>> PlanImageAsync(FakeCakeWorld world)
    {
        var closure = new BinaryClosureBuilder()
            .AddPrimaryFile("C:/vcpkg/bin/SDL2_image.dll", "sdl2-image")
            .Build();
        var planner = CreatePlanner(world, _windowsProfile);
        return planner.CreatePlanAsync(ManifestFixture.CreateTestSatelliteLibrary(), closure, new DirectoryPath("/output"), _manifest, DeploymentStrategy.DirectCopy);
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
