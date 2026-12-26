using Build.Data.BindingGeneration;
using Build.Data.Manifest;
using Build.Host.Cake;
using Cake.Core.IO;

namespace Build.Tests.Fixtures;

internal static class GeneratedStampWorld
{
    public static FakeCakeWorld Create(string? repoRoot = null)
    {
        var world = FakeCakeWorld.CreateLinux(repoRoot).WithManifestObject(ManifestFixture.RealManifest).WithScope("sdl2-image");
        SeedInputs(world);
        world
            .WithTextFile("vcpkg_installed/x64-linux-hybrid/include/SDL2/SDL_image.h", "image\n")
            .WithTextFile("vcpkg_installed/x64-linux-hybrid/include/SDL2/SDL.h", "umbrella\n")
            .WithTextFile("vcpkg_installed/x64-linux-hybrid/include/SDL2/SDL_config.h", "linux\n")
            .WithTextFile("vcpkg_installed/x64-linux-hybrid/include/SDL2/nested/transitive.h", "transitive\n")
            .WithTextFile("src/SDL2.Image/Generated/Modern/z.g.cs", "z\n")
            .WithTextFile("src/SDL2.Image/Generated/Compat/a.g.cs", "a\n");
        return world;
    }

    public static DirectoryPath IncludeDirectory(FakeCakeWorld world) => world.RepoRoot.Combine("vcpkg_installed/x64-linux-hybrid/include/SDL2");

    public static async Task SealAsync(FakeCakeWorld world, string family = "sdl2-image")
    {
        var context = world.CreateBuildContext();
        var configurations = new BindingGenerationConfigRepository(new ManifestRepository(context, context.Paths.GetManifestFile()));
        var profile = configurations.Load(family).Value;
        var inputs = new GeneratedStampInputs(context, context.Paths);
        var generated = await inputs.ReadGeneratedAsync(context.Paths.RepoRoot.Combine(profile.GeneratedRoot), CancellationToken.None);
        var stamp = await inputs.CaptureAsync(profile, generated, CancellationToken.None);
        stamp = await inputs.CaptureHeadersAsync(stamp, profile, IncludeDirectory(world), CancellationToken.None) ?? stamp;
        await new GeneratedStampRepository(context).SaveAsync(context.Paths.RepoRoot.Combine(profile.GeneratedRoot), stamp);
    }

    public static void SeedInputs(FakeCakeWorld world)
    {
        var inputs = CakeJsonExtensions.DeserializeJson<Dictionary<string, string>>(FixtureLoader.Load("BindingGeneration/stamp-inputs.json"))!;

        foreach (var input in inputs)
        {
            world.WithTextFile(input.Key, input.Value);
        }
    }
}
