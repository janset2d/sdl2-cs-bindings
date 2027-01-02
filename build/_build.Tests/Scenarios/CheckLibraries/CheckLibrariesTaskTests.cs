using Build.Data;
using Build.Targets.CheckLibraries;
using Build.Tests.Fixtures;
using Build.Tests.Fixtures.Builders;
using Cake.Core;
using TUnit.Assertions.Enums;

namespace Build.Tests.Scenarios.CheckLibraries;

public sealed class CheckLibrariesTaskTests
{
    private const string Core = "src/SDL2.Core/SDL2.Core.csproj";
    private const string Image = "src/SDL2.Image/SDL2.Image.csproj";
    private static readonly string[] CoreAssets = ["lib/net472/Janset.SDL2.Core.dll", "lib/net11.0/Janset.SDL2.Core.dll"];
    private static readonly string[] ImageAssets = ["lib/net472/Janset.SDL2.Image.dll", "lib/net11.0/Janset.SDL2.Image.dll"];

    [Test]
    [Arguments(true)]
    [Arguments(false)]
    public async Task RunAsync_Should_Check_Every_Family_And_Build_X86_On_Windows_Only(bool windows)
    {
        var world = World(windows ? FakeCakeWorld.CreateWindows() : FakeCakeWorld.CreateLinux(), ImageAssets);
        var root = world.RepoRoot.FullPath;

        var result = await RunAsync(world);

        await Assert.That(result.Exception).IsNull();
        string[] everywhere =
        [
            $"build \"{root}/{Core}\" --configuration Release",
            $"pack \"{root}/{Core}\" --output \"{root}/artifacts/generated-packages/sdl2-core\" --no-build --configuration Release",
            $"build \"{root}/{Image}\" --configuration Release",
            $"pack \"{root}/{Image}\" --output \"{root}/artifacts/generated-packages/sdl2-image\" --no-build --configuration Release",
            $"build \"{root}/tests/api-snapshot/ApiSnapshot.csproj\" --configuration Release",
            $"build \"{root}/tests/layout-proof/LayoutProof.csproj\" --configuration Release",
        ];
        await Assert.That(world.ProcessInvocations.Skip(1).Select(call => call.Arguments))
            .IsEquivalentTo(windows ? [.. everywhere, X86(root, Core), X86(root, Image)] : everywhere, CollectionOrdering.Matching);
    }

    [Test]
    [Arguments("lib/net472/Janset.SDL2.Image.dll")]
    [Arguments("lib/net11.0/Janset.SDL2.Image.dll lib/net11.0/Other.dll lib/net472/Janset.SDL2.Image.dll")]
    public async Task RunAsync_Should_Name_Every_Failure_In_One_Run(string imageAssets)
    {
        ArgumentNullException.ThrowIfNull(imageAssets);
        var world = World(FakeCakeWorld.CreateWindows(), imageAssets.Split(' '));
        const string error = ".NET CLI: Process returned an error (exit code 1).";

        world
            .WithProcessResult("dotnet", $"build \"C:/repo/{Core}\" --configuration Release", exitCode: 1, stdOut: "")
            .WithProcessResult("dotnet", X86("C:/repo", Image), exitCode: 1, stdOut: "");

        var result = await RunAsync(world);

        await Assert.That(result.Exception).IsTypeOf<CakeException>();
        await Assert.That(result.Exception!.Message).IsEqualTo(
            $"sdl2-core: {error}\nsdl2-image: the package holds '{imageAssets}', " +
            $"expected 'lib/net11.0/Janset.SDL2.Image.dll lib/net472/Janset.SDL2.Image.dll'.\nsdl2-image net472 x86: {error}");
    }

    [Test]
    public async Task RunAsync_Should_Name_A_Family_Whose_Package_Is_Unreadable_Or_Missing()
    {
        var world = World(FakeCakeWorld.CreateLinux(), ImageAssets)
            .WithProcessSideEffect("dotnet", current => current.WithTextFile("artifacts/generated-packages/sdl2-core/sdl2-core.nupkg", "no archive"));

        var result = await RunAsync(world);

        await Assert.That(result.Exception).IsTypeOf<CakeException>();
        await Assert.That(result.Exception!.Message).StartsWith("sdl2-core: ").And.EndsWith("\nsdl2-image: the pack wrote 0 packages, expected one.");
    }

    [Test]
    public async Task RunAsync_Should_Refuse_A_Manifest_Without_Families()
    {
        var world = FakeCakeWorld.CreateLinux().WithManifestObject(ManifestFixture.CreateTestManifestConfig() with { PackageFamilies = [] });

        var result = await RunAsync(world);

        await Assert.That(result.Exception?.Message).IsEqualTo("CheckLibraries has nothing to check: manifest.json package_families[] is empty.");
    }

    private static string X86(string root, string project) => $"build \"{root}/{project}\" --framework net472 --configuration Release /property:Platform=x86";

    private static FakeCakeWorld World(FakeCakeWorld world, string[] imageAssets) => world
        .WithManifestObject(ManifestFixture.CreateTestManifestConfig())
        .WithToolPath("dotnet", "/bin/dotnet")
        .WithProcessResult("dotnet", 0, "net472;net11.0")
        .WithProcessSideEffect("dotnet", current =>
        {
            var arguments = current.ProcessInvocations[^1].Arguments;
            var (family, assets) = arguments.Contains("sdl2-core", StringComparison.Ordinal) ? ("sdl2-core", CoreAssets) : ("sdl2-image", imageAssets);

            if (arguments.StartsWith("pack ", StringComparison.Ordinal))
            {
                var package = current.RepoRoot.CombineWithFilePath($"artifacts/generated-packages/{family}/{family}.nupkg");
                NuspecBuilder.SeedEntries(current, package, assets.Append("README.md").Select(asset => (asset, "")));
            }
        });

    private static Task<TargetRunResult> RunAsync(FakeCakeWorld world) =>
        new TargetTestHost<CheckLibrariesTask>(world).WithServices(services => services.AddData()).RunAsync();
}
