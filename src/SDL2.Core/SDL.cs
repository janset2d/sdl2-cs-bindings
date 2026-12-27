using System.Runtime.CompilerServices;

namespace Janset.SDL2;

/// <summary>
/// The macros of SDL that the parser cannot translate, because they hold a text, a variable argument or two expressions,
/// or because their value follows from the byte order of the machine. <see cref="PtrToStringUTF8"/> is no macro: older frameworks do not have it.
/// </summary>
public static partial class SDL
{
    /// <summary>The byte order of this machine: <see cref="SDL_LIL_ENDIAN"/> or <see cref="SDL_BIG_ENDIAN"/>.</summary>
    public static int SDL_BYTEORDER => BitConverter.IsLittleEndian ? SDL_LIL_ENDIAN : SDL_BIG_ENDIAN;

    /// <summary>The byte order of a floating-point number on this machine.</summary>
    public static int SDL_FLOATWORDORDER => SDL_BYTEORDER;

    /// <summary>Unsigned 16-bit samples in the byte order of this machine.</summary>
    public static ushort AUDIO_U16SYS => (ushort)(BitConverter.IsLittleEndian ? AUDIO_U16LSB : AUDIO_U16MSB);

    /// <summary>Signed 16-bit samples in the byte order of this machine.</summary>
    public static ushort AUDIO_S16SYS => (ushort)(BitConverter.IsLittleEndian ? AUDIO_S16LSB : AUDIO_S16MSB);

    /// <summary>32-bit integer samples in the byte order of this machine.</summary>
    public static ushort AUDIO_S32SYS => (ushort)(BitConverter.IsLittleEndian ? AUDIO_S32LSB : AUDIO_S32MSB);

    /// <summary>32-bit floating-point samples in the byte order of this machine.</summary>
    public static ushort AUDIO_F32SYS => (ushort)(BitConverter.IsLittleEndian ? AUDIO_F32LSB : AUDIO_F32MSB);

    /// <summary>Loads a surface from a BMP file. Free it with <see cref="SDL_FreeSurface"/>. NULL says that it failed.</summary>
    [OverloadResolutionPriority(1)]
    public static SDL_SurfacePtr SDL_LoadBMP(string file) => SDL_LoadBMP_RW(SDL_RWFromFile(file, "rb"), 1);

    /// <inheritdoc cref="SDL_LoadBMP(string)"/>
    public static SDL_SurfacePtr SDL_LoadBMP(ReadOnlySpan<byte> file) => SDL_LoadBMP_RW(SDL_RWFromFile(file, "rb"u8), 1);

    /// <summary>Saves a surface to a file in BMP format. Zero says that it worked.</summary>
    [OverloadResolutionPriority(1)]
    public static int SDL_SaveBMP(SDL_SurfacePtr surface, string file) => SDL_SaveBMP_RW(surface, SDL_RWFromFile(file, "wb"), 1);

    /// <inheritdoc cref="SDL_SaveBMP(SDL_SurfacePtr, string)"/>
    public static int SDL_SaveBMP(SDL_SurfacePtr surface, ReadOnlySpan<byte> file) => SDL_SaveBMP_RW(surface, SDL_RWFromFile(file, "wb"u8), 1);

    /// <summary>Adds the game controller mappings of a file and returns how many it added, or -1 when it failed.</summary>
    [OverloadResolutionPriority(1)]
    public static int SDL_GameControllerAddMappingsFromFile(string file) => SDL_GameControllerAddMappingsFromRW(SDL_RWFromFile(file, "rb"), 1);

    /// <inheritdoc cref="SDL_GameControllerAddMappingsFromFile(string)"/>
    public static int SDL_GameControllerAddMappingsFromFile(ReadOnlySpan<byte> file) => SDL_GameControllerAddMappingsFromRW(SDL_RWFromFile(file, "rb"u8), 1);

    /// <summary>Loads a WAV file. The samples are a copy, so there is nothing to free. Null says that it failed.</summary>
    [OverloadResolutionPriority(1)]
    public static SDL_AudioSpec? SDL_LoadWAV(string file, out SDL_AudioSpec spec, out byte[]? audio_buf) =>
        SDL_LoadWAV_RW(SDL_RWFromFile(file, "rb"), 1, out spec, out audio_buf);

    /// <inheritdoc cref="SDL_LoadWAV(string, out SDL_AudioSpec, out byte[])"/>
    public static SDL_AudioSpec? SDL_LoadWAV(ReadOnlySpan<byte> file, out SDL_AudioSpec spec, out byte[]? audio_buf) =>
        SDL_LoadWAV_RW(SDL_RWFromFile(file, "rb"u8), 1, out spec, out audio_buf);

    /// <summary>Copies a text of SDL that ends with a zero, such as the result of a pointer form. NULL stays <see langword="null"/>. It frees nothing.</summary>
    public static string? PtrToStringUTF8(nint text) => text == 0 ? null : NativeText.Read(text);

    /// <summary>Sets the error text that SDL uses for a wrong argument and returns -1.</summary>
    public static int SDL_InvalidParamError(string param) => SDL_SetError($"Parameter '{param}' is invalid");

    /// <summary>Says whether a quit event waits in the queue. It stays there.</summary>
    public static SDL_bool SDL_QuitRequested()
    {
        SDL_PumpEvents();
        return SDL_PeepEvents([], SDL_eventaction.SDL_PEEKEVENT, SDL_EventType.SDL_QUIT, SDL_EventType.SDL_QUIT) > 0;
    }
}
