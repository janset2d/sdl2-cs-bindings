using System.Diagnostics;
using Janset.SDL2;
using Janset.SDL2.Gfx;
using Janset.SDL2.Ttf;
using static Janset.SDL2.SDL;

// Pong for two people on one keyboard, or for one against the computer.
// Start reading here: this file opens the window, reads the keys and draws. Game.cs has the rules, Texts.cs the score, Sounds.cs the tones.

// SDL counts the picture in these units. A bigger window shows the same picture, only larger.
const int Width = Game.Width;
const int Height = Game.Height;

Console.WriteLine($"Janset.SDL2.Core {FileVersionInfo.GetVersionInfo(typeof(SDL).Assembly.Location).ProductVersion}");

if (SDL_Init(SDL_INIT_VIDEO) != 0 || SDL_ttf.TTF_Init() != 0)
{
    Console.Error.WriteLine($"SDL could not start: {SDL_GetError()}");
    return 1;
}

var window = SDL_CreateWindow(
    "Pong",
    SDL_WINDOWPOS_CENTERED, SDL_WINDOWPOS_CENTERED, Width, Height,
    SDL_WindowFlags.SDL_WINDOW_RESIZABLE);

if (window == default)
{
    Console.Error.WriteLine($"No window: {SDL_GetError()}");
    return 1;
}

// PRESENTVSYNC makes SDL_RenderPresent wait for the screen, so the loop does not run as fast as the processor can.
var renderer = SDL_CreateRenderer(window, -1, SDL_RendererFlags.SDL_RENDERER_PRESENTVSYNC);

if (renderer == default)
{
    Console.Error.WriteLine($"No renderer: {SDL_GetError()}");
    return 1;
}

SDL_RenderSetLogicalSize(renderer, Width, Height);

// The font lies beside the program. Its letters fit a grid of 8 dots, so sizes that 8 divides look sharp.
var fontFile = Path.Combine(AppContext.BaseDirectory, "font", "Silkscreen-Regular.ttf");
var bigFont = SDL_ttf.TTF_OpenFont(fontFile, 80);
var smallFont = SDL_ttf.TTF_OpenFont(fontFile, 16);

if (bigFont == default || smallFont == default)
{
    Console.Error.WriteLine($"No font: {SDL_GetError()}");
    return 1;
}

var texts = new Texts(renderer, bigFont, smallFont);
var sounds = new Sounds();
var game = new Game(sounds);
var running = true;
var last = SDL_GetTicks64();

while (running)
{
    // Events tell what happened since the last picture: a key went down, the window was closed.
    while (SDL_PollEvent(out var e) != 0)
    {
        if (e.type == SDL_EventType.SDL_QUIT)
        {
            running = false;
        }
        else if (e.type == SDL_EventType.SDL_KEYDOWN)
        {
            switch (e.key.keysym.sym)
            {
                case SDL_KeyCode.SDLK_ESCAPE:
                    running = false;
                    break;
                case SDL_KeyCode.SDLK_SPACE when e.key.repeat == 0:
                    game.Serve();
                    break;
            }
        }
    }

    // The keyboard state tells which keys are down right now. That fits movement better than events do.
    var keys = SDL_GetKeyboardState();
    var left = Direction(keys, SDL_Scancode.SDL_SCANCODE_W, SDL_Scancode.SDL_SCANCODE_S);
    var right = Direction(keys, SDL_Scancode.SDL_SCANCODE_UP, SDL_Scancode.SDL_SCANCODE_DOWN);

    // Movement is speed times time, so the game is equally fast on a 60 Hz and on a 144 Hz screen.
    // The limit stops the ball from jumping through a paddle after the window was dragged.
    var now = SDL_GetTicks64();
    var seconds = Math.Min((now - last) / 1000f, 0.03f);
    last = now;

    game.Update(seconds, left, right);
    Draw(renderer, game, texts);
}

// Clean up in the opposite order: first what came last, and SDL itself at the very end.
sounds.Dispose();
texts.Dispose();
SDL_ttf.TTF_CloseFont(smallFont);
SDL_ttf.TTF_CloseFont(bigFont);
SDL_DestroyRenderer(renderer);
SDL_DestroyWindow(window);
SDL_ttf.TTF_Quit();
SDL_Quit();
return 0;

static int Direction(ReadOnlySpan<byte> keys, SDL_Scancode up, SDL_Scancode down) => keys[(int)down] - keys[(int)up];

static void Draw(SDL_Renderer renderer, Game game, Texts texts)
{
    SDL_SetRenderDrawColor(renderer, 16, 24, 32, 255);
    SDL_RenderClear(renderer);

    SDL_SetRenderDrawColor(renderer, 240, 240, 240, 255);
    for (var y = 10; y < Height; y += 30)
    {
        SDL_RenderFillRect(renderer, new SDL_Rect { x = Width / 2 - 2, y = y, w = 4, h = 15 });
    }

    SDL_RenderFillRectF(renderer, game.LeftPaddle);
    SDL_RenderFillRectF(renderer, game.RightPaddle);
    texts.DrawScore(game.LeftScore, Width / 4);
    texts.DrawScore(game.RightScore, Width * 3 / 4);

    if (game.WaitsForServe)
    {
        texts.DrawHelp();
    }

    // SDL itself has no circles. SDL2_gfx draws them.
    SDL2_gfx.filledCircleRGBA(renderer, (short)game.BallX, (short)game.BallY, Game.BallRadius, 255, 200, 60, 255);

    // Everything above went to a hidden picture. Now it appears at once.
    SDL_RenderPresent(renderer);
}
