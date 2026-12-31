using System.Text.Json;
using Build.Data.Harvest;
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

        await AssertFailureAsync("metadata file cannot be validated");
    }

    [Test]
    public async Task ValidateAsync_Should_Fail_When_Metadata_Entry_Missing_From_Nupkg()
    {
        NuspecBuilder.SeedEntries(_world, PackagePath, [("package.nuspec", "<package />")]);
        // No janset-native-metadata.json.

        await AssertFailureAsync("does not contain root metadata file");
    }

    [Test]
    [Arguments("janset-native-metadata.json")]
    [Arguments("JANSET-NATIVE-METADATA.JSON")]
    public async Task ValidateAsync_Should_Reject_Duplicate_Root_Metadata_Entries(string second)
    {
        var json = JsonSerializer.Serialize(ConsistentMetadata(_manifest, Family, ExpectedFamilyVersion, ExpectedCommit));
        NuspecBuilder.SeedEntries(_world, PackagePath, [("janset-native-metadata.json", json), (second, json)]);

        await AssertFailureAsync("duplicate root metadata");
    }

    [Test]
    [Arguments(null)]
    [Arguments(" ")]
    [Arguments("x64-windows-hybrid")]
    public async Task ValidateAsync_Should_Reject_Extra_Triplets(string? extra)
    {
        var json = JsonSerializer.SerializeToNode(ConsistentMetadata(_manifest, Family, ExpectedFamilyVersion, ExpectedCommit))!;
        json["triplet_set"]!.AsArray().Add(extra);
        NuspecBuilder.SeedEntries(_world, PackagePath, [("janset-native-metadata.json", json.ToJsonString())]);

        await AssertFailureAsync("triplet_set");
    }

    [Test]
    public async Task ValidateAsync_Should_Fail_When_Metadata_Json_Is_Invalid()
    {
        NuspecBuilder.SeedEntries(_world, PackagePath, [("janset-native-metadata.json", FixtureLoader.Load("NativePackageMetadata/native-metadata-invalid.json"))]);

        await AssertFailureAsync("not valid JSON");
    }

    [Test]
    [Arguments("janset_family_version", "C:/Users/private-key/root")]
    [Arguments("compiler", "compiler_path")]
    [Arguments("sha512", "file_path")]
    [Arguments("compiler", "compiler")]
    [Arguments("win-x64", "win-x64")]
    public async Task ValidateAsync_Should_Reject_Extra_Or_Repeated_Members_Without_Disclosing_Paths(string before, string member)
    {
        var metadata = ConsistentMetadata(_manifest, Family, ExpectedFamilyVersion, ExpectedCommit);
        var json = JsonSerializer.Serialize(metadata);
        var runtime = metadata.Runtimes?["win-x64"];
        var text = member == "compiler" ? runtime?.Compiler : "C:/Users/private-value/cl.exe";
        var value = member == "win-x64" ? JsonSerializer.Serialize(runtime) : JsonSerializer.Serialize(text);
        // Insert in the text so both copies survive. Parse before packing to rule out a syntax error.
        var offset = json.IndexOf($"\"{before}\":", StringComparison.Ordinal);
        using var input = JsonDocument.Parse(json.Insert(offset, $"\"{member}\":{value},"));
        NuspecBuilder.SeedEntries(_world, PackagePath, [("janset-native-metadata.json", input.RootElement.GetRawText())]);

        var result = await ValidateAsync();

        await Assert.That(result?.Code).IsEqualTo("G55");
        await Assert.That(result?.Message).Contains(PackagePath.GetFilename().FullPath).And.Contains("janset-native-metadata.json").And.Contains("schema");
        await Assert.That(result?.Message).DoesNotContain("private-").And.DoesNotContain("C:/Users/");
    }

    [Test]
    public async Task ValidateAsync_Should_Fail_When_Family_Version_Mismatches_Expected()
    {
        SeedNupkg(ConsistentMetadata(_manifest, Family, "9.9.9", ExpectedCommit));

        await AssertFailureAsync("janset_family_version expected '2.32.0' actual '9.9.9'");
    }

    [Test]
    public async Task ValidateAsync_Should_Fail_When_Build_Commit_Mismatches_Expected()
    {
        SeedNupkg(ConsistentMetadata(_manifest, Family, ExpectedFamilyVersion, "deadbeefdeadbeefdeadbeefdeadbeefdeadbeef"));

        var result = await ValidateAsync();

        await Assert.That(result).IsNotNull();
        await Assert.That(result!.Message).Contains("build_commit expected");
    }

    [Test]
    [Arguments("missing", "runtime fingerprints differ")]
    [Arguments("null-files", "Null files for win-x64")]
    [Arguments("null-links", "Null links for win-x64")]
    [Arguments("files", "Null file for win-x64")]
    [Arguments("links", "Null link target for win-x64")]
    public async Task ValidateAsync_Should_Aggregate_Multiple_Mismatches_In_One_Check(string field, string reason)
    {
        var library = _manifest.CoreLibrary;
        var source = ManifestFixture.CoreHarvest.Rids.Single().Fingerprint ?? throw new InvalidDataException("Missing Core fingerprint.");
        // The packed JSON can contain nulls for both collections and their elements.
        var packed = field switch
        {
            "missing" => null,
            "null-files" => source with { Files = null! },
            "null-links" => source with { Links = null! },
            "files" => source with { Files = [null!] },
            "links" => source with { Links = new Dictionary<string, string>(StringComparer.Ordinal) { ["C:/Users/private-key/link"] = null! } },
            _ => throw new ArgumentOutOfRangeException(nameof(field)),
        };
        var driftedMetadata = new NativePackageMetadataDocument
        {
            JansetFamilyVersion = "9.9.9",                       // mismatch
            FamilyIdentifier = "sdl2-bogus",                     // mismatch
            UpstreamLibrary = "wrong-vcpkg-name",                // mismatch
            UpstreamVersion = library.VcpkgVersion,
            VcpkgPortVersion = library.VcpkgPortVersion,
            TripletSet = [.. _manifest.Runtimes.Select(r => r.Triplet)],
            Runtimes = packed is null ? null : new Dictionary<string, NativeFingerprint>(StringComparer.Ordinal) { ["win-x64"] = packed },
            BuildCommit = ExpectedCommit,
        };
        SeedNupkg(driftedMetadata);

        var result = await ValidateAsync();

        await Assert.That(result).IsNotNull();
        await Assert.That(result!.Message).Contains("janset_family_version");
        await Assert.That(result.Message).Contains("family_identifier");
        await Assert.That(result.Message).Contains("upstream_library");
        await Assert.That(result.Code).IsEqualTo("G55");
        await Assert.That(result.Message).Contains(reason).And.DoesNotContain("private-key").And.DoesNotContain("C:/Users/");
    }

    private async Task AssertFailureAsync(string expectedMessage)
    {
        var result = await ValidateAsync();

        await Assert.That(result).IsNotNull();
        await Assert.That(result!.Code).IsEqualTo("G55");
        await Assert.That(result.Message).Contains(expectedMessage);
    }

    private Task<ValidationCheck?> ValidateAsync() =>
        new NativePackageMetadataValidator(new NativePackageMetadataRepository(_world.CakeContext), _world.CakeContext)
            .ValidateAsync(Family, PackagePath, ExpectedFamilyVersion, ExpectedCommit, _manifest, ManifestFixture.CoreHarvest, expectedSourceChanged: false);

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
