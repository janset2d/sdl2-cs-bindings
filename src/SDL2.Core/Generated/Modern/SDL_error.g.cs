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
    public static partial class SDL
    {
        public static int SDL_SetError(string message)
        {
            unsafe
            {
                using var text = new PreformattedText(message);
                fixed (byte* fmt = text.Format)
                {
                    return SDL_SetError_FixedPrefix(fmt);
                }
            }
        }

        [LibraryImport("SDL2", EntryPoint = "SDL_SetError")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        private static unsafe partial int SDL_SetError_FixedPrefix([NativeTypeName("const char *")] byte* fmt);

        [LibraryImport("SDL2", EntryPoint = "SDL_GetError")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("const char *")]
        public static safe partial byte* SDL_GetErrorPtr();

        public static string SDL_GetError()
        {
            unsafe
            {
                var result = (nint)SDL_GetErrorPtr();
                return result == 0 ? string.Empty : NativeText.Read(result);
            }
        }

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("char *")]
        public static unsafe partial byte* SDL_GetErrorMsg([NativeTypeName("char *")] byte* errstr, int maxlen);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial void SDL_ClearError();

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial int SDL_Error(SDL_errorcode code);
    }
    #nullable restore
}
