using System.Text.Json;
using Build.Data.Manifest.Models;
using Build.Tests.Fixtures;
using Build.Tests.Fixtures.RepositoryGates;
using Build.Validation.Manifest;
using Build.Validation.Models;

namespace Build.Tests.Integration.RepositoryGates;

/// <summary>PreFlightCheck compares the two files only in a release run and in ci-sim. This compares the committed ones in every pull request.</summary>
[GitWorkTreeOnly]
public sealed class NativeVersionGateTests
{
    [Test]
    public async Task Manifest_Should_Name_The_Versions_That_Vcpkg_Builds()
    {
        var manifest = JsonSerializer.Deserialize<ManifestConfig>(RepositoryFiles.ReadText("build/manifest.json")!)!;
        var vcpkgManifest = JsonSerializer.Deserialize<VcpkgManifest>(RepositoryFiles.ReadText("vcpkg.json")!)!;

        var validation = new VersionConsistencyValidator().Validate(manifest, vcpkgManifest);
        var differences = validation.Checks.Where(check => check.Status != LibraryVersionCheckStatus.Match);

        await Assert.That(string.Join('\n', differences)).IsEqualTo(string.Empty);
    }
}
