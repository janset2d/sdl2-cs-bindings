using System.Runtime.InteropServices;
using Janset.SDL2;
using Janset.SDL2.Gfx;
using Janset.SDL2.Image;
using Janset.SDL2.Mixer;
using Janset.SDL2.Ttf;

namespace Publish.NetFramework;

/// <summary>Loads each packaged library, which fails when it is missing or has another architecture than this process.</summary>
internal static class Program
{
    public static int Main()
    {
        Console.WriteLine($"{RuntimeInformation.ProcessArchitecture} process in {AppContext.BaseDirectory}");

        try
        {
            SDL.SDL_GetVersion(out _);
            SDL_image.IMG_Quit();
            SDL_mixer.Mix_Quit();
            SDL_ttf.TTF_Quit();
            SDL2_gfx.SDL_imageFilterMMXoff();
        }
        catch (Exception missing) when (missing is BadImageFormatException or DllNotFoundException)
        {
            Console.Error.WriteLine(missing);
            return 1;
        }

        return 0;
    }
}
