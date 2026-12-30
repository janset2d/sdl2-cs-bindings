using Janset.SDL2;
using Janset.SDL2.Image;

namespace Library;

public static class Picture
{
    public static string LoadMissingFile()
    {
        SDL_image.IMG_Load("janset-missing/input");
        return SDL.SDL_GetError();
    }
}
