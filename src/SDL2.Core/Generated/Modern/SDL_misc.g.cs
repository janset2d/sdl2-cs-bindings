using System.Runtime.InteropServices;
using System.Runtime.CompilerServices;

namespace Janset.SDL2
{
    #nullable enable
    public static partial class SDL
    {
        [LibraryImport("SDL2", EntryPoint = "SDL_OpenURL")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static unsafe partial int SDL_OpenURLPtr([NativeTypeName("const char *")] byte* url);

        [System.Runtime.CompilerServices.OverloadResolutionPriority(1)]
        public static int SDL_OpenURL(string url)
        {
            unsafe
            {
                using var urlText = new NativeText(url ?? throw new ArgumentNullException(nameof(url)), stackalloc byte[NativeText.StackSize]);
                fixed (byte* urlPointer = urlText)
                {
                    return SDL_OpenURLPtr(urlPointer);
                }
            }
        }

        public static int SDL_OpenURL(ReadOnlySpan<byte> url)
        {
            unsafe
            {
                using var urlText = new NativeText(url, stackalloc byte[NativeText.StackSize]);
                fixed (byte* urlPointer = urlText)
                {
                    return SDL_OpenURLPtr(urlPointer);
                }
            }
        }
    }
    #nullable restore
}
