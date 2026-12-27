using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Janset.SDL2
{

    #nullable enable
    public static unsafe partial class SDL
    {
        /// <include file='../Documentation/SDL_guid.xml' path='doc/member[@name="SDL_GUIDToString"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial void SDL_GUIDToString(Guid guid, [NativeTypeName("char *")] byte* pszGUID, int cbGUID);

        /// <include file='../Documentation/SDL_guid.xml' path='doc/member[@name="SDL_GUIDToString(Guid, Span{byte})"]/*'/>
        public static void SDL_GUIDToString(Guid guid, Span<byte> pszGUID)
        {
            byte pszGUIDEmpty = default;
            fixed (byte* pszGUIDPointer = pszGUID)
            {
                SDL_GUIDToString(guid, pszGUIDPointer != null ? pszGUIDPointer : &pszGUIDEmpty, pszGUID.Length);
            }
        }

        /// <include file='../Documentation/SDL_guid.xml' path='doc/member[@name="SDL_GUIDFromString"]/*'/>
        [LibraryImport("SDL2", EntryPoint = "SDL_GUIDFromString")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial Guid SDL_GUIDFromStringPtr([NativeTypeName("const char *")] byte* pchGUID);

        /// <include file='../Documentation/SDL_guid.xml' path='doc/member[@name="SDL_GUIDFromString(string)"]/*'/>
        [System.Runtime.CompilerServices.OverloadResolutionPriority(1)]
        public static Guid SDL_GUIDFromString(string pchGUID)
        {
            using var pchGUIDText = new NativeText(pchGUID ?? throw new ArgumentNullException(nameof(pchGUID)), stackalloc byte[NativeText.StackSize]);
            fixed (byte* pchGUIDPointer = pchGUIDText)
            {
                return SDL_GUIDFromStringPtr(pchGUIDPointer);
            }
        }

        /// <inheritdoc cref="SDL_GUIDFromString(string)"/>
        public static Guid SDL_GUIDFromString(ReadOnlySpan<byte> pchGUID)
        {
            using var pchGUIDText = new NativeText(pchGUID, stackalloc byte[NativeText.StackSize]);
            fixed (byte* pchGUIDPointer = pchGUIDText)
            {
                return SDL_GUIDFromStringPtr(pchGUIDPointer);
            }
        }
    }
    #nullable restore
}
