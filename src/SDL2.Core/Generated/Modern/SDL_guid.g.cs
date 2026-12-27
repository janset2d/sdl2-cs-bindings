using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Janset.SDL2
{

    #nullable enable
    public static partial class SDL
    {
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static unsafe partial void SDL_GUIDToString(Guid guid, [NativeTypeName("char *")] byte* pszGUID, int cbGUID);

        public static void SDL_GUIDToString(Guid guid, Span<byte> pszGUID)
        {
            unsafe
            {
                byte pszGUIDEmpty = default;
                fixed (byte* pszGUIDPointer = pszGUID)
                {
                    SDL_GUIDToString(guid, pszGUIDPointer != null ? pszGUIDPointer : &pszGUIDEmpty, pszGUID.Length);
                }
            }
        }

        [LibraryImport("SDL2", EntryPoint = "SDL_GUIDFromString")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static unsafe partial Guid SDL_GUIDFromStringPtr([NativeTypeName("const char *")] byte* pchGUID);

        [System.Runtime.CompilerServices.OverloadResolutionPriority(1)]
        public static Guid SDL_GUIDFromString(string pchGUID)
        {
            unsafe
            {
                using var pchGUIDText = new NativeText(pchGUID ?? throw new ArgumentNullException(nameof(pchGUID)), stackalloc byte[NativeText.StackSize]);
                fixed (byte* pchGUIDPointer = pchGUIDText)
                {
                    return SDL_GUIDFromStringPtr(pchGUIDPointer);
                }
            }
        }

        public static Guid SDL_GUIDFromString(ReadOnlySpan<byte> pchGUID)
        {
            unsafe
            {
                using var pchGUIDText = new NativeText(pchGUID, stackalloc byte[NativeText.StackSize]);
                fixed (byte* pchGUIDPointer = pchGUIDText)
                {
                    return SDL_GUIDFromStringPtr(pchGUIDPointer);
                }
            }
        }
    }
    #nullable restore
}
