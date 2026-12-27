using System;
using System.Runtime.InteropServices;
using System.Runtime.CompilerServices;

namespace Janset.SDL2
{
    [StructLayout(LayoutKind.Sequential)]
    public partial struct SDL_version
    {
        [NativeTypeName("Uint8")]
        public byte major;

        [NativeTypeName("Uint8")]
        public byte minor;

        [NativeTypeName("Uint8")]
        public byte patch;
    }

    #nullable enable
    public static partial class SDL
    {
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static unsafe partial void SDL_GetVersion(SDL_version* ver);

        public static void SDL_GetVersion(out SDL_version ver)
        {
            unsafe
            {
                SDL_version verValue = default;
                SDL_GetVersion(&verValue);
                ver = verValue;
            }
        }

        [LibraryImport("SDL2", EntryPoint = "SDL_GetRevision")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("const char *")]
        public static safe partial byte* SDL_GetRevisionPtr();

        public static string SDL_GetRevision()
        {
            unsafe
            {
                var result = (nint)SDL_GetRevisionPtr();
                return result == 0 ? string.Empty : NativeText.Read(result);
            }
        }

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [Obsolete]
        public static safe partial int SDL_GetRevisionNumber();

        [NativeTypeName("#define SDL_MAJOR_VERSION 2")]
        public const int SDL_MAJOR_VERSION = 2;

        [NativeTypeName("#define SDL_MINOR_VERSION 32")]
        public const int SDL_MINOR_VERSION = 32;

        [NativeTypeName("#define SDL_PATCHLEVEL 10")]
        public const int SDL_PATCHLEVEL = 10;

        [NativeTypeName("#define SDL_COMPILEDVERSION SDL_VERSIONNUM(SDL_MAJOR_VERSION, SDL_MINOR_VERSION, SDL_PATCHLEVEL)")]
        public const int SDL_COMPILEDVERSION = ((2) * 1000 + (32) * 100 + (10));
    }
    #nullable restore
}
