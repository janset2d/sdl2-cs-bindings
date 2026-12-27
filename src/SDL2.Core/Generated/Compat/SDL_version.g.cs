using System;
using System.Runtime.InteropServices;

namespace Janset.SDL2
{
    /// <include file='../Documentation/SDL_version.xml' path='doc/member[@name="SDL_version"]/*'/>
    [StructLayout(LayoutKind.Sequential)]
    public partial struct SDL_version
    {
        /// <include file='../Documentation/SDL_version.xml' path='doc/member[@name="SDL_version.major"]/*'/>
        [NativeTypeName("Uint8")]
        public byte major;

        /// <include file='../Documentation/SDL_version.xml' path='doc/member[@name="SDL_version.minor"]/*'/>
        [NativeTypeName("Uint8")]
        public byte minor;

        /// <include file='../Documentation/SDL_version.xml' path='doc/member[@name="SDL_version.patch"]/*'/>
        [NativeTypeName("Uint8")]
        public byte patch;
    }

    #nullable enable
    public static unsafe partial class SDL
    {
        /// <include file='../Documentation/SDL_version.xml' path='doc/member[@name="SDL_GetVersion"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SDL_GetVersion(SDL_version* ver);

        /// <include file='../Documentation/SDL_version.xml' path='doc/member[@name="SDL_GetVersion(out SDL_version)"]/*'/>
        public static void SDL_GetVersion(out SDL_version ver)
        {
            SDL_version verValue = default;
            SDL_GetVersion(&verValue);
            ver = verValue;
        }

        /// <include file='../Documentation/SDL_version.xml' path='doc/member[@name="SDL_GetRevision"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, EntryPoint = "SDL_GetRevision")]
        [return: NativeTypeName("const char *")]
        public static extern byte* SDL_GetRevisionPtr();

        /// <include file='../Documentation/SDL_version.xml' path='doc/member[@name="SDL_GetRevision()"]/*'/>
        public static string SDL_GetRevision()
        {
            var result = (nint)SDL_GetRevisionPtr();
            return result == 0 ? string.Empty : NativeText.Read(result);
        }

        /// <include file='../Documentation/SDL_version.xml' path='doc/member[@name="SDL_GetRevisionNumber"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        [Obsolete]
        public static extern int SDL_GetRevisionNumber();

        [NativeTypeName("#define SDL_MAJOR_VERSION 2")]
        public const int SDL_MAJOR_VERSION = 2;

        [NativeTypeName("#define SDL_MINOR_VERSION 32")]
        public const int SDL_MINOR_VERSION = 32;

        [NativeTypeName("#define SDL_PATCHLEVEL 10")]
        public const int SDL_PATCHLEVEL = 10;

        /// <include file='../Documentation/SDL_version.xml' path='doc/member[@name="SDL_COMPILEDVERSION"]/*'/>
        [NativeTypeName("#define SDL_COMPILEDVERSION SDL_VERSIONNUM(SDL_MAJOR_VERSION, SDL_MINOR_VERSION, SDL_PATCHLEVEL)")]
        public const int SDL_COMPILEDVERSION = ((2) * 1000 + (32) * 100 + (10));
    }
    #nullable restore
}
