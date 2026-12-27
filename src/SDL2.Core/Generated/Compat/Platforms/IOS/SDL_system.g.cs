using System;
using System.Runtime.InteropServices;
#if NET5_0_OR_GREATER
using System.Runtime.Versioning;
#endif

namespace Janset.SDL2
{

    public static unsafe partial class SDL
    {
        /// <remarks>An exception must not leave the callback: on Windows it ends the call of SDL halfway and leaves the lock of SDL held.</remarks>
        #if NET5_0_OR_GREATER
        [SupportedOSPlatform("ios")]
        #endif
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_iPhoneSetAnimationCallback(SDL_Window window, int interval, [NativeTypeName("SDL_iOSAnimationCallback")] delegate* unmanaged[Cdecl]<nint, void> callback, [NativeTypeName("void*")] nint callbackParam);

        #if NET5_0_OR_GREATER
        [SupportedOSPlatform("ios")]
        #endif

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SDL_iPhoneSetEventPump(SDL_bool enabled);

        #if NET5_0_OR_GREATER
        [SupportedOSPlatform("ios")]
        #endif

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SDL_OnApplicationDidChangeStatusBarOrientation();
    }
}
