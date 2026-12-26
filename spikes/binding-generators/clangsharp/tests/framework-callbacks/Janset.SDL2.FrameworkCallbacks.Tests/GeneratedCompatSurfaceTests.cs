using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using SDL2;
using static SDL2.SDL;

namespace Janset.SDL2.FrameworkCallbacks.Tests;

public sealed class GeneratedCompatSurfaceTests
{
    private const string SdlGlobalState = nameof(SdlGlobalState);

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    private unsafe delegate void AudioCallback(nint userdata, byte* stream, int length);

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    private delegate void JoystickUpdateCallback(nint userdata);

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    private delegate int JoystickRumbleCallback(nint userdata, ushort low, ushort high);

    [Before(Test)]
    public async Task LoadNativeLibrary() => await ProcessNativeLibrary.LoadAsync();

    [Test]
    [Arguments(nameof(SDL_AudioSpec), 32, 16, 24, 24, 16, 20)]
    [Arguments(nameof(SDL_VirtualJoystickDesc), 88, 40, 80, 56, 32, 52)]
    public async Task GeneratedStructs_Should_Keep_The_Native_Layout(string name, int size64, int first64, int second64, int size86, int first86, int second86)
    {
        var (type, field, size, first, second) = ReadLayout(name);
        var (expectedSize, expectedFirst, expectedSecond) = IntPtr.Size == 8 ? (size64, first64, second64) : (size86, first86, second86);

        await Assert.That((size, first, second)).IsEqualTo((expectedSize, expectedFirst, expectedSecond));
        await Assert.That(Marshal.OffsetOf(type, field).ToInt32()).IsEqualTo(expectedFirst);
    }

    [Test]
    public async Task SdlAudioCvt_Should_Keep_The_Native_Filter_Offsets()
    {
        var expected = IntPtr.Size == 8 ? (Filters: 48, FilterIndex: 128) : (Filters: 40, FilterIndex: 80);
        var actual = ReadFilterSlots(expected.Filters, expected.FilterIndex);

        await Assert.That(actual).IsEqualTo((1234, 5678, 7));
    }

    [Test]
    public async Task SdlAudioCvt_Should_Distinguish_Storage_Capacity_From_Native_Stride()
    {
        await Assert.That(SDL_AudioCVT.NativeSize).IsEqualTo(IntPtr.Size == 8 ? 136 : 84);
        await Assert.That(SDL_AudioCVT.NativeAlignment).IsEqualTo(IntPtr.Size);
        await Assert.That(Unsafe.SizeOf<SDL_AudioCVTStorage>()).IsEqualTo(136);
    }

    private static unsafe (int First, int Last, int Index) ReadFilterSlots(int filters, int index)
    {
        SDL_AudioCVTStorage storage = default;
        var cvt = SDL_AudioCVT.FromStorage(&storage);
        cvt[0] = new SDL_AudioFilter((delegate* unmanaged[Cdecl]<SDL_AudioCVTNative*, ushort, void>)1234);
        cvt[9] = new SDL_AudioFilter((delegate* unmanaged[Cdecl]<SDL_AudioCVTNative*, ushort, void>)5678);
        cvt.filter_index = 7;
        var address = (nint)(&storage);
        return (Marshal.ReadIntPtr(address, filters).ToInt32(), Marshal.ReadIntPtr(address, filters + (9 * IntPtr.Size)).ToInt32(),
            Marshal.ReadInt32(address, index));
    }

    [Test]
    public async Task SdlBuildAudioCvt_Should_Convert_Through_The_Native_Filter_Fields() =>
        await Assert.That(ConvertAudio(throughField: false)).IsEqualTo((1, 1, 16, 0, 64, 0.124566853f, 0.253999174f));

    [Test]
    public async Task SdlAudioCvtFilter_Should_Be_Callable_From_Managed_Code()
    {
        var (built, _, _, _, length, first, third) = ConvertAudio(throughField: true);

        await Assert.That((built, length, first, third)).IsEqualTo((1, 64, 0.124566853f, 0.253999174f));
    }

    [Test]
    public async Task SdlRWseek_Should_Pass_And_Return_64_Bit_Values()
    {
        var (size, position, read, text, closed) = ReadMemory();

        await Assert.That((size, position)).IsEqualTo((12L, 6L));
        await Assert.That((read, text, closed)).IsEqualTo(((nuint)5, "World", 0));
    }

    [Test]
    public async Task SdlLoadWavRw_Should_Fill_The_Generated_Audio_Spec()
    {
        var (returnedSpec, spec, length) = LoadWav();

        await Assert.That(returnedSpec).IsTrue();
        await Assert.That((spec.freq, spec.format, spec.channels, spec.samples, length))
            .IsEqualTo((44100, (ushort)0x8010, (byte)1, (ushort)4096, 8U));
    }

    [Test]
    [NotInParallel(SdlGlobalState)]
    public async Task SdlOpenAudioDevice_Should_Call_The_Managed_Callback_Stored_In_The_Spec()
    {
        var (device, frequency, channels, signaled) = OpenAudioDevice();

        await Assert.That(device).IsNotEqualTo(0U);
        await Assert.That((frequency, channels)).IsEqualTo((44100, (byte)2));
        await Assert.That(signaled).IsTrue();
    }

    [Test]
    [NotInParallel(SdlGlobalState)]
    public async Task SdlJoystickAttachVirtualEx_Should_Call_The_Managed_Descriptor_Callbacks()
    {
        var (index, result, updates, low, high) = UpdateAndRumble();

        await Assert.That(index).IsGreaterThanOrEqualTo(0);
        await Assert.That(updates).IsGreaterThan(0);
        await Assert.That(result).IsEqualTo(0);
        await Assert.That((low, high)).IsEqualTo(((ushort)0x1234, (ushort)0x5678));
    }

    private static unsafe (long Size, long Position, nuint Read, string Text, int Closed) ReadMemory()
    {
        var buffer = stackalloc byte[5];

        fixed (byte* source = "Hello World!"u8)
        {
            var memory = SDL_RWFromMem((nint)source, 12);
            var size = SDL_RWsize(memory);
            var position = SDL_RWseek(memory, 6, RW_SEEK_SET);
            var read = SDL_RWread(memory, (nint)buffer, (nuint)1, (nuint)5);
            return (size, position, read, Marshal.PtrToStringAnsi((nint)buffer, 5), SDL_RWclose(memory));
        }
    }

    private static unsafe (Type Type, string Field, int Size, long First, long Second) ReadLayout(string name)
    {
        SDL_AudioSpec spec = default;
        SDL_VirtualJoystickDesc desc = default;
        return name switch
        {
            nameof(SDL_AudioSpec) => (typeof(SDL_AudioSpec), nameof(spec.callback), sizeof(SDL_AudioSpec),
                (byte*)&spec.callback - (byte*)&spec, (byte*)&spec.userdata - (byte*)&spec),
            nameof(SDL_VirtualJoystickDesc) => (typeof(SDL_VirtualJoystickDesc), nameof(desc.Update), sizeof(SDL_VirtualJoystickDesc),
                (byte*)&desc.Update - (byte*)&desc, (byte*)&desc.SendEffect - (byte*)&desc),
            _ => throw new ArgumentOutOfRangeException(nameof(name), name, "Unknown layout."),
        };
    }

    private static unsafe (int Built, int Needed, int Multiplier, int Result, int Length, float First, float Third) ConvertAudio(bool throughField)
    {
        SDL_AudioCVTStorage storage = default;
        var cvt = SDL_AudioCVT.FromStorage(&storage);
        var built = SDL_BuildAudioCVT(cvt.Pointer, AUDIO_S16LSB, 1, 22050, AUDIO_F32LSB, 2, 44100);

        if (built != 1 || cvt.len_mult != 16)
        {
            return (built, cvt.needed, cvt.len_mult, -1, 0, 0, 0);
        }

        var buffer = stackalloc byte[128];
        ReadOnlySpan<byte> input = [0, 16, 32, 48, 64, 80, 96, 112];
        input.CopyTo(new Span<byte>(buffer, input.Length));

        cvt.buf = buffer;
        cvt.len = input.Length;
        var result = 0;

        if (throughField)
        {
            cvt.len_cvt = cvt.len;
            cvt.filter_index = 0;
            cvt[0].Value(cvt.Pointer, cvt.src_format);
        }
        else
        {
            result = SDL_ConvertAudio(cvt.Pointer);
        }

        var samples = (float*)buffer;
        return (built, cvt.needed, cvt.len_mult, result, cvt.len_cvt, samples[0], samples[2]);
    }

    private static unsafe (bool ReturnedSpec, SDL_AudioSpec Spec, uint Length) LoadWav()
    {
        ReadOnlySpan<byte> wav =
        [
            (byte)'R', (byte)'I', (byte)'F', (byte)'F', 44, 0, 0, 0, (byte)'W', (byte)'A', (byte)'V', (byte)'E',
            (byte)'f', (byte)'m', (byte)'t', (byte)' ', 16, 0, 0, 0, 1, 0, 1, 0, 0x44, 0xAC, 0, 0, 0x88, 0x58, 1, 0, 2, 0, 16, 0,
            (byte)'d', (byte)'a', (byte)'t', (byte)'a', 8, 0, 0, 0, 1, 0, 2, 0, 3, 0, 4, 0,
        ];

        fixed (byte* source = wav)
        {
            SDL_AudioSpec spec = default;
            byte* data = null;
            uint length = 0;
            var returned = SDL_LoadWAV_RW(SDL_RWFromConstMem((nint)source, wav.Length), 1, &spec, &data, &length);
            SDL_FreeWAV(data);
            return (returned == &spec, spec, length);
        }
    }

    private static unsafe (uint Device, int Frequency, byte Channels, bool Signaled) OpenAudioDevice()
    {
        using ManualResetEventSlim signal = new();
        AudioCallback callback = (_, _, _) => signal.Set();

        fixed (byte* driver = "SDL_AUDIODRIVER"u8, dummy = "dummy"u8)
        {
            _ = SDL_SetHintWithPriority(driver, dummy, SDL_HintPriority.SDL_HINT_OVERRIDE);
            var initialized = SDL_InitSubSystem(SDL_INIT_AUDIO) == 0;

            try
            {
                SDL_AudioSpec desired = new()
                {
                    freq = 44100,
                    format = AUDIO_S16LSB,
                    channels = 2,
                    samples = 512,
                    callback = (delegate* unmanaged[Cdecl]<nint, byte*, int, void>)Marshal.GetFunctionPointerForDelegate(callback),
                };
                SDL_AudioSpec obtained = default;
                var device = initialized ? SDL_OpenAudioDevice(null, 0, &desired, &obtained, 0) : 0;

                if (device == 0)
                {
                    return default;
                }

                SDL_PauseAudioDevice(device, 0);
                return (device, obtained.freq, obtained.channels, signal.Wait(TimeSpan.FromSeconds(5)));
            }
            finally
            {
                SDL_QuitSubSystem(SDL_INIT_AUDIO);
                SDL_ResetHint(driver);
                GC.KeepAlive(callback);
            }
        }
    }

    private static unsafe (int Index, int Result, int Updates, ushort Low, ushort High) UpdateAndRumble()
    {
        var updates = 0;
        (ushort Low, ushort High) speeds = default;
        JoystickUpdateCallback update = _ => updates++;
        JoystickRumbleCallback rumble = (_, low, high) =>
        {
            speeds = (low, high);
            return 0;
        };

        var initialized = SDL_InitSubSystem(SDL_INIT_JOYSTICK) == 0;

        try
        {
            SDL_VirtualJoystickDesc descriptor = new()
            {
                version = SDL_VIRTUAL_JOYSTICK_DESC_VERSION,
                type = (ushort)SDL_JoystickType.SDL_JOYSTICK_TYPE_GAMECONTROLLER,
                Update = (delegate* unmanaged[Cdecl]<nint, void>)Marshal.GetFunctionPointerForDelegate(update),
                Rumble = (delegate* unmanaged[Cdecl]<nint, ushort, ushort, int>)Marshal.GetFunctionPointerForDelegate(rumble),
            };
            var index = initialized ? SDL_JoystickAttachVirtualEx(&descriptor) : -1;

            if (index < 0)
            {
                return (index, -1, 0, 0, 0);
            }

            var joystick = SDL_JoystickOpen(index);
            updates = 0;
            SDL_JoystickUpdate();
            var result = joystick.IsNull ? -1 : SDL_JoystickRumble(joystick, 0x1234, 0x5678, 100);
            return (index, result, updates, speeds.Low, speeds.High);
        }
        finally
        {
            SDL_QuitSubSystem(SDL_INIT_JOYSTICK);
            GC.KeepAlive(update);
            GC.KeepAlive(rumble);
        }
    }
}
