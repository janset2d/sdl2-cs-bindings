using System.Runtime.InteropServices;
using System.Runtime.CompilerServices;

namespace Janset.SDL2
{
    #nullable enable
    public delegate uint SDL_TimerCallback(uint interval);

    public static partial class SDL
    {
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("Uint32")]
        public static safe partial uint SDL_GetTicks();

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("Uint64")]
        public static safe partial ulong SDL_GetTicks64();

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("Uint64")]
        public static safe partial ulong SDL_GetPerformanceCounter();

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("Uint64")]
        public static safe partial ulong SDL_GetPerformanceFrequency();

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial void SDL_Delay([NativeTypeName("Uint32")] uint ms);

        /// <remarks>An exception must not leave the callback: on Windows it ends the call of SDL halfway and leaves the lock of SDL held.</remarks>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("SDL_TimerID")]
        public static unsafe partial int SDL_AddTimer([NativeTypeName("Uint32")] uint interval, [NativeTypeName("SDL_TimerCallback")] delegate* unmanaged[Cdecl]<uint, nint, uint> callback, [NativeTypeName("void*")] nint param2);

        /// <summary>
        /// Takes a method or a lambda and keeps it alive until it returns zero or <c>SDL_RemoveTimer</c> ends it.
        /// An exception that leaves it ends the process.
        /// </summary>
        public static int SDL_AddTimer(uint interval, SDL_TimerCallback callback)
        {
            unsafe
            {
                var number = SDL_AddTimerCallbacks.Table.Add(callback ?? throw new ArgumentNullException(nameof(callback)));
                SDL_RemoveTimer_Removed ??= SDL_AddTimerCallbacks.Table.RemoveResult;
                var result = SDL_AddTimer(interval, SDL_AddTimerCallbacks.Pointer, number);
                SDL_AddTimerCallbacks.Table.SetResult(number, result);
                return result;
            }
        }

        private static class SDL_AddTimerCallbacks
        {
            internal static readonly CallbackTable<SDL_TimerCallback> Table = new CallbackTable<SDL_TimerCallback>();
            internal static delegate* unmanaged[Cdecl]<uint, nint, uint> Pointer
            {
                get
                {
                    unsafe
                    {
                        return &Run;
                    }
                }
            }

            [UnmanagedCallersOnly(CallConvs = new[] { typeof(CallConvCdecl) })]
            private static uint Run(uint interval, nint userdata)
            {
                unsafe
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
        }

        private static volatile Action<int>? SDL_RemoveTimer_Removed;

        public static SDL_bool SDL_RemoveTimer([NativeTypeName("SDL_TimerID")] int id)
        {
            var result = SDL_RemoveTimer_Import(id);
            SDL_RemoveTimer_Removed?.Invoke(id);
            return result;
        }

        [LibraryImport("SDL2", EntryPoint = "SDL_RemoveTimer")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        private static safe partial SDL_bool SDL_RemoveTimer_Import([NativeTypeName("SDL_TimerID")] int id);
    }
    #nullable restore
}
