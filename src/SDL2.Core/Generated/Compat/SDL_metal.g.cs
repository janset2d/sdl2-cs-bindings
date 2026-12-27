using System.Runtime.InteropServices;

namespace Janset.SDL2
{
    #nullable enable
    public static unsafe partial class SDL
    {
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        [return: NativeTypeName("SDL_MetalView")]
        public static extern SDL_MetalView SDL_Metal_CreateView(SDL_Window window);

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SDL_Metal_DestroyView([NativeTypeName("SDL_MetalView")] SDL_MetalView view);

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        [return: NativeTypeName("void*")]
        public static extern nint SDL_Metal_GetLayer([NativeTypeName("SDL_MetalView")] SDL_MetalView view);

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SDL_Metal_GetDrawableSize(SDL_Window window, int* w, int* h);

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
