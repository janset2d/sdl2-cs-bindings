using SDL2;

namespace Janset.SDL2.AbiTests.Infrastructure.Sdl.Callbacks;

/// <summary>Raises the predefined categories to verbose and puts back exactly the priorities they had.</summary>
internal sealed partial class SdlLogCapture
{
    private const int CategoryCount = (int)SDL_LogCategory.SDL_LOG_CATEGORY_CUSTOM + 1;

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
        for (int category = 0; category < CategoryCount; category++)
        {
            SDL.SDL_LogSetPriority(category, _previousPriorities[category]);
        }
    }
}
