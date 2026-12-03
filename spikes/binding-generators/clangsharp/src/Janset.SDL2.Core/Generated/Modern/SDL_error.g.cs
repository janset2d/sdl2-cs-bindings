using System.Runtime.InteropServices;
using System.Runtime.CompilerServices;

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

        [LibraryImport("SDL2", EntryPoint = "SDL_SetError")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        private static partial int SDL_SetError_FixedPrefix([NativeTypeName("const char *")] byte* fmt);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("const char *")]
        public static partial byte* SDL_GetError();

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("char *")]
        public static partial byte* SDL_GetErrorMsg([NativeTypeName("char *")] byte* errstr, int maxlen);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial void SDL_ClearError();

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_Error(SDL_errorcode code);
    }
}
