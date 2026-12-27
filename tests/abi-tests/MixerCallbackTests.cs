using System.Runtime.InteropServices;
using Janset.SDL2.AbiTests.Infrastructure.Classification;
using Janset.SDL2.AbiTests.Infrastructure.Sdl.Requirements;
using Janset.SDL2.AbiTests.Infrastructure.Sdl.Scopes;
using Janset.SDL2.Mixer;
using static Janset.SDL2.Mixer.SDL_mixer;
using static Janset.SDL2.SDL;

namespace Janset.SDL2.AbiTests;

/// <summary>The callbacks of SDL_mixer, which runs them on its audio thread with the dummy driver.</summary>
[NotInParallel(AbiParallelKeys.SdlGlobalState)]
[RequiresAudioDummyDriver]
[Category(AbiCategories.Mechanical)]
[Category(AbiCategories.DummyDriver)]
[Category(AbiCategories.SdlAudio)]
public sealed class MixerCallbackTests
{
    private const int BufferSamples = 512;
    private const int BufferBytes = BufferSamples * 2 * sizeof(short);

    [Test]
    public async Task MixChannelFinished_Should_Call_On_The_Audio_Thread_When_A_Channel_Ends()
    {
        using MixerScope mixer = new();
        using ManualResetEventSlim ended = new();
        var thread = 0;
        List<string> seen = [];
        var listener = Listener.Register(seen, listener => Mix_ChannelFinished(channel =>
        {
            listener.OnNative(channel);
            thread = Environment.CurrentManagedThreadId;
            ended.Set();
        }));

        mixer.Play(channel: 3, loops: 0);
        var hasEnded = ended.Wait(TimeSpan.FromSeconds(10));
        var caller = Environment.CurrentManagedThreadId;
        Mix_ChannelFinished(null);

        await Assert.That(hasEnded).IsTrue();
        await Assert.That(string.Join(' ', seen)).IsEqualTo("channel3");
        await Assert.That(thread).IsNotEqualTo(caller);
        await Assert.That(listener.IsAlive).IsFalse();
    }

    [Test]
    public async Task MixChannelFinished_Should_Let_A_Replaced_Callback_Go_And_Stop_At_Null()
    {
        using MixerScope mixer = new();
        List<string> first = [];
        List<string> second = [];
        var replaced = Listener.Register(first, listener => Mix_ChannelFinished(listener.OnNative));
        var current = Listener.Register(second, listener => Mix_ChannelFinished(listener.OnNative));

        mixer.PlayAndHalt(channel: 1);
        Mix_ChannelFinished(null);
        mixer.PlayAndHalt(channel: 2);

        await Assert.That(first).IsEmpty();
        await Assert.That(string.Join(' ', second)).IsEqualTo("channel1");
        await Assert.That((replaced.IsAlive, current.IsAlive)).IsEqualTo((false, false));
    }

    [Test]
    public async Task MixHookMusicFinished_Should_Call_When_The_Music_Stops_Until_Null()
    {
        using MixerScope mixer = new();
        List<string> seen = [];
        var listener = Listener.Register(seen, listener => Mix_HookMusicFinished(listener.OnMusic));
        var wave = Wave();
        var file = SDL_calloc(1, (nuint)wave.Length);
        Marshal.Copy(wave, 0, file, wave.Length);
        var music = Mix_LoadMUSType_RW(SDL_RWFromConstMem(file, wave.Length), Mix_MusicType.MUS_WAV, freesrc: 1);

        var played = (Mix_PlayMusic(music, -1), Mix_HaltMusic());
        Mix_HookMusicFinished(null);
        var playedAgain = (Mix_PlayMusic(music, -1), Mix_HaltMusic());
        Mix_FreeMusic(music);
        SDL_free(file);

        await Assert.That((played, playedAgain)).IsEqualTo(((0, 0), (0, 0)));
        await Assert.That(string.Join(' ', seen)).IsEqualTo("music");
        await Assert.That(listener.IsAlive).IsFalse();
    }

    /// <summary>The first hook writes the music, and the second one sees what the mixer is about to play.</summary>
    [Test]
    public async Task MixHookMusic_And_MixSetPostMix_Should_Give_The_Bytes_Of_The_Buffer()
    {
        using MixerScope mixer = new();
        using ManualResetEventSlim mixed = new();
        (int Length, byte First, byte Last) seen = default;
        Mix_SetPostMix(stream =>
        {
            if (stream[0] != 0)
            {
                seen = (stream.Length, stream[0], stream[^1]);
                mixed.Set();
            }
        });
        Mix_HookMusic(stream => stream.Fill(7));

        var wasMixed = mixed.Wait(TimeSpan.FromSeconds(10));
        Mix_HookMusic(null);
        Mix_SetPostMix(null);

        await Assert.That(wasMixed).IsTrue();
        await Assert.That(seen).IsEqualTo((BufferBytes, (byte)7, (byte)7));
    }

    /// <summary>A WAVE file with one buffer of silence. SDL_mixer does not play the compression of the upstream sample as music.</summary>
    private static byte[] Wave() =>
    [
        .. "RIFF"u8, .. BitConverter.GetBytes(36 + BufferBytes), .. "WAVEfmt "u8, .. BitConverter.GetBytes(16),
        1, 0, 2, 0, .. BitConverter.GetBytes(44100), .. BitConverter.GetBytes(44100 * 2 * sizeof(short)), 2 * sizeof(short), 0, 16, 0,
        .. "data"u8, .. BitConverter.GetBytes(BufferBytes), .. new byte[BufferBytes],
    ];

    /// <summary>An open mixer and a chunk of one buffer.</summary>
    private sealed class MixerScope : IDisposable
    {
        private readonly SdlDriverScope _driver = new("SDL_AUDIODRIVER", "dummy");
        private readonly SdlSubsystemScope _audio = new(SDL_INIT_AUDIO);
        private readonly nint _samples = SDL_calloc(1, BufferBytes);

        private readonly Mix_ChunkPtr _chunk;

        public unsafe MixerScope()
        {
            if (Mix_OpenAudio(44100, AUDIO_S16LSB, 2, BufferSamples) != 0)
            {
                throw new InvalidOperationException(SDL_GetError());
            }

            _chunk = Mix_QuickLoad_RAW((byte*)_samples, BufferBytes);
        }

        public void Play(int channel, int loops)
        {
            if (Mix_PlayChannel(channel, _chunk, loops) != channel)
            {
                throw new InvalidOperationException(SDL_GetError());
            }
        }

        public void PlayAndHalt(int channel)
        {
            Play(channel, loops: -1);
            _ = Mix_HaltChannel(channel);
        }

        public void Dispose()
        {
            Mix_FreeChunk(_chunk);
            Mix_CloseAudio();
            SDL_free(_samples);
            _audio.Dispose();
            _driver.Dispose();
        }
    }
}
