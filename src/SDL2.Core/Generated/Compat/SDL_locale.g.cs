using System.Runtime.InteropServices;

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
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_Locale* SDL_GetPreferredLocales();
    }
}
