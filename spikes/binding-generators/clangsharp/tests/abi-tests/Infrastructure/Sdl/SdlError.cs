using SDL2;

namespace Janset.SDL2.AbiTests.Infrastructure.Sdl;

internal static unsafe class SdlError
{
    public static string Current => SdlUtf8.FromNullTerminated(SDL.SDL_GetErrorPtr());

    public static void Clear() => SDL.SDL_ClearError();
}
