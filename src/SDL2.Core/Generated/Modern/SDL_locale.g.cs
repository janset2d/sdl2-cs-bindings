using System.Runtime.InteropServices;
using System.Runtime.CompilerServices;

namespace Janset.SDL2
{
    [StructLayout(LayoutKind.Sequential)]
    public partial struct SDL_Locale
    {
        [NativeTypeName("const char *")]
        public unsafe byte* language;

        [NativeTypeName("const char *")]
        public unsafe byte* country;
    }

    public static partial class SDL
    {
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial SDL_Locale* SDL_GetPreferredLocales();
    }
}
