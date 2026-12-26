using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Janset.SDL2
{

    #nullable enable
    public static unsafe partial class SDL
    {
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial void SDL_GUIDToString(Guid guid, [NativeTypeName("char *")] byte* pszGUID, int cbGUID);

        [LibraryImport("SDL2", EntryPoint = "SDL_GUIDFromString")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial Guid SDL_GUIDFromStringPtr([NativeTypeName("const char *")] byte* pchGUID);

        [System.Runtime.CompilerServices.OverloadResolutionPriority(1)]
        public static Guid SDL_GUIDFromString(string pchGUID)
        {
            using var pchGUIDText = new NativeText(pchGUID ?? throw new ArgumentNullException(nameof(pchGUID)), stackalloc byte[NativeText.StackSize]);
            fixed (byte* pchGUIDPointer = pchGUIDText)
            {
                return SDL_GUIDFromStringPtr(pchGUIDPointer);
            }
        }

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
