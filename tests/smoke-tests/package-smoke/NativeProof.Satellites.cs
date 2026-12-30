using Janset.SDL2.Gfx;
using Janset.SDL2.Image;
using Janset.SDL2.Mixer;
using Janset.SDL2.Net;
using Janset.SDL2.Ttf;

namespace Janset.SDL2;

internal static partial class NativeProof
{
    internal static async Task<string[]> VerifyAsync(string? feed = null)
    {
        using var packages = new StreamReader(typeof(NativeProof).Assembly.GetManifestResourceStream("NativePackages")!);
        var paths = (await packages.ReadToEndAsync()).Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries);
        return await VerifyAsync(feed is null ? paths : paths.Select(path => Path.Combine(feed, Path.GetFileName(path.Replace('\\', '/')))).ToArray());
    }

    internal static async Task<string[]> VerifyAsync(string[] packages)
    {
        CheckErrors();
        return await CompareAsync(packages);
    }

    private static void CheckErrors()
    {
        const string missing = "janset-missing/input";

        // In a program that has called nothing before, this satellite brings Core in. Core's own import must then find the same copy.
        SDL_image.IMG_Load(missing);
        CheckError("Image", () => SDL_image.IMG_Load(missing));
        CheckError("Mixer", () => SDL_mixer.Mix_LoadWAV(missing));
        CheckError("Ttf", () => SDL_ttf.TTF_OpenFont(missing, 12));
        CheckError("Gfx", () => SDL2_gfx.rotateSurface90Degrees(default, 1));
        SDL.SDL_ClearError();
        SDL_net.SDLNet_SetError("from Net");

        if (SDL.SDL_GetError() != "from Net")
        {
            throw new InvalidOperationException("Core did not see the error from Net.");
        }

        SDL.SDL_ClearError();
        SDL.SDL_SetError("from Core");

        if (SDL_net.SDLNet_GetError() != "from Core")
        {
            throw new InvalidOperationException("Net did not see the error from Core.");
        }

        SDL.SDL_ClearError();
    }

    private static void CheckError(string satellite, Action fail)
    {
        SDL.SDL_ClearError();
        fail();

        if (string.IsNullOrEmpty(SDL.SDL_GetError()))
        {
            throw new InvalidOperationException($"Core did not see the error from {satellite}.");
        }
    }
}
