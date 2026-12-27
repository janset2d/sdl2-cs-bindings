using System.Runtime.InteropServices;
using System.Runtime.CompilerServices;

namespace Janset.SDL2
{
    public enum SDL_LogCategory : int
    {
        SDL_LOG_CATEGORY_APPLICATION,
        SDL_LOG_CATEGORY_ERROR,
        SDL_LOG_CATEGORY_ASSERT,
        SDL_LOG_CATEGORY_SYSTEM,
        SDL_LOG_CATEGORY_AUDIO,
        SDL_LOG_CATEGORY_VIDEO,
        SDL_LOG_CATEGORY_RENDER,
        SDL_LOG_CATEGORY_INPUT,
        SDL_LOG_CATEGORY_TEST,
        SDL_LOG_CATEGORY_RESERVED1,
        SDL_LOG_CATEGORY_RESERVED2,
        SDL_LOG_CATEGORY_RESERVED3,
        SDL_LOG_CATEGORY_RESERVED4,
        SDL_LOG_CATEGORY_RESERVED5,
        SDL_LOG_CATEGORY_RESERVED6,
        SDL_LOG_CATEGORY_RESERVED7,
        SDL_LOG_CATEGORY_RESERVED8,
        SDL_LOG_CATEGORY_RESERVED9,
        SDL_LOG_CATEGORY_RESERVED10,
        SDL_LOG_CATEGORY_CUSTOM,
    }

    public enum SDL_LogPriority : int
    {
        SDL_LOG_PRIORITY_VERBOSE = 1,
        SDL_LOG_PRIORITY_DEBUG,
        SDL_LOG_PRIORITY_INFO,
        SDL_LOG_PRIORITY_WARN,
        SDL_LOG_PRIORITY_ERROR,
        SDL_LOG_PRIORITY_CRITICAL,
        SDL_NUM_LOG_PRIORITIES,
    }

    #nullable enable
    public delegate void SDL_LogOutputFunction(int category, SDL_LogPriority priority, string message);

    public static partial class SDL
    {
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial void SDL_LogSetAllPriority(SDL_LogPriority priority);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial void SDL_LogSetPriority(int category, SDL_LogPriority priority);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial SDL_LogPriority SDL_LogGetPriority(int category);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial void SDL_LogResetPriorities();

        public static void SDL_Log(string message)
        {
            unsafe
            {
                using var text = new PreformattedText(message);
                fixed (byte* fmt = text.Format)
                {
                    SDL_Log_FixedPrefix(fmt);
                }
            }
        }

        [LibraryImport("SDL2", EntryPoint = "SDL_Log")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        private static unsafe partial void SDL_Log_FixedPrefix([NativeTypeName("const char *")] byte* fmt);

        public static void SDL_LogVerbose(int category, string message)
        {
            unsafe
            {
                using var text = new PreformattedText(message);
                fixed (byte* fmt = text.Format)
                {
                    SDL_LogVerbose_FixedPrefix(category, fmt);
                }
            }
        }

        [LibraryImport("SDL2", EntryPoint = "SDL_LogVerbose")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        private static unsafe partial void SDL_LogVerbose_FixedPrefix(int category, [NativeTypeName("const char *")] byte* fmt);

        public static void SDL_LogDebug(int category, string message)
        {
            unsafe
            {
                using var text = new PreformattedText(message);
                fixed (byte* fmt = text.Format)
                {
                    SDL_LogDebug_FixedPrefix(category, fmt);
                }
            }
        }

        [LibraryImport("SDL2", EntryPoint = "SDL_LogDebug")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        private static unsafe partial void SDL_LogDebug_FixedPrefix(int category, [NativeTypeName("const char *")] byte* fmt);

        public static void SDL_LogInfo(int category, string message)
        {
            unsafe
            {
                using var text = new PreformattedText(message);
                fixed (byte* fmt = text.Format)
                {
                    SDL_LogInfo_FixedPrefix(category, fmt);
                }
            }
        }

        [LibraryImport("SDL2", EntryPoint = "SDL_LogInfo")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        private static unsafe partial void SDL_LogInfo_FixedPrefix(int category, [NativeTypeName("const char *")] byte* fmt);

        public static void SDL_LogWarn(int category, string message)
        {
            unsafe
            {
                using var text = new PreformattedText(message);
                fixed (byte* fmt = text.Format)
                {
                    SDL_LogWarn_FixedPrefix(category, fmt);
                }
            }
        }

        [LibraryImport("SDL2", EntryPoint = "SDL_LogWarn")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        private static unsafe partial void SDL_LogWarn_FixedPrefix(int category, [NativeTypeName("const char *")] byte* fmt);

        public static void SDL_LogError(int category, string message)
        {
            unsafe
            {
                using var text = new PreformattedText(message);
                fixed (byte* fmt = text.Format)
                {
                    SDL_LogError_FixedPrefix(category, fmt);
                }
            }
        }

        [LibraryImport("SDL2", EntryPoint = "SDL_LogError")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        private static unsafe partial void SDL_LogError_FixedPrefix(int category, [NativeTypeName("const char *")] byte* fmt);

        public static void SDL_LogCritical(int category, string message)
        {
            unsafe
            {
                using var text = new PreformattedText(message);
                fixed (byte* fmt = text.Format)
                {
                    SDL_LogCritical_FixedPrefix(category, fmt);
                }
            }
        }

        [LibraryImport("SDL2", EntryPoint = "SDL_LogCritical")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        private static unsafe partial void SDL_LogCritical_FixedPrefix(int category, [NativeTypeName("const char *")] byte* fmt);

        public static void SDL_LogMessage(int category, SDL_LogPriority priority, string message)
        {
            unsafe
            {
                using var text = new PreformattedText(message);
                fixed (byte* fmt = text.Format)
                {
                    SDL_LogMessage_FixedPrefix(category, priority, fmt);
                }
            }
        }

        [LibraryImport("SDL2", EntryPoint = "SDL_LogMessage")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        private static unsafe partial void SDL_LogMessage_FixedPrefix(int category, SDL_LogPriority priority, [NativeTypeName("const char *")] byte* fmt);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static unsafe partial void SDL_LogGetOutputFunction([NativeTypeName("SDL_LogOutputFunction *")] delegate* unmanaged[Cdecl]<nint, int, SDL_LogPriority, byte*, void>* callback, [NativeTypeName("void **")] nint* userdata);

        /// <remarks>An exception must not leave the callback: on Windows it ends the call of SDL halfway and leaves the lock of SDL held.</remarks>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static unsafe partial void SDL_LogSetOutputFunction([NativeTypeName("SDL_LogOutputFunction")] delegate* unmanaged[Cdecl]<nint, int, SDL_LogPriority, byte*, void> callback, [NativeTypeName("void*")] nint userdata);

        /// <summary>
        /// Takes a method or a lambda and keeps it alive until another one or <see langword="null"/> takes its place.
        /// An exception that leaves it ends the process.
        /// </summary>
        public static void SDL_LogSetOutputFunction(SDL_LogOutputFunction? callback)
        {
            unsafe
            {
                if (callback is null)
                {
                    SDL_LogSetOutputFunction(null, 0);
                    SDL_LogSetOutputFunctionCallbacks.Current = null;
                    return;
                }

                SDL_LogSetOutputFunctionCallbacks.Current = callback;
                SDL_LogSetOutputFunction(SDL_LogSetOutputFunctionCallbacks.Pointer, 0);
            }
        }

        private static class SDL_LogSetOutputFunctionCallbacks
        {
            internal static volatile SDL_LogOutputFunction? Current;
            internal static delegate* unmanaged[Cdecl]<nint, int, SDL_LogPriority, byte*, void> Pointer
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
            private static void Run(nint userdata, int category, SDL_LogPriority priority, byte* message)
            {
                unsafe
                {
                    try
                    {
                        Current?.Invoke(category, priority, NativeText.Read((nint)message));
                    }
                    catch (Exception error)
                    {
                        CallbackFailure.End("SDL_LogSetOutputFunction", error);
                        throw;
                    }
                }
            }
        }

        [NativeTypeName("#define SDL_MAX_LOG_MESSAGE 4096")]
        public const int SDL_MAX_LOG_MESSAGE = 4096;
    }
    #nullable restore
}
