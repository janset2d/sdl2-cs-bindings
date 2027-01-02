using Build.Host.Runtime;
using Build.Targets.GenerateBindings.Oracle;
using Build.Tests.Fixtures;
using Build.Validation.Harvesting;

namespace Build.Tests.Unit.Validation.Harvesting;

public sealed class LibraryExportPolicyTests
{
    [Test]
    [Arguments("SDL_Init SDL_InitSubSystem SDL_DYNAPI_entry", "")]
    [Arguments("SDL_Init SDL_InitSubSystem FT_Init_FreeType", "SDL2.so shows 'FT_Init_FreeType', which is no function of SDL2.")]
    [Arguments("SDL_Init", "SDL2.so has no 'SDL_InitSubSystem', which src/Generated/Modern/SDL.g.cs imports.")]
    [Arguments("SDL_Init SDL_InitSubSystem SDL_InitPtr", "'SDL_InitPtr' in src/Generated/Modern/SDL.g.cs calls 'SDL_Init', not 'SDL_InitPtr'.")]
    [Arguments("", "SDL2.so: read 0 exports and 3 imports of SDL2, so nothing was compared.")]
    public async Task Check_Should_Name_Each_Difference(string exports, string expected)
    {
        ArgumentNullException.ThrowIfNull(exports);
        var report = Check("src/Generated/Modern/SDL.g.cs", exports);

        await Assert.That(string.Join('\n', report)).IsEqualTo(expected);
    }

    [Test]
    [Arguments(RuntimeFamily.Windows, "WindowsDesktop")]
    [Arguments(RuntimeFamily.Linux, "Linux")]
    [Arguments(RuntimeFamily.OSX, "MacOS")]
    public async Task Check_Should_Ask_Only_For_The_Functions_Of_Its_System(RuntimeFamily system, string folder)
    {
        await Assert.That(Check($"src/Generated/Modern/Platforms/{folder}/SDL.g.cs", "SDL_Quit", system)).Count().IsEqualTo(2);
        await Assert.That(Check("src/Generated/Modern/Platforms/Android/SDL.g.cs", "SDL_Quit", system)).IsEmpty();
    }

    private static IEnumerable<string> Check(string path, string exports, RuntimeFamily system = RuntimeFamily.Linux)
    {
        var imports = CSharpEvidenceExtractor.Extract(path, FixtureLoader.Load("NativeTools/imports.txt"), []).Functions;

        return LibraryExportPolicy
            .Check(ManifestFixture.CreateTestCoreLibrary(), system, "SDL2.so", exports.Split(' ', StringSplitOptions.RemoveEmptyEntries), imports)
            .Errors
            .Select(error => error.Message);
    }
}
