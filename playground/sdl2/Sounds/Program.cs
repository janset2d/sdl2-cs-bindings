using System.Runtime.InteropServices;
using Janset.SDL2;
using Janset.SDL2.Mixer;
using static Janset.SDL2.Mixer.SDL_mixer;
using static Janset.SDL2.SDL;

// Music plays, and three pads play a sound over it. The line in the middle is everything that you hear, drawn as a wave.
// Start reading here: first the window and the sounds, then the loop that runs for every frame, and below it the functions that the loop calls.

const int Width = 900;
const int Height = 400;
const int PadWidth = Width / 3;

// Stereo, 16-bit numbers, 44100 of them each second and side. 1024 at a time go to the sound card: fewer react faster, more stutter less.
if (SDL_Init(SDL_INIT_VIDEO | SDL_INIT_AUDIO) != 0 || Mix_OpenAudioDevice(44100, MIX_DEFAULT_FORMAT, 2, 1024, null, 0) != 0)
{
    Console.Error.WriteLine($"This program needs a screen and a loudspeaker or headphones: {SDL_GetError()}");
    return 1;
}

var window = SDL_CreateWindow("Sounds - click a pad or press 1, 2, 3", SDL_WINDOWPOS_CENTERED, SDL_WINDOWPOS_CENTERED, Width, Height, default);

// PRESENTVSYNC makes SDL_RenderPresent wait for the screen, so the loop does not run as fast as the processor can.
var renderer = SDL_CreateRenderer(window, -1, SDL_RendererFlags.SDL_RENDERER_PRESENTVSYNC);

if (renderer.IsNull)
{
    Console.Error.WriteLine($"No window to draw in: {SDL_GetError()}");
    return 1;
}

// SDL_mixer knows two kinds of sound. Music is long, is read while it plays, and only one piece plays at a time.
// A chunk is short, lies in memory as a whole, and many play at once. Despite its name Mix_LoadWAV reads OGG, MP3 and FLAC too.
var folder = Path.Combine(AppContext.BaseDirectory, "audio");
var music = Mix_LoadMUS(Path.Combine(folder, "music.ogg"));
Mix_ChunkPtr[] sounds =
[
    Mix_LoadWAV(Path.Combine(folder, "drum.wav")),
    Mix_LoadWAV(Path.Combine(folder, "clap.wav")),
    Mix_LoadWAV(Path.Combine(folder, "bell.wav")),
];

if (music.IsNull || sounds.Any(sound => sound.IsNull))
{
    Console.Error.WriteLine($"A sound did not open: {Mix_GetError()}");
    return 1;
}

SDL_Color[] colors = [new() { r = 230, g = 80, b = 90 }, new() { r = 240, g = 170, b = 60 }, new() { r = 60, g = 180, b = 170 }];

// SDL_mixer calls this each time it has mixed the next piece, with the finished numbers: left, right, left, right.
// It runs on a thread of its own and must be quick, so it only leaves a copy for the loop below.
short[] wave = [];
Mix_SetPostMix(stream => wave = MemoryMarshal.Cast<byte, short>(stream).ToArray());

// -1 repeats the music until the program ends.
Mix_VolumeMusic(MIX_MAX_VOLUME / 2);
Mix_PlayMusic(music, -1);

var running = true;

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
            case SDL_EventType.SDL_MOUSEBUTTONDOWN:
                // While a button is down, the mouse can leave the window and still click.
                var x = Math.Clamp(e.button.x, 0, Width - 1);
                Play(x / PadWidth, x);
                break;
            case SDL_EventType.SDL_KEYDOWN when e.key.repeat == 0 && e.key.keysym.sym is >= SDL_KeyCode.SDLK_1 and <= SDL_KeyCode.SDLK_3:
                var pad = e.key.keysym.sym - SDL_KeyCode.SDLK_1;
                Play(pad, pad * PadWidth + PadWidth / 2);
                break;
            case SDL_EventType.SDL_KEYDOWN when e.key.repeat == 0 && e.key.keysym.sym == SDL_KeyCode.SDLK_m:
                PauseOrResumeMusic();
                break;
            case SDL_EventType.SDL_MOUSEWHEEL:
                // With -1 the function changes nothing and only tells the volume.
                Mix_VolumeMusic(Math.Clamp(Mix_VolumeMusic(-1) + e.wheel.y * 8, 0, MIX_MAX_VOLUME));
                break;
        }
    }

    for (var pad = 0; pad < sounds.Length; pad++)
    {
        DrawPad(pad);
    }

    DrawWave(wave);
    SDL_RenderPresent(renderer);
}

// Clean up in the opposite order: first what came last, and SDL itself at the very end.
Mix_SetPostMix(null);

foreach (var sound in sounds)
{
    Mix_FreeChunk(sound);
}

Mix_FreeMusic(music);
Mix_CloseAudio();
Mix_Quit();
SDL_DestroyRenderer(renderer);
SDL_DestroyWindow(window);
SDL_Quit();
return 0;

void Play(int pad, int x)
{
    // Every sound needs a channel. -1 takes one that is free. SDL_mixer has eight, and when all are busy, it plays nothing.
    var channel = Mix_PlayChannel(-1, sounds[pad], 0);

    if (channel < 0)
    {
        return;
    }

    // The place in the window decides how loud the sound is on each side, from 0 to 255.
    var right = (byte)(x * 255 / Width);
    Mix_SetPanning(channel, (byte)(255 - right), right);
}

void PauseOrResumeMusic()
{
    if (Mix_PausedMusic() != 0)
    {
        Mix_ResumeMusic();
    }
    else
    {
        Mix_PauseMusic();
    }
}

void DrawPad(int pad)
{
    // A pad is bright as long as one of the channels plays its sound.
    var plays = Enumerable.Range(0, MIX_CHANNELS).Any(channel => Mix_Playing(channel) != 0 && Mix_GetChunk(channel) == sounds[pad]);
    var divisor = plays ? 1 : 3;
    var color = colors[pad];
    SDL_SetRenderDrawColor(renderer, (byte)(color.r / divisor), (byte)(color.g / divisor), (byte)(color.b / divisor), 255);
    SDL_RenderFillRect(renderer, new SDL_Rect { x = pad * PadWidth, w = PadWidth, h = Height });

    // One, two or three dots tell the key.
    SDL_SetRenderDrawColor(renderer, 255, 255, 255, 255);

    for (var dot = 0; dot <= pad; dot++)
    {
        SDL_RenderFillRect(renderer, new SDL_Rect { x = pad * PadWidth + 20 + dot * 20, y = 20, w = 10, h = 10 });
    }
}

void DrawWave(short[] samples)
{
    // Two numbers belong together, one for each side. Their average is one point of the line.
    var points = new SDL_FPoint[samples.Length / 2];

    for (var i = 0; i < points.Length; i++)
    {
        var loudness = (samples[2 * i] + samples[2 * i + 1]) / 65536f;
        points[i] = new SDL_FPoint { x = (float)i * Width / points.Length, y = Height / 2 - loudness * Height };
    }

    SDL_RenderDrawLinesF(renderer, points);
}
