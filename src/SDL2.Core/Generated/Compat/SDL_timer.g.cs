using System;
using System.Runtime.InteropServices;

namespace Janset.SDL2
{

    #nullable enable
    public delegate uint SDL_TimerCallback(uint interval);

    public static unsafe partial class SDL
    {
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        [return: NativeTypeName("Uint32")]
        public static extern uint SDL_GetTicks();

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        [return: NativeTypeName("Uint64")]
        public static extern ulong SDL_GetTicks64();

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        [return: NativeTypeName("Uint64")]
        public static extern ulong SDL_GetPerformanceCounter();

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        [return: NativeTypeName("Uint64")]
        public static extern ulong SDL_GetPerformanceFrequency();

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SDL_Delay([NativeTypeName("Uint32")] uint ms);

        /// <remarks>An exception must not leave the callback: on Windows it ends the call of SDL halfway and leaves the lock of SDL held.</remarks>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        [return: NativeTypeName("SDL_TimerID")]
        public static extern int SDL_AddTimer([NativeTypeName("Uint32")] uint interval, [NativeTypeName("SDL_TimerCallback")] delegate* unmanaged[Cdecl]<uint, nint, uint> callback, [NativeTypeName("void*")] nint param2);

        /// <summary>
        /// Takes a method or a lambda and keeps it alive until it returns zero or <c>SDL_RemoveTimer</c> ends it.
        /// An exception that leaves it ends the process.
        /// </summary>
        public static int SDL_AddTimer(uint interval, SDL_TimerCallback callback)
        {
            var number = SDL_AddTimerCallbacks.Table.Add(callback ?? throw new ArgumentNullException(nameof(callback)));
            SDL_RemoveTimer_Removed ??= SDL_AddTimerCallbacks.Table.RemoveResult;
            var result = SDL_AddTimer(interval, SDL_AddTimerCallbacks.Pointer, number);
            SDL_AddTimerCallbacks.Table.SetResult(number, result);
            return result;
        }

        private static class SDL_AddTimerCallbacks
        {
            internal static readonly CallbackTable<SDL_TimerCallback> Table = new CallbackTable<SDL_TimerCallback>();
            [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
            private delegate uint Native(uint interval, nint userdata);
            private static readonly Native Rooted = Run;
            internal static delegate* unmanaged[Cdecl]<uint, nint, uint> Pointer => (delegate* unmanaged[Cdecl]<uint, nint, uint> )Marshal.GetFunctionPointerForDelegate(Rooted);

            private static uint Run(uint interval, nint userdata)
            {
                try
                {
                    var next = Table.Find(userdata)?.Invoke(interval) ?? default;
                    if (next == 0)
                    {
                        Table.Remove(userdata);
                    }

                    return next;
                }
                catch (Exception error)
                {
                    CallbackFailure.End("SDL_AddTimer", error);
                    throw;
                }
            }
        }

        private static volatile Action<int>? SDL_RemoveTimer_Removed;

        public static SDL_bool SDL_RemoveTimer([NativeTypeName("SDL_TimerID")] int id)
        {
            var result = SDL_RemoveTimer_Import(id);
            SDL_RemoveTimer_Removed?.Invoke(id);
            return result;
        }

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, EntryPoint = "SDL_RemoveTimer")]
        private static extern SDL_bool SDL_RemoveTimer_Import([NativeTypeName("SDL_TimerID")] int id);
    }
    #nullable restore
}
