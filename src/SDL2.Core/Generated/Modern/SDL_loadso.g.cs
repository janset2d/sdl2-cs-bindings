using System.Runtime.InteropServices;
using System.Runtime.CompilerServices;

namespace Janset.SDL2
{
    #nullable enable
    public static partial class SDL
    {
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("void*")]
        public static unsafe partial nint SDL_LoadObject([NativeTypeName("const char *")] byte* sofile);

        [LibraryImport("SDL2", EntryPoint = "SDL_LoadFunction")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("void*")]
        public static unsafe partial nint SDL_LoadFunctionPtr([NativeTypeName("void*")] nint handle, [NativeTypeName("const char *")] byte* name);

        [System.Runtime.CompilerServices.OverloadResolutionPriority(1)]
        public static unsafe nint SDL_LoadFunction(nint handle, string name)
        {
            unsafe
            {
                using var nameText = new NativeText(name ?? throw new ArgumentNullException(nameof(name)), stackalloc byte[NativeText.StackSize]);
                fixed (byte* namePointer = nameText)
                {
                    return SDL_LoadFunctionPtr(handle, namePointer);
                }
            }
        }

        public static unsafe nint SDL_LoadFunction(nint handle, ReadOnlySpan<byte> name)
        {
            unsafe
            {
                using var nameText = new NativeText(name, stackalloc byte[NativeText.StackSize]);
                fixed (byte* namePointer = nameText)
                {
                    return SDL_LoadFunctionPtr(handle, namePointer);
                }
            }
        }

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static unsafe partial void SDL_UnloadObject([NativeTypeName("void*")] nint handle);
    }
    #nullable restore
}
