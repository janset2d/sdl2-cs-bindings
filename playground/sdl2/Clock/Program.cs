using Janset.SDL2;
using static Janset.SDL2.Gfx.SDL2_gfx;
using static Janset.SDL2.SDL;

// A clock that shows the time of your machine. SDL itself draws only lines and rectangles. Everything round here comes from SDL2_gfx.
// Start reading here: first the window, then the loop that runs for every frame, and below it the functions that draw the clock.

// SDL counts the picture in these units. A bigger window shows the same picture, only larger.
const int Size = 600;
const int Middle = Size / 2;

// A colour is one number in SDL2_gfx: two digits each for red, green, blue and for how solid it is.
const uint Dial = 0xF6F1E4FF;
const uint Dark = 0x2A2D43FF;
const uint Red = 0xE0533DFF;
const uint Glow = 0xFFB84D70;

if (SDL_Init(SDL_INIT_VIDEO) != 0)
{
    Console.Error.WriteLine($"SDL could not start: {SDL_GetError()}");
    return 1;
}

var window = SDL_CreateWindow("Clock", SDL_WINDOWPOS_CENTERED, SDL_WINDOWPOS_CENTERED, Size, Size, SDL_WindowFlags.SDL_WINDOW_RESIZABLE);

// PRESENTVSYNC makes SDL_RenderPresent wait for the screen, so the loop does not run as fast as the processor can.
var renderer = SDL_CreateRenderer(window, -1, SDL_RendererFlags.SDL_RENDERER_PRESENTVSYNC);

if (renderer.IsNull)
{
    Console.Error.WriteLine($"No window to draw in: {SDL_GetError()}");
    return 1;
}

SDL_RenderSetLogicalSize(renderer, Size, Size);

var running = true;

while (running)
{
    while (SDL_PollEvent(out var e) != 0)
    {
        if (e.type == SDL_EventType.SDL_QUIT || (e.type == SDL_EventType.SDL_KEYDOWN && e.key.keysym.sym == SDL_KeyCode.SDLK_ESCAPE))
        {
            running = false;
        }
    }

    SDL_SetRenderDrawColor(renderer, 42, 45, 67, 255);
    SDL_RenderClear(renderer);
    DrawDial();
    DrawTime(DateTime.Now.TimeOfDay);
    SDL_RenderPresent(renderer);
}

// Clean up in the opposite order: first what came last, and SDL itself at the very end.
SDL_DestroyRenderer(renderer);
SDL_DestroyWindow(window);
SDL_Quit();
return 0;

void DrawDial()
{
    // A filled shape has hard steps at its edge. The same shape with "aa" before its name draws only the edge, but a smooth one.
    filledCircleColor(renderer, Middle, Middle, 270, Dial);
    aacircleColor(renderer, Middle, Middle, 270, Dial);

    for (var minute = 0; minute < 60; minute++)
    {
        var isHour = minute % 5 == 0;
        var (x1, y1) = At(minute / 60.0, isHour ? 228 : 246);
        var (x2, y2) = At(minute / 60.0, 254);
        thickLineColor(renderer, x1, y1, x2, y2, (byte)(isHour ? 7 : 2), Dark);
    }
}

void DrawTime(TimeSpan now)
{
    // The pie grows with each second. It counts in whole degrees, clockwise, and zero is on the right, where the 3 is.
    filledPieColor(renderer, Middle, Middle, 215, -90, (short)(now.TotalSeconds % 60 * 6 - 90), Glow);

    DrawHand(now.TotalHours / 12, length: 135, width: 11);
    DrawHand(now.TotalMinutes / 60, length: 205, width: 8);

    var (x, y) = At(now.TotalMinutes, 225);
    var (tailX, tailY) = At(now.TotalMinutes + 0.5, 45);
    thickLineColor(renderer, tailX, tailY, x, y, 3, Red);
    filledCircleColor(renderer, Middle, Middle, 12, Red);
    aacircleColor(renderer, Middle, Middle, 12, Red);
}

// A hand is a polygon with four corners: one list has each x, the other each y.
void DrawHand(double turn, int length, int width)
{
    var (x1, y1) = At(turn, length);
    var (x2, y2) = At(turn + 0.25, width);
    var (x3, y3) = At(turn + 0.5, 30);
    var (x4, y4) = At(turn + 0.75, width);
    filledPolygonColor(renderer, [x1, x2, x3, x4], [y1, y2, y3, y4], Dark);
    aapolygonColor(renderer, [x1, x2, x3, x4], [y1, y2, y3, y4], Dark);
}

// The place on the clock after so many turns from the 12. SDL2_gfx counts in whole numbers of 16 bits, which C# calls short.
(short X, short Y) At(double turns, double radius)
{
    var (sin, cos) = Math.SinCos(turns * 2 * Math.PI);
    return ((short)Math.Round(Middle + sin * radius), (short)Math.Round(Middle - cos * radius));
}
