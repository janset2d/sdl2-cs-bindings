using System.Runtime.InteropServices;
using System.Runtime.CompilerServices;

namespace Janset.SDL2
{
    /// <include file='../Documentation/SDL_atomic.xml' path='doc/member[@name="SDL_atomic_t"]/*'/>
    [StructLayout(LayoutKind.Sequential)]
    public partial struct SDL_atomic_t
    {
        public int value;
    }

    #nullable enable
    public static unsafe partial class SDL
    {
        /// <include file='../Documentation/SDL_atomic.xml' path='doc/member[@name="SDL_AtomicTryLock"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_bool SDL_AtomicTryLock([NativeTypeName("SDL_SpinLock *")] int* @lock);

        /// <include file='../Documentation/SDL_atomic.xml' path='doc/member[@name="SDL_AtomicTryLock(ref int)"]/*'/>
        public static SDL_bool SDL_AtomicTryLock(ref int @lock)
        {
            fixed (int* lockPointer = &@lock)
            {
                return SDL_AtomicTryLock(lockPointer);
            }
        }

        /// <include file='../Documentation/SDL_atomic.xml' path='doc/member[@name="SDL_AtomicLock"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial void SDL_AtomicLock([NativeTypeName("SDL_SpinLock *")] int* @lock);

        /// <include file='../Documentation/SDL_atomic.xml' path='doc/member[@name="SDL_AtomicLock(ref int)"]/*'/>
        public static void SDL_AtomicLock(ref int @lock)
        {
            fixed (int* lockPointer = &@lock)
            {
                SDL_AtomicLock(lockPointer);
            }
        }

        /// <include file='../Documentation/SDL_atomic.xml' path='doc/member[@name="SDL_AtomicUnlock"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial void SDL_AtomicUnlock([NativeTypeName("SDL_SpinLock *")] int* @lock);

        /// <include file='../Documentation/SDL_atomic.xml' path='doc/member[@name="SDL_AtomicUnlock(ref int)"]/*'/>
        public static void SDL_AtomicUnlock(ref int @lock)
        {
            fixed (int* lockPointer = &@lock)
            {
                SDL_AtomicUnlock(lockPointer);
            }
        }

        /// <include file='../Documentation/SDL_atomic.xml' path='doc/member[@name="SDL_MemoryBarrierReleaseFunction"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial void SDL_MemoryBarrierReleaseFunction();

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial void SDL_MemoryBarrierAcquireFunction();

        /// <include file='../Documentation/SDL_atomic.xml' path='doc/member[@name="SDL_AtomicCAS"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_bool SDL_AtomicCAS(SDL_atomic_t* a, int oldval, int newval);

        /// <include file='../Documentation/SDL_atomic.xml' path='doc/member[@name="SDL_AtomicCAS(ref SDL_atomic_t, int, int)"]/*'/>
        public static SDL_bool SDL_AtomicCAS(ref SDL_atomic_t a, int oldval, int newval)
        {
            fixed (SDL_atomic_t* aPointer = &a)
            {
                return SDL_AtomicCAS(aPointer, oldval, newval);
            }
        }

        /// <include file='../Documentation/SDL_atomic.xml' path='doc/member[@name="SDL_AtomicSet"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_AtomicSet(SDL_atomic_t* a, int v);

        /// <include file='../Documentation/SDL_atomic.xml' path='doc/member[@name="SDL_AtomicSet(ref SDL_atomic_t, int)"]/*'/>
        public static int SDL_AtomicSet(ref SDL_atomic_t a, int v)
        {
            fixed (SDL_atomic_t* aPointer = &a)
            {
                return SDL_AtomicSet(aPointer, v);
            }
        }

        /// <include file='../Documentation/SDL_atomic.xml' path='doc/member[@name="SDL_AtomicGet"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_AtomicGet(SDL_atomic_t* a);

        /// <include file='../Documentation/SDL_atomic.xml' path='doc/member[@name="SDL_AtomicGet(ref SDL_atomic_t)"]/*'/>
        public static int SDL_AtomicGet(ref SDL_atomic_t a)
        {
            fixed (SDL_atomic_t* aPointer = &a)
            {
                return SDL_AtomicGet(aPointer);
            }
        }

        /// <include file='../Documentation/SDL_atomic.xml' path='doc/member[@name="SDL_AtomicAdd"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_AtomicAdd(SDL_atomic_t* a, int v);

        /// <include file='../Documentation/SDL_atomic.xml' path='doc/member[@name="SDL_AtomicAdd(ref SDL_atomic_t, int)"]/*'/>
        public static int SDL_AtomicAdd(ref SDL_atomic_t a, int v)
        {
            fixed (SDL_atomic_t* aPointer = &a)
            {
                return SDL_AtomicAdd(aPointer, v);
            }
        }

        /// <include file='../Documentation/SDL_atomic.xml' path='doc/member[@name="SDL_AtomicCASPtr"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_bool SDL_AtomicCASPtr([NativeTypeName("void **")] nint* a, [NativeTypeName("void*")] nint oldval, [NativeTypeName("void*")] nint newval);

        /// <include file='../Documentation/SDL_atomic.xml' path='doc/member[@name="SDL_AtomicCASPtr(ref nint, nint, nint)"]/*'/>
        public static SDL_bool SDL_AtomicCASPtr(ref nint a, nint oldval, nint newval)
        {
            fixed (nint* aPointer = &a)
            {
                return SDL_AtomicCASPtr(aPointer, oldval, newval);
            }
        }

        /// <include file='../Documentation/SDL_atomic.xml' path='doc/member[@name="SDL_AtomicSetPtr"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("void*")]
        public static partial nint SDL_AtomicSetPtr([NativeTypeName("void **")] nint* a, [NativeTypeName("void*")] nint v);

        /// <include file='../Documentation/SDL_atomic.xml' path='doc/member[@name="SDL_AtomicSetPtr(ref nint, nint)"]/*'/>
        public static nint SDL_AtomicSetPtr(ref nint a, nint v)
        {
            fixed (nint* aPointer = &a)
            {
                return SDL_AtomicSetPtr(aPointer, v);
            }
        }

        /// <include file='../Documentation/SDL_atomic.xml' path='doc/member[@name="SDL_AtomicGetPtr"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("void*")]
        public static partial nint SDL_AtomicGetPtr([NativeTypeName("void **")] nint* a);

        /// <include file='../Documentation/SDL_atomic.xml' path='doc/member[@name="SDL_AtomicGetPtr(ref nint)"]/*'/>
        public static nint SDL_AtomicGetPtr(ref nint a)
        {
            fixed (nint* aPointer = &a)
            {
                return SDL_AtomicGetPtr(aPointer);
            }
        }
    }
    #nullable restore
}
