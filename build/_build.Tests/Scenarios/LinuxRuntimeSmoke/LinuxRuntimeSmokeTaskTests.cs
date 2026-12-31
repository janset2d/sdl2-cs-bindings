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
        .WithManifestObject(ManifestFixture.CreateTestManifestConfig() with { Runtimes = ManifestFixture.RealManifest.Runtimes })
        .WithVersionsFile("versions.json")
        .WithTextFile("versions.json", FixtureLoader.Load("Versions/versions-valid.json"))
        .WithTextFile("empty.json", FixtureLoader.Load("Versions/versions-empty.json"))
        .WithTextFile("partial.json", FixtureLoader.Load("Versions/versions-single-family.json"))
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
        var publish = $"/bin/dotnet publish \"{Project}\" --output \"/repo dir/artifacts/linux-runtime-smoke/{rid}/publish/{rid}\" " +
            $"--runtime {rid} --framework net10.0 --configuration Release --self-contained " +
            $"/property:LocalPackageFeed=/repo%20dir/artifacts/packages /property:RestorePackagesPath={root}/packages-cache " +
            $"/property:JansetSdl2CorePackageVersion=2.32.0 /property:JansetSdl2ImagePackageVersion=2.8.0 /property:ArtifactsPath={root}/build" +
            (trigger == "pull_request" ? " /property:JansetConsumerHangDump=true" : "");

        var expected = DockerCommands(rid, architecture, images, trigger == "pull_request").Prepend(publish);
        await Assert.That(calls.Skip(1).Select(call => $"{call.Command.FullPath} {call.Arguments}")).IsEquivalentTo(expected, CollectionOrdering.Matching);
    }

    [Test]
    [Arguments(null, Metadata, "--versions-file", 0)]
    [Arguments("missing.json", Metadata, "file does not exist", 0)]
    [Arguments("empty.json", Metadata, "Missing: sdl2-core, sdl2-image", 0)]
    [Arguments("partial.json", Metadata, "Missing: sdl2-image", 0)]
    [Arguments("versions.json", "", "returned empty output", 1)]
    [Arguments("versions.json", """{"Properties":{"TargetFrameworks":"net11.0","DefaultTargetFramework":"net10.0"}}""", "DefaultTargetFramework", 1)]
    public async Task Run_Should_Reject_Invalid_Inputs_Before_Cleaning_The_Cache(string? versions, string metadata, string error, int calls)
    {
        var stale = $"artifacts/linux-runtime-smoke/{_world.Rid}/packages-cache/stale";
        _world.WithTextFile(stale, "old package").WithVersionsFile(versions).WithProcessResult("dotnet", 0, metadata);

        var result = await RunAsync();

        await Assert.That(result.Exception).IsTypeOf<CakeException>();
        await Assert.That(result.Exception?.Message).Contains(error);
        await Assert.That(_world.ProcessInvocations.Count).IsEqualTo(calls);
        await Assert.That(_world.FileExists(stale)).IsTrue();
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
    [Arguments(0)]
    [Arguments(4)]
    [Arguments(8)]
    public async Task Run_Should_Stop_When_The_Consumer_Is_Cancelled(int calls)
    {
        using var cancellation = new CancellationTokenSource();
        var completion = calls == 0 ? cancellation.CancelAsync() : Task.CompletedTask;
        var expected = calls == 0 ? [] : DockerCommands(_world.Rid, "x64", [Current, FloorX64]).Take(calls - 2).ToArray();
        _world.WithCancellationToken(cancellation.Token).WithProcessSideEffect("docker", current =>
        {
            var launch = current.ProcessInvocations[^1];

            if (!cancellation.IsCancellationRequested && $"{launch.Command.FullPath} {launch.Arguments}" == expected[^1])
            {
                completion = cancellation.CancelAsync();
            }
        });

        var result = await RunAsync();
        await completion;
        await TargetCancellationAssertions.AssertCancelledAsync(result, _world, cancellation.Token, calls);
        await Assert.That(_world.ProcessInvocations.Skip(2).Select(call => $"{call.Command.FullPath} {call.Arguments}")).IsEquivalentTo(expected, CollectionOrdering.Matching);
    }

    private static IEnumerable<string> DockerCommands(string rid, string architecture, IEnumerable<string> images, bool pullRequest = false) =>
        images.SelectMany(image =>
        {
            string Run(string order) => $"/bin/docker {Container(rid, image, pullRequest ? order : null)} {Consumer(order, architecture, pullRequest)}";
            return new[] { $"/bin/docker {Container(rid, image)} getconf GNU_LIBC_VERSION", Run("core"), Run("satellite") };
        });

    private static string Container(string rid, string image, string? order = null) =>
        "run --rm --workdir /tmp --env HOME=/tmp " +
        $"""--mount "type=bind,\"src=/repo dir/artifacts/linux-runtime-smoke/{rid}/publish/{rid}\",dst=/game,readonly" """ +
        """--mount "type=bind,\"src=/repo dir/artifacts/packages\",dst=/packages,readonly" """ +
        (order is null ? "" : $"""--mount "type=bind,\"src=/repo dir/artifacts/linux-runtime-smoke/{rid}/{order}/TestResults\",dst=/results" """) + $"\"{image}\"";

    private static string Consumer(string order, string architecture, bool pullRequest = false) =>
        "\"/game/PackageConsumer.Smoke\" --zero-tests-policy strict --test-parameter \"feed=/packages\" " +
        $"--test-parameter \"first={order}\" --test-parameter \"expected-architecture={architecture}\" " +
        (pullRequest ? "--results-directory /results --timeout 8m --hangdump --hangdump-timeout 5m --hangdump-type Mini" : "--results-directory /tmp/results");

    private Task<TargetRunResult> RunAsync() =>
        new TargetTestHost<LinuxRuntimeSmokeTask>(_world)
            .WithServices(services => services.AddData().AddPackage().AddPackageConsumerSmoke())
            .RunAsync();
}
