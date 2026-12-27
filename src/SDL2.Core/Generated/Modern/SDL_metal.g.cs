using System.Runtime.InteropServices;
using System.Runtime.CompilerServices;

namespace Janset.SDL2
{
    #nullable enable
    public static unsafe partial class SDL
    {
        /// <include file='../Documentation/SDL_metal.xml' path='doc/member[@name="SDL_Metal_CreateView"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("SDL_MetalView")]
        public static partial SDL_MetalView SDL_Metal_CreateView(SDL_Window window);

        /// <include file='../Documentation/SDL_metal.xml' path='doc/member[@name="SDL_Metal_DestroyView"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial void SDL_Metal_DestroyView([NativeTypeName("SDL_MetalView")] SDL_MetalView view);

        /// <include file='../Documentation/SDL_metal.xml' path='doc/member[@name="SDL_Metal_GetLayer"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("void*")]
        public static partial nint SDL_Metal_GetLayer([NativeTypeName("SDL_MetalView")] SDL_MetalView view);

        /// <include file='../Documentation/SDL_metal.xml' path='doc/member[@name="SDL_Metal_GetDrawableSize"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial void SDL_Metal_GetDrawableSize(SDL_Window window, int* w, int* h);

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
