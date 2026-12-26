using SDL2;

namespace Janset.SDL2.AbiTests.Infrastructure.Sdl;

internal static class SdlBoolStorage
{
    public static unsafe int Size => sizeof(SDL_bool);

    public static unsafe int Raw(SDL_bool value) => *(int*)&value;
}
