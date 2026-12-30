using Build.Data.Manifest;
using Build.Data.Manifest.Models;
using Build.Host;
using Build.Host.Runtime;
using Build.Tests.Fixtures;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;

namespace Build.Tests.Unit.Host;

public sealed class ServiceCollectionExtensionsTests
{
    [Test]
    public async Task AddHostBuildingBlocks_Should_Name_The_Unknown_Runtime_And_The_Known_Ones()
    {
        var world = FakeCakeWorld.CreateWindows();
        var services = CreateServices(world);
        var repository = Substitute.For<IManifestRepository>();
        repository.Load().Returns(ManifestFixture.CreateTestManifestConfig());
        services.AddHostBuildingBlocks(CreateParsedArguments("win-typo"), world.RepoRoot);
        services.AddSingleton(repository);
        using var provider = services.BuildServiceProvider();

        var error = await Assert.That(() => provider.GetRequiredService<IRuntimeProfile>()).Throws<InvalidOperationException>();

        await Assert.That(error!.Message).IsEqualTo("Unknown runtime 'win-typo'. Known runtimes: win-x64.");
    }

    [Test]
    public async Task AddHostBuildingBlocks_Should_Load_RuntimeProfile_Manifest_Through_Repository()
    {
        var world = FakeCakeWorld.CreateWindows()
            .WithTextFile("build/manifest.json", "not valid json");
        var manifest = ManifestFixture.CreateTestManifestConfig();
        var repository = Substitute.For<IManifestRepository>();
        repository.Load().Returns(manifest);
        var services = CreateServices(world);

        services.AddHostBuildingBlocks(CreateParsedArguments(), world.RepoRoot);
        services.AddSingleton(repository);

        using var provider = services.BuildServiceProvider();
        var resolved = provider.GetRequiredService<IRuntimeProfile>();

        await Assert.That(resolved.Rid).IsEqualTo("win-x64");
        repository.Received(1).Load();
    }

    [Test]
    public async Task AddHostBuildingBlocks_Should_Not_Register_Derived_Manifest_Projection_Config()
    {
        var world = FakeCakeWorld.CreateWindows();
        var services = CreateServices(world);

        services.AddHostBuildingBlocks(CreateParsedArguments(), world.RepoRoot);

        using var provider = services.BuildServiceProvider();

        await Assert.That(provider.GetService<RuntimeConfig>()).IsNull();
        await Assert.That(provider.GetService<SystemArtefactsConfig>()).IsNull();
        await Assert.That(provider.GetService<ManifestConfig>()).IsNull();
    }

    private static ServiceCollection CreateServices(FakeCakeWorld world)
    {
        var services = new ServiceCollection();
        services.AddSingleton(world.CakeContext);
        services.AddSingleton(world.CakeContext.Log);
        services.AddSingleton(world.CakeContext.Environment);
        services.AddSingleton(world.CakeContext.FileSystem);
        return services;
    }

    private static ParsedArguments CreateParsedArguments(string rid = "win-x64") => new(
        RepoRoot: null,
        Config: "Release",
        VcpkgDir: null,
        VcpkgInstalledDir: null,
        Library: [],
        Rid: rid,
        Dll: [],
        Suffix: null,
        Scope: [],
        ExplicitVersion: [],
        ExplicitVersions: null,
        VersionsFile: null);
}
