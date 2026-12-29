using System.Runtime.InteropServices;
using Janset.SDL2.Image;
using Janset.SDL2.Mixer;
using Janset.SDL2.Ttf;
using static Janset.SDL2.SDL;

namespace Janset.SDL2;

internal static class Media
{
    internal static void Check()
    {
        static void UseDummy(ReadOnlySpan<byte> driver) =>
            SDL_SetHintWithPriority(driver, "dummy", SDL_HintPriority.SDL_HINT_OVERRIDE);

        UseDummy(SDL_HINT_VIDEODRIVER);
        UseDummy(SDL_HINT_AUDIODRIVER);
        try
        {
            Require(SDL_Init(SDL_INIT_AUDIO | SDL_INIT_VIDEO) == 0 && SDL_GetCurrentAudioDriver() == "dummy"
                && SDL_GetCurrentVideoDriver() == "dummy", nameof(SDL_Init));
            Picture();
            Sound();
            Glyph();
        }
        finally
        {
            SDL_Quit();
        }
    }

    private static void Picture()
    {
        const string file = "icon.bmp";
        var icon = SDL_image.IMG_Load(Path.Combine(AppContext.BaseDirectory, file));
        try
        {
            // The BMP stores two palette indices per byte, bottom row first. SDL expands each to a byte.
            Require(icon.IsNotNull && icon.w == 32 && icon.h == 32 && Marshal.ReadByte(icon.pixels) == 0
                && Marshal.ReadByte(icon.pixels, 8 * icon.pitch + 10) == 1 && Marshal.ReadByte(icon.pixels, 8 * icon.pitch + 12) == 2, file);
        }
        finally
        {
            SDL_FreeSurface(icon);
        }
    }

    private static void Sound()
    {
        const string file = "sample.wav";
        Require(SDL_mixer.Mix_OpenAudio(22050, AUDIO_S16LSB, 1, 1024) == 0, file);
        var sound = SDL_mixer.Mix_LoadWAV(Path.Combine(AppContext.BaseDirectory, file));
        try
        {
            // Each of the 238 ADPCM blocks starts with two literal samples in reverse order.
            Require(sound.IsNotNull && sound.alen == 238 * 1012 * sizeof(short)
                && sound.abuf.StartsWith((ReadOnlySpan<byte>)[0x00, 0xff, 0x00, 0xf6]), file);
        }
        finally
        {
            SDL_mixer.Mix_FreeChunk(sound);
            SDL_mixer.Mix_CloseAudio();
        }
    }

    private static void Glyph()
    {
        const string file = "TTC.ttc";
        Require(SDL_ttf.TTF_Init() == 0, file);
        var font = SDL_ttf.TTF_OpenFont(Path.Combine(AppContext.BaseDirectory, file), 48);
        SDL_SurfacePtr glyph = default;
        try
        {
            Require(!font.IsNull && SDL_ttf.TTF_GlyphIsProvided(font, '.') != 0, file);
            glyph = SDL_ttf.TTF_RenderGlyph_Solid(font, '.', new SDL_Color { r = 255, a = 255 });
            Require(glyph.IsNotNull, file);
            var pixels = from y in Enumerable.Range(0, glyph.h)
                         from x in Enumerable.Range(0, glyph.w)
                         select Marshal.ReadByte(glyph.pixels, y * glyph.pitch + x);
            Require(pixels.ToHashSet().SetEquals([0, 1]), file);
        }
        finally
        {
            SDL_FreeSurface(glyph);
            SDL_ttf.TTF_CloseFont(font);
            SDL_ttf.TTF_Quit();
        }
    }

    private static void Require(bool success, string file)
    {
        if (!success)
        {
            throw new InvalidOperationException($"Failed to verify {file}. {SDL_GetError()}");
        }
    }
}
