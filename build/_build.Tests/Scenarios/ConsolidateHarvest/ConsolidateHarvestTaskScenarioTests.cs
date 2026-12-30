using System.Text.Json;
using Build.Data;
using Build.Data.Harvest;
using Build.Data.Manifest;
using Build.Host.Cake;
using Build.Targets.ConsolidateHarvest;
using Build.Targets.ConsolidateHarvest.Reporting;
using Build.Targets.ConsolidateHarvest.Services;
using Build.Tests.Fixtures;
using Cake.Core.Diagnostics;

namespace Build.Tests.Scenarios.ConsolidateHarvest;

/// <summary>
/// In-process behavior coverage for <c>ConsolidateHarvestTask</c>: exercises real task
/// orchestration against the fake Cake world. Covers precondition gates (harvest output
/// missing / empty), per-library handling (skip when no rid-status, fail-aggregate on
/// invalid JSON), the staged-replace manifest write, and the license union with divergence
/// detection. Behavior is asserted against the fake filesystem outputs (<c>harvest-manifest.json</c>,
/// <c>licenses/_consolidated/</c>) so the staged-replace contract is verified end-to-end.
/// </summary>
public sealed class ConsolidateHarvestTaskScenarioTests
{
    private const string LibraryName = "sdl2-core";
    private const string RidWindows = "win-x64";
    private const string RidLinux = "linux-x64";

    [Test]
    public async Task Constructor_Should_Throw_When_TimeProvider_Is_Null()
    {
        var world = FakeCakeWorld.CreateWindows();
        var paths = world.CreateBuildContext().Paths;

        var error = await Assert.That(() => new ConsolidateHarvestTask(
            new HarvestManifestRepository(world.CakeContext, paths), new LicenseUnionWriter(world.CakeContext, paths),
            new StagedArtifactSwapper(world.CakeContext), new ConsolidateHarvestReporter(world.AnsiConsole, world.Log),
            world.CakeContext, paths, new ManifestRepository(world.CakeContext, paths.GetManifestFile()), null!))
            .Throws<ArgumentNullException>();

        await Assert.That(error!.ParamName).IsEqualTo("timeProvider");
    }

    [Test]
    public async Task RunAsync_Should_Throw_When_Harvest_Output_Root_Is_Missing()
    {
        var world = FakeCakeWorld.CreateWindows();

        var result = await CreateHost(world).RunAsync();

        await Assert.That(result.Success).IsFalse();
        await Assert.That(result.Exception!.Message).Contains("harvest output root", StringComparison.Ordinal);
        await Assert.That(result.Exception.Message).Contains("is missing", StringComparison.Ordinal);
    }

    [Test]
    public async Task RunAsync_Should_Throw_When_Harvest_Output_Has_No_Library_Directories()
    {
        // Harvest root directory exists but contains nothing.
        var world = FakeCakeWorld.CreateWindows()
            .WithTextFile("artifacts/harvest_output/.placeholder", string.Empty);

        var result = await CreateHost(world).RunAsync();

        await Assert.That(result.Success).IsFalse();
        await Assert.That(result.Exception!.Message).Contains("contains no library directories", StringComparison.Ordinal);
    }

    [Test]
    public async Task RunAsync_Should_Skip_Library_With_No_Rid_Status_Files()
    {
        // Library dir exists but rid-status/ is empty -> repository returns null -> reporter logs
        // skip + info, no failure aggregation.
        var world = FakeCakeWorld.CreateWindows()
            .WithTextFile($"artifacts/harvest_output/{LibraryName}/.placeholder", string.Empty);

        var result = await CreateHost(world).RunAsync();

        await Assert.That(result.Success).IsTrue();
        await Assert.That(result.Log.HasMessage(LogLevel.Information, "No RID status files found")).IsTrue();
        // No manifest written because we skipped.
        var manifestRelative = $"artifacts/harvest_output/{LibraryName}/harvest-manifest.json";
        await Assert.That(world.FileExists(manifestRelative)).IsFalse();
    }

    [Test]
    public async Task RunAsync_Should_Propagate_Cancellation_Before_Reading_Receipts()
    {
        using var cancellation = new CancellationTokenSource();
        await cancellation.CancelAsync();
        var world = FakeCakeWorld.CreateWindows().WithCancellationToken(cancellation.Token);
        world.WithTextFile($"artifacts/harvest_output/{LibraryName}/rid-status/{RidWindows}.json", SuccessRidStatus(RidWindows, "x64-windows-hybrid"));

        var result = await CreateHost(world).RunAsync();

        await TargetCancellationAssertions.AssertCancelledAsync(result, world, cancellation.Token);
    }

    [Test]
    [Arguments("invalid", "unreadable or invalid", "linux-x64.json")]
    [Arguments("filename", "expected 'win-x64.json'", "linux-x64.json")]
    [Arguments("triplet", "Duplicate triplet 'x64-windows-hybrid'", RidWindows)]
    [Arguments("mapping", "linux-x64.json", "expected 'x64-linux-hybrid', found 'arm64-linux-hybrid'")]
    [Arguments("mapping-with-sibling", "linux-x64.json", "expected 'x64-linux-hybrid', found 'arm64-linux-hybrid'")]
    [Arguments("conflict", "version '2.32.9' from linux-x64, found '2.32.10'", RidWindows)]
    [Arguments("mixed", "'null'", "linux-x64.json")]
    [Arguments("multiple", "linux-x64.json", "win-x64.json")]
    public async Task RunAsync_Should_Aggregate_Failure_When_Rid_Receipt_Is_Invalid(string change, string reason, string other)
    {
        const string root = $"artifacts/harvest_output/{LibraryName}";
        const string sibling = "artifacts/harvest_output/SDL2_image";
        var windows = change == "multiple" ? FixtureLoader.Load("Harvest/rid-status-null.json") : SuccessRidStatus(RidWindows, "x64-windows-hybrid");
        var linux = change switch
        {
            "invalid" or "multiple" => FixtureLoader.Load("Harvest/rid-status-invalid.json"),
            "filename" => windows,
            "triplet" => SuccessRidStatus(RidLinux, "x64-windows-hybrid"),
            "mapping" or "mapping-with-sibling" => SuccessRidStatus(RidLinux, "arm64-linux-hybrid"),
            "conflict" => SuccessRidStatus(RidLinux, "x64-linux-hybrid").Replace("2.32.10", "2.32.9", StringComparison.Ordinal),
            "mixed" => FixtureLoader.Load("Harvest/rid-status-null.json"),
            _ => throw new ArgumentOutOfRangeException(nameof(change)),
        };
        var world = FakeCakeWorld.CreateWindows()
            .WithTextFile($"{root}/rid-status/{RidWindows}.json", windows)
            .WithTextFile($"{root}/rid-status/{RidLinux}.json", linux)
            .WithTextFile($"{root}/licenses/{RidWindows}/zlib/copyright", "new license")
            .WithTextFile($"{root}/licenses/_consolidated/zlib/copyright", "previous license")
            .WithTextFile($"{root}/harvest-manifest.json", "previous manifest");

        if (change == "mapping-with-sibling")
        {
            world
                .WithTextFile($"{sibling}/rid-status/{RidWindows}.json", SuccessRidStatus(RidWindows, "x64-windows-hybrid", "SDL2_image"))
                .WithTextFile($"{sibling}/licenses/{RidWindows}/sdl2-image/copyright", "new image license")
                .WithTextFile($"{sibling}/licenses/_consolidated/sdl2-image/copyright", "previous image license")
                .WithTextFile($"{sibling}/licenses/_consolidated.tmp/sdl2-image/copyright", "pending image license")
                .WithTextFile($"{sibling}/harvest-manifest.json", "previous image manifest")
                .WithTextFile($"{sibling}/harvest-summary.json", "previous image summary")
                .WithTextFile($"{root}/harvest-manifest.tmp.json", "pending manifest");
        }

        var result = await CreateHost(world).RunAsync();

        await Assert.That(result.Success).IsFalse();
        await Assert.That(result.Exception!.Message).Contains("ConsolidateHarvest failed for 1", StringComparison.Ordinal);
        await Assert.That(result.Exception.Message).Contains(RidLinux).And.Contains(reason).And.Contains(other);
        await Assert.That(result.Log.HasMessage(LogLevel.Error, "Failed to consolidate harvest for library")).IsTrue();

        if (change == "mapping-with-sibling")
        {
            await Assert.That(result.Log.HasMessage(LogLevel.Information, "Found 1 RID status files for library: SDL2_image")).IsTrue();
            await Assert.That(world.ReadAllText($"{sibling}/harvest-manifest.json")).IsEqualTo("previous image manifest");
            await Assert.That(world.ReadAllText($"{sibling}/harvest-summary.json")).IsEqualTo("previous image summary");
            await Assert.That(world.ReadAllText($"{sibling}/licenses/_consolidated/sdl2-image/copyright")).IsEqualTo("previous image license");
            await Assert.That(world.ReadAllText($"{sibling}/licenses/_consolidated.tmp/sdl2-image/copyright")).IsEqualTo("pending image license");
            await Assert.That(world.ReadAllText($"{root}/harvest-manifest.tmp.json")).IsEqualTo("pending manifest");
        }

        await Assert.That(result.Log.HasMessage(LogLevel.Information, "unique license entries")).IsFalse();
        await Assert.That(world.ReadAllText($"{root}/harvest-manifest.json")).IsEqualTo("previous manifest");
        await Assert.That(world.ReadAllText($"{root}/licenses/_consolidated/zlib/copyright")).IsEqualTo("previous license");
    }

    [Test]
    public async Task RunAsync_Should_Write_Manifest_With_Success_Stats_When_All_Rids_Succeed()
    {
        // Two RIDs, both successful, no divergent licenses.
        var world = FakeCakeWorld.CreateWindows()
            .WithTextFile($"artifacts/harvest_output/{LibraryName}/rid-status/{RidWindows}.json", SuccessRidStatus(RidWindows, "x64-windows-hybrid"))
            .WithTextFile($"artifacts/harvest_output/{LibraryName}/rid-status/{RidLinux}.json", SuccessRidStatus(RidLinux, "x64-linux-hybrid"));

        var result = await CreateHost(world).RunAsync();

        await Assert.That(result.Success).IsTrue();
        await Assert.That(result.Log.HasMessage(LogLevel.Information, "Harvest consolidation completed successfully")).IsTrue();

        var manifestRelative = $"artifacts/harvest_output/{LibraryName}/harvest-manifest.json";
        await Assert.That(world.FileExists(manifestRelative)).IsTrue();
        var manifest = await world.CakeContext.ToJsonAsync<HarvestManifest>(world.RepoRoot.CombineWithFilePath(manifestRelative));
        await Assert.That(manifest.LibraryName).IsEqualTo(LibraryName);
        await Assert.That(manifest.GeneratedTimestamp).IsEqualTo(ClockData.Timestamp);
        await Assert.That(manifest.Summary.TotalRids).IsEqualTo(2);
        await Assert.That(manifest.Summary.SuccessfulRids).IsEqualTo(2);
        await Assert.That(manifest.Rids.Single(item => item.Rid == RidLinux).Fingerprint!.Triplet).IsEqualTo("x64-linux-hybrid");
        await Assert.That(manifest.Summary.FailedRids).IsEqualTo(0);

        // Tmp staging files should have been swapped away — final exists, tmp does not.
        var manifestTempRelative = $"artifacts/harvest_output/{LibraryName}/harvest-manifest.tmp.json";
        await Assert.That(world.FileExists(manifestTempRelative)).IsFalse();
    }

    [Test]
    public async Task RunAsync_Should_Detect_License_Divergence_Across_Rids()
    {
        // Same package "zlib", same file "copyright", different content per RID → divergence.
        var world = FakeCakeWorld.CreateWindows()
            .WithTextFile($"artifacts/harvest_output/{LibraryName}/rid-status/{RidWindows}.json", SuccessRidStatus(RidWindows, "x64-windows-hybrid"))
            .WithTextFile($"artifacts/harvest_output/{LibraryName}/rid-status/{RidLinux}.json", SuccessRidStatus(RidLinux, "x64-linux-hybrid"))
            .WithTextFile($"artifacts/harvest_output/{LibraryName}/licenses/{RidWindows}/zlib/copyright", "windows-flavored copyright text")
            .WithTextFile($"artifacts/harvest_output/{LibraryName}/licenses/{RidLinux}/zlib/copyright", "linux-flavored copyright text");

        var result = await CreateHost(world).RunAsync();

        await Assert.That(result.Success).IsTrue();
        await Assert.That(result.Log.HasMessage(LogLevel.Warning, "License divergence detected")).IsTrue();

        var manifestRelative = $"artifacts/harvest_output/{LibraryName}/harvest-manifest.json";
        var manifest = await world.CakeContext.ToJsonAsync<HarvestManifest>(world.RepoRoot.CombineWithFilePath(manifestRelative));
        await Assert.That(manifest.Consolidation).IsNotNull();
        await Assert.That(manifest.Consolidation!.LicensesConsolidated).IsTrue();
        await Assert.That(manifest.Consolidation.DivergentLicenses.Count).IsEqualTo(1);
        await Assert.That(manifest.Consolidation.DivergentLicenses[0].Package).IsEqualTo("zlib");
        await Assert.That(manifest.Consolidation.DivergentLicenses[0].FileName).IsEqualTo("copyright");

        // Per-RID variants written under the package dir.
        await Assert.That(world.FileExists($"artifacts/harvest_output/{LibraryName}/licenses/_consolidated/zlib/copyright.{RidWindows}")).IsTrue();
        await Assert.That(world.FileExists($"artifacts/harvest_output/{LibraryName}/licenses/_consolidated/zlib/copyright.{RidLinux}")).IsTrue();
    }

    [Test]
    public async Task RunAsync_Should_Collapse_Identical_Licenses_To_Canonical_Path()
    {
        // Same content across RIDs → single canonical entry, no divergence record.
        const string sharedContent = "shared zlib copyright text";
        var world = FakeCakeWorld.CreateWindows()
            .WithTextFile($"artifacts/harvest_output/{LibraryName}/rid-status/{RidWindows}.json", SuccessRidStatus(RidWindows, "x64-windows-hybrid"))
            .WithTextFile($"artifacts/harvest_output/{LibraryName}/rid-status/{RidLinux}.json", SuccessRidStatus(RidLinux, "x64-linux-hybrid"))
            .WithTextFile($"artifacts/harvest_output/{LibraryName}/licenses/{RidWindows}/zlib/copyright", sharedContent)
            .WithTextFile($"artifacts/harvest_output/{LibraryName}/licenses/{RidLinux}/zlib/copyright", sharedContent);

        var result = await CreateHost(world).RunAsync();

        await Assert.That(result.Success).IsTrue();

        var manifestRelative = $"artifacts/harvest_output/{LibraryName}/harvest-manifest.json";
        var manifest = await world.CakeContext.ToJsonAsync<HarvestManifest>(world.RepoRoot.CombineWithFilePath(manifestRelative));
        await Assert.That(manifest.Consolidation!.DivergentLicenses.Count).IsEqualTo(0);

        // Canonical path written; per-RID variants NOT written.
        await Assert.That(world.FileExists($"artifacts/harvest_output/{LibraryName}/licenses/_consolidated/zlib/copyright")).IsTrue();
        await Assert.That(world.FileExists($"artifacts/harvest_output/{LibraryName}/licenses/_consolidated/zlib/copyright.{RidWindows}")).IsFalse();
    }

    private static string SuccessRidStatus(string rid, string triplet, string libraryName = LibraryName)
    {
        var receipt = ManifestFixture.CoreHarvest.Rids.Single();
        var status = receipt with { LibraryName = libraryName, Rid = rid, Triplet = triplet, Fingerprint = receipt.Fingerprint! with { Triplet = triplet } };
        return JsonSerializer.Serialize(status, CakeJsonExtensions.DefaultJsonOptions);
    }

    private static TargetTestHost<ConsolidateHarvestTask> CreateHost(FakeCakeWorld world)
    {
        var host = new TargetTestHost<ConsolidateHarvestTask>(world).WithManifest(ManifestFixture.RealManifest);
        return host.WithServices(services => services
            .AddData()
            .AddConsolidateHarvest());
    }
}
