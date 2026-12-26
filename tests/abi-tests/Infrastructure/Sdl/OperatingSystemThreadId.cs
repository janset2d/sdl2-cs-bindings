using System.Runtime.InteropServices;

namespace Janset.SDL2.AbiTests.Infrastructure.Sdl;

/// <summary>Reads the identifier SDL returns for the current thread directly from the operating system.</summary>
internal static class OperatingSystemThreadId
{
    public static ulong Current => OperatingSystem.IsWindows() ? GetCurrentThreadId() : PthreadSelf();

    [DllImport("kernel32", EntryPoint = "GetCurrentThreadId", ExactSpelling = true)]
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    private static extern uint GetCurrentThreadId();

    /// <summary>pthread_t is a pointer-sized value on every shipped Unix RID.</summary>
    [DllImport("libc", EntryPoint = "pthread_self", CallingConvention = CallingConvention.Cdecl)]
    [DefaultDllImportSearchPaths(DllImportSearchPath.SafeDirectories)]
    private static extern nuint PthreadSelf();
}
