using System.Text.Json.Nodes;
using Build.Data.Harvest;
using Build.Data.NativePackageMetadata;
using Build.Host.Cake;
using Build.Targets.Package.Models;
using Build.Targets.Package.Services;
using Build.Tests.Fixtures;
using Cake.Core;

namespace Build.Tests.Unit.Targets.Package.Services;

public sealed class NativePackageMetadataGeneratorTests
{
    [Test]
    [Arguments("clean", false, false)]
    [Arguments("pack", false, true)]
    [Arguments("harvest", false, true)]
    [Arguments("clean", true, false)]
    [Arguments("harvest", true, null)]
    [Arguments("unknown", true, null)]
    [Arguments("commit", true, null)]
    public async Task GenerateAsync_Should_Combine_Checkout_And_Harvest_State(string change, bool release, bool? expected)
    {
        var world = FakeCakeWorld.CreateWindows();
        var paths = world.CreateBuildContext().Paths;
        var manifest = ManifestFixture.CreateTestManifestConfig();
        var family = manifest.PackageFamilies.Single(item => item.Name == "sdl2-core");
        var receipt = ManifestFixture.CoreHarvest;
        var status = receipt.Rids.Single();
        var fingerprint = status.Fingerprint! with { SourceChanged = change == "unknown" ? null : change == "harvest" };
        var commit = change == "commit" ? new string('d', 40) : fingerprint.SourceCommit;
        var source = new PackageSource(commit, change == "pack", release ? commit : null);
        var generator = new NativePackageMetadataGenerator(paths, new NativePackageMetadataRepository(world.CakeContext), new HarvestManifestRepository(world.CakeContext, paths));
        var input = receipt with { Rids = [status with { Fingerprint = fingerprint }] };
        world.WithTextFile(paths.GetHarvestLibraryManifestFile(family.LibraryRef), world.CakeContext.SerializeJson(input));
        var path = paths.GetHarvestLibraryNativeMetadataFile(family.LibraryRef);

        if (expected is null)
        {
            var error = await Assert.That(() => generator.GenerateAsync(manifest, family, "2.32.0", source)).Throws<CakeException>();
            await Assert.That(error?.Message).Contains($"{family.Name}/{status.Rid}").And.Contains(commit);
            await Assert.That(error?.Message).Contains(fingerprint.SourceCommit).And.Contains($"changed={fingerprint.SourceChanged?.ToString() ?? "unknown"}");
            await Assert.That(world.FileSystem.GetFile(path).Exists).IsFalse();
            return;
        }

        var changed = await generator.GenerateAsync(manifest, family, "2.32.0", source);
        var metadata = await world.CakeContext.ToJsonAsync<NativePackageMetadataDocument>(path);
        await Assert.That((changed, metadata.SourceChanged, metadata.JansetFamilyVersion)).IsEqualTo((expected.Value, expected.Value, "2.32.0"));
    }

    [Test]
    public async Task GenerateAsync_Should_Write_Metadata_To_Native_Metadata_Path()
    {
        const string hostTool = "vcpkg-cmake:x64-windows";
        var manifest = ManifestFixture.CreateTestManifestConfig() with { Runtimes = ManifestFixture.RealManifest.Runtimes };
        var family = manifest.PackageFamilies.Single(candidate => candidate.Name == "sdl2-core");
        var world = FakeCakeWorld.CreateWindows();
        var paths = world.CreateBuildContext().Paths;
        var receipt = ManifestFixture.CoreHarvest;
        var status = receipt.Rids.Single() with { ErrorMessage = "C:/Users/private-user/build-machine" };
        var source = status.Fingerprint ?? throw new InvalidDataException(status.Rid);
        var dependencies = new Dictionary<string, string>(StringComparer.Ordinal) { [hostTool] = new string('d', 64) };
        var windows = status with { Fingerprint = source with { Dependencies = dependencies } };
        var linux = source with { Triplet = "x64-linux-hybrid", SourceCommit = new string('c', 40), Compiler = "GNU", CompilerVersion = "14" };
        var mac = source with { Triplet = "arm64-osx-hybrid", Compiler = "AppleClang", CompilerVersion = "21.0.0.21000334" };
        var receiptPath = paths.GetHarvestLibraryManifestFile(family.LibraryRef);
        var repository = new NativePackageMetadataRepository(world.CakeContext);
        var generator = new NativePackageMetadataGenerator(paths, repository, new HarvestManifestRepository(world.CakeContext, paths));
        RidHarvestStatus Runtime(string rid, NativeFingerprint fingerprint) => status with { Rid = rid, Triplet = fingerprint.Triplet, Fingerprint = fingerprint };
        var legacy = JsonNode.Parse(world.CakeContext.SerializeJson(receipt with { Rids = [windows, Runtime("linux-x64", linux), Runtime("osx-arm64", mac)] }))!;
        legacy["rids"]![1]!["fingerprint"]!.AsObject().Remove("source_changed");
        world.WithTextFile(receiptPath, legacy.ToJsonString());

        var checkout = new PackageSource("0123456789abcdef0123456789abcdef01234567", false, null);
        await Assert.That(await generator.GenerateAsync(manifest, family, "2.32.0", checkout)).IsTrue();

        var path = paths.GetHarvestLibraryNativeMetadataFile(family.LibraryRef);
        var metadata = await world.CakeContext.ToJsonAsync<NativePackageMetadataDocument>(path);
        await Assert.That(await world.CakeContext.ReadAllTextAsync(path)).DoesNotContain("private-user");
        await Assert.That(metadata.JansetFamilyVersion).IsEqualTo("2.32.0");
        await Assert.That(metadata.FamilyIdentifier).IsEqualTo("sdl2-core");
        await Assert.That(metadata.UpstreamLibrary).IsEqualTo("sdl2");
        await Assert.That(metadata.BuildCommit).IsEqualTo("0123456789abcdef0123456789abcdef01234567");
        await Assert.That(metadata.TripletSet).IsEquivalentTo(["arm64-osx-hybrid", "x64-linux-hybrid", "x64-windows-hybrid"], TUnit.Assertions.Enums.CollectionOrdering.Matching);
        var runtimes = metadata.Runtimes ?? throw new InvalidDataException(path.FullPath);
        await Assert.That((runtimes["win-x64"].SourceCommit, runtimes["win-x64"].PackageAbi)).IsEqualTo((source.SourceCommit, source.PackageAbi));
        await Assert.That(runtimes["win-x64"].Dependencies[hostTool]).IsEqualTo(dependencies[hostTool]);
        await Assert.That((runtimes["linux-x64"].SourceCommit, runtimes["linux-x64"].CompilerVersion)).IsEqualTo((linux.SourceCommit, "14"));
        await Assert.That((runtimes["osx-arm64"].Compiler, runtimes["osx-arm64"].CompilerVersion)).IsEqualTo(("AppleClang", "21.0.0.21000334"));
        await Assert.That((await world.CakeContext.ToJsonAsync<JsonObject>(path))["source_changed"]?.ToJsonString()).IsEqualTo("true");
        await Assert.That((runtimes["win-x64"].SourceChanged, runtimes["linux-x64"].SourceChanged, runtimes["osx-arm64"].SourceChanged))
            .IsEqualTo((false, null, false));

        foreach (var (rejected, reason) in new[]
        {
            (Runtime("win-x64", source with { Compiler = "C:/Users/private-user/cl.exe" }), "Invalid compiler for SDL2/win-x64."),
            (Runtime("win-x64", source with { Dependencies = null! }), "Missing dependencies for SDL2/win-x64."), // Explicit JSON null.
            (Runtime("win-x64", source with { Links = new Dictionary<string, string>(StringComparer.Ordinal) { ["a"] = "b", ["b"] = "a" } }), "Link cycle for SDL2/win-x64."),
            (Runtime("linux-x64", linux with { Triplet = "arm64-linux-hybrid" }), "Triplet for SDL2/linux-x64.json: expected 'x64-linux-hybrid', found 'arm64-linux-hybrid'."),
        })
        {
            world.WithTextFile(receiptPath, world.CakeContext.SerializeJson(receipt with { Rids = [rejected] }));
            var error = await Assert.That(() => generator.GenerateAsync(manifest, family, "2.32.0", checkout)).Throws<CakeException>();
            await Assert.That(error?.Message).IsEqualTo(reason);
        }
    }
}
