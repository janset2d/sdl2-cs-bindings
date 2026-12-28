using System.Diagnostics;
using Janset.SDL2.AbiTests.Infrastructure.Classification;
using Janset.SDL2.Gfx;
using Janset.SDL2.Image;
using Janset.SDL2.Mixer;
using Janset.SDL2.Net;
using Janset.SDL2.Ttf;

namespace Janset.SDL2.AbiTests;

public sealed class LoadedLibraryAbiTests
{
    /// <summary>A system can have an SDL of its own. The suite proves something about ours only when ours is loaded.</summary>
    [Test]
    [Category(AbiCategories.Mechanical)]
    public async Task Every_SDL_Library_Should_Come_From_The_Package()
    {
        Skip.When(OperatingSystem.IsMacOS(), ".NET lists only the program itself among the modules of a process on macOS.");
        SDL.SDL_GetVersion(out _);
        SDL2_gfx.gfxPrimitivesSetFontRotation(0);
        _ = (SDL_image.IMG_Linked_Version(), SDL_mixer.Mix_Linked_Version(), SDL_ttf.TTF_Linked_Version(), SDL_net.SDLNet_Linked_Version());
        using var process = Process.GetCurrentProcess();
        var libraries = process.Modules
            .Cast<ProcessModule>()
            .Select(module => module.FileName)
            .Where(path => Path.GetFileName(path) is { } name && (name.StartsWith("SDL2", StringComparison.Ordinal) || name.StartsWith("libSDL2", StringComparison.Ordinal)))
            .ToArray();
        var foreign = libraries.Where(path => !path.StartsWith(AppContext.BaseDirectory, StringComparison.OrdinalIgnoreCase));

        await Assert.That(libraries).Count().IsEqualTo(6);
        await Assert.That(foreign).IsEmpty();
    }
}
