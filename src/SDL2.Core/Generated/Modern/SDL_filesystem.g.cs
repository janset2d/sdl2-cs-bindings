using System.Runtime.InteropServices;
using System.Runtime.CompilerServices;

namespace Janset.SDL2
{
    #nullable enable
    public static partial class SDL
    {
        [LibraryImport("SDL2", EntryPoint = "SDL_GetBasePath")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("char *")]
        public static safe partial byte* SDL_GetBasePathPtr();

        public static string? SDL_GetBasePath()
        {
            unsafe
            {
                var result = (nint)SDL_GetBasePathPtr();
                return result == 0 ? null : NativeText.ReadAndFree(result);
            }
        }

        [LibraryImport("SDL2", EntryPoint = "SDL_GetPrefPath")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("char *")]
        public static unsafe partial byte* SDL_GetPrefPathPtr([NativeTypeName("const char *")] byte* org, [NativeTypeName("const char *")] byte* app);

        [System.Runtime.CompilerServices.OverloadResolutionPriority(1)]
        public static string? SDL_GetPrefPath(string org, string app)
        {
            unsafe
            {
                using var orgText = new NativeText(org ?? throw new ArgumentNullException(nameof(org)), stackalloc byte[NativeText.StackSize]);
                using var appText = new NativeText(app ?? throw new ArgumentNullException(nameof(app)), stackalloc byte[NativeText.StackSize]);
                fixed (byte* orgPointer = orgText)
                fixed (byte* appPointer = appText)
                {
                    var result = (nint)SDL_GetPrefPathPtr(orgPointer, appPointer);
                    return result == 0 ? null : NativeText.ReadAndFree(result);
                }
            }
        }

        public static string? SDL_GetPrefPath(ReadOnlySpan<byte> org, ReadOnlySpan<byte> app)
        {
            unsafe
            {
                using var orgText = new NativeText(org, stackalloc byte[NativeText.StackSize]);
                using var appText = new NativeText(app, stackalloc byte[NativeText.StackSize]);
                fixed (byte* orgPointer = orgText)
                fixed (byte* appPointer = appText)
                {
                    var result = (nint)SDL_GetPrefPathPtr(orgPointer, appPointer);
                    return result == 0 ? null : NativeText.ReadAndFree(result);
                }
            }
        }
    }
    #nullable restore
}
