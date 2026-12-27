using System.Runtime.InteropServices;

namespace Janset.SDL2
{
    #nullable enable
    public static unsafe partial class SDL
    {
        /// <include file='../Documentation/SDL_loadso.xml' path='doc/member[@name="SDL_LoadObject"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        [return: NativeTypeName("void*")]
        public static extern nint SDL_LoadObject([NativeTypeName("const char *")] byte* sofile);

        /// <include file='../Documentation/SDL_loadso.xml' path='doc/member[@name="SDL_LoadFunction"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, EntryPoint = "SDL_LoadFunction")]
        [return: NativeTypeName("void*")]
        public static extern nint SDL_LoadFunctionPtr([NativeTypeName("void*")] nint handle, [NativeTypeName("const char *")] byte* name);

        /// <include file='../Documentation/SDL_loadso.xml' path='doc/member[@name="SDL_LoadFunction(nint, string)"]/*'/>
        [System.Runtime.CompilerServices.OverloadResolutionPriority(1)]
        public static nint SDL_LoadFunction(nint handle, string name)
        {
            using var nameText = new NativeText(name ?? throw new ArgumentNullException(nameof(name)), stackalloc byte[NativeText.StackSize]);
            fixed (byte* namePointer = nameText)
            {
                return SDL_LoadFunctionPtr(handle, namePointer);
            }
        }

        /// <inheritdoc cref="SDL_LoadFunction(nint, string)"/>
        public static nint SDL_LoadFunction(nint handle, ReadOnlySpan<byte> name)
        {
            using var nameText = new NativeText(name, stackalloc byte[NativeText.StackSize]);
            fixed (byte* namePointer = nameText)
            {
                return SDL_LoadFunctionPtr(handle, namePointer);
            }
        }

        /// <include file='../Documentation/SDL_loadso.xml' path='doc/member[@name="SDL_UnloadObject"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SDL_UnloadObject([NativeTypeName("void*")] nint handle);
    }
    #nullable restore
}
