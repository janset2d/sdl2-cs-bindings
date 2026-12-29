using System.Collections.Immutable;
using Build.Data;
using Build.Data.Harvest;
using Build.Data.Manifest.Models;
using Build.Host.Cake;
using Build.Targets.InspectHarvestedDependencies;
using Build.Tests.Fixtures;

namespace Build.Tests.Scenarios.InspectHarvestedDependencies;

public sealed class InspectHarvestedDependenciesTaskScenarios
{
    [Test]
    public async Task RunAsync_Should_Run_Ldd_Against_The_Real_Library_On_Linux()
    {
        var world = FakeCakeWorld.CreateLinux()
            .WithManifestObject(ManifestFixture.CreateTestManifestConfig())
            .WithLibraries("SDL2")
            .WithProcessResult("ldd", exitCode: 0,
                stdOut: "    libc.so.6 => /lib/x86_64-linux-gnu/libc.so.6 (0x...)\n")
            .WithToolPath("ldd", "/usr/bin/ldd");

        await CheckScanAsync(world, "linux-x64", "ldd", "libSDL2-2.0.so.0", "libSDL2.so");
    }

    [Test]
    [Arguments(true, "SDL2", "win-x64", "dumpbin.exe")]
    [Arguments(false, "SDL2", "win-x64", null)]
    [Arguments(true, "SDL2_image", "win-x64", null)]
    [Arguments(true, "SDL2", "win-x86", null)]
    public async Task RunAsync_Should_Run_Dumpbin_Only_For_A_Matching_Successful_Harvest(bool success, string library, string rid, string? scanner)
    {
        var world = FakeCakeWorld.CreateWindows()
            .WithManifestObject(ManifestFixture.CreateTestManifestConfig())
            .WithLibraries("SDL2")
            .WithProcessResult("dumpbin.exe", exitCode: 0, stdOut: "    KERNEL32.dll\n")
            .WithToolPath("C:/dumpbin/dumpbin.exe")
            .WithTextFile("artifacts/harvest_output/SDL2/runtimes/win-x64/native/SDL2.dll", "fake binary");

        var receipt = WindowsStatus with { LibraryName = library, Rid = rid, Success = success };
        world.WithTextFile("artifacts/harvest_output/SDL2/rid-status/win-x64.json", world.CakeContext.SerializeJson(receipt));
        var host = CreateHost(world);
        var result = await host.RunAsync();

        await Assert.That(world.ProcessInvocations.SingleOrDefault()?.Command.GetFilename().FullPath).IsEqualTo(scanner);
        await Assert.That(result.Exception?.Message).IsEqualTo(scanner is null ? "Invalid harvest receipt for 'SDL2' on 'win-x64'." : null);
    }

    [Test]
    public async Task RunAsync_Should_Run_Otool_Against_The_Real_Library_On_Macos()
    {
        var world = FakeCakeWorld.CreateOsx()
            .WithManifestObject(ManifestFixture.CreateTestManifestConfig())
            .WithLibraries("SDL2")
            .WithProcessResult("otool", exitCode: 0,
                stdOut: "/path/libSDL2.dylib:\n\t/usr/lib/libSystem.B.dylib (compatibility version 1.0.0, current version 1.0.0)\n")
            .WithToolPath("otool", "/usr/bin/otool");

        await CheckScanAsync(world, "osx-x64", "otool", "libSDL2-2.0.0.dylib", "libSDL2.dylib");
    }

    [Test]
    public async Task RunAsync_Should_Throw_When_Harvest_Native_Directory_Missing()
    {
        var world = FakeCakeWorld.CreateLinux()
            .WithManifestObject(ManifestFixture.CreateTestManifestConfig())
            .WithLibraries("SDL2");

        var host = CreateHost(world);
        var result = await host.RunAsync();

        await Assert.That(result.Success).IsFalse();
        await Assert.That(result.Exception!.Message).Contains("missing");
        await Assert.That(result.Exception.Message).Contains("--target Harvest --rid linux-x64");
    }

    [Test]
    [Arguments(false)]
    [Arguments(true)]
    public async Task RunAsync_Should_Refuse_A_Forwarder_Or_Unrecorded_File_In_Place_Of_The_Real_Library(bool stale)
    {
        var world = FakeCakeWorld.CreateLinux()
            .WithManifestObject(ManifestFixture.CreateTestManifestConfig())
            .WithLibraries("SDL2")
            .WithToolPath("ldd", "/usr/bin/ldd")
            .WithProcessResult("ldd", 0, "    libc.so.6 => /lib/libc.so.6 (0x1234)\n")
            .WithTextFile("artifacts/harvest_output/SDL2/runtimes/linux-x64/native/libSDL2.so", "forwarder");

        if (stale)
        {
            world.WithTextFile("artifacts/harvest_output/SDL2/runtimes/linux-x64/native/libSDL2-2.0.so", "stale");
        }

        WriteStatus(world, "linux-x64", "libSDL2-2.0.so.0", "libSDL2.so");

        await CheckMissingPrimaryAsync(world);
    }

    [Test]
    public async Task RunAsync_Should_Throw_When_Requested_Library_Is_Not_In_Manifest()
    {
        var world = FakeCakeWorld.CreateLinux()
            .WithManifestObject(ManifestFixture.CreateTestManifestConfig())
            .WithLibraries("SDL2_not_real");

        var host = CreateHost(world);
        var result = await host.RunAsync();

        await Assert.That(result.Success).IsFalse();
        await Assert.That(result.Exception!.Message).Contains("SDL2_not_real");
    }

    [Test]
    public async Task RunAsync_Should_Throw_When_Primary_Binary_Missing_From_Native_Directory()
    {
        var world = FakeCakeWorld.CreateWindows()
            .WithManifestObject(ManifestFixture.CreateTestManifestConfig())
            .WithLibraries("SDL2")
            .WithTextFile("artifacts/harvest_output/SDL2/runtimes/win-x64/native/README.txt", "no primary here");
        WriteStatus(world, "win-x64", "SDL2.dll", null);

        await CheckMissingPrimaryAsync(world);
    }

    [Test]
    public async Task RunAsync_Should_Reject_Library_With_No_PrimaryBinary_Entry_For_Current_Os()
    {
        var manifest = ManifestFixture.CreateTestManifestConfig() with
        {
            LibraryManifests = ImmutableList.Create(
                ManifestFixture.CreateTestCoreLibrary() with
                {
                    PrimaryBinaries = ImmutableList.Create(
                        new PrimaryBinary { Os = "Linux", Patterns = ImmutableList.Create("libSDL2*") }),
                }),
        };

        var world = FakeCakeWorld.CreateWindows()
            .WithManifestObject(manifest)
            .WithLibraries("SDL2")
            .WithTextFile("artifacts/harvest_output/SDL2/runtimes/win-x64/native/SDL2.dll", "dll");

        var host = CreateHost(world);
        var result = await host.RunAsync();

        await Assert.That(result.Success).IsFalse();
        await Assert.That(result.Exception!.Message).Contains("no primary_binaries entry for OS 'Windows'");
    }

    private static async Task CheckMissingPrimaryAsync(FakeCakeWorld world)
    {
        var host = CreateHost(world);
        var result = await host.RunAsync();

        await Assert.That(result.Success).IsFalse();
        await Assert.That(result.Exception!.Message).Contains("no primary binary matched");
    }

    private static async Task CheckScanAsync(FakeCakeWorld world, string rid, string tool, string real, string alias)
    {
        var directory = $"artifacts/harvest_output/SDL2/runtimes/{rid}/native";
        world.WithTextFile($"{directory}/{real}", "real").WithTextFile($"{directory}/{alias}", "forwarder");
        WriteStatus(world, rid, real, alias);

        var result = await CreateHost(world).RunAsync();

        await Assert.That(result.Success).IsTrue();
        await Assert.That(world.ProcessInvocations.Single(p => p.Command.FullPath.Contains(tool, StringComparison.Ordinal)).Arguments).Contains(real);
    }

    private static RidHarvestStatus WindowsStatus => CakeJsonExtensions.DeserializeJson<RidHarvestStatus>(FixtureLoader.Load("Harvest/rid-status-success-win-x64.json"))
        ?? throw new InvalidDataException("Missing Windows harvest status.");

    private static void WriteStatus(FakeCakeWorld world, string rid, string name, string? alias)
    {
        var status = WindowsStatus;
        var statistics = status.Statistics! with { InstalledFiles = new Dictionary<string, string>(StringComparer.Ordinal) { [name] = name }, Forwarder = alias };
        var receipt = status with { LibraryName = "SDL2", Rid = rid, Triplet = world.CreateBuildContext().Runtime.Triplet, Statistics = statistics };
        world.WithTextFile($"artifacts/harvest_output/SDL2/rid-status/{rid}.json", world.CakeContext.SerializeJson(receipt));
    }

    private static TargetTestHost<InspectHarvestedDependenciesTask> CreateHost(FakeCakeWorld world)
    {
        return new TargetTestHost<InspectHarvestedDependenciesTask>(world)
            .WithServices(services =>
            {
                services.AddData();
                services.AddInspectHarvestedDependenciesTarget();
            });
    }
}
