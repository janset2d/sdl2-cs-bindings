using Build.Targets.GenerateBindings;
using Build.Tests.Fixtures;

namespace Build.Tests.Scenarios.GenerateBindings;

public sealed class BindingPostProcessTests
{
    [Test]
    public async Task ApplyAsync_Should_Refuse_A_Rostered_Name_That_Is_Not_Variadic()
    {
        var world = PostProcessFixture.World().WithTextFile("Janset.SDL2.Core/Generated/Compat/SDL_log.g.cs", PostProcessFixture.Source("preformattedSource"));
        var config = await PostProcessFixture.ConfigAsync(world);
        var directory = world.RepoRoot.Combine("Janset.SDL2.Core/Generated/Compat");
        var profile = ManifestFixture.RealCoreLibrary.BindingGeneration;
        var error = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            BindingPostProcess.ApplyAsync(world.CakeContext, config, profile, directory, "strip-varargs"));
        await Assert.That(error!.Message).IsEqualTo(
            "strip-varargs: preformatted_functions not found as variadics: " +
            "SDL_Log, SDL_LogCritical, SDL_LogDebug, SDL_LogError, SDL_LogInfo, SDL_LogVerbose, SDL_LogWarn.");
    }
}
