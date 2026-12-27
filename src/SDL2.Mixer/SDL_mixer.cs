namespace Janset.SDL2.Mixer;

/// <summary>
/// The other names of SDL functions that the header defines, which the parser cannot name because they belong to a class of
/// another assembly, and a format that follows the byte order of the machine.
/// </summary>
public static partial class SDL_mixer
{
    /// <summary>Signed 16-bit samples in the byte order of this machine.</summary>
    public static ushort MIX_DEFAULT_FORMAT => SDL.AUDIO_S16SYS;

    /// <summary>Sets the error text of SDL and returns -1.</summary>
    public static int Mix_SetError(string message) => SDL.SDL_SetError(message);

    /// <summary>Gets the error text of SDL, or an empty text when there is none.</summary>
    public static string Mix_GetError() => SDL.SDL_GetError();

    /// <summary>Clears the error text of SDL.</summary>
    public static void Mix_ClearError() => SDL.SDL_ClearError();

    /// <summary>Sets the error text for missing memory and returns -1.</summary>
    public static int Mix_OutOfMemory() => SDL.SDL_OutOfMemory();
}
