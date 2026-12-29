using System.Text.Json;
using Build.Data;
using Build.Data.PackageFeed;
using Build.Targets.PublishStaging;
using Build.Tests.Fixtures;
using Cake.Core;
using Cake.Core.IO;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using TUnit.Assertions.Enums;

namespace Build.Tests.Scenarios.PublishStaging;

/// <summary>
/// In-process behavior coverage for <c>PublishStagingTask</c>: exercises real task
/// orchestration against a fake Cake world with a substituted <see cref="INuGetFeedClient"/>.
/// Happy path pushes a managed + native nupkg pair per family; failure paths cover the
/// boundary preconditions (versions empty, auth token missing, local-suffix guard).
/// </summary>
public sealed class PublishStagingTaskScenarioTests
{
    [Test]
    public async Task RunAsync_Should_Push_Managed_And_Native_Pair_Per_Family_When_Happy_Path()
    {
        using var cts = new CancellationTokenSource();
        var feedClient = Substitute.For<INuGetFeedClient>();
        var world = NewWorld(feedClient).WithCancellationToken(cts.Token);
        // Multi-family fixture: sdl2-core@2.32.0 + sdl2-image@2.8.0.
        SeedFeedNupkgs(world, ("sdl2-core", "2.32.0"), ("sdl2-image", "2.8.0"));
        world.Environment.SetEnvironmentVariable("GH_TOKEN", "test-token");

        var result = await CreateHost(world, feedClient).RunAsync();

        await Assert.That(result.Exception).IsNull();
        await Assert.That(result.Success).IsTrue();
        // 2 families × (managed + native) = 4 pushes, all forwarding the BuildContext's ct.
        await feedClient.Received(4).PushAsync(
            Arg.Is<string>(url => url.Contains("nuget.pkg.github.com", StringComparison.Ordinal)),
            Arg.Is<string>(token => token == "test-token"),
            Arg.Any<FilePath>(),
            Arg.Is<CancellationToken>(ct => ct == cts.Token));
    }

    [Test]
    [Arguments("Connection broken", false)]
    [Arguments("Lost reply", true)]
    [Arguments("Cancelled", false)]
    [Arguments("Timeout", true)]
    public async Task RunAsync_Should_Keep_Partial_Wave_And_Push_New_Versions_In_Dependency_Order(string failure, bool arrived, CancellationToken ct)
    {
        using var cancellation = new CancellationTokenSource();
        var feed = Substitute.For<INuGetFeedClient>();
        var world = NewWorld(feed).WithCancellationToken(cancellation.Token);
        world.Environment.SetEnvironmentVariable("GH_TOKEN", "test-token");
        var host = CreateHost(world, feed);
        var first = SeedWave(world, "ci.42.1");
        var pushed = new List<string>();
        feed.PushAsync("https://nuget.pkg.github.com/janset2d/index.json", "test-token", Arg.Any<FilePath>(), Arg.Any<CancellationToken>()).Returns(async call =>
        {
            var file = call.Arg<FilePath>().GetFilename().FullPath;

            if (pushed.Contains(file, StringComparer.Ordinal))
            {
                throw new HttpRequestException("Version already exists");
            }

            if (file != first[2] || arrived)
            {
                pushed.Add(file);
            }

            if (file == first[2])
            {
                switch (failure)
                {
                    case "Cancelled":
                        await cancellation.CancelAsync();
                        throw new OperationCanceledException(failure, call.Arg<CancellationToken>());
                    case "Timeout":
                        throw new TaskCanceledException(failure);
                    default:
                        throw new HttpRequestException(failure);
                }
            }
        });

        var failed = await host.RunAsync();

        var partial = first[..(arrived ? 3 : 2)];
        await Assert.That(pushed).IsEquivalentTo(partial, CollectionOrdering.Matching);

        if (failure == "Cancelled")
        {
            await TargetCancellationAssertions.AssertCancelledAsync(failed, world, cancellation.Token);
        }
        else
        {
            await Assert.That(failed.Exception).IsTypeOf<CakeException>();
        }

        await Assert.That(failed.Exception!.Message)
            .Contains($"GitHub Packages did not confirm '{first[2]}': {failure}")
            .And
            .Contains($"Confirmed uploads: {first[0]}, {first[1]}.")
            .And
            .Contains("new suffix");

        var second = SeedWave(world.WithCancellationToken(ct), "ci.43.1");
        var recovered = await host.RunAsync();

        await Assert.That(recovered.Exception).IsNull();
        await Assert.That(pushed).IsEquivalentTo(partial.Concat(second), CollectionOrdering.Matching);
    }

    [Test]
    public async Task RunAsync_Should_Throw_When_FamilyVersions_Empty()
    {
        var feedClient = Substitute.For<INuGetFeedClient>();
        var world = NewWorld(feedClient);
        world.WithVersionsFile(null);

        var result = await CreateHost(world, feedClient).RunAsync();

        await Assert.That(result.Success).IsFalse();
        await Assert.That(result.Exception!.Message).Contains("requires --versions-file", StringComparison.Ordinal);
    }

    [Test]
    public async Task RunAsync_Should_Throw_When_Auth_Token_Missing()
    {
        var feedClient = Substitute.For<INuGetFeedClient>();
        var world = NewWorld(feedClient);
        SeedFeedNupkgs(world, ("sdl2-core", "2.32.0"), ("sdl2-image", "2.8.0"));
        // No GH_TOKEN / GITHUB_TOKEN set.

        var result = await CreateHost(world, feedClient).RunAsync();

        await Assert.That(result.Success).IsFalse();
        await Assert.That(result.Exception!.Message).Contains("auth token", StringComparison.Ordinal);
        await Assert.That(result.Exception.Message).Contains("GH_TOKEN", StringComparison.Ordinal);
    }

    [Test]
    public async Task RunAsync_Should_Refuse_Push_When_Version_Has_Local_Suffix()
    {
        var feedClient = Substitute.For<INuGetFeedClient>();
        var world = NewWorld(feedClient);
        SeedVersionsFromFixture(world, "Versions/versions-local-suffix.json");
        SeedFeedNupkgs(world, ("sdl2-core", "2.32.0-local.20260421T120000"));
        world.Environment.SetEnvironmentVariable("GH_TOKEN", "test-token");

        var result = await CreateHost(world, feedClient).RunAsync();

        await Assert.That(result.Success).IsFalse();
        await Assert.That(result.Exception!.Message).Contains("local.", StringComparison.Ordinal);
        await feedClient.DidNotReceiveWithAnyArgs().PushAsync(default!, default!, default!, default);
    }

    [Test]
    public async Task RunAsync_Should_Throw_When_Required_Nupkg_Missing_From_Output_Dir()
    {
        var feedClient = Substitute.For<INuGetFeedClient>();
        var world = NewWorld(feedClient);
        // Multi-family fixture (sdl2-core@2.32.0 + sdl2-image@2.8.0); seed only sdl2-core nupkgs.
        world.WithBinaryFile("artifacts/packages/Janset.SDL2.Core.2.32.0.nupkg", []);
        world.WithBinaryFile("artifacts/packages/Janset.SDL2.Core.Native.2.32.0.nupkg", []);
        world.Environment.SetEnvironmentVariable("GH_TOKEN", "test-token");

        var result = await CreateHost(world, feedClient).RunAsync();

        await Assert.That(result.Success).IsFalse();
        await Assert.That(result.Exception!.Message).Contains("not found", StringComparison.Ordinal);
        await feedClient.DidNotReceiveWithAnyArgs().PushAsync(default!, default!, default!, default);
    }

    // ── helpers ────────────────────────────────────────────────────────────────

    private const string VersionsFilePath = "artifacts/resolve-versions/versions.json";

    private static string[] SeedWave(FakeCakeWorld world, string suffix)
    {
        var versions = ManifestFixture.CreateTestVersions().ToDictionary(entry => entry.Family.Value, entry => $"{entry.Version}-{suffix}", StringComparer.Ordinal);
        world.WithTextFile(VersionsFilePath, JsonSerializer.Serialize(versions));
        SeedFeedNupkgs(world, ("sdl2-core", versions["sdl2-core"]), ("sdl2-image", versions["sdl2-image"]));
        return
        [
            $"Janset.SDL2.Core.Native.2.32.0-{suffix}.nupkg",
            $"Janset.SDL2.Core.2.32.0-{suffix}.nupkg",
            $"Janset.SDL2.Image.Native.2.8.0-{suffix}.nupkg",
            $"Janset.SDL2.Image.2.8.0-{suffix}.nupkg",
        ];
    }

    private static FakeCakeWorld NewWorld(INuGetFeedClient feedClient)
    {
        ArgumentNullException.ThrowIfNull(feedClient);
        return FakeCakeWorld.CreateWindows()
            .WithManifestObject(ManifestFixture.CreateTestManifestConfig())
            .WithVersionsFile(VersionsFilePath)
            .WithTextFile(VersionsFilePath, FixtureLoader.Load("Versions/versions-multi-family.json"));
    }

    private static void SeedVersionsFromFixture(FakeCakeWorld world, string fixtureRelativePath)
    {
        world.WithTextFile(VersionsFilePath, FixtureLoader.Load(fixtureRelativePath));
    }

    private static void SeedFeedNupkgs(FakeCakeWorld world, params (string Family, string Version)[] entries)
    {
        foreach (var (family, version) in entries)
        {
            var infix = family switch
            {
                "sdl2-core" => "SDL2.Core",
                "sdl2-image" => "SDL2.Image",
                _ => family,
            };
            world.WithBinaryFile($"artifacts/packages/Janset.{infix}.{version}.nupkg", []);
            world.WithBinaryFile($"artifacts/packages/Janset.{infix}.Native.{version}.nupkg", []);
        }
    }

    private static TargetTestHost<PublishStagingTask> CreateHost(FakeCakeWorld world, INuGetFeedClient feedClient)
    {
        feedClient
            .PushAsync(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<FilePath>(), Arg.Any<CancellationToken>())
            .Returns(Task.CompletedTask);

        return new TargetTestHost<PublishStagingTask>(world)
            .WithManifest(ManifestFixture.CreateTestManifestConfig())
            .WithServices(services =>
            {
                services.AddData();
                services.AddSingleton(feedClient);
            });
    }
}
