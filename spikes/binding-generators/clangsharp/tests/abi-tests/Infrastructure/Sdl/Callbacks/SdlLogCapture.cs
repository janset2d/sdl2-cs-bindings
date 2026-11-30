using System.Runtime.InteropServices;
using SDL2;

namespace Janset.SDL2.AbiTests.Infrastructure.Sdl.Callbacks;

/// <summary>Raises the predefined categories to verbose and puts back exactly the priorities they had.</summary>
internal sealed partial class SdlLogCapture
{
    private const int CategoryCount = (int)SDL_LogCategory.SDL_LOG_CATEGORY_CUSTOM + 1;

    private static readonly ThreadLocal<nint> ActiveUserdata = new();

    private readonly List<(int Category, SDL_LogPriority Priority, string Text)> _entries = [];
    private readonly SDL_LogPriority[] _previousPriorities;

    private static SDL_LogPriority[] RaiseEveryCategoryToVerbose()
    {
        var previous = new SDL_LogPriority[CategoryCount];

        for (int category = 0; category < CategoryCount; category++)
        {
            previous[category] = SDL.SDL_LogGetPriority(category);
        }

        for (int category = 0; category < CategoryCount; category++)
        {
            SDL.SDL_LogSetPriority(category, SDL_LogPriority.SDL_LOG_PRIORITY_VERBOSE);
        }

        return previous;
    }

    private void RestorePriorities()
    {
        // SDL2 cannot remove one override, so restoring an inherited priority makes it explicit.
        for (int category = 0; category < CategoryCount; category++)
        {
            SDL.SDL_LogSetPriority(category, _previousPriorities[category]);
        }
    }

    private static unsafe void CaptureEntry(nint userdata, int category, SDL_LogPriority priority, byte* message)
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
