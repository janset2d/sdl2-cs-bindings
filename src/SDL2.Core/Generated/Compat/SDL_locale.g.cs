using System.Runtime.InteropServices;

namespace Janset.SDL2
{
    [StructLayout(LayoutKind.Sequential)]
    public unsafe partial struct SDL_Locale
    {
        [NativeTypeName("const char *")]
        public byte* language;

        [NativeTypeName("const char *")]
        public byte* country;
    }

    public static unsafe partial class SDL
    {
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_Locale* SDL_GetPreferredLocales();
    }
}
