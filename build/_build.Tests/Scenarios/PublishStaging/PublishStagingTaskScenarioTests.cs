using System.Text.Json;
using Build.Data;
using Build.Data.PackageFeed;
using Build.Data.Versions;
using Build.Targets.PublishStaging;
using Build.Tests.Fixtures;
using Build.Validation.Conventions;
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
        var world = NewWorld("Versions/versions-public-preview.json").WithCancellationToken(cts.Token);
        var expected = SeedFeedNupkgs(world, ManifestFixture.OrderWithGfxDependingOnImage);
        world.Environment.SetEnvironmentVariable("GH_TOKEN", "test-token");
        var pushed = new List<string>();
        feedClient
            .PushAsync(Arg.Any<string>(), Arg.Any<string>(), Arg.Do<FilePath>(file => pushed.Add(file.GetFilename().FullPath)), Arg.Any<CancellationToken>())
            .Returns(Task.CompletedTask);

        var result = await CreateHost(world, feedClient).WithManifest(ManifestFixture.WithGfxDependingOnImage).RunAsync();

        await Assert.That(result.Exception).IsNull();
        await Assert.That(result.Success).IsTrue();
        await Assert.That(pushed).IsEquivalentTo(expected, CollectionOrdering.Matching);
        await feedClient.Received(expected.Length).PushAsync(
            Arg.Is<string>(url => url.Contains("nuget.pkg.github.com", StringComparison.Ordinal)),
            Arg.Is<string>(token => token == "test-token"),
            Arg.Any<FilePath>(),
            Arg.Is<CancellationToken>(ct => ct == cts.Token));
    }

    [Test]
    [Arguments("Connection broken")]
    [Arguments("Cancelled")]
    [Arguments("Timeout")]
    public async Task RunAsync_Should_Keep_Partial_Wave_And_Push_New_Versions_In_Dependency_Order(string failure, CancellationToken ct)
    {
        using var cancellation = new CancellationTokenSource();
        var feed = Substitute.For<INuGetFeedClient>();
        var world = NewWorld().WithCancellationToken(cancellation.Token);
        world.Environment.SetEnvironmentVariable("GH_TOKEN", "test-token");
        var host = CreateHost(world, feed);
        var first = SeedWave(world, "ci.42.1");
        var pushed = new List<string>();
        feed.PushAsync(PublishStagingTask.GitHubPackagesFeedUrl, "test-token", Arg.Any<FilePath>(), Arg.Any<CancellationToken>()).Returns(async call =>
        {
            var file = call.Arg<FilePath>().GetFilename().FullPath;

            if (file != first[2])
            {
                pushed.Add(file);
                return;
            }

            if (failure == "Cancelled")
            {
                await cancellation.CancelAsync();
                throw new OperationCanceledException(failure, call.Arg<CancellationToken>());
            }

            throw failure == "Timeout" ? new TaskCanceledException(failure) : new HttpRequestException(failure);
        });

        var failed = await host.RunAsync();

        var partial = first[..2];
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
        var world = NewWorld().WithVersionsFile(null);

        var result = await CreateHost(world, feedClient).RunAsync();

        await Assert.That(result.Success).IsFalse();
        await Assert.That(result.Exception!.Message).Contains("requires --versions-file", StringComparison.Ordinal);
    }

    [Test]
    public async Task RunAsync_Should_Throw_When_Auth_Token_Missing()
    {
        var feedClient = Substitute.For<INuGetFeedClient>();
        var world = NewWorld();
        SeedFeedNupkgs(world, "sdl2-core", "sdl2-image");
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
        var world = NewWorld("Versions/versions-local-suffix.json");
        SeedFeedNupkgs(world, "sdl2-core");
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
        var world = NewWorld();
        SeedFeedNupkgs(world, "sdl2-core");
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
        return SeedFeedNupkgs(world, [.. versions.Keys]);
    }

    private static FakeCakeWorld NewWorld(string versionsFixture = "Versions/versions-multi-family.json")
    {
        return FakeCakeWorld.CreateWindows()
            .WithManifestObject(ManifestFixture.CreateTestManifestConfig())
            .WithVersionsFile(VersionsFilePath)
            .WithTextFile(VersionsFilePath, FixtureLoader.Load(versionsFixture));
    }

    private static string[] SeedFeedNupkgs(FakeCakeWorld world, params string[] families)
    {
        var paths = world.CreateBuildContext().Paths;
        var versions = new VersionFileRepository(world.CakeContext).Load(world.RepoRoot.CombineWithFilePath(VersionsFilePath));
        var files = new List<string>();

        foreach (var family in families)
        {
            var version = versions.RequireVersion(new PackageFamilyId(family)).ToNormalizedString();
            var native = paths.GetPackageOutputFile(FamilyIdentifierConventions.NativePackageId(family), version);
            var managed = paths.GetPackageOutputFile(FamilyIdentifierConventions.ManagedPackageId(family), version);
            world.WithBinaryFile(native, []).WithBinaryFile(managed, []);
            files.Add(native.GetFilename().FullPath);
            files.Add(managed.GetFilename().FullPath);
        }

        return [.. files];
    }

    private static TargetTestHost<PublishStagingTask> CreateHost(FakeCakeWorld world, INuGetFeedClient feedClient)
    {
        return new TargetTestHost<PublishStagingTask>(world)
            .WithServices(services =>
            {
                services.AddData();
                services.AddSingleton(feedClient);
            });
    }
}
