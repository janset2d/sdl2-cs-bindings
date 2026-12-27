using System.Runtime.InteropServices;
using System.Runtime.CompilerServices;

namespace Janset.SDL2
{

    public enum SDL_ThreadPriority : int
    {
        SDL_THREAD_PRIORITY_LOW,
        SDL_THREAD_PRIORITY_NORMAL,
        SDL_THREAD_PRIORITY_HIGH,
        SDL_THREAD_PRIORITY_TIME_CRITICAL,
    }

    #nullable enable
    public static unsafe partial class SDL
    {
        [LibraryImport("SDL2", EntryPoint = "SDL_GetThreadName")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("const char *")]
        public static partial byte* SDL_GetThreadNamePtr(SDL_Thread thread);

        public static string? SDL_GetThreadName(SDL_Thread thread)
        {
            var result = (nint)SDL_GetThreadNamePtr(thread);
            return result == 0 ? null : NativeText.Read(result);
        }

        [return: NativeTypeName("SDL_threadID")]
        public static ulong SDL_ThreadID()
        {
            return SDL_ThreadID_CLong().Value;
        }

        [LibraryImport("SDL2", EntryPoint = "SDL_ThreadID")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("SDL_threadID")]
        private static partial CULong SDL_ThreadID_CLong();

        [return: NativeTypeName("SDL_threadID")]
        public static ulong SDL_GetThreadID(SDL_Thread thread)
        {
            return SDL_GetThreadID_CLong(thread).Value;
        }

        [LibraryImport("SDL2", EntryPoint = "SDL_GetThreadID")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("SDL_threadID")]
        private static partial CULong SDL_GetThreadID_CLong(SDL_Thread thread);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_SetThreadPriority(SDL_ThreadPriority priority);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial void SDL_WaitThread(SDL_Thread thread, int* status);

        public static void SDL_WaitThread(SDL_Thread thread, out int status)
        {
            int statusValue = default;
            SDL_WaitThread(thread, &statusValue);
            status = statusValue;
        }

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial void SDL_DetachThread(SDL_Thread thread);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("SDL_TLSID")]
        public static partial uint SDL_TLSCreate();

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("void*")]
        public static partial nint SDL_TLSGet([NativeTypeName("SDL_TLSID")] uint id);

        /// <remarks>An exception must not leave the callback: on Windows it ends the call of SDL halfway and leaves the lock of SDL held.</remarks>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_TLSSet([NativeTypeName("SDL_TLSID")] uint id, [NativeTypeName("const void *")] nint value, [NativeTypeName("SDL_TLSDestructorCallback")] delegate* unmanaged[Cdecl]<nint, void> destructor);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial void SDL_TLSCleanup();
    }
    #nullable restore
}
