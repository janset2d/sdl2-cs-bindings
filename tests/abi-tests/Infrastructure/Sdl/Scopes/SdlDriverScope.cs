namespace Janset.SDL2.AbiTests.Infrastructure.Sdl.Scopes;

/// <summary>Sets a hint over the environment, and resets it after the test.</summary>
internal sealed class SdlDriverScope : IDisposable
{
    private readonly string _name;

    public unsafe SdlDriverScope(string name, string value)
    {
        _name = name;
        using PinnedUtf8 pinnedName = SdlUtf8.Pin(name);
        using PinnedUtf8 pinnedValue = SdlUtf8.Pin(value);

        SDL_bool result = SDL.SDL_SetHintWithPriorityPtr(pinnedName.Pointer, pinnedValue.Pointer, SDL_HintPriority.SDL_HINT_OVERRIDE);

        if (result != SDL_bool.SDL_TRUE)
        {
            throw new InvalidOperationException($"SDL_SetHintWithPriority failed for {name}: {SdlError.Current}");
        }
    }

    public unsafe void Dispose()
    {
        using PinnedUtf8 pinnedName = SdlUtf8.Pin(_name);
        SDL.SDL_ResetHintPtr(pinnedName.Pointer);
    }
}
