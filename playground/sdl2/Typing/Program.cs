using System.Globalization;
using Janset.SDL2;
using Janset.SDL2.Ttf;
using static Janset.SDL2.SDL;
using static Janset.SDL2.Ttf.SDL_ttf;

// A text box that fills the window. Type, paste, delete, and change how the text looks.
// Start reading here: first the window and the font, then the loop that waits for you, and below it the functions that the loop calls.

const int Margin = 40;
const string Title = "Typing - F1 bold, F2 italic, F3 left, middle or right";

if (SDL_Init(SDL_INIT_VIDEO) != 0 || TTF_Init() != 0)
{
    Console.Error.WriteLine($"SDL could not start: {SDL_GetError()}");
    return 1;
}

var window = SDL_CreateWindow(Title, SDL_WINDOWPOS_CENTERED, SDL_WINDOWPOS_CENTERED, 900, 420, SDL_WindowFlags.SDL_WINDOW_RESIZABLE);
var renderer = SDL_CreateRenderer(window, -1, SDL_RendererFlags.SDL_RENDERER_PRESENTVSYNC);

if (renderer.IsNull)
{
    Console.Error.WriteLine($"No window to draw in: {SDL_GetError()}");
    return 1;
}

// A font file holds only some of all letters. This one has most letters of Europe, with Turkish and Cyrillic, but not Greek.
var font = TTF_OpenFont(Path.Combine(AppContext.BaseDirectory, "font", "PT_Sans-Web-Regular.ttf"), 36);

if (font.IsNull)
{
    Console.Error.WriteLine($"No font: {TTF_GetError()}");
    return 1;
}

var text = """
    Dağ dağa kavuşmaz, insan insana kavuşur.
    Mountains never meet, but people do.

    A Turkish proverb. And what do you say?

    """;

// SDL sends what you type as text too, and not only as keys. A computer does so from the start, a phone only after this call.
SDL_StartTextInput();

var running = true;

// Nothing moves here by itself. So the program sleeps in SDL_WaitEvent until something happens, and only then draws again.
while (running && SDL_WaitEvent(out var e) != 0)
{
    do
    {
        switch (e.type)
        {
            case SDL_EventType.SDL_QUIT:
                running = false;
                break;
            case SDL_EventType.SDL_TEXTINPUT:
                // A letter can take several keys, such as é, and a word in Chinese many more. Here it arrives finished.
                text += e.text.GetText();
                break;
            case SDL_EventType.SDL_KEYDOWN:
                PressKey(e.key.keysym);
                break;
        }
    }
    while (SDL_PollEvent(out e) != 0);

    Draw();
}

// Clean up in the opposite order: first what came last, and SDL itself at the very end.
TTF_CloseFont(font);
SDL_DestroyRenderer(renderer);
SDL_DestroyWindow(window);
TTF_Quit();
SDL_Quit();
return 0;

void PressKey(SDL_Keysym key)
{
    switch (key.sym)
    {
        case SDL_KeyCode.SDLK_ESCAPE:
            running = false;
            break;
        case SDL_KeyCode.SDLK_RETURN or SDL_KeyCode.SDLK_KP_ENTER:
            text += "\n";
            break;
        case SDL_KeyCode.SDLK_BACKSPACE when text != "":
            // What the eye sees as one letter can be several characters in a string. This finds where the last one begins.
            text = text[..StringInfo.ParseCombiningCharacters(text)[^1]];
            break;
        case SDL_KeyCode.SDLK_v when (key.mod & (SDL_Keymod.KMOD_CTRL | SDL_Keymod.KMOD_GUI)) != 0:
            // KMOD_GUI is the Command key of a Mac. Windows ends a line with \r\n, and the font has no picture for \r.
            text += SDL_GetClipboardText().Replace("\r", "");
            break;
        case SDL_KeyCode.SDLK_F1:
            TTF_SetFontStyle(font, TTF_GetFontStyle(font) ^ TTF_STYLE_BOLD);
            break;
        case SDL_KeyCode.SDLK_F2:
            TTF_SetFontStyle(font, TTF_GetFontStyle(font) ^ TTF_STYLE_ITALIC);
            break;
        case SDL_KeyCode.SDLK_F3:
            // Left is 0, the middle is 1, right is 2, and then it begins again.
            TTF_SetFontWrappedAlign(font, (TTF_HorizontalAlignment)(((int)TTF_GetFontWrappedAlign(font) + 1) % 3));
            break;
    }
}

void Draw()
{
    SDL_SetRenderDrawColor(renderer, 250, 246, 236, 255);
    SDL_RenderClear(renderer);

    // SDL_ttf makes a picture of the text and breaks each line that is wider than the window. The | at the end is the cursor.
    // An empty text would give no picture but an error, and the cursor prevents that too.
    SDL_GetRendererOutputSize(renderer, out var width, out var height);
    var surface = TTF_RenderUTF8_Blended_Wrapped(font, text + "|", new SDL_Color { r = 60, g = 50, b = 90, a = 255 }, (uint)Math.Max(1, width - 2 * Margin));
    var texture = SDL_CreateTextureFromSurface(renderer, surface);
    SDL_FreeSurface(surface);
    SDL_SetWindowTitle(window, texture.IsNull ? $"Typing - this text is too long for the graphics card: {SDL_GetError()}" : Title);

    // When the text is higher than the window, its end is what you see.
    SDL_QueryTexture(texture, out _, out _, out var w, out var h);
    SDL_RenderCopy(renderer, texture, null, new SDL_Rect { x = Margin, y = Math.Min(Margin, height - Margin - h), w = w, h = h });
    SDL_DestroyTexture(texture);
    SDL_RenderPresent(renderer);
}
