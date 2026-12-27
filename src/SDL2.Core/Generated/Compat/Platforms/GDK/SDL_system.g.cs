using System;
using System.Runtime.InteropServices;
#if NET5_0_OR_GREATER
using System.Runtime.Versioning;
#endif

namespace Janset.SDL2
{

    #nullable enable
    public static unsafe partial class SDL
    {

        #if NET5_0_OR_GREATER
        [SupportedOSPlatform("windows")]
        #endif

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_GDKGetTaskQueue([NativeTypeName("XTaskQueueHandle *")] nint* outTaskQueue);

        #if NET5_0_OR_GREATER
        [SupportedOSPlatform("windows")]
        #endif

        public static int SDL_GDKGetTaskQueue(out nint outTaskQueue)
        {
            outTaskQueue = default;
            fixed (nint* outTaskQueuePointer = &outTaskQueue)
            {
                return SDL_GDKGetTaskQueue(outTaskQueuePointer);
            }
        }

        #if NET5_0_OR_GREATER
        [SupportedOSPlatform("windows")]
        #endif

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_GDKGetDefaultUser([NativeTypeName("XUserHandle *")] nint* outUserHandle);

        #if NET5_0_OR_GREATER
        [SupportedOSPlatform("windows")]
        #endif

        public static int SDL_GDKGetDefaultUser(out nint outUserHandle)
        {
            outUserHandle = default;
            fixed (nint* outUserHandlePointer = &outUserHandle)
            {
                return SDL_GDKGetDefaultUser(outUserHandlePointer);
            }
        }
    }
    #nullable restore
}
