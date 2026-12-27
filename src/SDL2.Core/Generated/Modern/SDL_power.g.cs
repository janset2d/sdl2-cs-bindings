using System.Runtime.InteropServices;
using System.Runtime.CompilerServices;

namespace Janset.SDL2
{
    public enum SDL_PowerState : int
    {
        SDL_POWERSTATE_UNKNOWN,
        SDL_POWERSTATE_ON_BATTERY,
        SDL_POWERSTATE_NO_BATTERY,
        SDL_POWERSTATE_CHARGING,
        SDL_POWERSTATE_CHARGED,
    }

    #nullable enable
    public static partial class SDL
    {
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static unsafe partial SDL_PowerState SDL_GetPowerInfo(int* seconds, int* percent);

        public static SDL_PowerState SDL_GetPowerInfo(out int seconds, out int percent)
        {
            unsafe
            {
                int secondsValue = default;
                int percentValue = default;
                var result = SDL_GetPowerInfo(&secondsValue, &percentValue);
                seconds = secondsValue;
                percent = percentValue;
                return result;
            }
        }
    }
    #nullable restore
}
