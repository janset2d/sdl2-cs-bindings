using System.Runtime.InteropServices;

namespace Janset.SDL2
{
    #nullable enable
    public static unsafe partial class SDL
    {
        /// <include file='../Documentation/SDL_vulkan.xml' path='doc/member[@name="SDL_Vulkan_LoadLibrary"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_Vulkan_LoadLibrary([NativeTypeName("const char *")] byte* path);

        /// <include file='../Documentation/SDL_vulkan.xml' path='doc/member[@name="SDL_Vulkan_GetVkGetInstanceProcAddr"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        [return: NativeTypeName("void*")]
        public static extern nint SDL_Vulkan_GetVkGetInstanceProcAddr();

        /// <include file='../Documentation/SDL_vulkan.xml' path='doc/member[@name="SDL_Vulkan_UnloadLibrary"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SDL_Vulkan_UnloadLibrary();

        /// <include file='../Documentation/SDL_vulkan.xml' path='doc/member[@name="SDL_Vulkan_GetInstanceExtensions"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_bool SDL_Vulkan_GetInstanceExtensions(SDL_Window window, [NativeTypeName("unsigned int *")] uint* pCount, [NativeTypeName("const char **")] byte** pNames);

        /// <include file='../Documentation/SDL_vulkan.xml' path='doc/member[@name="SDL_Vulkan_CreateSurface"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_bool SDL_Vulkan_CreateSurface(SDL_Window window, [NativeTypeName("VkInstance")] nint instance, [NativeTypeName("VkSurfaceKHR *")] ulong* surface);

        /// <include file='../Documentation/SDL_vulkan.xml' path='doc/member[@name="SDL_Vulkan_CreateSurface(SDL_Window, nint, out ulong)"]/*'/>
        public static SDL_bool SDL_Vulkan_CreateSurface(SDL_Window window, nint instance, out ulong surface)
        {
            ulong surfaceValue = default;
            var result = SDL_Vulkan_CreateSurface(window, instance, &surfaceValue);
            surface = surfaceValue;
            return result;
        }

        /// <include file='../Documentation/SDL_vulkan.xml' path='doc/member[@name="SDL_Vulkan_GetDrawableSize"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SDL_Vulkan_GetDrawableSize(SDL_Window window, int* w, int* h);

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
