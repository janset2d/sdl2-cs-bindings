using System.Runtime.InteropServices;
using System.Runtime.CompilerServices;
#if NET5_0_OR_GREATER
using System.Runtime.Versioning;
#endif

namespace Janset.SDL2
{
    #nullable enable
    public static partial class SDL
    {
        #if NET5_0_OR_GREATER
        [SupportedOSPlatform("windows")]
        #endif
        [LibraryImport("SDL2", EntryPoint = "SDL_RegisterApp")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static unsafe partial int SDL_RegisterAppPtr([NativeTypeName("const char *")] byte* name, [NativeTypeName("Uint32")] uint style, [NativeTypeName("void*")] nint hInst);
        #if NET5_0_OR_GREATER
        [SupportedOSPlatform("windows")]
        #endif
        public static unsafe int SDL_RegisterApp(string? name, uint style, nint hInst)
        {
            unsafe
            {
                using var nameText = new NativeText(name, stackalloc byte[NativeText.StackSize]);
                fixed (byte* namePointer = nameText)
                {
                    return SDL_RegisterAppPtr(namePointer, style, hInst);
                }
            }
        }

        #if NET5_0_OR_GREATER
        [SupportedOSPlatform("windows")]
        #endif

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial void SDL_UnregisterApp();
    }
    #nullable restore
}
