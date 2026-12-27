using System.Runtime.InteropServices;
using System.Runtime.CompilerServices;

namespace Janset.SDL2
{
    #nullable enable
    public static partial class SDL
    {
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("SDL_MetalView")]
        public static safe partial SDL_MetalView SDL_Metal_CreateView(SDL_Window window);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static unsafe partial void SDL_Metal_DestroyView([NativeTypeName("SDL_MetalView")] SDL_MetalView view);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("void*")]
        public static safe partial nint SDL_Metal_GetLayer([NativeTypeName("SDL_MetalView")] SDL_MetalView view);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static unsafe partial void SDL_Metal_GetDrawableSize(SDL_Window window, int* w, int* h);

        public static void SDL_Metal_GetDrawableSize(SDL_Window window, out int w, out int h)
        {
            unsafe
            {
                int wValue = default;
                int hValue = default;
                SDL_Metal_GetDrawableSize(window, &wValue, &hValue);
                w = wValue;
                h = hValue;
            }
        }
    }
    #nullable restore
}
