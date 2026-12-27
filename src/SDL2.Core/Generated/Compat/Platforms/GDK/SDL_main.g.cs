using System.Runtime.InteropServices;
#if NET5_0_OR_GREATER
using System.Runtime.Versioning;
#endif

namespace Janset.SDL2
{
    public static unsafe partial class SDL
    {

        /// <include file='../../../Documentation/SDL_main.xml' path='doc/member[@name="SDL_GDKSuspendComplete"]/*'/>
        #if NET5_0_OR_GREATER
        [SupportedOSPlatform("windows")]
        #endif

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SDL_GDKSuspendComplete();
    }
}
