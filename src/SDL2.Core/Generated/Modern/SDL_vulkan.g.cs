using System.Runtime.InteropServices;
using System.Runtime.CompilerServices;

namespace Janset.SDL2
{
    #nullable enable
    public static unsafe partial class SDL
    {
        /// <include file='../Documentation/SDL_vulkan.xml' path='doc/member[@name="SDL_Vulkan_LoadLibrary"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_Vulkan_LoadLibrary([NativeTypeName("const char *")] byte* path);

        /// <include file='../Documentation/SDL_vulkan.xml' path='doc/member[@name="SDL_Vulkan_GetVkGetInstanceProcAddr"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("void*")]
        public static partial nint SDL_Vulkan_GetVkGetInstanceProcAddr();

        /// <include file='../Documentation/SDL_vulkan.xml' path='doc/member[@name="SDL_Vulkan_UnloadLibrary"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial void SDL_Vulkan_UnloadLibrary();

        /// <include file='../Documentation/SDL_vulkan.xml' path='doc/member[@name="SDL_Vulkan_GetInstanceExtensions"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_bool SDL_Vulkan_GetInstanceExtensions(SDL_Window window, [NativeTypeName("unsigned int *")] uint* pCount, [NativeTypeName("const char **")] byte** pNames);

        /// <include file='../Documentation/SDL_vulkan.xml' path='doc/member[@name="SDL_Vulkan_CreateSurface"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_bool SDL_Vulkan_CreateSurface(SDL_Window window, [NativeTypeName("VkInstance")] nint instance, [NativeTypeName("VkSurfaceKHR *")] ulong* surface);

        /// <include file='../Documentation/SDL_vulkan.xml' path='doc/member[@name="SDL_Vulkan_CreateSurface(SDL_Window, nint, out ulong)"]/*'/>
        public static SDL_bool SDL_Vulkan_CreateSurface(SDL_Window window, nint instance, out ulong surface)
        {
            ulong surfaceValue = default;
            var result = SDL_Vulkan_CreateSurface(window, instance, &surfaceValue);
            surface = surfaceValue;
            return result;
        }

        /// <include file='../Documentation/SDL_vulkan.xml' path='doc/member[@name="SDL_Vulkan_GetDrawableSize"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial void SDL_Vulkan_GetDrawableSize(SDL_Window window, int* w, int* h);

        /// <include file='../Documentation/SDL_vulkan.xml' path='doc/member[@name="SDL_Vulkan_GetDrawableSize(SDL_Window, out int, out int)"]/*'/>
        public static void SDL_Vulkan_GetDrawableSize(SDL_Window window, out int w, out int h)
        {
            int wValue = default;
            int hValue = default;
            SDL_Vulkan_GetDrawableSize(window, &wValue, &hValue);
            w = wValue;
            h = hValue;
        }
    }
    #nullable restore
}
