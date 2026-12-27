using System.Runtime.InteropServices;

namespace Janset.SDL2
{

    public static partial class SDL
    {
        /// <include file='../Documentation/SDL_main.xml' path='doc/member[@name="SDL_SetMainReady"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SDL_SetMainReady();
    }
}
