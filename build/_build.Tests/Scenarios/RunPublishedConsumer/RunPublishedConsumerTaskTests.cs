using Build.Data;
using Build.Targets.PackageConsumerSmoke;
using Build.Targets.RunPublishedConsumer;
using Build.Tests.Fixtures;
using TUnit.Assertions.Enums;

namespace Build.Tests.Scenarios.RunPublishedConsumer;

public sealed class RunPublishedConsumerTaskTests
{
    private const string Programs = "artifacts/cross-publish/publish";
    private const string Packages = "\"/repo dir/artifacts/packages/Janset.SDL2.Core.Native.2.32.0.nupkg\" \"/repo dir/artifacts/packages/Janset.SDL2.Image.Native.2.8.0.nupkg\"";
    private const string Portable = $"\"/repo dir/{Programs}/portable/Consumer.dll\" --work --order";
    private const string Specific = $"\"/repo dir/{Programs}/linux-arm64/Consumer.dll\" --work --order";

    private readonly FakeCakeWorld _world = FakeCakeWorld
        .CreateLinux("/repo dir")
        .WithRid("linux-arm64")
        .WithVersionsFile("versions.json")
        .WithTextFile("versions.json", FixtureLoader.Load("Versions/versions-valid.json"))
        .WithTextFile($"{Programs}/portable/Consumer.dll", "portable")
        .WithProcessResult("dotnet", 0, "");

    [Test]
    public async Task Run_Should_Start_Only_The_Published_Programs_In_Both_Orders()
    {
        _world.WithTextFile($"{Programs}/linux-arm64/Consumer.dll", "specific");

        var result = await RunAsync();

        await Assert.That(result.Exception).IsNull();
        string[] expected = [$"{Portable} core {Packages}", $"{Portable} satellite {Packages}", $"{Specific} core {Packages}", $"{Specific} satellite {Packages}"];
        await Assert.That(_world.ProcessInvocations.Select(call => call.Arguments)).IsEquivalentTo(expected, CollectionOrdering.Matching);
    }

    [Test]
    public async Task Run_Should_Name_The_Missing_Program()
    {
        var result = await RunAsync();

        await Assert.That(result.Exception?.Message).Contains("linux-arm64/Consumer.dll");
    }

    [Test]
    public async Task Run_Should_Name_The_Failed_Program_And_Import_Order()
    {
        _world.WithProcessResult("dotnet", $"{Portable} satellite {Packages}", 17, "");

        var result = await RunAsync();

        await Assert.That(result.Exception?.Message).Contains("portable/Consumer.dll").And.Contains("satellite").And.Contains("exit code 17");
    }

    private Task<TargetRunResult> RunAsync() =>
        new TargetTestHost<RunPublishedConsumerTask>(_world)
            .WithServices(services => services.AddData().AddPackageConsumerSmoke())
            .RunAsync();
}
