using System.Runtime.InteropServices;

namespace Janset.SDL2.FrameworkCallbacks;

/// <summary>Compat-style SDL2 imports with typed callbacks and typed struct pointers.</summary>
public static unsafe class FrameworkCallbackNative
{
    private const string Library = "SDL2";

    public static FrameworkRWops* SDL_RWFromMem(void* mem, int size) => (FrameworkRWops*)Imports.SDL_RWFromMemNative(mem, size);

    public static FrameworkRWops* SDL_AllocRW() => (FrameworkRWops*)Imports.SDL_AllocRWNative();

    public static void SDL_FreeRW(FrameworkRWops* area) => Imports.SDL_FreeRWNative(area);

    public static long SDL_RWsize(FrameworkRWops* context) => Imports.SDL_RWsizeNative(context);

    public static long SDL_RWseek(FrameworkRWops* context, long offset, int whence) => Imports.SDL_RWseekNative(context, offset, whence);

    public static nuint SDL_RWread(FrameworkRWops* context, void* buffer, nuint size, nuint maxnum) => Imports.SDL_RWreadNative(context, buffer, size, maxnum);

    public static int SDL_RWclose(FrameworkRWops* context) => Imports.SDL_RWcloseNative(context);

    [DllImport(Library, CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
    public static extern void SDL_qsort(void* @base, nuint nmemb, nuint size, delegate* unmanaged[Cdecl]<void*, void*, int> compare);

    [DllImport(Library, CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
    public static extern void SDL_LogGetOutputFunction(delegate* unmanaged[Cdecl]<void*, int, int, byte*, void>* callback, void** userdata);

    [DllImport(Library, CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
    public static extern void SDL_LogSetOutputFunction(delegate* unmanaged[Cdecl]<void*, int, int, byte*, void> callback, void* userdata);

    /// <summary>Takes the struct pointer directly, which the .NET Framework marshaller rejects; the forwarders avoid it.</summary>
    [DllImport(Library, EntryPoint = "SDL_RWsize", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
    public static extern long SDL_RWsizeDirect(FrameworkRWops* context);

    /// <summary>The .NET Framework marshaller never sees <see cref="FrameworkRWops"/>: these imports take its pointer as <c>void*</c>.</summary>
    private static class Imports
    {
        [DllImport(Library, EntryPoint = "SDL_RWFromMem", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void* SDL_RWFromMemNative(void* mem, int size);

        [DllImport(Library, EntryPoint = "SDL_AllocRW", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void* SDL_AllocRWNative();

        [DllImport(Library, EntryPoint = "SDL_FreeRW", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SDL_FreeRWNative(void* area);

        [DllImport(Library, EntryPoint = "SDL_RWsize", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern long SDL_RWsizeNative(void* context);

        [DllImport(Library, EntryPoint = "SDL_RWseek", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern long SDL_RWseekNative(void* context, long offset, int whence);

        [DllImport(Library, EntryPoint = "SDL_RWread", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern nuint SDL_RWreadNative(void* context, void* buffer, nuint size, nuint maxnum);

        [DllImport(Library, EntryPoint = "SDL_RWclose", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_RWcloseNative(void* context);
    }
}
