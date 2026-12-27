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

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static unsafe partial int SDL_GDKGetTaskQueue([NativeTypeName("XTaskQueueHandle *")] nint* outTaskQueue);

        #if NET5_0_OR_GREATER
        [SupportedOSPlatform("windows")]
        #endif

        public static int SDL_GDKGetTaskQueue(out nint outTaskQueue)
        {
            unsafe
            {
                nint outTaskQueueValue = default;
                var result = SDL_GDKGetTaskQueue(&outTaskQueueValue);
                outTaskQueue = outTaskQueueValue;
                return result;
            }
        }

        #if NET5_0_OR_GREATER
        [SupportedOSPlatform("windows")]
        #endif

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static unsafe partial int SDL_GDKGetDefaultUser([NativeTypeName("XUserHandle *")] nint* outUserHandle);

        #if NET5_0_OR_GREATER
        [SupportedOSPlatform("windows")]
        #endif

        public static int SDL_GDKGetDefaultUser(out nint outUserHandle)
        {
            unsafe
            {
                nint outUserHandleValue = default;
                var result = SDL_GDKGetDefaultUser(&outUserHandleValue);
                outUserHandle = outUserHandleValue;
                return result;
            }
        }
    }
    #nullable restore
}
