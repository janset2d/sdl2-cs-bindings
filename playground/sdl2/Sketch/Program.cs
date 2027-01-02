using Janset.SDL2;
using static Janset.SDL2.SDL;

// A sheet of paper to draw on, with the mouse or with a game controller. Until you begin, the pen draws a flower by itself.
// Start reading here: first the window, then the loop that runs for every frame, and below it the functions that the loop calls.

const int Width = 900;
const int Height = 600;

if (SDL_Init(SDL_INIT_VIDEO | SDL_INIT_GAMECONTROLLER) != 0)
{
    Console.Error.WriteLine($"SDL could not start: {SDL_GetError()}");
    return 1;
}

var window = SDL_CreateWindow("Sketch - hold the mouse button and draw", SDL_WINDOWPOS_CENTERED, SDL_WINDOWPOS_CENTERED, Width, Height, default);

// PRESENTVSYNC makes SDL_RenderPresent wait for the screen, so the loop does not run as fast as the processor can.
var renderer = SDL_CreateRenderer(window, -1, SDL_RendererFlags.SDL_RENDERER_PRESENTVSYNC);

if (renderer.IsNull)
{
    Console.Error.WriteLine($"No window to draw in: {SDL_GetError()}");
    return 1;
}

// The window is drawn anew for every frame. The paper is a texture of its own, and what is on it stays.
var paper = SDL_CreateTexture(renderer, SDL_PixelFormatEnum.SDL_PIXELFORMAT_ARGB8888, SDL_TextureAccess.SDL_TEXTUREACCESS_TARGET, Width, Height);
Clear();

// The flower begins at the right end of its first petal, and so does the pen.
var pen = new SDL_FPoint { x = Width / 2 + 250, y = Height / 2 };
SDL_GameController controller = default;
var brush = 7;
var hue = 0f;
var flower = 0f;
var youDraw = false;
var running = true;
var last = SDL_GetTicks64();

while (running)
{
    while (SDL_PollEvent(out var e) != 0)
    {
        switch (e.type)
        {
            case SDL_EventType.SDL_QUIT:
            case SDL_EventType.SDL_KEYDOWN when e.key.keysym.sym == SDL_KeyCode.SDLK_ESCAPE:
                running = false;
                break;
            case SDL_EventType.SDL_KEYDOWN when e.key.keysym.sym == SDL_KeyCode.SDLK_c:
                Begin();
                Clear();
                break;
            case SDL_EventType.SDL_KEYDOWN:
                SDL_SetWindowTitle(window, $"Sketch - that was the key {SDL_GetKeyName(e.key.keysym.sym)}, and C clears the paper");
                break;
            case SDL_EventType.SDL_MOUSEBUTTONDOWN:
                Begin();
                pen = new SDL_FPoint { x = e.button.x, y = e.button.y };
                MovePen(e.button.x, e.button.y, draws: true, erases: e.button.button == SDL_BUTTON_RIGHT);
                break;
            case SDL_EventType.SDL_MOUSEMOTION when youDraw:
                // The state tells which buttons are down while the mouse moves.
                MovePen(e.motion.x, e.motion.y, draws: e.motion.state != 0, erases: e.motion.state.HasFlag(SDL_BUTTON_RMASK));
                break;
            case SDL_EventType.SDL_MOUSEWHEEL:
                brush = Math.Clamp(brush + e.wheel.y, 1, 60);
                break;
            case SDL_EventType.SDL_CONTROLLERDEVICEADDED when controller.IsNull:
                // This comes for a controller that is there at the start as well, and for one that is plugged in later.
                controller = SDL_GameControllerOpen(e.cdevice.which);
                break;
            case SDL_EventType.SDL_CONTROLLERDEVICEREMOVED when SDL_GameControllerFromInstanceID(e.cdevice.which) == controller:
                // The event comes for every joystick, and this one was ours. Now the next one that is plugged in can take its place.
                SDL_GameControllerClose(controller);
                controller = default;
                break;
            case SDL_EventType.SDL_CONTROLLERBUTTONDOWN:
                Begin();
                break;
            case SDL_EventType.SDL_RENDER_TARGETS_RESET:
                // The graphics card has lost the paper, for example while the screen was locked.
                Clear();
                break;
        }
    }

    // Movement is speed times time, so the pen is equally fast on a 60 Hz and on a 144 Hz screen.
    var now = SDL_GetTicks64();
    var seconds = Math.Min((now - last) / 1000f, 0.05f);
    last = now;

    if (!youDraw && flower < 3 * MathF.PI)
    {
        // After one turn and a half the flower is complete, and the pen rests.
        flower = Math.Min(flower + 2.4f * seconds, 3 * MathF.PI);
        var size = 250 * MathF.Cos(flower * 5 / 3);
        MovePen(Width / 2 + size * MathF.Cos(flower), Height / 2 + size * MathF.Sin(flower), draws: true, erases: false);
    }
    else if (controller.IsNotNull)
    {
        var x = pen.x + Stick(SDL_GameControllerAxis.SDL_CONTROLLER_AXIS_LEFTX) * 480 * seconds;
        var y = pen.y + Stick(SDL_GameControllerAxis.SDL_CONTROLLER_AXIS_LEFTY) * 480 * seconds;
        var draws = SDL_GameControllerGetButton(controller, SDL_GameControllerButton.SDL_CONTROLLER_BUTTON_A) != 0;
        MovePen(Math.Clamp(x, 0, Width), Math.Clamp(y, 0, Height), draws, erases: false);
    }

    SDL_RenderCopy(renderer, paper, null, null);

    // The pen itself goes on the window and not on the paper, so it leaves no trace.
    SDL_SetRenderDrawColor(renderer, 255, 255, 255, 255);
    FillCircle(pen.x, pen.y, Math.Max(2, brush / 3));
    SDL_RenderPresent(renderer);
}

// Clean up in the opposite order: first what came last, and SDL itself at the very end.
SDL_GameControllerClose(controller);
SDL_DestroyTexture(paper);
SDL_DestroyRenderer(renderer);
SDL_DestroyWindow(window);
SDL_Quit();
return 0;

void Begin()
{
    // The first touch takes the flower away. The paper is yours now.
    if (!youDraw)
    {
        youDraw = true;
        Clear();
    }
}

void Clear()
{
    // From here on everything is drawn on the paper, until the target is the window again.
    SDL_SetRenderTarget(renderer, paper);
    SDL_SetRenderDrawColor(renderer, 24, 24, 38, 255);
    SDL_RenderClear(renderer);
    SDL_SetRenderTarget(renderer, default);
}

void MovePen(float x, float y, bool draws, bool erases)
{
    // A quick mouse jumps, so many circles close together fill the way from the last place to this one.
    var distance = MathF.Sqrt((x - pen.x) * (x - pen.x) + (y - pen.y) * (y - pen.y));
    var steps = (int)(distance / 2) + 1;
    SDL_SetRenderTarget(renderer, paper);

    for (var i = 1; draws && i <= steps; i++)
    {
        // Three waves, one for each colour, give a rainbow that goes on as long as you draw.
        hue += 0.006f * distance / steps;
        SDL_SetRenderDrawColor(renderer, Wave(hue), Wave(hue + 2), Wave(hue + 4), 255);

        if (erases)
        {
            SDL_SetRenderDrawColor(renderer, 24, 24, 38, 255);
        }

        FillCircle(pen.x + (x - pen.x) * i / steps, pen.y + (y - pen.y) * i / steps, erases ? 3 * brush : brush);
    }

    SDL_SetRenderTarget(renderer, default);
    pen = new SDL_FPoint { x = x, y = y };
}

byte Wave(float at) => (byte)(155 + 100 * MathF.Sin(at));

// SDL has no function for circles. This one is made of lines, from top to bottom.
void FillCircle(float x, float y, int radius)
{
    for (var row = -radius; row <= radius; row++)
    {
        var half = MathF.Sqrt(radius * radius - row * row);
        SDL_RenderDrawLineF(renderer, x - half, y + row, x + half, y + row);
    }
}

// From -1 to 1. A stick that nobody touches is never exactly in the middle, so a small value counts as zero.
float Stick(SDL_GameControllerAxis axis)
{
    var value = SDL_GameControllerGetAxis(controller, axis) / 32768f;
    return Math.Abs(value) < 0.2f ? 0 : value;
}
