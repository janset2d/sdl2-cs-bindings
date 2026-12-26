using System;
using System.Runtime.InteropServices;

namespace SDL2
{
    public enum SDL_LogCategory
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

    public enum SDL_LogPriority
    {
        SDL_LOG_PRIORITY_VERBOSE = 1,
        SDL_LOG_PRIORITY_DEBUG,
        SDL_LOG_PRIORITY_INFO,
        SDL_LOG_PRIORITY_WARN,
        SDL_LOG_PRIORITY_ERROR,
        SDL_LOG_PRIORITY_CRITICAL,
        SDL_NUM_LOG_PRIORITIES,
    }

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public unsafe delegate void SDL_LogOutputFunction([NativeTypeName("void*")] nint userdata, int category, SDL_LogPriority priority, [NativeTypeName("const char *")] byte* message);

    public static unsafe partial class SDL
    {
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SDL_LogSetAllPriority(SDL_LogPriority priority);

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SDL_LogSetPriority(int category, SDL_LogPriority priority);

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_LogPriority SDL_LogGetPriority(int category);

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SDL_LogResetPriorities();

        public static void SDL_Log(string message)
        {
            if (message is null)
                throw new System.ArgumentNullException(nameof(message));
            if (message.IndexOf('\0') >= 0)
                throw new System.ArgumentException("The message contains an embedded NUL character.", nameof(message));
            byte[] text = System.Text.Encoding.UTF8.GetBytes(message.Replace("%", "%%") + "\0");
            fixed (byte* fmt = text)
            {
                SDL_Log_FixedPrefix(fmt);
            }
        }

        [DllImport("SDL2", EntryPoint = "SDL_Log", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        private static extern void SDL_Log_FixedPrefix([NativeTypeName("const char *")] byte* fmt);

        public static void SDL_LogVerbose(int category, string message)
        {
            if (message is null)
                throw new System.ArgumentNullException(nameof(message));
            if (message.IndexOf('\0') >= 0)
                throw new System.ArgumentException("The message contains an embedded NUL character.", nameof(message));
            byte[] text = System.Text.Encoding.UTF8.GetBytes(message.Replace("%", "%%") + "\0");
            fixed (byte* fmt = text)
            {
                SDL_LogVerbose_FixedPrefix(category, fmt);
            }
        }

        [DllImport("SDL2", EntryPoint = "SDL_LogVerbose", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        private static extern void SDL_LogVerbose_FixedPrefix(int category, [NativeTypeName("const char *")] byte* fmt);

        public static void SDL_LogDebug(int category, string message)
        {
            if (message is null)
                throw new System.ArgumentNullException(nameof(message));
            if (message.IndexOf('\0') >= 0)
                throw new System.ArgumentException("The message contains an embedded NUL character.", nameof(message));
            byte[] text = System.Text.Encoding.UTF8.GetBytes(message.Replace("%", "%%") + "\0");
            fixed (byte* fmt = text)
            {
                SDL_LogDebug_FixedPrefix(category, fmt);
            }
        }

        [DllImport("SDL2", EntryPoint = "SDL_LogDebug", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        private static extern void SDL_LogDebug_FixedPrefix(int category, [NativeTypeName("const char *")] byte* fmt);

        public static void SDL_LogInfo(int category, string message)
        {
            if (message is null)
                throw new System.ArgumentNullException(nameof(message));
            if (message.IndexOf('\0') >= 0)
                throw new System.ArgumentException("The message contains an embedded NUL character.", nameof(message));
            byte[] text = System.Text.Encoding.UTF8.GetBytes(message.Replace("%", "%%") + "\0");
            fixed (byte* fmt = text)
            {
                SDL_LogInfo_FixedPrefix(category, fmt);
            }
        }

        [DllImport("SDL2", EntryPoint = "SDL_LogInfo", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        private static extern void SDL_LogInfo_FixedPrefix(int category, [NativeTypeName("const char *")] byte* fmt);

        public static void SDL_LogWarn(int category, string message)
        {
            if (message is null)
                throw new System.ArgumentNullException(nameof(message));
            if (message.IndexOf('\0') >= 0)
                throw new System.ArgumentException("The message contains an embedded NUL character.", nameof(message));
            byte[] text = System.Text.Encoding.UTF8.GetBytes(message.Replace("%", "%%") + "\0");
            fixed (byte* fmt = text)
            {
                SDL_LogWarn_FixedPrefix(category, fmt);
            }
        }

        [DllImport("SDL2", EntryPoint = "SDL_LogWarn", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        private static extern void SDL_LogWarn_FixedPrefix(int category, [NativeTypeName("const char *")] byte* fmt);

        public static void SDL_LogError(int category, string message)
        {
            if (message is null)
                throw new System.ArgumentNullException(nameof(message));
            if (message.IndexOf('\0') >= 0)
                throw new System.ArgumentException("The message contains an embedded NUL character.", nameof(message));
            byte[] text = System.Text.Encoding.UTF8.GetBytes(message.Replace("%", "%%") + "\0");
            fixed (byte* fmt = text)
            {
                SDL_LogError_FixedPrefix(category, fmt);
            }
        }

        [DllImport("SDL2", EntryPoint = "SDL_LogError", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        private static extern void SDL_LogError_FixedPrefix(int category, [NativeTypeName("const char *")] byte* fmt);

        public static void SDL_LogCritical(int category, string message)
        {
            if (message is null)
                throw new System.ArgumentNullException(nameof(message));
            if (message.IndexOf('\0') >= 0)
                throw new System.ArgumentException("The message contains an embedded NUL character.", nameof(message));
            byte[] text = System.Text.Encoding.UTF8.GetBytes(message.Replace("%", "%%") + "\0");
            fixed (byte* fmt = text)
            {
                SDL_LogCritical_FixedPrefix(category, fmt);
            }
        }

        [DllImport("SDL2", EntryPoint = "SDL_LogCritical", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        private static extern void SDL_LogCritical_FixedPrefix(int category, [NativeTypeName("const char *")] byte* fmt);

        public static void SDL_LogMessage(int category, SDL_LogPriority priority, string message)
        {
            if (message is null)
                throw new System.ArgumentNullException(nameof(message));
            if (message.IndexOf('\0') >= 0)
                throw new System.ArgumentException("The message contains an embedded NUL character.", nameof(message));
            byte[] text = System.Text.Encoding.UTF8.GetBytes(message.Replace("%", "%%") + "\0");
            fixed (byte* fmt = text)
            {
                SDL_LogMessage_FixedPrefix(category, priority, fmt);
            }
        }

        [DllImport("SDL2", EntryPoint = "SDL_LogMessage", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        private static extern void SDL_LogMessage_FixedPrefix(int category, SDL_LogPriority priority, [NativeTypeName("const char *")] byte* fmt);

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SDL_LogGetOutputFunction([NativeTypeName("SDL_LogOutputFunction *")] IntPtr* callback, [NativeTypeName("void **")] nint* userdata);

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SDL_LogSetOutputFunction([NativeTypeName("SDL_LogOutputFunction")] IntPtr callback, [NativeTypeName("void*")] nint userdata);

        [NativeTypeName("#define SDL_MAX_LOG_MESSAGE 4096")]
        public const int SDL_MAX_LOG_MESSAGE = 4096;
    }
}
