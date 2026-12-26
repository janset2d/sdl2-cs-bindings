using System.Runtime.InteropServices;

namespace Janset.SDL2
{
    #nullable enable
    public static unsafe partial class SDL
    {
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, EntryPoint = "SDL_GetPlatform")]
        [return: NativeTypeName("const char *")]
        public static extern byte* SDL_GetPlatformPtr();

        public static string SDL_GetPlatform()
        {
            var result = (nint)SDL_GetPlatformPtr();
            return result == 0 ? string.Empty : NativeText.Read(result);
        }
    }
    #nullable restore
}
