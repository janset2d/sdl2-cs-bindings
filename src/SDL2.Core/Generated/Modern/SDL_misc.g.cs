using System.Runtime.InteropServices;
using System.Runtime.CompilerServices;

namespace Janset.SDL2
{
    #nullable enable
    public static unsafe partial class SDL
    {
        /// <include file='../Documentation/SDL_misc.xml' path='doc/member[@name="SDL_OpenURL"]/*'/>
        [LibraryImport("SDL2", EntryPoint = "SDL_OpenURL")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_OpenURLPtr([NativeTypeName("const char *")] byte* url);

        /// <include file='../Documentation/SDL_misc.xml' path='doc/member[@name="SDL_OpenURL(string)"]/*'/>
        [System.Runtime.CompilerServices.OverloadResolutionPriority(1)]
        public static int SDL_OpenURL(string url)
        {
            using var urlText = new NativeText(url ?? throw new ArgumentNullException(nameof(url)), stackalloc byte[NativeText.StackSize]);
            fixed (byte* urlPointer = urlText)
            {
                return SDL_OpenURLPtr(urlPointer);
            }
        }

        /// <inheritdoc cref="SDL_OpenURL(string)"/>
        public static int SDL_OpenURL(ReadOnlySpan<byte> url)
        {
            using var urlText = new NativeText(url, stackalloc byte[NativeText.StackSize]);
            fixed (byte* urlPointer = urlText)
            {
                return SDL_OpenURLPtr(urlPointer);
            }
        }
    }
    #nullable restore
}
