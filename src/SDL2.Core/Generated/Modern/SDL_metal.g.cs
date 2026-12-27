using System.Runtime.InteropServices;
using System.Runtime.CompilerServices;

namespace Janset.SDL2
{
    #nullable enable
    public static unsafe partial class SDL
    {
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("SDL_MetalView")]
        public static partial SDL_MetalView SDL_Metal_CreateView(SDL_Window window);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial void SDL_Metal_DestroyView([NativeTypeName("SDL_MetalView")] SDL_MetalView view);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("void*")]
        public static partial nint SDL_Metal_GetLayer([NativeTypeName("SDL_MetalView")] SDL_MetalView view);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial void SDL_Metal_GetDrawableSize(SDL_Window window, int* w, int* h);

        public static void SDL_Metal_GetDrawableSize(SDL_Window window, out int w, out int h)
        {
            w = default;
            h = default;
            fixed (int* wPointer = &w)
            fixed (int* hPointer = &h)
            {
                SDL_Metal_GetDrawableSize(window, wPointer, hPointer);
            }
        }
    }
    #nullable restore
}
