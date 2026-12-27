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

        /// <include file='../../../Documentation/SDL_system.xml' path='doc/member[@name="SDL_GDKGetTaskQueue"]/*'/>
        #if NET5_0_OR_GREATER
        [SupportedOSPlatform("windows")]
        #endif

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_GDKGetTaskQueue([NativeTypeName("XTaskQueueHandle *")] nint* outTaskQueue);

        /// <include file='../../../Documentation/SDL_system.xml' path='doc/member[@name="SDL_GDKGetTaskQueue(out nint)"]/*'/>
        #if NET5_0_OR_GREATER
        [SupportedOSPlatform("windows")]
        #endif

        public static int SDL_GDKGetTaskQueue(out nint outTaskQueue)
        {
            nint outTaskQueueValue = default;
            var result = SDL_GDKGetTaskQueue(&outTaskQueueValue);
            outTaskQueue = outTaskQueueValue;
            return result;
        }

        /// <include file='../../../Documentation/SDL_system.xml' path='doc/member[@name="SDL_GDKGetDefaultUser"]/*'/>
        #if NET5_0_OR_GREATER
        [SupportedOSPlatform("windows")]
        #endif

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_GDKGetDefaultUser([NativeTypeName("XUserHandle *")] nint* outUserHandle);

        /// <include file='../../../Documentation/SDL_system.xml' path='doc/member[@name="SDL_GDKGetDefaultUser(out nint)"]/*'/>
        #if NET5_0_OR_GREATER
        [SupportedOSPlatform("windows")]
        #endif

        public static int SDL_GDKGetDefaultUser(out nint outUserHandle)
        {
            nint outUserHandleValue = default;
            var result = SDL_GDKGetDefaultUser(&outUserHandleValue);
            outUserHandle = outUserHandleValue;
            return result;
        }
    }
    #nullable restore
}
