using Build.Targets.PackageConsumerSmoke.Services;
using Build.Tests.Fixtures;
using Build.Tests.Fixtures.Builders;

namespace Build.Tests.Unit.Targets.PackageConsumerSmoke.Services;

public sealed class PreviousWaveTests
{
    [Test]
    [Arguments("Janset.SDL2.Core.Native", "[0.0.0-prior]")]
    [Arguments("Janset.SDL2.Core.Extra", "1.2.3")]
    public async Task CreateAsync_Should_Change_Only_Dependencies_In_The_Wave(string dependency, string expected)
    {
        var world = FakeCakeWorld.CreateLinux();
        var context = world.CreateBuildContext();
        var previous = context.Paths.PackageConsumerSmokeOutput.Combine("previous");
        const string id = "Janset.SDL2.Core";
        const string version = "1.2.3";
        var managed = NuspecBuilder.WithCrossFamilyDependency(id, version, dependency, version);
        var native = NuspecBuilder.WithoutDependencies(id + ".Native", version);
        world
            .WithBinaryFile(context.Paths.GetPackageOutputFile(id, version), NuspecBuilder.AsNupkgZip("managed.nuspec", managed))
            .WithBinaryFile(context.Paths.GetPackageOutputFile(id + ".Native", version), NuspecBuilder.AsNupkgZip("native.nuspec", native));

        var current = new Dictionary<string, string>(StringComparer.Ordinal) { ["sdl2-core"] = version };
        await new PreviousWave(context, context.Runtime).CreateAsync(context.Paths, previous, current);

        var copy = previous.CombineWithFilePath($"{id}.{PreviousWave.Version}.nupkg");
        await Assert.That(NuspecReader.GetDependencyVersion(world, copy, dependency)).IsEqualTo(expected);
    }
}
