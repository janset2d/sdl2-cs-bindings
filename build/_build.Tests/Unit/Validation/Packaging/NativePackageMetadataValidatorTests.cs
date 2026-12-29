using System.Text.Json;
using Build.Data.Manifest.Models;
using Build.Data.NativePackageMetadata;
using Build.Host.Cake;
using Build.Results;
using Build.Tests.Fixtures;
using Build.Tests.Fixtures.Builders;
using Build.Validation.Packaging;
using Cake.Core.IO;

namespace Build.Tests.Unit.Validation.Packaging;

/// <summary>
/// Solitary unit tests for <see cref="NativePackageMetadataValidator"/> — exercise the
/// validator directly against a Cake <c>FakeFileSystem</c> (the standard boundary fake)
/// without routing through <see cref="PackageOutputValidator"/>. The sociable side
/// (consumer wires the real instance) is covered by
/// <c>PackageOutputValidatorTests.Validate_Should_*</c>.
/// </summary>
public sealed class NativePackageMetadataValidatorTests
{
    private const string ExpectedFamilyVersion = "2.32.0";
    private const string ExpectedCommit = "0123456789abcdef0123456789abcdef01234567";

    private readonly FakeCakeWorld _world = FakeCakeWorld.CreateWindows();
    private readonly ManifestConfig _manifest = ManifestFixture.CreateTestManifestConfig();
    private PackageFamilyConfig Family => _manifest.PackageFamilies.Single(f => f.Name == "sdl2-core");
    private FilePath PackagePath => _world.CreateBuildContext().Paths.GetPackageOutputFile("Janset.SDL2.Core.Native", ExpectedFamilyVersion);

    [Test]
    public async Task ValidateAsync_Should_Return_Null_When_Metadata_Matches_Manifest()
    {
        SeedNupkg(ConsistentMetadata(_manifest, Family, ExpectedFamilyVersion, ExpectedCommit));

        var result = await ValidateAsync();

        await Assert.That(result).IsNull();
    }

    [Test]
    public async Task ValidateAsync_Should_Fail_When_Native_Package_Is_Missing()
    {
        // No nupkg seeded.

        var result = await ValidateAsync();

        await Assert.That(result).IsNotNull();
        await Assert.That(result!.Code).IsEqualTo("G55");
        await Assert.That(result.Message).Contains("metadata file cannot be validated");
    }

    [Test]
    public async Task ValidateAsync_Should_Fail_When_Metadata_Entry_Missing_From_Nupkg()
    {
        NuspecBuilder.SeedEntries(_world, PackagePath, [("package.nuspec", "<package />")]);
        // No janset-native-metadata.json.

        var result = await ValidateAsync();

        await Assert.That(result).IsNotNull();
        await Assert.That(result!.Code).IsEqualTo("G55");
        await Assert.That(result.Message).Contains("does not contain root metadata file");
    }

    [Test]
    public async Task ValidateAsync_Should_Fail_When_Metadata_Json_Is_Invalid()
    {
        NuspecBuilder.SeedEntries(_world, PackagePath, [("janset-native-metadata.json", FixtureLoader.Load("NativePackageMetadata/native-metadata-invalid.json"))]);

        var result = await ValidateAsync();

        await Assert.That(result).IsNotNull();
        await Assert.That(result!.Code).IsEqualTo("G55");
        await Assert.That(result.Message).Contains("not valid JSON");
    }

    [Test]
    public async Task ValidateAsync_Should_Fail_When_Family_Version_Mismatches_Expected()
    {
        var driftedMetadata = ConsistentMetadata(_manifest, Family, "9.9.9", ExpectedCommit);
        SeedNupkg(driftedMetadata);

        var result = await ValidateAsync();

        await Assert.That(result).IsNotNull();
        await Assert.That(result!.Code).IsEqualTo("G55");
        await Assert.That(result.Message).Contains("janset_family_version expected '2.32.0' actual '9.9.9'");
    }

    [Test]
    public async Task ValidateAsync_Should_Fail_When_Build_Commit_Mismatches_Expected()
    {
        var driftedMetadata = ConsistentMetadata(_manifest, Family, ExpectedFamilyVersion, "deadbeefdeadbeefdeadbeefdeadbeefdeadbeef");
        SeedNupkg(driftedMetadata);

        var result = await ValidateAsync();

        await Assert.That(result).IsNotNull();
        await Assert.That(result!.Message).Contains("build_commit expected");
    }

    [Test]
    public async Task ValidateAsync_Should_Aggregate_Multiple_Mismatches_In_One_Check()
    {
        var library = _manifest.CoreLibrary;
        var driftedMetadata = new NativePackageMetadataDocument
        {
            JansetFamilyVersion = "9.9.9",                       // mismatch
            FamilyIdentifier = "sdl2-bogus",                     // mismatch
            UpstreamLibrary = "wrong-vcpkg-name",                // mismatch
            UpstreamVersion = library.VcpkgVersion,
            VcpkgPortVersion = library.VcpkgPortVersion,
            TripletSet = [.. _manifest.Runtimes.Select(r => r.Triplet)],
            BuildCommit = ExpectedCommit,
        };
        SeedNupkg(driftedMetadata);

        var result = await ValidateAsync();

        await Assert.That(result).IsNotNull();
        await Assert.That(result!.Message).Contains("janset_family_version");
        await Assert.That(result.Message).Contains("family_identifier");
        await Assert.That(result.Message).Contains("upstream_library");
    }

    private Task<ValidationCheck?> ValidateAsync()
    {
        var validator = new NativePackageMetadataValidator(new NativePackageMetadataRepository(_world.CakeContext), _world.CakeContext);
        return validator.ValidateAsync(Family, PackagePath, ExpectedFamilyVersion, ExpectedCommit, _manifest, ManifestFixture.CoreHarvest);
    }

    private static NativePackageMetadataDocument ConsistentMetadata(
        ManifestConfig manifest,
        PackageFamilyConfig family,
        string familyVersion,
        string commit)
    {
        var library = manifest.LibraryManifests.Single(l => string.Equals(l.Name, family.LibraryRef, StringComparison.OrdinalIgnoreCase));
        return new NativePackageMetadataDocument
        {
            JansetFamilyVersion = familyVersion,
            FamilyIdentifier = family.Name,
            UpstreamLibrary = library.VcpkgName,
            UpstreamVersion = library.VcpkgVersion,
            VcpkgPortVersion = library.VcpkgPortVersion,
            TripletSet = [.. manifest.Runtimes
                .Select(r => r.Triplet)
                .Where(t => !string.IsNullOrWhiteSpace(t))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(t => t, StringComparer.OrdinalIgnoreCase)],
            Runtimes = ManifestFixture.CoreHarvest.Rids.ToDictionary(item => item.Rid, item => item.Fingerprint!, StringComparer.Ordinal),
            BuildCommit = commit,
        };
    }

    private void SeedNupkg(NativePackageMetadataDocument metadata)
    {
        NuspecBuilder.SeedEntries(_world, PackagePath,
        [
            ("janset-native-metadata.json", JsonSerializer.Serialize(metadata, CakeJsonExtensions.DefaultJsonOptions)),
            ("package.nuspec", "<package />"),
        ]);
    }
}
