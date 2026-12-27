using System.Runtime.InteropServices;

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

        [DllImport("SDL2", EntryPoint = "SDL_SetError", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        private static extern int SDL_SetError_FixedPrefix([NativeTypeName("const char *")] byte* fmt);

        /// <include file='../Documentation/SDL_error.xml' path='doc/member[@name="SDL_GetError"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, EntryPoint = "SDL_GetError")]
        [return: NativeTypeName("const char *")]
        public static extern byte* SDL_GetErrorPtr();

        /// <include file='../Documentation/SDL_error.xml' path='doc/member[@name="SDL_GetError()"]/*'/>
        public static string SDL_GetError()
        {
            var result = (nint)SDL_GetErrorPtr();
            return result == 0 ? string.Empty : NativeText.Read(result);
        }

        /// <include file='../Documentation/SDL_error.xml' path='doc/member[@name="SDL_GetErrorMsg"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        [return: NativeTypeName("char *")]
        public static extern byte* SDL_GetErrorMsg([NativeTypeName("char *")] byte* errstr, int maxlen);

        /// <include file='../Documentation/SDL_error.xml' path='doc/member[@name="SDL_ClearError"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SDL_ClearError();

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_Error(SDL_errorcode code);
    }
    #nullable restore
}
