using Build.Data;
using Build.Targets.LinuxDesktopSmoke;
using Build.Targets.Package;
using Build.Targets.PackageConsumerSmoke;
using Build.Tests.Fixtures;
using Cake.Core;
using TUnit.Assertions.Enums;

namespace Build.Tests.Scenarios.LinuxDesktopSmoke;

public sealed class LinuxDesktopSmokeTaskTests
{
    private const string Root = "artifacts/linux-desktop-smoke";
    private const string Program = $"/repo/{Root}/program/Janset.SDL2.AbiTests";
    private static readonly string[] Packages =
        ["Janset.SDL2.Core.2.32.0", "Janset.SDL2.Core.Native.2.32.0", "Janset.SDL2.Image.2.8.0", "Janset.SDL2.Image.Native.2.8.0"];

    private readonly FakeCakeWorld _world = FakeCakeWorld.CreateLinux()
        .WithManifestObject(ManifestFixture.CreateTestManifestConfig())
        .WithVersionsFile("versions.json")
        .WithTextFile("versions.json", FixtureLoader.Load("Versions/versions-valid.json"))
        .WithTextFile($"{Root}/stale", "")
        .WithToolPath("dotnet", "/bin/dotnet")
        .WithProcessResult("dotnet", 0, """{"Properties":{"TargetFrameworks":"net10.0;net11.0","DefaultTargetFramework":"net10.0","LatestTargetFramework":"net11.0"}}""")
        .WithProcessResult("Janset.SDL2.AbiTests", 0, "");

    [Test]
    public async Task Run_Should_Build_With_The_Packages_And_Start_The_Program_Once()
    {
        var result = await RunAsync(Packages);

        await Assert.That(result.Exception).IsNull();
        await Assert.That(_world.FileExists($"{Root}/stale")).IsFalse();
        string[] expected =
        [
            $"/bin/dotnet build \"/repo/tests/abi-tests/AbiTests.csproj\" --output \"/repo/{Root}/program\" --framework net11.0 --configuration Release " +
            $"/property:LocalPackageFeed=/repo/artifacts/packages /property:RestorePackagesPath=/repo/{Root}/packages-cache " +
            "/property:JansetSdl2CorePackageVersion=2.32.0 /property:JansetSdl2ImagePackageVersion=2.8.0",
            $"{Program} --output Detailed --minimum-expected-tests 12 --treenode-filter \"/*/*/DesktopDriverTests/*\" --results-directory \"/repo/{Root}/results\"",
        ];
        await Assert.That(_world.ProcessInvocations.Skip(1).Select(call => $"{call.Command.FullPath} {call.Arguments}")).IsEquivalentTo(expected, CollectionOrdering.Matching);
    }

    [Test]
    public async Task Run_Should_Refuse_A_Missing_Package_Before_It_Builds()
    {
        var result = await RunAsync(Packages[..3]);

        await Assert.That(result.Exception).IsTypeOf<CakeException>();
        await Assert.That(result.Exception?.Message).Contains("LinuxDesktopSmoke expected local feed package 'Janset.SDL2.Image.Native.2.8.0.nupkg'");
        await Assert.That(_world.ProcessInvocations.Where(call => !call.Arguments.StartsWith("msbuild ", StringComparison.Ordinal))).IsEmpty();
        await Assert.That(_world.FileExists($"{Root}/stale")).IsTrue();
    }

    private Task<TargetRunResult> RunAsync(IEnumerable<string> packages)
    {
        foreach (var package in packages)
        {
            _world.WithTextFile($"artifacts/packages/{package}.nupkg", "");
        }

        return new TargetTestHost<LinuxDesktopSmokeTask>(_world)
            .WithServices(services => services.AddData().AddPackage().AddPackageConsumerSmoke())
            .RunAsync();
    }
}
