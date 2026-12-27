using System.Runtime.InteropServices;

namespace Janset.SDL2
{

    public static unsafe partial class SDL
    {
        /// <include file='../Documentation/SDL_mutex.xml' path='doc/member[@name="SDL_CreateMutex"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_mutex SDL_CreateMutex();

        /// <include file='../Documentation/SDL_mutex.xml' path='doc/member[@name="SDL_LockMutex"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_LockMutex(SDL_mutex mutex);

        /// <include file='../Documentation/SDL_mutex.xml' path='doc/member[@name="SDL_TryLockMutex"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_TryLockMutex(SDL_mutex mutex);

        /// <include file='../Documentation/SDL_mutex.xml' path='doc/member[@name="SDL_UnlockMutex"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_UnlockMutex(SDL_mutex mutex);

        /// <include file='../Documentation/SDL_mutex.xml' path='doc/member[@name="SDL_DestroyMutex"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SDL_DestroyMutex(SDL_mutex mutex);

        /// <include file='../Documentation/SDL_mutex.xml' path='doc/member[@name="SDL_CreateSemaphore"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_sem SDL_CreateSemaphore([NativeTypeName("Uint32")] uint initial_value);

        /// <include file='../Documentation/SDL_mutex.xml' path='doc/member[@name="SDL_DestroySemaphore"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SDL_DestroySemaphore(SDL_sem sem);

        /// <include file='../Documentation/SDL_mutex.xml' path='doc/member[@name="SDL_SemWait"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_SemWait(SDL_sem sem);

        /// <include file='../Documentation/SDL_mutex.xml' path='doc/member[@name="SDL_SemTryWait"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_SemTryWait(SDL_sem sem);

        /// <include file='../Documentation/SDL_mutex.xml' path='doc/member[@name="SDL_SemWaitTimeout"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_SemWaitTimeout(SDL_sem sem, [NativeTypeName("Uint32")] uint timeout);

        /// <include file='../Documentation/SDL_mutex.xml' path='doc/member[@name="SDL_SemPost"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_SemPost(SDL_sem sem);

        /// <include file='../Documentation/SDL_mutex.xml' path='doc/member[@name="SDL_SemValue"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        [return: NativeTypeName("Uint32")]
        public static extern uint SDL_SemValue(SDL_sem sem);

        /// <include file='../Documentation/SDL_mutex.xml' path='doc/member[@name="SDL_CreateCond"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_cond SDL_CreateCond();

        /// <include file='../Documentation/SDL_mutex.xml' path='doc/member[@name="SDL_DestroyCond"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SDL_DestroyCond(SDL_cond cond);

        /// <include file='../Documentation/SDL_mutex.xml' path='doc/member[@name="SDL_CondSignal"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_CondSignal(SDL_cond cond);

        /// <include file='../Documentation/SDL_mutex.xml' path='doc/member[@name="SDL_CondBroadcast"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_CondBroadcast(SDL_cond cond);

        /// <include file='../Documentation/SDL_mutex.xml' path='doc/member[@name="SDL_CondWait"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_CondWait(SDL_cond cond, SDL_mutex mutex);

        /// <include file='../Documentation/SDL_mutex.xml' path='doc/member[@name="SDL_CondWaitTimeout"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_CondWaitTimeout(SDL_cond cond, SDL_mutex mutex, [NativeTypeName("Uint32")] uint ms);

        /// <include file='../Documentation/SDL_mutex.xml' path='doc/member[@name="SDL_MUTEX_TIMEDOUT"]/*'/>
        [NativeTypeName("#define SDL_MUTEX_TIMEDOUT 1")]
        public const int SDL_MUTEX_TIMEDOUT = 1;

        /// <include file='../Documentation/SDL_mutex.xml' path='doc/member[@name="SDL_MUTEX_MAXWAIT"]/*'/>
        [NativeTypeName("#define SDL_MUTEX_MAXWAIT (~(Uint32)0)")]
        public const uint SDL_MUTEX_MAXWAIT = (~(uint)(0));
    }
}
