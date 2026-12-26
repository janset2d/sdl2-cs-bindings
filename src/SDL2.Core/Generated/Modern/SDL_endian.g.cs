namespace Janset.SDL2
{
    public static partial class SDL
    {
        [NativeTypeName("#define SDL_LIL_ENDIAN 1234")]
        public const int SDL_LIL_ENDIAN = 1234;

        [NativeTypeName("#define SDL_BIG_ENDIAN 4321")]
        public const int SDL_BIG_ENDIAN = 4321;
    }
}
