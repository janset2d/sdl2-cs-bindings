using Janset.SDL2;
using Janset.SDL2.Ttf;
using static Janset.SDL2.SDL;

// The texts of the game. SDL2_ttf turns letters into a picture, and that takes time.
// So each text is made once at the start and then only copied to the screen.
internal sealed class Texts : IDisposable
{
    private readonly SDL_Renderer _renderer;
    private readonly SDL_Texture[] _scores = new SDL_Texture[Game.WinningScore + 1];
    private readonly SDL_Texture _moveHelp;
    private readonly SDL_Texture _serveHelp;

    public Texts(SDL_Renderer renderer, TTF_Font big, TTF_Font small)
    {
        _renderer = renderer;
        for (var score = 0; score < _scores.Length; score++)
        {
            _scores[score] = Make(big, $"{score}");
        }

        _moveHelp = Make(small, "W/S and UP/DOWN move");
        _serveHelp = Make(small, "SPACE serves");
    }

    public void DrawScore(int score, int centerX) => Draw(_scores[score], centerX, 20);

    public void DrawHelp()
    {
        Draw(_moveHelp, Game.Width / 4, Game.Height - 50);
        Draw(_serveHelp, Game.Width * 3 / 4, Game.Height - 50);
    }

    public void Dispose()
    {
        foreach (var score in _scores)
        {
            SDL_DestroyTexture(score);
        }

        SDL_DestroyTexture(_moveHelp);
        SDL_DestroyTexture(_serveHelp);
    }

    private SDL_Texture Make(TTF_Font font, string text)
    {
        // A surface lies in normal memory, a texture in the memory of the graphics card. The renderer draws only textures.
        var surface = SDL_ttf.TTF_RenderUTF8_Blended(font, text, new SDL_Color { r = 240, g = 240, b = 240, a = 255 });
        var texture = SDL_CreateTextureFromSurface(_renderer, surface);
        SDL_FreeSurface(surface);
        return texture;
    }

    private void Draw(SDL_Texture text, int centerX, int top)
    {
        SDL_QueryTexture(text, out _, out _, out var width, out var height);
        SDL_RenderCopy(_renderer, text, null, new SDL_Rect { x = centerX - width / 2, y = top, w = width, h = height });
    }
}
