using System.Runtime.InteropServices;
using System.Runtime.CompilerServices;

namespace Janset.SDL2
{
    #nullable enable
    public static unsafe partial class SDL
    {
        /// <include file='../Documentation/SDL_platform.xml' path='doc/member[@name="SDL_GetPlatform"]/*'/>
        [LibraryImport("SDL2", EntryPoint = "SDL_GetPlatform")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("const char *")]
        public static partial byte* SDL_GetPlatformPtr();

        /// <include file='../Documentation/SDL_platform.xml' path='doc/member[@name="SDL_GetPlatform()"]/*'/>
        public static string SDL_GetPlatform()
        {
            var result = (nint)SDL_GetPlatformPtr();
            return result == 0 ? string.Empty : NativeText.Read(result);
        }
    }
    #nullable restore
}
