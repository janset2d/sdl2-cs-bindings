using System;
using System.Runtime.InteropServices;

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
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, EntryPoint = "SDL_GetThreadName")]
        [return: NativeTypeName("const char *")]
        public static extern byte* SDL_GetThreadNamePtr(SDL_Thread thread);

        public static string? SDL_GetThreadName(SDL_Thread thread)
        {
            var result = (nint)SDL_GetThreadNamePtr(thread);
            return result == 0 ? null : NativeText.Read(result);
        }

        [return: NativeTypeName("SDL_threadID")]
        public static ulong SDL_ThreadID()
        {
            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
                return SDL_ThreadID_Win32();
            return (ulong)SDL_ThreadID_Unix64();
        }

        [DllImport("SDL2", EntryPoint = "SDL_ThreadID", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        [return: NativeTypeName("SDL_threadID")]
        private static extern uint SDL_ThreadID_Win32();

        [DllImport("SDL2", EntryPoint = "SDL_ThreadID", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        [return: NativeTypeName("SDL_threadID")]
        private static extern nuint SDL_ThreadID_Unix64();

        [return: NativeTypeName("SDL_threadID")]
        public static ulong SDL_GetThreadID(SDL_Thread thread)
        {
            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
                return SDL_GetThreadID_Win32(thread);
            return (ulong)SDL_GetThreadID_Unix64(thread);
        }

        [DllImport("SDL2", EntryPoint = "SDL_GetThreadID", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        [return: NativeTypeName("SDL_threadID")]
        private static extern uint SDL_GetThreadID_Win32(SDL_Thread thread);

        [DllImport("SDL2", EntryPoint = "SDL_GetThreadID", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        [return: NativeTypeName("SDL_threadID")]
        private static extern nuint SDL_GetThreadID_Unix64(SDL_Thread thread);

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_SetThreadPriority(SDL_ThreadPriority priority);

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SDL_WaitThread(SDL_Thread thread, int* status);

        public static void SDL_WaitThread(SDL_Thread thread, out int status)
        {
            int statusValue = default;
            SDL_WaitThread(thread, &statusValue);
            status = statusValue;
        }

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SDL_DetachThread(SDL_Thread thread);

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        [return: NativeTypeName("SDL_TLSID")]
        public static extern uint SDL_TLSCreate();

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        [return: NativeTypeName("void*")]
        public static extern nint SDL_TLSGet([NativeTypeName("SDL_TLSID")] uint id);

        /// <remarks>An exception must not leave the callback: on Windows it ends the call of SDL halfway and leaves the lock of SDL held.</remarks>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_TLSSet([NativeTypeName("SDL_TLSID")] uint id, [NativeTypeName("const void *")] nint value, [NativeTypeName("SDL_TLSDestructorCallback")] delegate* unmanaged[Cdecl]<nint, void> destructor);

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SDL_TLSCleanup();
    }
    #nullable restore
}
