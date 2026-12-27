using System.Runtime.InteropServices;

namespace Janset.SDL2.AbiTests.Infrastructure.Sdl;

/// <summary>Writable memory between two pages that nobody may touch. One byte beyond either end ends the process, read or written.</summary>
internal sealed class GuardedMemory : IDisposable
{
    private readonly nint _start;
    private readonly nint _length;
    private readonly nint _writable;

    public GuardedMemory(int size)
    {
        var page = Environment.SystemPageSize;
        _writable = (Math.Max(size, 1) + page - 1) / page * page;
        _length = _writable + (2 * page);
        _start = Reserve(_length);
        First = _start + page;
        MakeWritable(First, _writable);
    }

    /// <summary>The first byte. The one before it is out of bounds.</summary>
    public nint First { get; }

    /// <summary>The address from which <paramref name="size"/> bytes end where the memory ends.</summary>
    public nint Last(int size) => First + _writable - size;

    public void Dispose() => Release(_start, _length);

    private static nint Reserve(nint length)
    {
        const uint reserveAndCommit = 0x3000;
        const uint noAccess = 0x01;
        const int privateAnonymous = 0x22;
        const int privateAnonymousOnMac = 0x1002;
        var flags = OperatingSystem.IsMacOS() ? privateAnonymousOnMac : privateAnonymous;
        var address = OperatingSystem.IsWindows()
            ? VirtualAlloc(0, length, reserveAndCommit, noAccess)
            : Map(0, length, protection: 0, flags, file: -1, offset: 0);
        return address is 0 or -1 ? throw new InvalidOperationException("No memory for a guarded buffer.") : address;
    }

    private static void MakeWritable(nint address, nint length)
    {
        const uint readWrite = 0x04;
        const int readAndWrite = 0x3;
        var succeeded = OperatingSystem.IsWindows() ? VirtualProtect(address, length, readWrite, out _) : Protect(address, length, readAndWrite) == 0;

        if (!succeeded)
        {
            throw new InvalidOperationException("The guarded buffer stays locked.");
        }
    }

    private static void Release(nint address, nint length)
    {
        const uint release = 0x8000;
        _ = OperatingSystem.IsWindows() ? VirtualFree(address, 0, release) : Unmap(address, length) == 0;
    }

    [DllImport("kernel32", ExactSpelling = true)]
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    private static extern nint VirtualAlloc(nint address, nint size, uint type, uint protection);

    [DllImport("kernel32", ExactSpelling = true)]
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool VirtualProtect(nint address, nint size, uint protection, out uint previous);

    [DllImport("kernel32", ExactSpelling = true)]
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool VirtualFree(nint address, nint size, uint type);

    [DllImport("libc", EntryPoint = "mmap", ExactSpelling = true)]
    [DefaultDllImportSearchPaths(DllImportSearchPath.SafeDirectories)]
    private static extern nint Map(nint address, nint length, int protection, int flags, int file, long offset);

    [DllImport("libc", EntryPoint = "mprotect", ExactSpelling = true)]
    [DefaultDllImportSearchPaths(DllImportSearchPath.SafeDirectories)]
    private static extern int Protect(nint address, nint length, int protection);

    [DllImport("libc", EntryPoint = "munmap", ExactSpelling = true)]
    [DefaultDllImportSearchPaths(DllImportSearchPath.SafeDirectories)]
    private static extern int Unmap(nint address, nint length);
}
