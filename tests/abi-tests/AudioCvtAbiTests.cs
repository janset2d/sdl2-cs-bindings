using System.Runtime.InteropServices;
using Janset.SDL2.AbiTests.Infrastructure.Classification;
using Janset.SDL2.AbiTests.Infrastructure.Sdl;
using TUnit.Assertions.Enums;
using static Janset.SDL2.SDL;

namespace Janset.SDL2.AbiTests;

[Category(AbiCategories.SdlAudio)]
[Category(AbiCategories.BehaviorCoverage)]
[NotInParallel(AbiParallelKeys.SdlGlobalState)]
public sealed class AudioCvtAbiTests
{
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    private unsafe delegate void Filter(SDL_AudioCVTNative* address, ushort format);

    [Test]
    public async Task SDL_ConvertAudio_Should_Preserve_Address_And_Alias_Writes_Through_Nested_Filters()
    {
        var result = ConvertWithFilters();

        await Assert.That(result.Outer).IsTrue();
        await Assert.That(result.Inner).IsTrue();
        await Assert.That(result.CallerDuringInner).IsEqualTo(27);
        await Assert.That(result.OuterAfterInner).IsEqualTo(29);
        await Assert.That(result.Length).IsEqualTo(30);
        await Assert.That(result.Converted).IsEqualTo(29);
        await Assert.That(result.Swapped).IsTrue();
    }

    [Test]
    public async Task SDL_BuildAudioCVT_Should_Expose_The_Partial_Chain_When_Three_Channel_Resampling_Fails()
    {
        var result = BuildUnsupportedResampler();

        await Assert.That(result.Status).IsEqualTo(-1);
        await Assert.That(result.Error).Contains("No conversion available");
        await Assert.That(result.Rate).IsEqualTo(2.0);
        await Assert.That(result.Ratio).IsEqualTo(3.0);
        await Assert.That(result.Multiplier).IsEqualTo(3);
        await Assert.That(result.ChannelFilter).IsTrue();
    }

    [Test]
    public async Task SDL_BuildAudioCVT_Should_Clear_A_Dirty_Record_Before_Checking_The_Rate()
    {
        var result = BuildInvalidRate();

        await Assert.That(result.Status).IsEqualTo(-1);
        await Assert.That(result.Error).Contains("Source rate");
        await Assert.That(result.Record).IsEquivalentTo(new byte[SDL_AudioCVT.NativeSize], CollectionOrdering.Matching);
    }

    [Test]
    public async Task SDL_ConvertAudio_Should_Keep_The_Converted_Length_When_The_Buffer_Is_Missing()
    {
        var result = ConvertWithoutBuffer();

        await Assert.That(result.Status).IsEqualTo(-1);
        await Assert.That(result.Error).Contains("No buffer");
        await Assert.That(result.Length).IsEqualTo(55);
    }

    [Test]
    public async Task SDL_ConvertAudio_Should_Resample_An_Impulse_Using_Both_Tail_Payloads()
    {
        var result = Resample();

        await Assert.That(result.Source).IsEqualTo(24000);
        await Assert.That(result.Target).IsEqualTo(48000);
        await Assert.That(result.Ratio).IsEqualTo(2.0);
        await Assert.That(result.Status).IsEqualTo(0);
        await Assert.That(result.Length).IsEqualTo(512);
        await Assert.That(result.Impulse).IsEqualTo(0.5f).Within(0.001f);
    }

    [Test]
    public async Task Native_Filter_Should_Convert_The_Same_When_Managed_Code_Calls_It()
    {
        var bySdl = ConvertToStereo(callFilter: false);
        var byHand = ConvertToStereo(callFilter: true);

        await Assert.That(bySdl).Count().IsEqualTo(64);
        await Assert.That(byHand).IsEquivalentTo(bySdl, CollectionOrdering.Matching);
    }

    /// <summary>Each filter calls the next one, so the first call does the whole conversion.</summary>
    private static unsafe byte[] ConvertToStereo(bool callFilter)
    {
        SDL_AudioCVTStorage storage = default;
        var cvt = SDL_AudioCVT.FromStorage(&storage);

        if (SDL_BuildAudioCVT(cvt.Pointer, AUDIO_S16LSB, 1, 22050, AUDIO_F32LSB, 2, 44100) != 1)
        {
            throw new InvalidOperationException($"SDL_BuildAudioCVT failed: {SdlError.Current}");
        }

        ReadOnlySpan<byte> input = [0, 16, 32, 48, 64, 80, 96, 112];
        var buffer = stackalloc byte[input.Length * cvt.len_mult];
        input.CopyTo(new Span<byte>(buffer, input.Length));
        cvt.buf = buffer;
        cvt.len = input.Length;

        if (callFilter)
        {
            cvt.len_cvt = cvt.len;
            cvt.filter_index = 0;
            cvt[0].Value(cvt.Pointer, cvt.src_format);
        }
        else if (SDL_ConvertAudio(cvt.Pointer) != 0)
        {
            throw new InvalidOperationException($"SDL_ConvertAudio failed: {SdlError.Current}");
        }

        return new Span<byte>(buffer, cvt.len_cvt).ToArray();
    }

    private static unsafe (bool Outer, bool Inner, int CallerDuringInner, int OuterAfterInner, int Length, int Converted, bool Swapped) ConvertWithFilters()
    {
        SDL_AudioCVTStorage storage = default;
        var cvt = SDL_AudioCVT.FromStorage(&storage);
        var caller = (SDL_AudioCVTNative*)&storage;
        byte* data = stackalloc byte[32];

        for (var i = 0; i < 32; i++)
        {
            data[i] = (byte)i;
        }

        if (SDL_BuildAudioCVT(cvt.Pointer, AUDIO_S16LSB, 1, 24000, AUDIO_S16MSB, 1, 24000) != 1 || cvt.len_mult != 1)
        {
            throw new InvalidOperationException("Expected a single in-place byte swap.");
        }

        var outer = false;
        var inner = false;
        var callerDuringInner = 0;
        var outerAfterInner = 0;
        Filter first = (address, format) =>
        {
            var view = new SDL_AudioCVT(address);
            outer = address == caller && format == AUDIO_S16MSB && view.filter_index == 1 && view.len_cvt == 32 &&
                view.buf == data && data[0] == 1;
            view.len_cvt = 27;
            view.filter_index = 2;
            view[2].Value(address, format);
            outerAfterInner = view.len_cvt;
        };
        Filter second = (address, format) =>
        {
            var view = new SDL_AudioCVT(address);
            var alias = new SDL_AudioCVT(caller);
            inner = address == caller && format == AUDIO_S16MSB && view.filter_index == 2 && view.len_cvt == 27;
            callerDuringInner = alias.len_cvt;
            alias.len = 30;
            view.len_cvt += 2;
        };

        cvt.buf = data;
        cvt.len = 32;
        cvt[1] = new SDL_AudioFilter((delegate* unmanaged[Cdecl]<SDL_AudioCVTNative*, ushort, void>)Marshal.GetFunctionPointerForDelegate(first));
        cvt[2] = new SDL_AudioFilter((delegate* unmanaged[Cdecl]<SDL_AudioCVTNative*, ushort, void>)Marshal.GetFunctionPointerForDelegate(second));
        var status = SDL_ConvertAudio(cvt.Pointer);
        GC.KeepAlive(first);
        GC.KeepAlive(second);
        var swapped = status == 0 && cvt.buf == data;

        for (var i = 0; i < 32; i++)
        {
            swapped &= data[i] == (i ^ 1);
        }

        return (outer, inner, callerDuringInner, outerAfterInner, cvt.len, cvt.len_cvt, swapped);
    }

    private static unsafe (int Status, string Error, double Rate, double Ratio, int Multiplier, bool ChannelFilter) BuildUnsupportedResampler()
    {
        SDL_AudioCVTStorage storage = default;
        var cvt = SDL_AudioCVT.FromStorage(&storage);
        SdlError.Clear();
        var status = SDL_BuildAudioCVT(cvt.Pointer, AUDIO_F32LSB, 1, 24000, AUDIO_F32LSB, 3, 48000);
        var error = SdlError.Current;
        SdlError.Clear();
        return (status, error, cvt.rate_incr, cvt.len_ratio, cvt.len_mult, cvt.filter_index == 1 && cvt[0].Value != null && cvt[1].Value == null);
    }

    private static unsafe (int Status, string Error, byte[] Record) BuildInvalidRate()
    {
        SDL_AudioCVTStorage storage = default;
        var cvt = SDL_AudioCVT.FromStorage(&storage);
        var bytes = new Span<byte>(&storage, SDL_AudioCVT.NativeSize);
        bytes.Fill(0x55);
        SdlError.Clear();
        var status = SDL_BuildAudioCVT(cvt.Pointer, AUDIO_S8, 1, 0, AUDIO_S8, 1, 48000);
        var error = SdlError.Current;
        SdlError.Clear();
        return (status, error, bytes.ToArray());
    }

    private static unsafe (int Status, string Error, int Length) ConvertWithoutBuffer()
    {
        SDL_AudioCVTStorage storage = default;
        var cvt = SDL_AudioCVT.FromStorage(&storage);
        cvt.len_cvt = 55;
        SdlError.Clear();
        var status = SDL_ConvertAudio(cvt.Pointer);
        var error = SdlError.Current;
        SdlError.Clear();
        return (status, error, cvt.len_cvt);
    }

    private static unsafe (int Source, int Target, double Ratio, int Status, int Length, float Impulse) Resample()
    {
        SDL_AudioCVTStorage storage = default;
        var cvt = SDL_AudioCVT.FromStorage(&storage);

        if (SDL_BuildAudioCVT(cvt.Pointer, AUDIO_F32LSB, 1, 24000, AUDIO_F32LSB, 1, 48000) != 1 || cvt.len_mult != 4)
        {
            throw new InvalidOperationException("Expected a 2x resampler with scratch space.");
        }

        float* data = stackalloc float[256];
        new Span<float>(data, 256).Clear();
        data[8] = 0.5f;
        cvt.buf = (byte*)data;
        cvt.len = 256;
        var status = SDL_ConvertAudio(cvt.Pointer);
        return ((int)(nint)cvt[8].Value, (int)(nint)cvt[9].Value, cvt.len_ratio, status, cvt.len_cvt, data[16]);
    }
}
