using System.Runtime.InteropServices;

namespace Janset.SDL2
{
    #nullable enable
    public static unsafe partial class SDL
    {
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        [return: NativeTypeName("void*")]
        public static extern nint SDL_LoadObject([NativeTypeName("const char *")] byte* sofile);

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, EntryPoint = "SDL_LoadFunction")]
        [return: NativeTypeName("void*")]
        public static extern nint SDL_LoadFunctionPtr([NativeTypeName("void*")] nint handle, [NativeTypeName("const char *")] byte* name);

        [System.Runtime.CompilerServices.OverloadResolutionPriority(1)]
        public static nint SDL_LoadFunction(nint handle, string name)
        {
            using var nameText = new NativeText(name ?? throw new ArgumentNullException(nameof(name)), stackalloc byte[NativeText.StackSize]);
            fixed (byte* namePointer = nameText)
            {
                return SDL_LoadFunctionPtr(handle, namePointer);
            }
        }

        public static nint SDL_LoadFunction(nint handle, ReadOnlySpan<byte> name)
        {
            using var nameText = new NativeText(name, stackalloc byte[NativeText.StackSize]);
            fixed (byte* namePointer = nameText)
            {
                return SDL_LoadFunctionPtr(handle, namePointer);
            }
        }

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SDL_UnloadObject([NativeTypeName("void*")] nint handle);
    }
    #nullable restore
}
