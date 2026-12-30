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
    [Arguments(null, null, false)]
    [Arguments(0, "No upload started.", false)]
    [Arguments(3, Restart, false)]
    [Arguments(null, "The wave is complete.", false)]
    [Arguments(0, "No upload started.", true)]
    [Arguments(2, Restart, true)]
    public async Task RunAsync_Should_Push_In_Dependency_Order_Until_Cancelled(int? cancelAfter, string? cancellationAdvice, bool cancelDuringDiscovery)
    {
        using var cts = new CancellationTokenSource();
        var feedClient = Substitute.For<INuGetFeedClient>();
        var world = NewWorld("Versions/versions-public-preview.json").WithCancellationToken(cts.Token);
        var wave = SeedFeedNupkgs(world, ManifestFixture.OrderWithGfxDependingOnImage);
        var expected = wave[..(cancelAfter ?? wave.Length)];
        var attempts = expected.Length + (cancelDuringDiscovery ? 1 : 0);
        world.Environment.SetEnvironmentVariable("GH_TOKEN", "test-token");
        var pushed = new List<string>();
        feedClient.PushAsync(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<FilePath>(), Arg.Any<Action>(), Arg.Any<CancellationToken>()).Returns(async call =>
        {
            await CancelIfDueAsync(discovering: true);
            call.Arg<CancellationToken>().ThrowIfCancellationRequested();
            call.Arg<Action>()?.Invoke();
            pushed.Add(call.Arg<FilePath>().GetFilename().FullPath);
            await CancelIfDueAsync(discovering: false);
        });

        await CancelIfDueAsync(discovering: false);
        var result = await CreateHost(world, feedClient).WithManifest(ManifestFixture.WithGfxDependingOnImage).RunAsync();

        if (cancellationAdvice is null)
        {
            await Assert.That(result.Exception).IsNull();
        }
        else
        {
            var confirmed = expected.Length == 0 ? "none" : string.Join(", ", expected);
            await Assert.That(result.Exception?.Message).IsEqualTo($"PublishStaging cancelled. Confirmed uploads: {confirmed}. {cancellationAdvice}");
            await TargetCancellationAssertions.AssertCancelledAsync(result, world, cts.Token);
            var messages = result.Log.Entries.Select(entry => entry.Message).Where(message => message.StartsWith("PublishStaging ", StringComparison.Ordinal));
            await Assert.That(messages).IsEquivalentTo(wave.Take(attempts).Select(file => $"PublishStaging preparing '{file}'."), CollectionOrdering.Matching);
        }

        await Assert.That(pushed).IsEquivalentTo(expected, CollectionOrdering.Matching);
        await feedClient.Received(attempts).PushAsync(GitHubPackages, "test-token", Arg.Any<FilePath>(), Arg.Any<Action>(), cts.Token);

        Task CancelIfDueAsync(bool discovering) =>
            cancellationAdvice is not null && discovering == cancelDuringDiscovery && pushed.Count == expected.Length ? cts.CancelAsync() : Task.CompletedTask;
    }

    [Test]
    [Arguments("Connection broken", false)]
    [Arguments("Cancelled", false)]
    [Arguments("Timeout", false)]
    [Arguments("Timeout", true)]
    public async Task RunAsync_Should_Keep_Partial_Wave_And_Push_New_Versions_In_Dependency_Order(string failure, bool duringDiscovery, CancellationToken ct)
    {
        using var cancellation = new CancellationTokenSource();
        var feed = Substitute.For<INuGetFeedClient>();
        var world = NewWorld().WithCancellationToken(cancellation.Token);
        world.Environment.SetEnvironmentVariable("GH_TOKEN", "test-token");
        var host = CreateHost(world, feed);
        var first = SeedWave(world, "ci.42.1");
        var pushed = new List<string>();
        Exception cause = failure switch
        {
            "Connection broken" => new HttpRequestException(failure),
            "Cancelled" => new OperationCanceledException(failure, cancellation.Token),
            _ => new TaskCanceledException(failure),
        };
        feed.PushAsync(GitHubPackages, "test-token", Arg.Any<FilePath>(), Arg.Any<Action>(), Arg.Any<CancellationToken>()).Returns(async call =>
        {
            var file = call.Arg<FilePath>().GetFilename().FullPath;

            if (file != first[2] || !duringDiscovery)
            {
                call.Arg<Action>()?.Invoke();
            }

            if (file == first[2])
            {
                if (failure == "Cancelled")
                {
                    await cancellation.CancelAsync();
                }

                throw cause;
            }

            pushed.Add(file);
        });

        var failed = await host.RunAsync();

        var partial = first[..2];
        await Assert.That(pushed).IsEquivalentTo(partial, CollectionOrdering.Matching);
        await feed.Received(3).PushAsync(GitHubPackages, "test-token", Arg.Any<FilePath>(), Arg.Any<Action>(), cancellation.Token);

        if (failure == "Cancelled")
        {
            await TargetCancellationAssertions.AssertCancelledAsync(failed, world, cancellation.Token);
        }
        else
        {
            await Assert.That(failed.Exception).IsTypeOf<CakeException>();
        }

        await Assert.That(cancellation.IsCancellationRequested).IsEqualTo(failure == "Cancelled");
        await Assert.That(failed.Exception?.InnerException).IsSameReferenceAs(cause);
        var confirmed = $"Confirmed uploads: {first[0]}, {first[1]}.";
        await Assert.That(failed.Exception?.Message).IsEqualTo(duringDiscovery
            ? $"GitHub Packages upload of '{first[2]}' did not start: {failure} {confirmed} {Restart}"
            : $"GitHub Packages did not confirm '{first[2]}': {failure} {confirmed} Check whether the last file arrived. {Restart}");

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
    [Arguments("Versions/versions-local-suffix.json", "'sdl2-core'", "prerelease label starts with 'local.'")]
    [Arguments("Versions/versions-multi-family.json", "Janset.SDL2.Image.Native.", "but it was not found.")]
    public async Task RunAsync_Should_Refuse_The_Whole_Wave_Before_The_First_Push(string versionsFixture, string subject, string reason)
    {
        var feedClient = Substitute.For<INuGetFeedClient>();
        var world = NewWorld(versionsFixture);
        SeedFeedNupkgs(world, "sdl2-core");
        world.Environment.SetEnvironmentVariable("GH_TOKEN", "test-token");

        var result = await CreateHost(world, feedClient).RunAsync();

        await Assert.That(result.Success).IsFalse();
        await Assert.That(result.Exception!.Message).Contains(subject, StringComparison.Ordinal).And.Contains(reason, StringComparison.Ordinal);
        await feedClient.DidNotReceiveWithAnyArgs().PushAsync(default!, default!, default!, default, default);
    }

    // ── helpers ────────────────────────────────────────────────────────────────

    private const string GitHubPackages = "https://nuget.pkg.github.com/janset2d/index.json";
    private const string Restart = "Start a new run with a new suffix for the whole wave.";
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
