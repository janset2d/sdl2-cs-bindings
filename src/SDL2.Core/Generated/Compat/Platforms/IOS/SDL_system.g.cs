using System;
using System.Runtime.InteropServices;
#if NET5_0_OR_GREATER
using System.Runtime.Versioning;
#endif

namespace Janset.SDL2
{

    public static unsafe partial class SDL
    {
        /// <include file='../../../Documentation/SDL_system.xml' path='doc/member[@name="SDL_iPhoneSetAnimationCallback"]/*'/>
        #if NET5_0_OR_GREATER
        [SupportedOSPlatform("ios")]
        #endif
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_iPhoneSetAnimationCallback(SDL_Window window, int interval, [NativeTypeName("SDL_iOSAnimationCallback")] delegate* unmanaged[Cdecl]<nint, void> callback, [NativeTypeName("void*")] nint callbackParam);

        /// <include file='../../../Documentation/SDL_system.xml' path='doc/member[@name="SDL_iPhoneSetEventPump"]/*'/>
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
