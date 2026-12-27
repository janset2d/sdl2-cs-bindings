using System.Runtime.InteropServices;
using System.Runtime.CompilerServices;

namespace Janset.SDL2
{
    /// <include file='../Documentation/SDL_log.xml' path='doc/member[@name="SDL_LogCategory"]/*'/>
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

    /// <include file='../Documentation/SDL_log.xml' path='doc/member[@name="SDL_LogPriority"]/*'/>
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
    /// <include file='../Documentation/SDL_log.xml' path='doc/member[@name="SDL_LogOutputFunction"]/*'/>
    public delegate void SDL_LogOutputFunction(SDL_LogCategory category, SDL_LogPriority priority, string message);

    public static unsafe partial class SDL
    {
        /// <include file='../Documentation/SDL_log.xml' path='doc/member[@name="SDL_LogSetAllPriority"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial void SDL_LogSetAllPriority(SDL_LogPriority priority);

        /// <include file='../Documentation/SDL_log.xml' path='doc/member[@name="SDL_LogSetPriority"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial void SDL_LogSetPriority(SDL_LogCategory category, SDL_LogPriority priority);

        /// <include file='../Documentation/SDL_log.xml' path='doc/member[@name="SDL_LogGetPriority"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_LogPriority SDL_LogGetPriority(SDL_LogCategory category);

        /// <include file='../Documentation/SDL_log.xml' path='doc/member[@name="SDL_LogResetPriorities"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial void SDL_LogResetPriorities();

        /// <include file='../Documentation/SDL_log.xml' path='doc/member[@name="SDL_Log"]/*'/>
        public static void SDL_Log(string message)
        {
            using var text = new PreformattedText(message);
            fixed (byte* fmt = text.Format)
            {
                SDL_Log_FixedPrefix(fmt);
            }
        }

        [LibraryImport("SDL2", EntryPoint = "SDL_Log")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        private static partial void SDL_Log_FixedPrefix([NativeTypeName("const char *")] byte* fmt);

        /// <include file='../Documentation/SDL_log.xml' path='doc/member[@name="SDL_LogVerbose"]/*'/>
        public static void SDL_LogVerbose(SDL_LogCategory category, string message)
        {
            using var text = new PreformattedText(message);
            fixed (byte* fmt = text.Format)
            {
                SDL_LogVerbose_FixedPrefix(category, fmt);
            }
        }

        [LibraryImport("SDL2", EntryPoint = "SDL_LogVerbose")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        private static partial void SDL_LogVerbose_FixedPrefix(SDL_LogCategory category, [NativeTypeName("const char *")] byte* fmt);

        /// <include file='../Documentation/SDL_log.xml' path='doc/member[@name="SDL_LogDebug"]/*'/>
        public static void SDL_LogDebug(SDL_LogCategory category, string message)
        {
            using var text = new PreformattedText(message);
            fixed (byte* fmt = text.Format)
            {
                SDL_LogDebug_FixedPrefix(category, fmt);
            }
        }

        [LibraryImport("SDL2", EntryPoint = "SDL_LogDebug")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        private static partial void SDL_LogDebug_FixedPrefix(SDL_LogCategory category, [NativeTypeName("const char *")] byte* fmt);

        /// <include file='../Documentation/SDL_log.xml' path='doc/member[@name="SDL_LogInfo"]/*'/>
        public static void SDL_LogInfo(SDL_LogCategory category, string message)
        {
            using var text = new PreformattedText(message);
            fixed (byte* fmt = text.Format)
            {
                SDL_LogInfo_FixedPrefix(category, fmt);
            }
        }

        [LibraryImport("SDL2", EntryPoint = "SDL_LogInfo")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        private static partial void SDL_LogInfo_FixedPrefix(SDL_LogCategory category, [NativeTypeName("const char *")] byte* fmt);

        /// <include file='../Documentation/SDL_log.xml' path='doc/member[@name="SDL_LogWarn"]/*'/>
        public static void SDL_LogWarn(SDL_LogCategory category, string message)
        {
            using var text = new PreformattedText(message);
            fixed (byte* fmt = text.Format)
            {
                SDL_LogWarn_FixedPrefix(category, fmt);
            }
        }

        [LibraryImport("SDL2", EntryPoint = "SDL_LogWarn")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        private static partial void SDL_LogWarn_FixedPrefix(SDL_LogCategory category, [NativeTypeName("const char *")] byte* fmt);

        /// <include file='../Documentation/SDL_log.xml' path='doc/member[@name="SDL_LogError"]/*'/>
        public static void SDL_LogError(SDL_LogCategory category, string message)
        {
            using var text = new PreformattedText(message);
            fixed (byte* fmt = text.Format)
            {
                SDL_LogError_FixedPrefix(category, fmt);
            }
        }

        [LibraryImport("SDL2", EntryPoint = "SDL_LogError")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        private static partial void SDL_LogError_FixedPrefix(SDL_LogCategory category, [NativeTypeName("const char *")] byte* fmt);

        /// <include file='../Documentation/SDL_log.xml' path='doc/member[@name="SDL_LogCritical"]/*'/>
        public static void SDL_LogCritical(SDL_LogCategory category, string message)
        {
            using var text = new PreformattedText(message);
            fixed (byte* fmt = text.Format)
            {
                SDL_LogCritical_FixedPrefix(category, fmt);
            }
        }

        [LibraryImport("SDL2", EntryPoint = "SDL_LogCritical")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        private static partial void SDL_LogCritical_FixedPrefix(SDL_LogCategory category, [NativeTypeName("const char *")] byte* fmt);

        /// <include file='../Documentation/SDL_log.xml' path='doc/member[@name="SDL_LogMessage"]/*'/>
        public static void SDL_LogMessage(SDL_LogCategory category, SDL_LogPriority priority, string message)
        {
            using var text = new PreformattedText(message);
            fixed (byte* fmt = text.Format)
            {
                SDL_LogMessage_FixedPrefix(category, priority, fmt);
            }
        }

        [LibraryImport("SDL2", EntryPoint = "SDL_LogMessage")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        private static partial void SDL_LogMessage_FixedPrefix(SDL_LogCategory category, SDL_LogPriority priority, [NativeTypeName("const char *")] byte* fmt);

        /// <include file='../Documentation/SDL_log.xml' path='doc/member[@name="SDL_LogGetOutputFunction"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial void SDL_LogGetOutputFunction([NativeTypeName("SDL_LogOutputFunction *")] delegate* unmanaged[Cdecl]<nint, int, SDL_LogPriority, byte*, void>* callback, [NativeTypeName("void **")] nint* userdata);

        /// <include file='../Documentation/SDL_log.xml' path='doc/member[@name="SDL_LogSetOutputFunction"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial void SDL_LogSetOutputFunction([NativeTypeName("SDL_LogOutputFunction")] delegate* unmanaged[Cdecl]<nint, int, SDL_LogPriority, byte*, void> callback, [NativeTypeName("void*")] nint userdata);

        /// <include file='../Documentation/SDL_log.xml' path='doc/member[@name="SDL_LogSetOutputFunction(SDL_LogOutputFunction?)"]/*'/>
        public static void SDL_LogSetOutputFunction(SDL_LogOutputFunction? callback)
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

        private static class SDL_LogSetOutputFunctionCallbacks
        {
            internal static volatile SDL_LogOutputFunction? Current;
            internal static delegate* unmanaged[Cdecl]<nint, int, SDL_LogPriority, byte*, void> Pointer => &Run;

            [UnmanagedCallersOnly(CallConvs = new[] { typeof(CallConvCdecl) })]
            private static void Run(nint userdata, int category, SDL_LogPriority priority, byte* message)
            {
                try
                {
                    Current?.Invoke((SDL_LogCategory)category, priority, NativeText.Read((nint)message));
                }
                catch (Exception error)
                {
                    CallbackFailure.End("SDL_LogSetOutputFunction", error);
                    throw;
                }
            }
        }

        /// <include file='../Documentation/SDL_log.xml' path='doc/member[@name="SDL_MAX_LOG_MESSAGE"]/*'/>
        [NativeTypeName("#define SDL_MAX_LOG_MESSAGE 4096")]
        public const int SDL_MAX_LOG_MESSAGE = 4096;
    }
    #nullable restore
}
