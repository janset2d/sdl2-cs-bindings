using System.Runtime.InteropServices;

namespace Janset.SDL2.AbiTests.Infrastructure.Sdl.Callbacks;

/// <summary>
/// Raises the predefined categories and the first two of a program to verbose and puts back exactly the priorities they had.
/// The output function is process-wide, so only lines logged on the capturing thread are kept.
/// </summary>
internal sealed unsafe partial class SdlLogCapture : IDisposable
{
    private const int CategoryCount = (int)SDL_LogCategory.SDL_LOG_CATEGORY_CUSTOM + 2;

    private static readonly ThreadLocal<nint> ActiveUserdata = new();

    private readonly List<(int Category, SDL_LogPriority Priority, string Text)> _entries = [];
    private readonly SDL_LogPriority[] _previousPriorities;
    private readonly delegate* unmanaged[Cdecl]<nint, int, SDL_LogPriority, byte*, void> _previousCallback;
    private readonly nint _previousUserdata;
    private readonly GCHandle _selfHandle;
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
        SDL.SDL_LogSetOutputFunction(Callback, ActiveUserdata.Value);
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

        // SDL2 cannot remove one override, so restoring an inherited priority makes it explicit.
        for (int category = 0; category < CategoryCount; category++)
        {
            SDL.SDL_LogSetPriority((SDL_LogCategory)category, _previousPriorities[category]);
        }

        ActiveUserdata.Value = 0;
        _selfHandle.Free();
        _disposed = true;
    }

    private static SDL_LogPriority[] RaiseEveryCategoryToVerbose()
    {
        var previous = new SDL_LogPriority[CategoryCount];

        for (int category = 0; category < CategoryCount; category++)
        {
            previous[category] = SDL.SDL_LogGetPriority((SDL_LogCategory)category);
        }

        for (int category = 0; category < CategoryCount; category++)
        {
            SDL.SDL_LogSetPriority((SDL_LogCategory)category, SDL_LogPriority.SDL_LOG_PRIORITY_VERBOSE);
        }

        return previous;
    }

    private static void CaptureEntry(nint userdata, int category, SDL_LogPriority priority, byte* message)
    {
        nint activeUserdata = ActiveUserdata.Value;

        if (activeUserdata == 0 || userdata != activeUserdata)
        {
            return;
        }

        var capture = (SdlLogCapture)GCHandle.FromIntPtr(userdata).Target!;
        capture._entries.Add((category, priority, SdlUtf8.FromNullTerminated(message)));
    }
}
