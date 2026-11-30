#if !NETFRAMEWORK
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using SDL2;

namespace Janset.SDL2.AbiTests.Infrastructure.Sdl.Callbacks;

/// <summary>The output function is process-wide, so only lines logged on the capturing thread are kept.</summary>
internal sealed unsafe partial class SdlLogCapture : IDisposable
{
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
        _previousPriorities = RaiseEveryCategoryToVerbose();
        ActiveUserdata.Value = GCHandle.ToIntPtr(_selfHandle);
        SDL.SDL_LogSetOutputFunction(&LogCallback, ActiveUserdata.Value);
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
        RestorePriorities();
        ActiveUserdata.Value = 0;
        _selfHandle.Free();
        _disposed = true;
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    private static void LogCallback(nint userdata, int category, SDL_LogPriority priority, byte* message)
        => CaptureEntry(userdata, category, priority, message);
}
#endif
