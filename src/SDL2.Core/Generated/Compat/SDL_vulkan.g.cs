using System.Runtime.InteropServices;

namespace Janset.SDL2
{
    #nullable enable
    public static unsafe partial class SDL
    {
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_Vulkan_LoadLibrary([NativeTypeName("const char *")] byte* path);

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        [return: NativeTypeName("void*")]
        public static extern nint SDL_Vulkan_GetVkGetInstanceProcAddr();

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SDL_Vulkan_UnloadLibrary();

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_bool SDL_Vulkan_GetInstanceExtensions(SDL_Window window, [NativeTypeName("unsigned int *")] uint* pCount, [NativeTypeName("const char **")] byte** pNames);

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_bool SDL_Vulkan_CreateSurface(SDL_Window window, [NativeTypeName("VkInstance")] nint instance, [NativeTypeName("VkSurfaceKHR *")] ulong* surface);

        public static SDL_bool SDL_Vulkan_CreateSurface(SDL_Window window, nint instance, out ulong surface)
        {
            surface = default;
            fixed (ulong* surfacePointer = &surface)
            {
                return SDL_Vulkan_CreateSurface(window, instance, surfacePointer);
            }
        }

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SDL_Vulkan_GetDrawableSize(SDL_Window window, int* w, int* h);

        public static void SDL_Vulkan_GetDrawableSize(SDL_Window window, out int w, out int h)
        {
            w = default;
            h = default;
            fixed (int* wPointer = &w)
            fixed (int* hPointer = &h)
            {
                SDL_Vulkan_GetDrawableSize(window, wPointer, hPointer);
            }
        }
    }
    #nullable restore
}
