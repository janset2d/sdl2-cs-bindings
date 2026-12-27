using System.Runtime.InteropServices;
using System.Runtime.CompilerServices;

namespace Janset.SDL2
{
    #nullable enable
    public static partial class SDL
    {
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static unsafe partial int SDL_Vulkan_LoadLibrary([NativeTypeName("const char *")] byte* path);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("void*")]
        public static safe partial nint SDL_Vulkan_GetVkGetInstanceProcAddr();

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial void SDL_Vulkan_UnloadLibrary();

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static unsafe partial SDL_bool SDL_Vulkan_GetInstanceExtensions(SDL_Window window, [NativeTypeName("unsigned int *")] uint* pCount, [NativeTypeName("const char **")] byte** pNames);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static unsafe partial SDL_bool SDL_Vulkan_CreateSurface(SDL_Window window, [NativeTypeName("VkInstance")] nint instance, [NativeTypeName("VkSurfaceKHR *")] ulong* surface);

        public static unsafe SDL_bool SDL_Vulkan_CreateSurface(SDL_Window window, nint instance, out ulong surface)
        {
            unsafe
            {
                ulong surfaceValue = default;
                var result = SDL_Vulkan_CreateSurface(window, instance, &surfaceValue);
                surface = surfaceValue;
                return result;
            }
        }

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static unsafe partial void SDL_Vulkan_GetDrawableSize(SDL_Window window, int* w, int* h);

        public static void SDL_Vulkan_GetDrawableSize(SDL_Window window, out int w, out int h)
        {
            unsafe
            {
                int wValue = default;
                int hValue = default;
                SDL_Vulkan_GetDrawableSize(window, &wValue, &hValue);
                w = wValue;
                h = hValue;
            }
        }
    }
    #nullable restore
}
