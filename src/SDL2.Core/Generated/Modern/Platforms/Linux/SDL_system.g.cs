using System.Runtime.InteropServices;
using System.Runtime.CompilerServices;
#if NET5_0_OR_GREATER
using System.Runtime.Versioning;
#endif

namespace Janset.SDL2
{
    public static partial class SDL
    {
        /// <include file='../../../Documentation/SDL_system.xml' path='doc/member[@name="SDL_LinuxSetThreadPriority"]/*'/>
        #if NET5_0_OR_GREATER
        [SupportedOSPlatform("linux")]
        #endif
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_LinuxSetThreadPriority([NativeTypeName("Sint64")] long threadID, int priority);

        /// <include file='../../../Documentation/SDL_system.xml' path='doc/member[@name="SDL_LinuxSetThreadPriorityAndPolicy"]/*'/>
        #if NET5_0_OR_GREATER
        [SupportedOSPlatform("linux")]
        #endif

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_LinuxSetThreadPriorityAndPolicy([NativeTypeName("Sint64")] long threadID, SDL_ThreadPriority sdlPriority, int schedPolicy);
    }
}
