using System.Runtime.InteropServices;
using Janset.SDL2.AbiTests.Infrastructure.Classification;
using Janset.SDL2.AbiTests.Infrastructure.Sdl.Requirements;
using Janset.SDL2.AbiTests.Infrastructure.Sdl.Scopes;
using TUnit.Assertions.Enums;
using static Janset.SDL2.SDL;

namespace Janset.SDL2.AbiTests;

/// <summary>
/// SDL calls a managed method back: given as a parameter, through a pointer slot, and in a field of a record. .NET Framework marshals such a
/// call on its own path, so the suite has to run there too.
/// </summary>
public sealed class ManagedCallbackAbiTests
{

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    private delegate int CompareCallback(nint left, nint right);

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    private delegate void LogOutputCallback(nint userdata, int category, int priority, nint message);

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    private unsafe delegate void AudioCallback(nint userdata, byte* stream, int length);

    [Test]
    [Category(AbiCategories.Mechanical)]
    public async Task SdlQsort_Should_Sort_Through_A_Typed_Cdecl_Comparer()
    {
        int[] values = [5, 3, 9, 1, 7];

        Sort(values);

        await Assert.That(values).IsEquivalentTo([1, 3, 5, 7, 9], CollectionOrdering.Matching);
    }

    [Test]
    [NotInParallel(AbiParallelKeys.SdlGlobalState)]
    [Category(AbiCategories.Mechanical)]
    [Category(AbiCategories.GlobalState)]
    public async Task SdlLogGetOutputFunction_Should_Return_The_Registered_Callback_Through_Its_Slot()
    {
        (nint Userdata, int Category, int Priority, string? Text) observed = default;
        LogOutputCallback log = (userdata, category, priority, message) =>
            observed = (userdata, category, priority, Marshal.PtrToStringAnsi(message));
        var registered = Marshal.GetFunctionPointerForDelegate(log);
        var original = GetLogOutput();
        (nint Callback, nint Userdata) slot;

        try
        {
            SetLogOutput(registered, 42);
            slot = GetLogOutput();
            CallLogOutput(slot.Callback, slot.Userdata);
        }
        finally
        {
            SetLogOutput(original.Callback, original.Userdata);
            GC.KeepAlive(log);
        }

        await Assert.That(slot).IsEqualTo((registered, 42));
        await Assert.That(observed).IsEqualTo((42, 1, 3, "hi"));
        await Assert.That(GetLogOutput()).IsEqualTo(original);
    }

    [Test]
    [NotInParallel(AbiParallelKeys.SdlGlobalState)]
    [RequiresAudioDummyDriver]
    [Category(AbiCategories.Mechanical)]
    [Category(AbiCategories.DummyDriver)]
    [Category(AbiCategories.SdlAudio)]
    public async Task SdlOpenAudioDevice_Should_Call_The_Callback_Stored_In_The_Spec()
    {
        var (device, frequency, channels, length, userdata) = PlayUntilCalled();

        await Assert.That(device).IsNotEqualTo(0U);
        await Assert.That((frequency, channels)).IsEqualTo((44100, (byte)2));
        await Assert.That((length, userdata)).IsEqualTo((512 * 2 * sizeof(short), 42)).Because("SDL asks for one buffer of 512 stereo samples");
    }

    private static unsafe (uint Device, int Frequency, byte Channels, int Length, nint Userdata) PlayUntilCalled()
    {
        using SdlDriverScope audioDriver = new("SDL_AUDIODRIVER", "dummy");
        using SdlSubsystemScope audio = new(SDL_INIT_AUDIO);
        using ManualResetEventSlim called = new();
        (int Length, nint Userdata) seen = default;
        AudioCallback callback = (userdata, _, length) =>
        {
            seen = (length, userdata);
            called.Set();
        };
        SDL_AudioSpec desired = new()
        {
            freq = 44100,
            format = AUDIO_S16LSB,
            channels = 2,
            samples = 512,
            callback = (delegate* unmanaged[Cdecl]<nint, byte*, int, void>)Marshal.GetFunctionPointerForDelegate(callback),
            userdata = 42,
        };
        SDL_AudioSpec obtained = default;
        var device = SDL_OpenAudioDevicePtr(null, 0, &desired, &obtained, 0);

        if (device == 0)
        {
            return default;
        }

        SDL_PauseAudioDevice(device, 0);
        called.Wait(TimeSpan.FromSeconds(5));
        SDL_CloseAudioDevice(device);
        GC.KeepAlive(callback);
        return (device, obtained.freq, obtained.channels, seen.Length, seen.Userdata);
    }

    private static unsafe void Sort(int[] values)
    {
        CompareCallback compare = static (left, right) => Marshal.ReadInt32(left).CompareTo(Marshal.ReadInt32(right));
        var pointer = (delegate* unmanaged[Cdecl]<nint, nint, int>)Marshal.GetFunctionPointerForDelegate(compare);

        fixed (int* first = values)
        {
            SDL_qsort((nint)first, (nuint)values.Length, sizeof(int), pointer);
        }

        GC.KeepAlive(compare);
    }

    private static unsafe (nint Callback, nint Userdata) GetLogOutput()
    {
        delegate* unmanaged[Cdecl]<nint, int, SDL_LogPriority, byte*, void> callback;
        nint userdata;
        SDL_LogGetOutputFunction(&callback, &userdata);
        return ((nint)callback, userdata);
    }

    private static unsafe void SetLogOutput(nint callback, nint userdata) =>
        SDL_LogSetOutputFunction((delegate* unmanaged[Cdecl]<nint, int, SDL_LogPriority, byte*, void>)callback, userdata);

    private static unsafe void CallLogOutput(nint callback, nint userdata)
    {
        fixed (byte* message = "hi"u8)
        {
            ((delegate* unmanaged[Cdecl]<nint, int, SDL_LogPriority, byte*, void>)callback)(userdata, 1, SDL_LogPriority.SDL_LOG_PRIORITY_INFO, message);
        }
    }
}
