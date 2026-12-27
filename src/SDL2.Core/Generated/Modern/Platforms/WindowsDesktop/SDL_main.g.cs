using System.Runtime.InteropServices;
using System.Runtime.CompilerServices;
#if NET5_0_OR_GREATER
using System.Runtime.Versioning;
#endif

namespace Janset.SDL2
{
    #nullable enable
    public static unsafe partial class SDL
    {
        /// <include file='../../../Documentation/SDL_main.xml' path='doc/member[@name="SDL_RegisterApp"]/*'/>
        #if NET5_0_OR_GREATER
        [SupportedOSPlatform("windows")]
        #endif
        [LibraryImport("SDL2", EntryPoint = "SDL_RegisterApp")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_RegisterAppPtr([NativeTypeName("const char *")] byte* name, [NativeTypeName("Uint32")] uint style, [NativeTypeName("void*")] nint hInst);
        /// <include file='../../../Documentation/SDL_main.xml' path='doc/member[@name="SDL_RegisterApp(string, uint, nint)"]/*'/>
        #if NET5_0_OR_GREATER
        [SupportedOSPlatform("windows")]
        #endif
        public static int SDL_RegisterApp(string? name, uint style, nint hInst)
        {
            using var nameText = new NativeText(name, stackalloc byte[NativeText.StackSize]);
            fixed (byte* namePointer = nameText)
            {
                return SDL_RegisterAppPtr(namePointer, style, hInst);
            }
        }

        /// <include file='../../../Documentation/SDL_main.xml' path='doc/member[@name="SDL_UnregisterApp"]/*'/>
        #if NET5_0_OR_GREATER
        [SupportedOSPlatform("windows")]
        #endif

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial void SDL_UnregisterApp();
    }
    #nullable restore
}
