using System.Runtime.InteropServices;

namespace Janset.SDL2
{

    public static partial class SDL
    {
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SDL_SetMainReady();
    }
}
