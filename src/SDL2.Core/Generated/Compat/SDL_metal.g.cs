using System.Runtime.InteropServices;

namespace Janset.SDL2
{
    #nullable enable
    public static unsafe partial class SDL
    {
        /// <include file='../Documentation/SDL_metal.xml' path='doc/member[@name="SDL_Metal_CreateView"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        [return: NativeTypeName("SDL_MetalView")]
        public static extern SDL_MetalView SDL_Metal_CreateView(SDL_Window window);

        /// <include file='../Documentation/SDL_metal.xml' path='doc/member[@name="SDL_Metal_DestroyView"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SDL_Metal_DestroyView([NativeTypeName("SDL_MetalView")] SDL_MetalView view);

        /// <include file='../Documentation/SDL_metal.xml' path='doc/member[@name="SDL_Metal_GetLayer"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        [return: NativeTypeName("void*")]
        public static extern nint SDL_Metal_GetLayer([NativeTypeName("SDL_MetalView")] SDL_MetalView view);

        /// <include file='../Documentation/SDL_metal.xml' path='doc/member[@name="SDL_Metal_GetDrawableSize"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SDL_Metal_GetDrawableSize(SDL_Window window, int* w, int* h);

        /// <include file='../Documentation/SDL_metal.xml' path='doc/member[@name="SDL_Metal_GetDrawableSize(SDL_Window, out int, out int)"]/*'/>
        public static void SDL_Metal_GetDrawableSize(SDL_Window window, out int w, out int h)
        {
            int wValue = default;
            int hValue = default;
            SDL_Metal_GetDrawableSize(window, &wValue, &hValue);
            w = wValue;
            h = hValue;
        }
    }
    #nullable restore
}
