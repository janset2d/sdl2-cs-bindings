#if !NETFRAMEWORK
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using SDL2;

namespace Janset.SDL2.AbiTests.Infrastructure.Sdl.Callbacks;

/// <summary>The output function is process-wide, so only lines logged on the capturing thread are kept.</summary>
internal sealed unsafe class SdlLogCapture : IDisposable
{
    private readonly List<(int Category, SDL_LogPriority Priority, string Text)> _entries = [];
    private readonly int _threadId = Environment.CurrentManagedThreadId;
    private readonly GCHandle _selfHandle;
    private readonly delegate* unmanaged[Cdecl]<nint, int, SDL_LogPriority, byte*, void> _previousCallback;
    private readonly nint _previousUserdata;
    private bool _disposed;

    private SdlLogCapture()
    {
        delegate* unmanaged[Cdecl]<nint, int, SDL_LogPriority, byte*, void> previousCallback;
        nint previousUserdata;
        SDL.SDL_LogGetOutputFunction(&previousCallback, &previousUserdata);
        _previousCallback = previousCallback;
        _previousUserdata = previousUserdata;
        _selfHandle = GCHandle.Alloc(this);
        SDL.SDL_LogSetAllPriority(SDL_LogPriority.SDL_LOG_PRIORITY_VERBOSE);
        SDL.SDL_LogSetOutputFunction(&LogCallback, GCHandle.ToIntPtr(_selfHandle));
    }

    public static SdlLogCapture AtEveryPriority() => new();

    public IReadOnlyList<(int Category, SDL_LogPriority Priority, string Text)> Entries => _entries;

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        SDL.SDL_LogSetOutputFunction(_previousCallback, _previousUserdata);
        SDL.SDL_LogResetPriorities();
        _selfHandle.Free();
        _disposed = true;
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    private static void LogCallback(nint userdata, int category, SDL_LogPriority priority, byte* message)
    {
        var capture = (SdlLogCapture)GCHandle.FromIntPtr(userdata).Target!;

        if (Environment.CurrentManagedThreadId == capture._threadId)
        {
            capture._entries.Add((category, priority, SdlUtf8.FromNullTerminated(message)));
        }
    }
}
#endif
