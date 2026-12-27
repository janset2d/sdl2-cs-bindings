namespace Janset.SDL2.Ttf;

/// <summary>
/// The other names of SDL functions that the header defines. The parser cannot name them, because they belong to a class of
/// another assembly.
/// </summary>
public static partial class SDL_ttf
{
    /// <summary>Sets the error text of SDL and returns -1.</summary>
    public static int TTF_SetError(string message) => SDL.SDL_SetError(message);

    /// <summary>Gets the error text of SDL, or an empty text when there is none.</summary>
    public static string TTF_GetError() => SDL.SDL_GetError();
}
