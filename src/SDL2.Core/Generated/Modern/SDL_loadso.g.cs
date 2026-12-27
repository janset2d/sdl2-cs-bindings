using System.Runtime.InteropServices;
using System.Runtime.CompilerServices;

namespace Janset.SDL2
{
    #nullable enable
    public static unsafe partial class SDL
    {
        /// <include file='../Documentation/SDL_loadso.xml' path='doc/member[@name="SDL_LoadObject"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("void*")]
        public static partial nint SDL_LoadObject([NativeTypeName("const char *")] byte* sofile);

        /// <include file='../Documentation/SDL_loadso.xml' path='doc/member[@name="SDL_LoadFunction"]/*'/>
        [LibraryImport("SDL2", EntryPoint = "SDL_LoadFunction")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("void*")]
        public static partial nint SDL_LoadFunctionPtr([NativeTypeName("void*")] nint handle, [NativeTypeName("const char *")] byte* name);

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
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial void SDL_UnloadObject([NativeTypeName("void*")] nint handle);
    }
    #nullable restore
}
