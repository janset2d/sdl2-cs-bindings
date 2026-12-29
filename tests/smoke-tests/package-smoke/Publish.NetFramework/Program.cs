using System.Diagnostics;
using System.Runtime.InteropServices;
using Janset.SDL2;
using Janset.SDL2.Gfx;
using Janset.SDL2.Image;
using Janset.SDL2.Mixer;
using Janset.SDL2.Net;
using Janset.SDL2.Ttf;

namespace Publish.NetFramework;

/// <summary>Loads each packaged library and ends with 0 when all lie beside the program and the process has the architecture of the argument.</summary>
internal static class Program
{
    private static readonly string[] Libraries = ["SDL2.dll", "SDL2_image.dll", "SDL2_mixer.dll", "SDL2_ttf.dll", "SDL2_gfx.dll", "SDL2_net.dll"];

    public static async Task<int> Main(string[] args)
    {
        try
        {
            SDL.SDL_GetVersion(out _);
            SDL_image.IMG_Quit();
            SDL_mixer.Mix_Quit();
            SDL_ttf.TTF_Quit();
            SDL2_gfx.SDL_imageFilterMMXoff();
            SDL_net.SDLNet_Quit();
            await NativeProof.VerifyAsync();
        }
        catch (Exception missing) when (missing is BadImageFormatException or DllNotFoundException)
        {
            await Console.Error.WriteLineAsync(missing.ToString());
            return 1;
        }

        // The loader also looks in the system, and an SDL there would hide a library that the packages left out.
        var architecture = RuntimeInformation.ProcessArchitecture.ToString();
        using var process = Process.GetCurrentProcess();
        var loaded = process.Modules.Cast<ProcessModule>().Select(module => module.FileName).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var elsewhere = Libraries.Where(library => !loaded.Contains(Path.Combine(AppContext.BaseDirectory, library))).ToList();

        Console.WriteLine($"{architecture} process in {AppContext.BaseDirectory}, libraries from elsewhere: {elsewhere.Count}");
        return elsewhere.Count == 0 && string.Equals(architecture, args.Single(), StringComparison.Ordinal) ? 0 : 1;
    }
}
