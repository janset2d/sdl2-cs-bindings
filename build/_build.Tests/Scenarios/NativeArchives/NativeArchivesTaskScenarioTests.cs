using System.Formats.Tar;
using System.IO.Compression;
using System.Text.Json.Nodes;
using Build.Data;
using Build.Data.Harvest;
using Build.Host.Cake;
using Build.Targets.NativeArchives;
using Build.Tests.Fixtures;
using Build.Tests.Fixtures.Builders;
using Cake.Core.IO;
using TUnit.Assertions.Enums;

namespace Build.Tests.Scenarios.NativeArchives;

public sealed class NativeArchivesTaskScenarioTests
{
    private readonly FakeCakeWorld _world = FakeCakeWorld.CreateWindows()
        .WithVersionsFile("versions.json")
        .WithTextFile("versions.json", FixtureLoader.Load("Versions/versions-single-family.json"));

    [Test]
    public async Task RunAsync_Should_Write_The_Installed_Libraries_With_Their_Links_And_Licenses()
    {
        var windows = ManifestFixture.CoreHarvest.Rids.Single().Fingerprint!;
        var linux = windows with
        {
            Files = [new NativeFile("libSDL2-2.0.so.0.3200.10", "libSDL2-2.0.so.0", "library", windows.Files[0].Sha512)],
            Links = new Dictionary<string, string>(StringComparer.Ordinal) { ["libSDL2.so"] = "libSDL2-2.0.so.0", ["libSDL2-2.0.so.0"] = "libSDL2-2.0.so.0.3200.10" },
        };
        var runtimes = new Dictionary<string, NativeFingerprint>(StringComparer.Ordinal) { ["linux-x64"] = linux, ["win-x64"] = windows };
        var metadata = JsonNode.Parse(FixtureLoader.Load("NativePackageMetadata/native-metadata-valid.json"))!;
        metadata["runtimes"] = JsonNode.Parse(_world.CakeContext.SerializeJson(runtimes));
        NuspecBuilder.SeedEntries(_world, _world.RepoRoot.CombineWithFilePath("artifacts/packages/Janset.SDL2.Core.Native.2.32.0.nupkg"),
        [
            ("janset-native-metadata.json", metadata.ToJsonString()), ("LICENSE", "license"),
            ("runtimes/linux-x64/native/libSDL2-2.0.so.0", "linux library"), ("runtimes/win-x64/native/SDL2.dll", "windows library"),
            ("licenses/sdl2/copyright", "sdl"), ("licenses/yuv2rgb/copyright.linux-x64", "linux text"), ("licenses/yuv2rgb/copyright.win-x64", "windows text"),
        ]);

        var result = await new TargetTestHost<NativeArchivesTask>(_world)
            .WithManifest(ManifestFixture.CreateTestManifestConfig())
            .WithServices(services => services.AddData())
            .RunAsync();

        await Assert.That(result.Exception).IsNull();
        await AssertArchiveAsync("SDL2-2.32.10-linux-x64", ".tar.gz",
        [
            "libSDL2-2.0.so.0.3200.10 = linux library", "licenses/sdl2/copyright = sdl", "licenses/yuv2rgb/copyright = linux text", "licenses/LICENSE.janset = license",
            "libSDL2.so -> libSDL2-2.0.so.0", "libSDL2-2.0.so.0 -> libSDL2-2.0.so.0.3200.10",
        ]);
        await AssertArchiveAsync("SDL2-2.32.10-win-x64", ".zip",
            ["SDL2.dll = windows library", "licenses/sdl2/copyright = sdl", "licenses/yuv2rgb/copyright = windows text", "licenses/LICENSE.janset = license"]);
    }

    private async Task AssertArchiveAsync(string folder, string extension, string[] expected)
    {
        var found = new List<string>();
        await using var stream = _world.FileSystem.GetFile(_world.RepoRoot.CombineWithFilePath($"artifacts/native-archives/{folder}{extension}")).OpenRead();

        if (extension == ".zip")
        {
            await using var zip = new ZipArchive(stream, ZipArchiveMode.Read);

            foreach (var entry in zip.Entries)
            {
                using var content = new StreamReader(await entry.OpenAsync());
                found.Add($"{entry.FullName} = {await content.ReadToEndAsync()}");
            }
        }
        else
        {
            await using var gzip = new GZipStream(stream, CompressionMode.Decompress);
            await using var tar = new TarReader(gzip);

            while (await tar.GetNextEntryAsync() is { } entry)
            {
                using var content = new StreamReader(entry.DataStream ?? Stream.Null);
                found.Add(entry.EntryType == TarEntryType.SymbolicLink ? $"{entry.Name} -> {entry.LinkName}" : $"{entry.Name} = {await content.ReadToEndAsync()}");
            }
        }

        var readme = found.Single(item => item.StartsWith($"{folder}/README.txt", StringComparison.Ordinal));
        await Assert.That(found.Where(item => item != readme)).IsEquivalentTo(expected.Select(item => $"{folder}/{item}"), CollectionOrdering.Matching);
    }
}
