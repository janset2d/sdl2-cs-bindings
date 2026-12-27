namespace Janset.SDL2.Ttf
{
    #nullable enable
    public static unsafe partial class SDL_ttf
    {
        public static void SDL_TTF_VERSION(SDL_version* X)
        {
            {
                (X)->major = 2;
                (X)->minor = 24;
                (X)->patch = 0;
            };
        }

        public static void SDL_TTF_VERSION(out SDL_version X)
        {
            SDL_version XValue = default;
            SDL_TTF_VERSION(&XValue);
            X = XValue;
        }

        public static SDL_bool SDL_TTF_VERSION_ATLEAST(int X, int Y, int Z)
        {
            return (SDL_bool)((2 >= X) && (2 > X || 24 >= Y) && (2 > X || 24 > Y || 0 >= Z));
        }
    }
    #nullable restore
}
