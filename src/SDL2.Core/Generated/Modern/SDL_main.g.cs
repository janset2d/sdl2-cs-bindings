using System.Runtime.InteropServices;
using System.Runtime.CompilerServices;

namespace Janset.SDL2
{
    public static partial class SDL
    {
        /// <include file='../Documentation/SDL_main.xml' path='doc/member[@name="SDL_SetMainReady"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial void SDL_SetMainReady();
    }
}
