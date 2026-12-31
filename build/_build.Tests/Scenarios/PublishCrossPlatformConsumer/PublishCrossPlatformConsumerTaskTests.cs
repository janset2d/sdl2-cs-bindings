using Build.Data;
using Build.Targets.Package;
using Build.Targets.PackageConsumerSmoke;
using Build.Targets.PublishCrossPlatformConsumer;
using Build.Tests.Fixtures;
using TUnit.Assertions.Enums;

namespace Build.Tests.Scenarios.PublishCrossPlatformConsumer;

public sealed class PublishCrossPlatformConsumerTaskTests
{
    private const string Project = "C:/repo dir/tests/smoke-tests/package-smoke/PackageConsumer.Smoke/PackageConsumer.Smoke.csproj";
    private const string Metadata = """{"Properties":{"TargetFrameworks":"net472;net10.0;net9.0","DefaultTargetFramework":"net9.0","LatestTargetFramework":"net10.0"}}""";
    private const string Query = "msbuild /getProperty:TargetFrameworks /getProperty:TargetFramework /getProperty:DefaultTargetFramework " +
        $"/getProperty:LatestTargetFramework /getProperty:Authors /getProperty:PackageLicenseFile /getProperty:PackageIcon /nologo \"{Project}\"";
    private static readonly string[] Commands = [Query, Publish(null), Publish("linux-x64"), Publish("linux-arm64"), Publish("osx-x64"), Publish("osx-arm64")];

    [Test]
    [Arguments(null)]
    [Arguments(0)]
    [Arguments(1)]
    [Arguments(2)]
    [Arguments(6)]
    public async Task Run_Should_Publish_Portable_Then_Each_Destination_Unless_Cancelled(int? cancelAfter)
    {
        const string stale = "artifacts/cross-publish/packages-cache/stale";
        using var cancellation = new CancellationTokenSource();
        var completion = cancelAfter == 0 ? cancellation.CancelAsync() : Task.CompletedTask;
        var world = FakeCakeWorld.CreateWindows("C:/repo dir")
            .WithCancellationToken(cancellation.Token)
            .WithVersionsFile("versions.json")
            .WithTextFile("versions.json", FixtureLoader.Load("Versions/versions-valid.json"))
            .WithTextFile(stale, "old package")
            .WithToolPath("C:/tools/dotnet.exe")
            .WithProcessResult("dotnet.exe", Query, 0, Metadata)
            .WithProcessResult("dotnet.exe", 0, "")
            .WithProcessSideEffect("dotnet.exe", current =>
            {
                if (current.ProcessInvocations.Count == cancelAfter)
                {
                    completion = cancellation.CancelAsync();
                }
            });

        var result = await new TargetTestHost<PublishCrossPlatformConsumerTask>(world)
            .WithManifest(ManifestFixture.RealManifest)
            .WithServices(services => services.AddData().AddPackage().AddPackageConsumerSmoke())
            .RunAsync();
        await completion;
        await Assert.That(world.ProcessInvocations.Select(call => call.Arguments)).IsEquivalentTo(Commands[..(cancelAfter ?? Commands.Length)], CollectionOrdering.Matching);
        await Assert.That(world.FileExists(stale)).IsEqualTo(cancelAfter is 0 or 1);
        await Assert.That(result.Success).IsEqualTo(cancelAfter is null).Because(result.Exception?.ToString() ?? "no exception");

        if (cancelAfter is { } calls)
        {
            await TargetCancellationAssertions.AssertCancelledAsync(result, world, cancellation.Token, calls);
        }
    }

    private static string Publish(string? rid) =>
        $"publish \"{Project}\" --output \"C:/repo dir/artifacts/cross-publish/publish/{rid ?? "portable"}\" " +
        (rid is null ? "" : $"--runtime {rid} ") + "--framework net10.0 --configuration Release --no-self-contained " +
        "/property:LocalPackageFeed=C:/repo%20dir/artifacts/packages /property:RestorePackagesPath=C:/repo%20dir/artifacts/cross-publish/packages-cache " +
        "/property:JansetSdl2CorePackageVersion=2.32.0 /property:JansetSdl2ImagePackageVersion=2.8.0 /property:ArtifactsPath=C:/repo%20dir/artifacts/cross-publish/build";
}
