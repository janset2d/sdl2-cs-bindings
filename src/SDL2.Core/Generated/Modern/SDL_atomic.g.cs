using System.Runtime.InteropServices;
using System.Runtime.CompilerServices;

namespace Janset.SDL2
{
    [StructLayout(LayoutKind.Sequential)]
    public partial struct SDL_atomic_t
    {
        public int value;
    }

    #nullable enable
    public static partial class SDL
    {
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static unsafe partial SDL_bool SDL_AtomicTryLock([NativeTypeName("SDL_SpinLock *")] int* @lock);

        public static SDL_bool SDL_AtomicTryLock(ref int @lock)
        {
            unsafe
            {
                fixed (int* lockPointer = &@lock)
                {
                    return SDL_AtomicTryLock(lockPointer);
                }
            }
        }

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static unsafe partial void SDL_AtomicLock([NativeTypeName("SDL_SpinLock *")] int* @lock);

        public static void SDL_AtomicLock(ref int @lock)
        {
            unsafe
            {
                fixed (int* lockPointer = &@lock)
                {
                    SDL_AtomicLock(lockPointer);
                }
            }
        }

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static unsafe partial void SDL_AtomicUnlock([NativeTypeName("SDL_SpinLock *")] int* @lock);

        public static void SDL_AtomicUnlock(ref int @lock)
        {
            unsafe
            {
                fixed (int* lockPointer = &@lock)
                {
                    SDL_AtomicUnlock(lockPointer);
                }
            }
        }

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial void SDL_MemoryBarrierReleaseFunction();

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial void SDL_MemoryBarrierAcquireFunction();

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static unsafe partial SDL_bool SDL_AtomicCAS(SDL_atomic_t* a, int oldval, int newval);

        public static SDL_bool SDL_AtomicCAS(ref SDL_atomic_t a, int oldval, int newval)
        {
            unsafe
            {
                fixed (SDL_atomic_t* aPointer = &a)
                {
                    return SDL_AtomicCAS(aPointer, oldval, newval);
                }
            }
        }

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static unsafe partial int SDL_AtomicSet(SDL_atomic_t* a, int v);

        public static int SDL_AtomicSet(ref SDL_atomic_t a, int v)
        {
            unsafe
            {
                fixed (SDL_atomic_t* aPointer = &a)
                {
                    return SDL_AtomicSet(aPointer, v);
                }
            }
        }

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static unsafe partial int SDL_AtomicGet(SDL_atomic_t* a);

        public static int SDL_AtomicGet(ref SDL_atomic_t a)
        {
            unsafe
            {
                fixed (SDL_atomic_t* aPointer = &a)
                {
                    return SDL_AtomicGet(aPointer);
                }
            }
        }

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static unsafe partial int SDL_AtomicAdd(SDL_atomic_t* a, int v);

        public static int SDL_AtomicAdd(ref SDL_atomic_t a, int v)
        {
            unsafe
            {
                fixed (SDL_atomic_t* aPointer = &a)
                {
                    return SDL_AtomicAdd(aPointer, v);
                }
            }
        }

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static unsafe partial SDL_bool SDL_AtomicCASPtr([NativeTypeName("void **")] nint* a, [NativeTypeName("void*")] nint oldval, [NativeTypeName("void*")] nint newval);

        public static unsafe SDL_bool SDL_AtomicCASPtr(ref nint a, nint oldval, nint newval)
        {
            unsafe
            {
                fixed (nint* aPointer = &a)
                {
                    return SDL_AtomicCASPtr(aPointer, oldval, newval);
                }
            }
        }

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("void*")]
        public static unsafe partial nint SDL_AtomicSetPtr([NativeTypeName("void **")] nint* a, [NativeTypeName("void*")] nint v);

        public static unsafe nint SDL_AtomicSetPtr(ref nint a, nint v)
        {
            unsafe
            {
                fixed (nint* aPointer = &a)
                {
                    return SDL_AtomicSetPtr(aPointer, v);
                }
            }
        }

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("void*")]
        public static unsafe partial nint SDL_AtomicGetPtr([NativeTypeName("void **")] nint* a);

        public static unsafe nint SDL_AtomicGetPtr(ref nint a)
        {
            unsafe
            {
                fixed (nint* aPointer = &a)
                {
                    return SDL_AtomicGetPtr(aPointer);
                }
            }
        }
    }
    #nullable restore
}
