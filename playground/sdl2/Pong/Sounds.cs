using System.Runtime.InteropServices;
using Janset.SDL2;
using static Janset.SDL2.SDL;

// Three short tones, calculated here instead of loaded from files.
internal sealed class Sounds : IDisposable
{
    private const int SamplesPerSecond = 44100;

    private readonly uint _device;
    private readonly short[] _paddle = Tone(hertz: 480, milliseconds: 60);
    private readonly short[] _wall = Tone(hertz: 240, milliseconds: 60);
    private readonly short[] _point = Tone(hertz: 160, milliseconds: 350);

    public Sounds()
    {
        // One channel of signed 16-bit numbers in the byte order of this machine.
        var wanted = new SDL_AudioSpec { freq = SamplesPerSecond, format = AUDIO_S16SYS, channels = 1, samples = 512 };

        if (SDL_InitSubSystem(SDL_INIT_AUDIO) == 0)
        {
            _device = SDL_OpenAudioDevice(null, 0, wanted, out _, 0);
        }

        if (_device == 0)
        {
            Console.Error.WriteLine($"The game runs without sound: {SDL_GetError()}");
            return;
        }

        // A new device is paused. Zero lets it play.
        SDL_PauseAudioDevice(_device, 0);
    }

    public void Paddle() => Play(_paddle);

    public void Wall() => Play(_wall);

    public void Point() => Play(_point);

    public void Dispose() => SDL_CloseAudioDevice(_device);

    private void Play(short[] tone)
    {
        // A new tone replaces the one that still plays, so the sound never lags behind the ball.
        SDL_ClearQueuedAudio(_device);
        SDL_QueueAudio(_device, MemoryMarshal.AsBytes<short>(tone));
    }

    private static short[] Tone(int hertz, int milliseconds)
    {
        var samples = new short[SamplesPerSecond * milliseconds / 1000];
        for (var i = 0; i < samples.Length; i++)
        {
            // A square wave is up for half of each swing and down for the other half. It fades out, because a sudden end clicks.
            var up = i * hertz * 2 / SamplesPerSecond % 2 == 0;
            var volume = 6000 * (samples.Length - i) / samples.Length;
            samples[i] = (short)(up ? volume : -volume);
        }

        return samples;
    }
}
