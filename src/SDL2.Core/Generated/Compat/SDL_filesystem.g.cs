using System.Runtime.InteropServices;

namespace Janset.SDL2
{
    #nullable enable
    public static unsafe partial class SDL
    {
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, EntryPoint = "SDL_GetBasePath")]
        [return: NativeTypeName("char *")]
        public static extern byte* SDL_GetBasePathPtr();

        public static string? SDL_GetBasePath()
        {
            var result = (nint)SDL_GetBasePathPtr();
            return result == 0 ? null : NativeText.ReadAndFree(result);
        }

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, EntryPoint = "SDL_GetPrefPath")]
        [return: NativeTypeName("char *")]
        public static extern byte* SDL_GetPrefPathPtr([NativeTypeName("const char *")] byte* org, [NativeTypeName("const char *")] byte* app);

        [System.Runtime.CompilerServices.OverloadResolutionPriority(1)]
        public static string? SDL_GetPrefPath(string org, string app)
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

        public static string? SDL_GetPrefPath(ReadOnlySpan<byte> org, ReadOnlySpan<byte> app)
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
    #nullable restore
}
