using Build.Data.Harvest;
using Build.Data.NativePackageMetadata;
using Build.Host.Cake;
using Build.Targets.Package.Services;
using Build.Tests.Fixtures;
using Cake.Core;

namespace Build.Tests.Unit.Targets.Package.Services;

public sealed class NativePackageMetadataGeneratorTests
{
    [Test]
    public async Task GenerateAsync_Should_Write_Metadata_To_Native_Metadata_Path()
    {
        var manifest = ManifestFixture.CreateTestManifestConfig() with { Runtimes = ManifestFixture.RealManifest.Runtimes };
        var family = manifest.PackageFamilies.Single(candidate => candidate.Name == "sdl2-core");
        var world = FakeCakeWorld.CreateWindows();
        var paths = world.CreateBuildContext().Paths;
        var receipt = ManifestFixture.CoreHarvest;
        var status = receipt.Rids.Single() with { ErrorMessage = "C:/Users/private-user/build-machine" };
        var receiptPath = paths.GetHarvestLibraryManifestFile(family.LibraryRef);
        var linux = status with
        {
            Rid = "linux-x64",
            Triplet = "x64-linux-hybrid",
            Fingerprint = status.Fingerprint! with { Triplet = "x64-linux-hybrid", SourceCommit = new string('c', 40) },
        };
        world.WithTextFile(receiptPath, world.CakeContext.SerializeJson(receipt with { Rids = [status, linux] }));
        var repository = new NativePackageMetadataRepository(world.CakeContext);
        var generator = new NativePackageMetadataGenerator(paths, repository, new HarvestManifestRepository(world.CakeContext, paths));

        await generator.GenerateAsync(manifest, family, "2.32.0", "0123456789abcdef0123456789abcdef01234567");

        var path = paths.GetHarvestLibraryNativeMetadataFile(family.LibraryRef);
        var metadata = await world.CakeContext.ToJsonAsync<NativePackageMetadataDocument>(path);
        await Assert.That(await world.CakeContext.ReadAllTextAsync(path)).DoesNotContain("private-user");
        await Assert.That(metadata.JansetFamilyVersion).IsEqualTo("2.32.0");
        await Assert.That(metadata.FamilyIdentifier).IsEqualTo("sdl2-core");
        await Assert.That(metadata.UpstreamLibrary).IsEqualTo("sdl2");
        await Assert.That(metadata.BuildCommit).IsEqualTo("0123456789abcdef0123456789abcdef01234567");
        await Assert.That(metadata.TripletSet).IsEquivalentTo(["x64-linux-hybrid", "x64-windows-hybrid"], TUnit.Assertions.Enums.CollectionOrdering.Matching);
        await Assert.That(metadata.Runtimes!["win-x64"].SourceCommit).IsEqualTo(status.Fingerprint.SourceCommit);
        await Assert.That(metadata.Runtimes["linux-x64"].SourceCommit).IsEqualTo(linux.Fingerprint.SourceCommit);
        await Assert.That(metadata.Runtimes["win-x64"].PackageAbi).IsEqualTo(status.Fingerprint.PackageAbi);

        foreach (var (fingerprint, reason) in new[]
        {
            (status.Fingerprint with { Compiler = "C:/Users/private-user/cl.exe" }, "Invalid compiler"),
            (status.Fingerprint with { Links = new Dictionary<string, string>(StringComparer.Ordinal) { ["a"] = "b", ["b"] = "a" } }, "Link cycle"),
            (status.Fingerprint with { Dependencies = null! }, "Missing dependencies"), // An explicit JSON null in the receipt.
        })
        {
            var rejected = status with { Fingerprint = fingerprint };
            world.WithTextFile(receiptPath, world.CakeContext.SerializeJson(receipt with { Rids = [rejected] }));
            var error = await Assert.That(() => generator.GenerateAsync(manifest, family, "2.32.0", metadata.BuildCommit)).Throws<CakeException>();
            await Assert.That(error?.Message).IsEqualTo($"{reason} for SDL2/win-x64.").And.DoesNotContain("private-user");
        }
    }
}
