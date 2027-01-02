using Janset.SDL2;
using static Janset.SDL2.Image.SDL_image;
using static Janset.SDL2.SDL;

// A picture viewer. It starts with a small animation. Drop a picture file on the window to see that one instead.
// Start reading here: first the window, then the loop that runs for every frame, and below it the functions that the loop calls.

if (SDL_Init(SDL_INIT_VIDEO) != 0)
{
    Console.Error.WriteLine($"SDL could not start: {SDL_GetError()}");
    return 1;
}

var window = SDL_CreateWindow("Viewer", SDL_WINDOWPOS_CENTERED, SDL_WINDOWPOS_CENTERED, 960, 540, SDL_WindowFlags.SDL_WINDOW_RESIZABLE);

// PRESENTVSYNC makes SDL_RenderPresent wait for the screen, so the loop does not run as fast as the processor can.
var renderer = SDL_CreateRenderer(window, -1, SDL_RendererFlags.SDL_RENDERER_PRESENTVSYNC);

if (renderer.IsNull)
{
    Console.Error.WriteLine($"No window to draw in: {SDL_GetError()}");
    return 1;
}

// Photos look better with it when they are made larger or smaller. It counts for every texture that is made afterwards.
SDL_SetHint(SDL_HINT_RENDER_SCALE_QUALITY, "linear");

// An animated GIF or WebP has many frames, and each one says how long it stays, in milliseconds. Any other picture has one frame.
SDL_Texture[] frames = [];
int[] delays = [];
var current = 0;
var nextFrameAt = 0UL;
var zoom = 1f;

Open(Path.Combine(AppContext.BaseDirectory, "pictures", "boat.gif"));

if (frames.Length == 0)
{
    Console.Error.WriteLine($"The first picture did not open: {IMG_GetError()}");
    return 1;
}

var running = true;

while (running)
{
    var save = false;

    while (SDL_PollEvent(out var e) != 0)
    {
        switch (e.type)
        {
            case SDL_EventType.SDL_QUIT:
            case SDL_EventType.SDL_KEYDOWN when e.key.keysym.sym == SDL_KeyCode.SDLK_ESCAPE:
                running = false;
                break;
            case SDL_EventType.SDL_KEYDOWN when e.key.keysym.sym == SDL_KeyCode.SDLK_s:
                save = true;
                break;
            case SDL_EventType.SDL_MOUSEWHEEL:
                zoom = Math.Clamp(zoom * MathF.Pow(1.1f, e.wheel.preciseY), 0.1f, 50);
                break;
            case SDL_EventType.SDL_DROPFILE when e.drop.GetFile() is { } file:
                Open(file);
                // SDL made this text for us, so we give it back.
                e.drop.FreeFile();
                break;
        }
    }

    Draw();

    // The finished frame can be read only before SDL_RenderPresent. Afterwards its content is undefined.
    if (save)
    {
        Save("viewer.png");
    }

    SDL_RenderPresent(renderer);
}

// Clean up in the opposite order: first what came last, and SDL itself at the very end.
CloseFrames();
SDL_DestroyRenderer(renderer);
SDL_DestroyWindow(window);
IMG_Quit();
SDL_Quit();
return 0;

void Open(string file)
{
    // This one call reads PNG, JPEG, WebP, AVIF, TIFF, BMP and GIF. It looks at the content, not at the name of the file.
    var animation = IMG_LoadAnimation(file);

    if (animation.IsNull)
    {
        SDL_SetWindowTitle(window, $"{Path.GetFileName(file)} is no picture that SDL knows: {IMG_GetError()}");
        return;
    }

    // The picture lies in normal memory now. The renderer draws only textures, which lie in the memory of the graphics card.
    CloseFrames();
    frames = new SDL_Texture[animation.count];

    for (var i = 0; i < frames.Length; i++)
    {
        frames[i] = SDL_CreateTextureFromSurface(renderer, animation.frames[i]);
    }

    delays = animation.delays.ToArray();
    current = 0;
    nextFrameAt = SDL_GetTicks64() + (ulong)delays[0];
    zoom = 1;
    SDL_SetWindowTitle(window, frames[0].IsNull
        ? $"The graphics card cannot show {Path.GetFileName(file)}: {SDL_GetError()}"
        : $"{Path.GetFileName(file)}, {animation.w} x {animation.h} - drop a picture, turn the wheel, S saves");
    IMG_FreeAnimation(animation);
}

void CloseFrames()
{
    foreach (var frame in frames)
    {
        SDL_DestroyTexture(frame);
    }
}

void Draw()
{
    if (SDL_GetTicks64() >= nextFrameAt)
    {
        current = (current + 1) % frames.Length;
        nextFrameAt = SDL_GetTicks64() + (ulong)delays[current];
    }

    // Zoom 1 is the size at which the whole picture just fits into the window.
    SDL_QueryTexture(frames[current], out _, out _, out var width, out var height);
    SDL_GetRendererOutputSize(renderer, out var windowWidth, out var windowHeight);
    var scale = zoom * Math.Min((float)windowWidth / width, (float)windowHeight / height);
    var place = new SDL_FRect { w = width * scale, h = height * scale };
    place.x = (windowWidth - place.w) / 2;
    place.y = (windowHeight - place.h) / 2;

    // Grey shows through where a picture is transparent, and both dark and light lines stay visible on it.
    SDL_SetRenderDrawColor(renderer, 90, 94, 104, 255);
    SDL_RenderClear(renderer);
    SDL_RenderCopyF(renderer, frames[current], null, place);
}

void Save(string file)
{
    // A surface is a picture in normal memory. It gets the pixels of the window and goes into the file.
    SDL_GetRendererOutputSize(renderer, out var width, out var height);
    var picture = SDL_CreateRGBSurfaceWithFormat(0, width, height, 32, SDL_PixelFormatEnum.SDL_PIXELFORMAT_ARGB8888);
    var saved = SDL_RenderReadPixels(renderer, null, SDL_PixelFormatEnum.SDL_PIXELFORMAT_ARGB8888, picture.pixels, picture.pitch) == 0 && IMG_SavePNG(picture, file) == 0;
    SDL_SetWindowTitle(window, saved ? $"Saved as {Path.GetFullPath(file)}" : $"Not saved: {IMG_GetError()}");
    SDL_FreeSurface(picture);
}
