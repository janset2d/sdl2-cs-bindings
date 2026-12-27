using System;
using System.Runtime.InteropServices;

namespace Janset.SDL2
{

    /// <include file='../Documentation/SDL_thread.xml' path='doc/member[@name="SDL_ThreadPriority"]/*'/>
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
        /// <include file='../Documentation/SDL_thread.xml' path='doc/member[@name="SDL_GetThreadName"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, EntryPoint = "SDL_GetThreadName")]
        [return: NativeTypeName("const char *")]
        public static extern byte* SDL_GetThreadNamePtr(SDL_Thread thread);

        /// <include file='../Documentation/SDL_thread.xml' path='doc/member[@name="SDL_GetThreadName(SDL_Thread)"]/*'/>
        public static string? SDL_GetThreadName(SDL_Thread thread)
        {
            var result = (nint)SDL_GetThreadNamePtr(thread);
            return result == 0 ? null : NativeText.Read(result);
        }

        /// <include file='../Documentation/SDL_thread.xml' path='doc/member[@name="SDL_ThreadID"]/*'/>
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

        /// <include file='../Documentation/SDL_thread.xml' path='doc/member[@name="SDL_GetThreadID"]/*'/>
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

        /// <include file='../Documentation/SDL_thread.xml' path='doc/member[@name="SDL_SetThreadPriority"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_SetThreadPriority(SDL_ThreadPriority priority);

        /// <include file='../Documentation/SDL_thread.xml' path='doc/member[@name="SDL_WaitThread"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SDL_WaitThread(SDL_Thread thread, int* status);

        /// <include file='../Documentation/SDL_thread.xml' path='doc/member[@name="SDL_WaitThread(SDL_Thread, out int)"]/*'/>
        public static void SDL_WaitThread(SDL_Thread thread, out int status)
        {
            int statusValue = default;
            SDL_WaitThread(thread, &statusValue);
            status = statusValue;
        }

        /// <include file='../Documentation/SDL_thread.xml' path='doc/member[@name="SDL_DetachThread"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SDL_DetachThread(SDL_Thread thread);

        /// <include file='../Documentation/SDL_thread.xml' path='doc/member[@name="SDL_TLSCreate"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        [return: NativeTypeName("SDL_TLSID")]
        public static extern uint SDL_TLSCreate();

        /// <include file='../Documentation/SDL_thread.xml' path='doc/member[@name="SDL_TLSGet"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        [return: NativeTypeName("void*")]
        public static extern nint SDL_TLSGet([NativeTypeName("SDL_TLSID")] uint id);

        /// <include file='../Documentation/SDL_thread.xml' path='doc/member[@name="SDL_TLSSet"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_TLSSet([NativeTypeName("SDL_TLSID")] uint id, [NativeTypeName("const void *")] nint value, [NativeTypeName("SDL_TLSDestructorCallback")] delegate* unmanaged[Cdecl]<nint, void> destructor);

        /// <include file='../Documentation/SDL_thread.xml' path='doc/member[@name="SDL_TLSCleanup"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SDL_TLSCleanup();
    }
    #nullable restore
}
