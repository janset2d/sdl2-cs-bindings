using System.Runtime.InteropServices;
using Janset.SDL2;
using Janset.SDL2.AbiTests.Infrastructure.Sdl;
using static Janset.SDL2.AbiTests.Infrastructure.Sdl.NetLoopback;
using static Janset.SDL2.Gfx.SDL2_gfx;
using static Janset.SDL2.Image.SDL_image;
using static Janset.SDL2.Mixer.SDL_mixer;
using static Janset.SDL2.Net.SDL_net;
using static Janset.SDL2.SDL;
using static Janset.SDL2.Ttf.SDL_ttf;

namespace LongRun;

/// <summary>What a game does, all from the main thread. Meanwhile a timer pushes events, which SDL allows from any thread, and callbacks signal.</summary>
internal sealed class Work : IDisposable
{
    private const string Text = "Grüße, 世界";
    private readonly ManualResetEventSlim _called = new();
    private readonly Action? _leak;
    private readonly int _timer;

    public Work(string? leak)
    {
        var kept = new byte[1024];
        _leak = leak switch
        {
            "sdl" => () => _ = SDL_CreateRGBSurfaceWithFormat(0, 1, 1, 32, SDL_PixelFormatEnum.SDL_PIXELFORMAT_ARGB8888),
            "dotnet" => () => SDL_AddEventWatch((ref _) => kept.Length > 0),
            "process" => () => Marshal.Copy(kept, 0, Marshal.AllocHGlobal(kept.Length), kept.Length),
            null => null,
            _ => throw new ArgumentOutOfRangeException(nameof(leak), leak, "sdl, dotnet or process"),
        };

        // An environment variable wins over a hint of a lower priority and could open real hardware.
        SDL_SetHintWithPriority(SDL_HINT_VIDEODRIVER, "dummy", SDL_HintPriority.SDL_HINT_OVERRIDE);
        SDL_SetHintWithPriority(SDL_HINT_AUDIODRIVER, "dummy", SDL_HintPriority.SDL_HINT_OVERRIDE);
        Check(SDL_Init(SDL_INIT_VIDEO | SDL_INIT_AUDIO | SDL_INIT_TIMER) == 0);
        OpenMixer();

        // SDL keeps the room of events and timers for the next ones, so its count rises with the most so far. Later there are never as many: the
        // thread of the timers gives the room of an ended one back before it runs the next, so Core needs the room of two.
        SDL_TimerCallback push = interval =>
        {
            var pushed = new SDL_Event { user = new SDL_UserEvent { type = SDL_EventType.SDL_USEREVENT } };
            Check(SDL_PushEvent(ref pushed) == 1);
            return interval;
        };
        Check(Enumerable.Repeat(5u, 1000).All(interval => push(interval) == interval));
        Check(Enumerable.Range(0, 2).All(_ => SDL_AddTimer(50, _ => 0) != 0));
        _timer = SDL_AddTimer(5, push);
    }

    public Action[] Parts => [Core, Image, Mixer, Ttf, Gfx, Net];

    public void Dispose()
    {
        SDL_RemoveTimer(_timer);
        Mix_CloseAudio();
        SDL_Quit();
        _called.Dispose();
    }

    private void Core()
    {
        var window = SDL_CreateWindow(Text, 0, 0, 64, 64, default);
        Check(window.IsNotNull && SDL_GetWindowTitle(window) == Text);
        SDL_DestroyWindow(window);
        SDL_SetClipboardText(Text);
        Check(SDL_GetClipboardText() == Text && SDL_SetHint("JANSET_TEXT", Text) && SDL_GetHint("JANSET_TEXT") == Text);
        Check(SDL_LoadFile(Media("missing")) is null && SDL_GetError().Length > 0);
        Check(SDL_LoadWAV(Media("sfx_s16le.wav"), out _, out _) is not null);
        Free(SDL_LoadBMP(Media("sample.bmp")));

        // The watch sees the events of the other timer. The mixer holds the only device for playing that the dummy driver has, so this one records.
        SDL_EventFilter watch = (ref _) => true;
        SDL_AddEventWatch(watch);
        WaitFor(() => Check(SDL_AddTimer(1, _ => Signal()) != 0));
        var device = SDL_OpenAudioDevice(null, 1, new() { freq = 48000, format = AUDIO_F32SYS, channels = 1, samples = 128 }, out _, 0, _ => Signal());
        WaitFor(() => SDL_PauseAudioDevice(device, 0));
        SDL_CloseAudioDevice(device);
        SDL_DelEventWatch(watch);
    }

    private static void Image()
    {
        Array.ForEach(["sample.png", "sample.jpg", "sample.webp", "sample.avif", "sample.tif"], file => Free(IMG_Load(Media(file))));
        Free(IMG_Load_RW(SDL_RWFromFile(Media("sample.png"), "rb"), 1));
        IMG_Quit();
    }

    private void Mixer()
    {
        Mix_CloseAudio();
        OpenMixer();

        foreach (var (file, tune) in new[] { ("sfx.ogg", "sfx.mp3"), ("sfx.flac", "test.mod"), ("sfx.mp3", "sfx.ogg"), ("sfx-opus.ogg", "sfx.flac") })
        {
            // The music plays until the sound has ended, so the audio thread decodes some of it.
            var (sound, music) = (Mix_LoadWAV(Media(file)), Mix_LoadMUS(Media(tune)));
            Check(sound.IsNotNull && Mix_RegisterEffect(0, (_, _) => { }, _ => { }) != 0 && Mix_PlayMusic(music, -1) == 0);
            WaitFor(() => Check(Mix_PlayChannelTimed(0, sound, 0, 1) == 0));
            _ = Mix_HaltMusic();
            Mix_FreeMusic(music);
            Mix_FreeChunk(sound);
        }
    }

    private void Ttf()
    {
        Check(TTF_Init() == 0);
        var font = TTF_OpenFont(Media("Amiri.ttf"), 24);
        Check(font.IsNotNull && TTF_FontFaceFamilyName(font) == "Amiri" && TTF_SizeUTF8(font, Text, out _, out _) == 0);
        Free(TTF_RenderUTF8_Blended(font, "ممم", new SDL_Color { a = 255 }));
        Free(TTF_RenderUTF8_Blended_Wrapped(font, "one two three", new SDL_Color { a = 255 }, 60));
        TTF_CloseFont(font);
        TTF_Quit();
        _leak?.Invoke();
    }

    private static void Gfx()
    {
        var canvas = SDL_CreateRGBSurfaceWithFormat(0, 64, 64, 32, SDL_PixelFormatEnum.SDL_PIXELFORMAT_ARGB8888);
        var renderer = SDL_CreateSoftwareRenderer(canvas);
        Check(filledEllipseRGBA(renderer, 32, 32, 20, 10, 255, 0, 0, 255) == 0 && characterRGBA(renderer, 2, 2, (byte)'A', 255, 255, 255, 255) == 0);
        SDL_RenderPresent(renderer);
        Free(rotozoomSurface(canvas, 30, 1.5, 1));

        // SDL2_gfx keeps a texture for each character, and the renderer takes them along. This makes it forget them first.
        gfxPrimitivesSetFont(0, 0, 0);
        SDL_DestroyRenderer(renderer);
        Free(canvas);
    }

    private static void Net()
    {
        // A closed connection keeps its port for up to two minutes. This pace leaves most of the about 16,000 ports free in every phase.
        SDL_Delay(10);
        using var connection = new NetLoopback();
        Check(SDLNet_TCP_Send(connection.Client, [7, 8, 9]) == 3 && Receive(connection.Accepted, 3)[2] == 9);
        var (from, to, packet, sockets) = (SDLNet_UDP_Open(0), SDLNet_UDP_Open(0), SDLNet_AllocPacket(4), SDLNet_AllocSocketSet(1));
        (packet.len, packet.address) = (4, AddressOf(to));
        Check(SDLNet_UDP_AddSocket(sockets, to) == 1 && SDLNet_UDP_Send(from, -1, packet) == 1);
        Check(SDLNet_CheckSockets(sockets, 10_000) == 1 && SDLNet_UDP_Recv(to, packet) == 1);
        SDLNet_FreeSocketSet(sockets);
        SDLNet_FreePacket(packet);
        SDLNet_UDP_Close(from);
        SDLNet_UDP_Close(to);
    }

    private void OpenMixer()
    {
        // A short buffer gives more repetitions. With one of 64 samples SDL_mixer loads the Opus sound empty.
        Check(Mix_OpenAudio(44100, AUDIO_S16LSB, 2, 128) == 0);
        Mix_SetPostMix(_ => { });
        Mix_ChannelFinished(_ => Signal());
    }

    private uint Signal()
    {
        _called.Set();
        return 0;
    }

    private void WaitFor(Action start)
    {
        _called.Reset();
        start();
        Check(_called.Wait(TimeSpan.FromSeconds(10)));
    }

    private static string Media(string file) => Path.Combine(AppContext.BaseDirectory, "media", file);

    private static void Free(SDL_SurfacePtr surface)
    {
        Check(surface.IsNotNull);
        SDL_FreeSurface(surface);
    }
}
