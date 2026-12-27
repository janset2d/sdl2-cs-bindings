using System.Runtime.InteropServices;
using System.Runtime.CompilerServices;

namespace Janset.SDL2
{
    [StructLayout(LayoutKind.Sequential)]
    public unsafe partial struct SDL_Locale
    {
        /// <include file='../Documentation/SDL_locale.xml' path='doc/member[@name="SDL_Locale.language"]/*'/>
        [NativeTypeName("const char *")]
        public byte* language;

        /// <include file='../Documentation/SDL_locale.xml' path='doc/member[@name="SDL_Locale.country"]/*'/>
        [NativeTypeName("const char *")]
        public byte* country;
    }

    public static unsafe partial class SDL
    {
        /// <include file='../Documentation/SDL_locale.xml' path='doc/member[@name="SDL_GetPreferredLocales"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_Locale* SDL_GetPreferredLocales();
    }
}
