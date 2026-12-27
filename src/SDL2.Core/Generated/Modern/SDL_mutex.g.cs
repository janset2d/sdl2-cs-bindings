using System.Runtime.InteropServices;
using System.Runtime.CompilerServices;

namespace Janset.SDL2
{

    public static unsafe partial class SDL
    {
        /// <include file='../Documentation/SDL_mutex.xml' path='doc/member[@name="SDL_CreateMutex"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_mutex SDL_CreateMutex();

        /// <include file='../Documentation/SDL_mutex.xml' path='doc/member[@name="SDL_LockMutex"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_LockMutex(SDL_mutex mutex);

        /// <include file='../Documentation/SDL_mutex.xml' path='doc/member[@name="SDL_TryLockMutex"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_TryLockMutex(SDL_mutex mutex);

        /// <include file='../Documentation/SDL_mutex.xml' path='doc/member[@name="SDL_UnlockMutex"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_UnlockMutex(SDL_mutex mutex);

        /// <include file='../Documentation/SDL_mutex.xml' path='doc/member[@name="SDL_DestroyMutex"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial void SDL_DestroyMutex(SDL_mutex mutex);

        /// <include file='../Documentation/SDL_mutex.xml' path='doc/member[@name="SDL_CreateSemaphore"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_sem SDL_CreateSemaphore([NativeTypeName("Uint32")] uint initial_value);

        /// <include file='../Documentation/SDL_mutex.xml' path='doc/member[@name="SDL_DestroySemaphore"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial void SDL_DestroySemaphore(SDL_sem sem);

        /// <include file='../Documentation/SDL_mutex.xml' path='doc/member[@name="SDL_SemWait"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_SemWait(SDL_sem sem);

        /// <include file='../Documentation/SDL_mutex.xml' path='doc/member[@name="SDL_SemTryWait"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_SemTryWait(SDL_sem sem);

        /// <include file='../Documentation/SDL_mutex.xml' path='doc/member[@name="SDL_SemWaitTimeout"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_SemWaitTimeout(SDL_sem sem, [NativeTypeName("Uint32")] uint timeout);

        /// <include file='../Documentation/SDL_mutex.xml' path='doc/member[@name="SDL_SemPost"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_SemPost(SDL_sem sem);

        /// <include file='../Documentation/SDL_mutex.xml' path='doc/member[@name="SDL_SemValue"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("Uint32")]
        public static partial uint SDL_SemValue(SDL_sem sem);

        /// <include file='../Documentation/SDL_mutex.xml' path='doc/member[@name="SDL_CreateCond"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_cond SDL_CreateCond();

        /// <include file='../Documentation/SDL_mutex.xml' path='doc/member[@name="SDL_DestroyCond"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial void SDL_DestroyCond(SDL_cond cond);

        /// <include file='../Documentation/SDL_mutex.xml' path='doc/member[@name="SDL_CondSignal"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_CondSignal(SDL_cond cond);

        /// <include file='../Documentation/SDL_mutex.xml' path='doc/member[@name="SDL_CondBroadcast"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_CondBroadcast(SDL_cond cond);

        /// <include file='../Documentation/SDL_mutex.xml' path='doc/member[@name="SDL_CondWait"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_CondWait(SDL_cond cond, SDL_mutex mutex);

        /// <include file='../Documentation/SDL_mutex.xml' path='doc/member[@name="SDL_CondWaitTimeout"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_CondWaitTimeout(SDL_cond cond, SDL_mutex mutex, [NativeTypeName("Uint32")] uint ms);

        /// <include file='../Documentation/SDL_mutex.xml' path='doc/member[@name="SDL_MUTEX_TIMEDOUT"]/*'/>
        [NativeTypeName("#define SDL_MUTEX_TIMEDOUT 1")]
        public const int SDL_MUTEX_TIMEDOUT = 1;

        /// <include file='../Documentation/SDL_mutex.xml' path='doc/member[@name="SDL_MUTEX_MAXWAIT"]/*'/>
        [NativeTypeName("#define SDL_MUTEX_MAXWAIT (~(Uint32)0)")]
        public const uint SDL_MUTEX_MAXWAIT = (~(uint)(0));
    }
}
