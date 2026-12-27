using System.Runtime.InteropServices;
using System.Runtime.CompilerServices;

namespace Janset.SDL2
{
    public enum SDL_errorcode : int
    {
        SDL_ENOMEM,
        SDL_EFREAD,
        SDL_EFWRITE,
        SDL_EFSEEK,
        SDL_UNSUPPORTED,
        SDL_LASTERROR,
    }

    #nullable enable
    public static unsafe partial class SDL
    {
        /// <include file='../Documentation/SDL_error.xml' path='doc/member[@name="SDL_SetError"]/*'/>
        public static int SDL_SetError(string message)
        {
            using var text = new PreformattedText(message);
            fixed (byte* fmt = text.Format)
            {
                return SDL_SetError_FixedPrefix(fmt);
            }
        }

        [LibraryImport("SDL2", EntryPoint = "SDL_SetError")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        private static partial int SDL_SetError_FixedPrefix([NativeTypeName("const char *")] byte* fmt);

        /// <include file='../Documentation/SDL_error.xml' path='doc/member[@name="SDL_GetError"]/*'/>
        [LibraryImport("SDL2", EntryPoint = "SDL_GetError")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("const char *")]
        public static partial byte* SDL_GetErrorPtr();

        /// <include file='../Documentation/SDL_error.xml' path='doc/member[@name="SDL_GetError()"]/*'/>
        public static string SDL_GetError()
        {
            var result = (nint)SDL_GetErrorPtr();
            return result == 0 ? string.Empty : NativeText.Read(result);
        }

        /// <include file='../Documentation/SDL_error.xml' path='doc/member[@name="SDL_GetErrorMsg"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("char *")]
        public static partial byte* SDL_GetErrorMsg([NativeTypeName("char *")] byte* errstr, int maxlen);

        /// <include file='../Documentation/SDL_error.xml' path='doc/member[@name="SDL_ClearError"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial void SDL_ClearError();

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_Error(SDL_errorcode code);
    }
    #nullable restore
}
