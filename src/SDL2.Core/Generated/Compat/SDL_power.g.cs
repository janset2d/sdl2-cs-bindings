using System.Runtime.InteropServices;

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
    public static unsafe partial class SDL
    {
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_PowerState SDL_GetPowerInfo(int* seconds, int* percent);

        public static SDL_PowerState SDL_GetPowerInfo(out int seconds, out int percent)
        {
            seconds = default;
            percent = default;
            fixed (int* secondsPointer = &seconds)
            fixed (int* percentPointer = &percent)
            {
                return SDL_GetPowerInfo(secondsPointer, percentPointer);
            }
        }
    }
    #nullable restore
}
