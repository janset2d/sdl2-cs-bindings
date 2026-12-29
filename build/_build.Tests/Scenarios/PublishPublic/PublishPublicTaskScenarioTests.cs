using System.Collections.Immutable;
using Build.Data;
using Build.Data.Manifest.Models;
using Build.Data.PackageFeed;
using Build.Targets.PublishPublic;
using Build.Tests.Fixtures;
using Cake.Core;
using Cake.Core.Diagnostics;
using Cake.Core.IO;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using NuGet.Configuration;
using NuGet.Versioning;
using TUnit.Assertions.Enums;

namespace Build.Tests.Scenarios.PublishPublic;

/// <summary>Runs the real task against a fake nuget.org that records what enters the staging group.</summary>
public sealed class PublishPublicTaskScenarioTests
{
    private const string NuGetOrg = NuGetConstants.V3FeedUrl;
    private const string ApiKey = "oy2-secret-key";

    /// <summary>The last part starts the SHA-256 of "sdl2-core=2.32.0-preview.1,sdl2-gfx=1.1.0-preview.1,…", the whole version mapping.</summary>
    private const string GroupId = "sdl2-core-2.32.0-preview.1-c9b0dabe";
    private const string VersionsFile = "artifacts/resolve-versions/versions.json";
    private const string SummaryFile = "C:/runner/summary.md";

    /// <summary>The SHA-512 of the package's name, which is the content that stands for the managed Core package here.</summary>
    private const string CorePackageHash =
        "fc730ac60297e2bc33875e907734357cab91177396ee972a8002339cd6dd2049" +
        "a38d61d17ed0de674f0aaec9648e02f85806952b237eebbe9fef4baa2c4d72d3";

    /// <summary>Core first, each native package before its managed one, symbols after their package.</summary>
    private static readonly string[] UploadOrder =
    [
        "Janset.SDL2.Core.Native.2.32.0-preview.1.nupkg",
        "Janset.SDL2.Core.2.32.0-preview.1.nupkg",
        "Janset.SDL2.Core.2.32.0-preview.1.snupkg",
        "Janset.SDL2.Gfx.Native.1.1.0-preview.1.nupkg",
        "Janset.SDL2.Gfx.1.1.0-preview.1.nupkg",
        "Janset.SDL2.Gfx.1.1.0-preview.1.snupkg",
        "Janset.SDL2.Image.Native.2.8.0-preview.1.nupkg",
        "Janset.SDL2.Image.2.8.0-preview.1.nupkg",
        "Janset.SDL2.Image.2.8.0-preview.1.snupkg",
        "Janset.SDL2.Mixer.Native.2.8.0-preview.1.nupkg",
        "Janset.SDL2.Mixer.2.8.0-preview.1.nupkg",
        "Janset.SDL2.Mixer.2.8.0-preview.1.snupkg",
        "Janset.SDL2.Ttf.Native.2.24.0-preview.1.nupkg",
        "Janset.SDL2.Ttf.2.24.0-preview.1.nupkg",
        "Janset.SDL2.Ttf.2.24.0-preview.1.snupkg",
    ];

    private readonly INuGetFeedClient _feed = Substitute.For<INuGetFeedClient>();
    private readonly List<string> _staged = [];
    private readonly Queue<Func<Task>> _interruptions = new();
    private readonly FakeCakeWorld _world = FakeCakeWorld.CreateWindows()
        .WithVersionsFile(VersionsFile)
        .WithTextFile(VersionsFile, FixtureLoader.Load("Versions/versions-public-preview.json"));

    public PublishPublicTaskScenarioTests()
    {
        _feed.GetVersionsAsync(NuGetOrg, Arg.Any<string>(), Arg.Any<CancellationToken>()).Returns([]);
        _feed
            .StageAsync(NuGetOrg, ApiKey, GroupId, Arg.Any<FilePath>(), Arg.Any<CancellationToken>())
            .Returns(call => TakeUpload(call.Arg<FilePath>().GetFilename().FullPath));

        foreach (var file in UploadOrder)
        {
            _world.WithTextFile($"artifacts/packages/{file}", file);
        }

        _world.Log.Verbosity = Verbosity.Diagnostic;
        _world.WithTextFile(SummaryFile, string.Empty);
        _world.Environment.SetEnvironmentVariable("NUGET_API_KEY", ApiKey);
        _world.Environment.SetEnvironmentVariable("GITHUB_ACTIONS", "true");
        _world.Environment.SetEnvironmentVariable("GITHUB_STEP_SUMMARY", SummaryFile);
        _world.Environment.SetEnvironmentVariable("GITHUB_SHA", "4d733c44");
        _world.Environment.SetEnvironmentVariable("GITHUB_ACTOR", "maintainer");
    }

    [Test]
    public async Task RunAsync_Should_Stage_Every_Package_And_Record_It()
    {
        // Make Gfx depend on Image. Both now have one dependency, but Image must go first.
        var families = ManifestFixture.RealManifest.PackageFamilies;
        var satellites = families.Where(f => f.DependsOn.Count > 0).OrderBy(f => f.Name, StringComparer.Ordinal).ToArray();
        var gfx = satellites[0];
        var image = satellites[1];
        var manifest = ManifestFixture.RealManifest with { PackageFamilies = families.Replace(gfx, gfx with { DependsOn = [image.Name] }) };
        var result = await RunAsync(manifest);

        await Assert.That(result.Exception).IsNull();
        string[] expected = [.. UploadOrder[..3], .. UploadOrder[6..9], .. UploadOrder[3..6], .. UploadOrder[9..]];
        await Assert.That(_staged).IsEquivalentTo(expected, CollectionOrdering.Matching);
        await _feed.Received(UploadOrder.Length).StageAsync(NuGetOrg, ApiKey, GroupId, Arg.Any<FilePath>(), Arg.Any<CancellationToken>());
        var summary = await ReadSummaryAsync();
        await Assert.That(summary).Contains($"`{GroupId}`").And.Contains("Commit 4d733c44, started by maintainer.");
        await Assert.That(summary).Contains($"| {UploadOrder[1]} | 2.32.0-preview.1 | `{CorePackageHash}` |");
    }

    [Test]
    [Arguments("Janset.SDL2.Image", "2.8.0-preview.1")]
    [Arguments("Janset.SDL2.Image", "2.8.0-preview.2")]
    [Arguments("Janset.SDL2.Image.Native", "2.8.0-preview.1")]
    public async Task RunAsync_Should_Upload_Nothing_When_The_Feed_Holds_The_Version_Or_A_Higher_One(string packageId, string published)
    {
        _feed.GetVersionsAsync(NuGetOrg, packageId, Arg.Any<CancellationToken>()).Returns([NuGetVersion.Parse(published)]);

        var result = await RunAsync();

        await Assert.That(result.Exception).IsTypeOf<CakeException>();
        await Assert.That(result.Exception!.Message)
            .Contains($"nuget.org already holds {packageId} {published}; this run has 2.8.0-preview.1.");
        await Assert.That(_staged).IsEmpty();
    }

    [Test]
    public async Task RunAsync_Should_Upload_Nothing_When_The_Label_Is_Internal()
    {
        _world.WithTextFile(VersionsFile, FixtureLoader.Load("Versions/versions-local-suffix.json"));
        _world.WithTextFile("artifacts/packages/Janset.SDL2.Core.Native.2.32.0-local.20260421T120000.nupkg", string.Empty);
        _world.WithTextFile("artifacts/packages/Janset.SDL2.Core.2.32.0-local.20260421T120000.nupkg", string.Empty);
        _world.WithTextFile("artifacts/packages/Janset.SDL2.Core.2.32.0-local.20260421T120000.snupkg", string.Empty);

        var result = await RunAsync();

        await Assert.That(result.Exception).IsTypeOf<CakeException>();
        await Assert.That(result.Exception!.Message)
            .Contains("Janset.SDL2.Core 2.32.0-local.20260421T120000 cannot go to nuget.org: label 'local.20260421T120000' is internal.");
        await _feed.DidNotReceiveWithAnyArgs().StageAsync(default!, default!, default!, default!, default);
    }

    [Test]
    [Arguments("503")]
    [Arguments("Cancelled")]
    [Arguments("Timeout")]
    public async Task RunAsync_Should_Report_Unconfirmed_File_And_Refill_The_Same_Group(string failure, CancellationToken ct)
    {
        using var cancellation = new CancellationTokenSource();
        _world.WithCancellationToken(cancellation.Token);
        _interruptions.Enqueue(async () =>
        {
            if (failure == "Cancelled")
            {
                await cancellation.CancelAsync();
                throw new OperationCanceledException(failure, cancellation.Token);
            }

            throw failure == "Timeout" ? new TaskCanceledException(failure) : new HttpRequestException(failure);
        });

        var failed = await RunAsync();

        if (failure == "Cancelled")
        {
            await TargetCancellationAssertions.AssertCancelledAsync(failed, _world, cancellation.Token);
        }
        else
        {
            await Assert.That(failed.Exception).IsTypeOf<CakeException>();
        }

        await Assert.That(failed.Exception!.Message)
            .Contains($"did not confirm '{UploadOrder[2]}': {failure}")
            .And
            .Contains($"Confirmed uploads to staging group '{GroupId}': {UploadOrder[0]}, {UploadOrder[1]}. Nothing is public.");
        await Assert.That(_staged).IsEquivalentTo(UploadOrder[..2], CollectionOrdering.Matching);

        _world.WithCancellationToken(ct);
        var repeated = await RunAsync();

        await Assert.That(repeated.Exception).IsNull();
        await Assert.That(_staged).IsEquivalentTo(UploadOrder, CollectionOrdering.Matching);
        await _feed.Received(UploadOrder.Length).StageAsync(NuGetOrg, ApiKey, GroupId, Arg.Any<FilePath>(), ct);
    }

    [Test]
    public async Task RunAsync_Should_Never_Write_The_Key()
    {
        _interruptions.Enqueue(() => Task.FromException(new HttpRequestException("503 (Service Unavailable)")));

        var failed = await RunAsync();
        var repeated = await RunAsync();

        await Assert.That(repeated.Success).IsTrue();
        await Assert.That(_world.Log.Entries.Select(entry => entry.Message)).IsNotEmpty();
        var written = string.Join('\n', _world.Log.Entries.Select(entry => entry.Message)) + failed.Exception + await ReadSummaryAsync();
        await Assert.That(written).DoesNotContain(ApiKey);
    }

    [Test]
    public async Task RunAsync_Should_Upload_Nothing_When_The_Key_Is_Missing()
    {
        _world.Environment.SetEnvironmentVariable("NUGET_API_KEY", string.Empty);

        var result = await RunAsync();

        await Assert.That(result.Exception).IsTypeOf<CakeException>();
        await Assert.That(result.Exception!.Message).Contains("requires NUGET_API_KEY");
        await _feed.DidNotReceiveWithAnyArgs().StageAsync(default!, default!, default!, default!, default);
    }

    private Task TakeUpload(string file)
    {
        if (file == UploadOrder[2] && _interruptions.TryDequeue(out var interrupt))
        {
            return interrupt();
        }

        if (!_staged.Contains(file, StringComparer.Ordinal))
        {
            _staged.Add(file);
        }

        return Task.CompletedTask;
    }

    private async Task<string> ReadSummaryAsync()
    {
        using var reader = new StreamReader(_world.FileSystem.GetFile(SummaryFile).OpenRead());
        return await reader.ReadToEndAsync();
    }

    private Task<TargetRunResult> RunAsync(ManifestConfig? manifest = null) => new TargetTestHost<PublishPublicTask>(_world)
        .WithManifest(manifest ?? ManifestFixture.RealManifest)
        .WithServices(services => services.AddData().AddSingleton(_feed))
        .RunAsync();
}
