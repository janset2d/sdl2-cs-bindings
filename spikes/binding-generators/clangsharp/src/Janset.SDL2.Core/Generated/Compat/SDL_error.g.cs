using System.Runtime.InteropServices;

namespace SDL2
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

    public static unsafe partial class SDL
    {
        public static int SDL_SetError(string message)
        {
            if (message is null)
                throw new System.ArgumentNullException(nameof(message));
            if (message.IndexOf('\0') >= 0)
                throw new System.ArgumentException("The message contains an embedded NUL character.", nameof(message));
            byte[] text = System.Text.Encoding.UTF8.GetBytes(message.Replace("%", "%%") + "\0");
            fixed (byte* fmt = text)
            {
                return SDL_SetError_FixedPrefix(fmt);
            }
        }

        [DllImport("SDL2", EntryPoint = "SDL_SetError", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        private static extern int SDL_SetError_FixedPrefix([NativeTypeName("const char *")] byte* fmt);

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        [return: NativeTypeName("const char *")]
        public static extern byte* SDL_GetError();

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        [return: NativeTypeName("char *")]
        public static extern byte* SDL_GetErrorMsg([NativeTypeName("char *")] byte* errstr, int maxlen);

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SDL_ClearError();

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_Error(SDL_errorcode code);
    }
}
