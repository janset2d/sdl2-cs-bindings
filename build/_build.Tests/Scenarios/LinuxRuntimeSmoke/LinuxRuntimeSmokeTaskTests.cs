using Build.Data;
using Build.Targets.LinuxRuntimeSmoke;
using Build.Targets.Package;
using Build.Targets.PackageConsumerSmoke;
using Build.Tests.Fixtures;
using Cake.Core;
using TUnit.Assertions.Enums;

namespace Build.Tests.Scenarios.LinuxRuntimeSmoke;

public sealed class LinuxRuntimeSmokeTaskTests
{
    private const string Project = "/repo dir/tests/smoke-tests/package-smoke/PackageConsumer.Smoke/PackageConsumer.Smoke.csproj";
    private const string Metadata = """{"Properties":{"TargetFrameworks":"net10.0;net11.0","DefaultTargetFramework":"net10.0","LatestTargetFramework":"net11.0"}}""";
    private const string Current = "mcr.microsoft.com/dotnet/runtime-deps:10.0-resolute@sha256:2b1fed5a2d335585554b335d47631beb36b5348c798f2b96c68a7d9035322385";
    private const string FloorX64 = "mcr.microsoft.com/dotnet/runtime-deps:3.1-bionic@sha256:fc43093b68919db33f48f07ee423c5986fb1267d9c09f55769b04a1dbefb502c";
    private const string FloorArm64 = "mcr.microsoft.com/dotnet/runtime-deps:3.1-bionic-arm64v8@sha256:c076f286d432bbfef38f9c3985f8ecea73fd54728b1310bf72ca3d8a8a1f4d26";

    private readonly FakeCakeWorld _world = FakeCakeWorld.CreateLinux("/repo dir")
        .WithVersionsFile("versions.json")
        .WithTextFile("versions.json", FixtureLoader.Load("Versions/versions-valid.json"))
        .WithToolPath("dotnet", "/bin/dotnet")
        .WithProcessResult("dotnet", 0, Metadata)
        .WithToolPath("docker", "/bin/docker")
        .WithProcessResult("docker", 0, "");

    [Test]
    [Arguments("linux-x64", "x64", "pull_request", new[] { Current })]
    [Arguments("linux-x64", "x64", "workflow_dispatch", new[] { Current, FloorX64 })]
    [Arguments("linux-arm64", "arm64", "schedule", new[] { Current, FloorArm64 })]
    public async Task Run_Should_Share_One_Publish_Across_The_Selected_Images(string rid, string architecture, string trigger, string[] images)
    {
        ArgumentNullException.ThrowIfNull(images);
        _world.WithRid(rid);
        _world.Environment.SetEnvironmentVariable("GITHUB_EVENT_NAME", trigger);
        var stale = $"artifacts/linux-runtime-smoke/{rid}/packages-cache/stale";
        _world.WithTextFile(stale, "old package");

        var result = await RunAsync();

        await Assert.That(result.Exception).IsNull();
        await Assert.That(_world.FileExists(stale)).IsFalse();
        var calls = _world.ProcessInvocations;
        await Assert.That(calls.Take(2).Select(call => call.Command.FullPath)).IsEquivalentTo(["/bin/dotnet", "/bin/dotnet"], CollectionOrdering.Matching);
        await Assert.That(calls[0].Arguments).StartsWith("msbuild ").And.Contains("/getProperty:DefaultTargetFramework").And.EndsWith($"\"{Project}\"");
        var root = $"/repo%20dir/artifacts/linux-runtime-smoke/{rid}";
        await Assert.That(calls[1].Arguments).IsEqualTo(
            $"publish \"{Project}\" --output \"/repo dir/artifacts/linux-runtime-smoke/{rid}/publish/{rid}\" " +
            $"--runtime {rid} --framework net10.0 --configuration Release --self-contained " +
            $"/property:LocalPackageFeed=/repo%20dir/artifacts/packages /property:RestorePackagesPath={root}/packages-cache " +
            $"/property:JansetSdl2CorePackageVersion=2.32.0 /property:JansetSdl2ImagePackageVersion=2.8.0 /property:ArtifactsPath={root}/build");

        var expected = images.SelectMany(image =>
        {
            var container = $"/bin/docker {Container(rid, image)}";
            return new[] { $"{container} getconf GNU_LIBC_VERSION", $"{container} {Consumer("core", architecture)}", $"{container} {Consumer("satellite", architecture)}" };
        });
        await Assert.That(calls.Skip(2).Select(call => $"{call.Command.FullPath} {call.Arguments}")).IsEquivalentTo(expected, CollectionOrdering.Matching);
    }

    [Test]
    public async Task Run_Should_Report_A_Failed_Container_With_Its_Image_And_Exit_Code()
    {
        _world.WithProcessResult("docker", $"{Container("linux-x64", FloorX64)} {Consumer("satellite", "x64")}", 17, "");

        var result = await RunAsync();

        await Assert.That(result.Exception?.Message).Contains($"{FloorX64} on linux-x64 (satellite first) exited with code 17");
        await Assert.That((result.Exception as CakeException)?.ExitCode).IsEqualTo(17);
    }

    [Test]
    public async Task Run_Should_Cancel_Before_Reading_Project_Metadata()
    {
        using var cancellation = new CancellationTokenSource();
        await cancellation.CancelAsync();
        _world.WithCancellationToken(cancellation.Token);
        var result = await RunAsync();

        await TargetCancellationAssertions.AssertCancelledAsync(result, _world, cancellation.Token);
    }

    private static string Container(string rid, string image) =>
        "run --rm --workdir /tmp --env HOME=/tmp " +
        $"""--mount "type=bind,\"src=/repo dir/artifacts/linux-runtime-smoke/{rid}/publish/{rid}\",dst=/game,readonly" """ +
        """--mount "type=bind,\"src=/repo dir/artifacts/packages\",dst=/packages,readonly" """ + $"\"{image}\"";

    private static string Consumer(string order, string architecture) =>
        "\"/game/PackageConsumer.Smoke\" --zero-tests-policy strict --test-parameter \"feed=/packages\" " +
        $"--test-parameter \"first={order}\" --test-parameter \"expected-architecture={architecture}\" --results-directory /tmp/results";

    private Task<TargetRunResult> RunAsync() =>
        new TargetTestHost<LinuxRuntimeSmokeTask>(_world)
            .WithServices(services => services.AddData().AddPackage().AddPackageConsumerSmoke())
            .RunAsync();
}
