using Build.Data.Versions;
using Build.Targets.LinuxRuntimeSmoke;
using Build.Tests.Fixtures;
using Build.Tools.Docker;
using Microsoft.Extensions.DependencyInjection;

namespace Build.Tests.Scenarios.LinuxRuntimeSmoke;

public sealed class LinuxRuntimeSmokeTaskTests
{
    [Test]
    [Arguments("linux-x64", "pull_request", new[] { "trixie" })]
    [Arguments("linux-x64", "workflow_dispatch", new[] { "trixie", "bionic", "sniper", "steamrt4", "scout" })]
    [Arguments("linux-arm64", "schedule", new[] { "trixie", "bionic" })]
    public async Task Run_Should_Share_One_Publish_Across_The_Selected_Images(string rid, string trigger, string[] images)
    {
        ArgumentNullException.ThrowIfNull(images);
        var world = World().WithRid(rid);
        world.Environment.SetEnvironmentVariable("GITHUB_EVENT_NAME", trigger);

        var result = await Host(world).RunAsync();

        await Assert.That(result.Exception).IsNull();
        var publish = world.ProcessInvocations.Single(call => call.Command.FullPath == "/bin/dotnet");
        await Assert.That(publish.Arguments).Contains("publish").And.Contains("--self-contained").And.Contains(rid);
        var runs = world.ProcessInvocations.Where(call => call.Command.FullPath == "/bin/docker").Select(call => call.Arguments).ToArray();
        await Assert.That(runs.Length).IsEqualTo(images.Length);

        foreach (var (run, image) in runs.Zip(images))
        {
            await Assert.That(run).StartsWith("run --rm ").And.Contains("@sha256:");
            await Assert.That(run).Contains($"src=/repo dir/artifacts/linux-runtime-smoke/{rid}/publish,dst=/game,readonly");
            await Assert.That(run).EndsWith($"\"sh\" \"/proof/run.sh\" \"{image}\" \"/packages/Janset.SDL2.Core.Native.2.32.0.nupkg\"");
        }
    }

    [Test]
    public async Task Run_Should_Report_A_Failed_Container_With_Its_Image_And_Exit_Code()
    {
        var result = await Host(World().WithProcessResult("docker", 17, "")).RunAsync();

        await Assert.That(result.Exception?.Message).Contains("trixie on linux-x64 exited with code 17");
    }

    private static FakeCakeWorld World() => FakeCakeWorld
        .CreateLinux("/repo dir")
        .WithVersionsFile("versions.json")
        .WithTextFile("versions.json", """{"sdl2-core":"2.32.0"}""")
        .WithTextFile("tests/smoke-tests/package-smoke/Consumer.csproj.in", "<Project />")
        .WithToolPath("dotnet", "/bin/dotnet")
        .WithProcessResult("dotnet", 0, "")
        .WithToolPath("docker", "/bin/docker")
        .WithProcessResult("docker", 0, "");

    private static TargetTestHost<LinuxRuntimeSmokeTask> Host(FakeCakeWorld world) =>
        new TargetTestHost<LinuxRuntimeSmokeTask>(world).WithServices(services =>
            services.AddSingleton<IVersionFileRepository, VersionFileRepository>().AddSingleton<DockerRunTool>());
}
