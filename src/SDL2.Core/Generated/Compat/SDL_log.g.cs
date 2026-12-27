using System;
using System.Runtime.InteropServices;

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

    public static unsafe partial class SDL
    {
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SDL_LogSetAllPriority(SDL_LogPriority priority);

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SDL_LogSetPriority(SDL_LogCategory category, SDL_LogPriority priority);

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_LogPriority SDL_LogGetPriority(SDL_LogCategory category);

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SDL_LogResetPriorities();

        public static void SDL_Log(string message)
        {
            using var text = new PreformattedText(message);
            fixed (byte* fmt = text.Format)
            {
                SDL_Log_FixedPrefix(fmt);
            }
        }

        [DllImport("SDL2", EntryPoint = "SDL_Log", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        private static extern void SDL_Log_FixedPrefix([NativeTypeName("const char *")] byte* fmt);

        public static void SDL_LogVerbose(SDL_LogCategory category, string message)
        {
            using var text = new PreformattedText(message);
            fixed (byte* fmt = text.Format)
            {
                SDL_LogVerbose_FixedPrefix(category, fmt);
            }
        }

        [DllImport("SDL2", EntryPoint = "SDL_LogVerbose", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        private static extern void SDL_LogVerbose_FixedPrefix(SDL_LogCategory category, [NativeTypeName("const char *")] byte* fmt);

        public static void SDL_LogDebug(SDL_LogCategory category, string message)
        {
            using var text = new PreformattedText(message);
            fixed (byte* fmt = text.Format)
            {
                SDL_LogDebug_FixedPrefix(category, fmt);
            }
        }

        [DllImport("SDL2", EntryPoint = "SDL_LogDebug", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        private static extern void SDL_LogDebug_FixedPrefix(SDL_LogCategory category, [NativeTypeName("const char *")] byte* fmt);

        public static void SDL_LogInfo(SDL_LogCategory category, string message)
        {
            using var text = new PreformattedText(message);
            fixed (byte* fmt = text.Format)
            {
                SDL_LogInfo_FixedPrefix(category, fmt);
            }
        }

        [DllImport("SDL2", EntryPoint = "SDL_LogInfo", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        private static extern void SDL_LogInfo_FixedPrefix(SDL_LogCategory category, [NativeTypeName("const char *")] byte* fmt);

        public static void SDL_LogWarn(SDL_LogCategory category, string message)
        {
            using var text = new PreformattedText(message);
            fixed (byte* fmt = text.Format)
            {
                SDL_LogWarn_FixedPrefix(category, fmt);
            }
        }

        [DllImport("SDL2", EntryPoint = "SDL_LogWarn", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        private static extern void SDL_LogWarn_FixedPrefix(SDL_LogCategory category, [NativeTypeName("const char *")] byte* fmt);

        public static void SDL_LogError(SDL_LogCategory category, string message)
        {
            using var text = new PreformattedText(message);
            fixed (byte* fmt = text.Format)
            {
                SDL_LogError_FixedPrefix(category, fmt);
            }
        }

        [DllImport("SDL2", EntryPoint = "SDL_LogError", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        private static extern void SDL_LogError_FixedPrefix(SDL_LogCategory category, [NativeTypeName("const char *")] byte* fmt);

        public static void SDL_LogCritical(SDL_LogCategory category, string message)
        {
            using var text = new PreformattedText(message);
            fixed (byte* fmt = text.Format)
            {
                SDL_LogCritical_FixedPrefix(category, fmt);
            }
        }

        [DllImport("SDL2", EntryPoint = "SDL_LogCritical", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        private static extern void SDL_LogCritical_FixedPrefix(SDL_LogCategory category, [NativeTypeName("const char *")] byte* fmt);

        public static void SDL_LogMessage(SDL_LogCategory category, SDL_LogPriority priority, string message)
        {
            using var text = new PreformattedText(message);
            fixed (byte* fmt = text.Format)
            {
                SDL_LogMessage_FixedPrefix(category, priority, fmt);
            }
        }

        [DllImport("SDL2", EntryPoint = "SDL_LogMessage", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        private static extern void SDL_LogMessage_FixedPrefix(SDL_LogCategory category, SDL_LogPriority priority, [NativeTypeName("const char *")] byte* fmt);

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SDL_LogGetOutputFunction([NativeTypeName("SDL_LogOutputFunction *")] delegate* unmanaged[Cdecl]<nint, int, SDL_LogPriority, byte*, void>* callback, [NativeTypeName("void **")] nint* userdata);

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SDL_LogSetOutputFunction([NativeTypeName("SDL_LogOutputFunction")] delegate* unmanaged[Cdecl]<nint, int, SDL_LogPriority, byte*, void> callback, [NativeTypeName("void*")] nint userdata);

        [NativeTypeName("#define SDL_MAX_LOG_MESSAGE 4096")]
        public const int SDL_MAX_LOG_MESSAGE = 4096;
    }
}
