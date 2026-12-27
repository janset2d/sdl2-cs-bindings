using System.Runtime.InteropServices;

namespace Janset.SDL2
{
    [StructLayout(LayoutKind.Sequential)]
    public partial struct SDL_atomic_t
    {
        public int value;
    }

    #nullable enable
    public static unsafe partial class SDL
    {
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_bool SDL_AtomicTryLock([NativeTypeName("SDL_SpinLock *")] int* @lock);

        public static SDL_bool SDL_AtomicTryLock(ref int @lock)
        {
            fixed (int* lockPointer = &@lock)
            {
                return SDL_AtomicTryLock(lockPointer);
            }
        }

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SDL_AtomicLock([NativeTypeName("SDL_SpinLock *")] int* @lock);

        public static void SDL_AtomicLock(ref int @lock)
        {
            fixed (int* lockPointer = &@lock)
            {
                SDL_AtomicLock(lockPointer);
            }
        }

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SDL_AtomicUnlock([NativeTypeName("SDL_SpinLock *")] int* @lock);

        public static void SDL_AtomicUnlock(ref int @lock)
        {
            fixed (int* lockPointer = &@lock)
            {
                SDL_AtomicUnlock(lockPointer);
            }
        }

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SDL_MemoryBarrierReleaseFunction();

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SDL_MemoryBarrierAcquireFunction();

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_bool SDL_AtomicCAS(SDL_atomic_t* a, int oldval, int newval);

        public static SDL_bool SDL_AtomicCAS(ref SDL_atomic_t a, int oldval, int newval)
        {
            fixed (SDL_atomic_t* aPointer = &a)
            {
                return SDL_AtomicCAS(aPointer, oldval, newval);
            }
        }

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_AtomicSet(SDL_atomic_t* a, int v);

        public static int SDL_AtomicSet(ref SDL_atomic_t a, int v)
        {
            fixed (SDL_atomic_t* aPointer = &a)
            {
                return SDL_AtomicSet(aPointer, v);
            }
        }

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_AtomicGet(SDL_atomic_t* a);

        public static int SDL_AtomicGet(ref SDL_atomic_t a)
        {
            fixed (SDL_atomic_t* aPointer = &a)
            {
                return SDL_AtomicGet(aPointer);
            }
        }

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_AtomicAdd(SDL_atomic_t* a, int v);

        public static int SDL_AtomicAdd(ref SDL_atomic_t a, int v)
        {
            fixed (SDL_atomic_t* aPointer = &a)
            {
                return SDL_AtomicAdd(aPointer, v);
            }
        }

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_bool SDL_AtomicCASPtr([NativeTypeName("void **")] nint* a, [NativeTypeName("void*")] nint oldval, [NativeTypeName("void*")] nint newval);

        public static SDL_bool SDL_AtomicCASPtr(ref nint a, nint oldval, nint newval)
        {
            fixed (nint* aPointer = &a)
            {
                return SDL_AtomicCASPtr(aPointer, oldval, newval);
            }
        }

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        [return: NativeTypeName("void*")]
        public static extern nint SDL_AtomicSetPtr([NativeTypeName("void **")] nint* a, [NativeTypeName("void*")] nint v);

        public static nint SDL_AtomicSetPtr(ref nint a, nint v)
        {
            fixed (nint* aPointer = &a)
            {
                return SDL_AtomicSetPtr(aPointer, v);
            }
        }

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        [return: NativeTypeName("void*")]
        public static extern nint SDL_AtomicGetPtr([NativeTypeName("void **")] nint* a);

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
