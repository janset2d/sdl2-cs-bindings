using System.Runtime.InteropServices;
using System.Runtime.CompilerServices;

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
        [LibraryImport("SDL2", EntryPoint = "SDL_GetThreadName")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("const char *")]
        public static partial byte* SDL_GetThreadNamePtr(SDL_Thread thread);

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
            return SDL_ThreadID_CLong().Value;
        }

        [LibraryImport("SDL2", EntryPoint = "SDL_ThreadID")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("SDL_threadID")]
        private static partial CULong SDL_ThreadID_CLong();

        /// <include file='../Documentation/SDL_thread.xml' path='doc/member[@name="SDL_GetThreadID"]/*'/>
        [return: NativeTypeName("SDL_threadID")]
        public static ulong SDL_GetThreadID(SDL_Thread thread)
        {
            return SDL_GetThreadID_CLong(thread).Value;
        }

        [LibraryImport("SDL2", EntryPoint = "SDL_GetThreadID")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("SDL_threadID")]
        private static partial CULong SDL_GetThreadID_CLong(SDL_Thread thread);

        /// <include file='../Documentation/SDL_thread.xml' path='doc/member[@name="SDL_SetThreadPriority"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_SetThreadPriority(SDL_ThreadPriority priority);

        /// <include file='../Documentation/SDL_thread.xml' path='doc/member[@name="SDL_WaitThread"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial void SDL_WaitThread(SDL_Thread thread, int* status);

        /// <include file='../Documentation/SDL_thread.xml' path='doc/member[@name="SDL_WaitThread(SDL_Thread, out int)"]/*'/>
        public static void SDL_WaitThread(SDL_Thread thread, out int status)
        {
            int statusValue = default;
            SDL_WaitThread(thread, &statusValue);
            status = statusValue;
        }

        /// <include file='../Documentation/SDL_thread.xml' path='doc/member[@name="SDL_DetachThread"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial void SDL_DetachThread(SDL_Thread thread);

        /// <include file='../Documentation/SDL_thread.xml' path='doc/member[@name="SDL_TLSCreate"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("SDL_TLSID")]
        public static partial uint SDL_TLSCreate();

        /// <include file='../Documentation/SDL_thread.xml' path='doc/member[@name="SDL_TLSGet"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("void*")]
        public static partial nint SDL_TLSGet([NativeTypeName("SDL_TLSID")] uint id);

        /// <include file='../Documentation/SDL_thread.xml' path='doc/member[@name="SDL_TLSSet"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_TLSSet([NativeTypeName("SDL_TLSID")] uint id, [NativeTypeName("const void *")] nint value, [NativeTypeName("SDL_TLSDestructorCallback")] delegate* unmanaged[Cdecl]<nint, void> destructor);

        /// <include file='../Documentation/SDL_thread.xml' path='doc/member[@name="SDL_TLSCleanup"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial void SDL_TLSCleanup();
    }
    #nullable restore
}
