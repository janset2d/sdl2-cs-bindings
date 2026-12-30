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
        world.WithTextFile(receiptPath, world.CakeContext.SerializeJson(receipt with { Rids = [windows, Runtime("linux-x64", linux), Runtime("osx-arm64", mac)] }));

        await generator.GenerateAsync(manifest, family, "2.32.0", "0123456789abcdef0123456789abcdef01234567");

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

        foreach (var (rejected, reason) in new[]
        {
            (Runtime("win-x64", source with { Compiler = "C:/Users/private-user/cl.exe" }), "Invalid compiler for SDL2/win-x64."),
            (Runtime("win-x64", source with { Dependencies = null! }), "Missing dependencies for SDL2/win-x64."), // Explicit JSON null.
            (Runtime("win-x64", source with { Links = new Dictionary<string, string>(StringComparer.Ordinal) { ["a"] = "b", ["b"] = "a" } }), "Link cycle for SDL2/win-x64."),
            (Runtime("linux-x64", linux with { Triplet = "arm64-linux-hybrid" }), "Triplet for SDL2/linux-x64.json: expected 'x64-linux-hybrid', found 'arm64-linux-hybrid'."),
        })
        {
            world.WithTextFile(receiptPath, world.CakeContext.SerializeJson(receipt with { Rids = [rejected] }));
            var error = await Assert.That(() => generator.GenerateAsync(manifest, family, "2.32.0", metadata.BuildCommit)).Throws<CakeException>();
            await Assert.That(error?.Message).IsEqualTo(reason);
        }
    }
}
