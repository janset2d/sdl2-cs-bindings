using Build.Tests.Fixtures;
using Build.Tests.Fixtures.RepositoryGates;
using Build.Validation.Packaging;

namespace Build.Tests.Integration.RepositoryGates;

/// <summary>Packing repairs the version table in its own copy of the README. This holds the committed one, which people read on GitHub.</summary>
[GitWorkTreeOnly]
public sealed class ReadmeMappingGateTests
{
    [Test]
    public async Task Readme_Should_Show_The_Versions_Of_The_Manifest()
    {
        var manifest = ManifestFixture.RealManifest;
        var world = FakeCakeWorld.CreateLinux().WithTextFile("README.md", RepositoryFiles.ReadText("README.md")!);

        var check = new ReadmeMappingTableValidator(world.FileSystem)
            .Validate(manifest.PackageFamilies[0], world.RepoRoot.CombineWithFilePath("README.md"), manifest);

        await Assert.That(check?.Message).IsNull();
    }
}
