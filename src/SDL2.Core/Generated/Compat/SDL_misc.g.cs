using System.Runtime.InteropServices;

namespace Janset.SDL2
{
    #nullable enable
    public static unsafe partial class SDL
    {
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, EntryPoint = "SDL_OpenURL")]
        public static extern int SDL_OpenURLPtr([NativeTypeName("const char *")] byte* url);

        [System.Runtime.CompilerServices.OverloadResolutionPriority(1)]
        public static int SDL_OpenURL(string url)
        {
            using var urlText = new NativeText(url ?? throw new ArgumentNullException(nameof(url)), stackalloc byte[NativeText.StackSize]);
            fixed (byte* urlPointer = urlText)
            {
                return SDL_OpenURLPtr(urlPointer);
            }
        }

        public static int SDL_OpenURL(ReadOnlySpan<byte> url)
        {
            using var urlText = new NativeText(url, stackalloc byte[NativeText.StackSize]);
            fixed (byte* urlPointer = urlText)
            {
                return SDL_OpenURLPtr(urlPointer);
            }
        }
    }
    #nullable restore
}
