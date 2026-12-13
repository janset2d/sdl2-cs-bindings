using Janset.SDL2.AbiTests.Infrastructure.Classification;
using Janset.SDL2.AbiTests.Infrastructure.Sdl;
using SDL2;

namespace Janset.SDL2.AbiTests;

[Category(AbiCategories.SdlAudio)]
[Category(AbiCategories.Pure)]
[Category(AbiCategories.Mechanical)]
public sealed class AudioCvtViewTests
{
    [Test]
    public async Task Borrow_Should_Keep_Each_Member_In_Its_Own_Byte_Range()
    {
        var fields = AudioCvtProbe.Measure().OrderBy(field => field.Offset).ToArray();

        await Assert.That(fields.Length).IsEqualTo(20);
        var end = 0;

        foreach (var field in fields)
        {
            await Assert.That(field.Offset).IsGreaterThanOrEqualTo(end);
            end = field.Offset + field.Extent;
        }

        await Assert.That(end).IsLessThanOrEqualTo(SDL_AudioCVT.NativeSize);
    }

    [Test]
    public unsafe void Borrow_Should_Reject_Null_And_Default_Before_Accessing_Memory()
    {
        Assert.Throws<ArgumentNullException>(() => { _ = new SDL_AudioCVT(null); });
        Assert.Throws<ArgumentNullException>(() => { _ = SDL_AudioCVT.FromStorage(null); });
        Assert.Throws<InvalidOperationException>(() => { _ = default(SDL_AudioCVT).Pointer; });
        Assert.Throws<InvalidOperationException>(() => { _ = default(SDL_AudioCVT).len_ratio; });
        Assert.Throws<InvalidOperationException>(() => { _ = default(SDL_AudioCVT)[9]; });
        Assert.Throws<InvalidOperationException>(() =>
        {
            SDL_AudioCVT view = default;
            view.filter_index = 1;
        });
    }

    [Test]
    [Arguments(-1)]
    [Arguments(10)]
    [Arguments(int.MaxValue)]
    public unsafe void Indexer_Should_Reject_Access_Outside_The_Native_Array(int slot)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
        {
            SDL_AudioCVTStorage storage = default;
            _ = SDL_AudioCVT.FromStorage(&storage)[slot];
        });
        Assert.Throws<ArgumentOutOfRangeException>(() =>
        {
            SDL_AudioCVTStorage storage = default;
            var view = SDL_AudioCVT.FromStorage(&storage);
            view[slot] = default;
        });
    }

    [Test]
    public async Task Borrow_Should_Preserve_All_Ten_Bit_Patterns_And_Adjacent_Records()
    {
        var (values, intact) = RoundTrip();

        await Assert.That(intact).IsTrue();
        await Assert.That(values).Count().IsEqualTo(10);

        for (var i = 0; i < values.Length; i++)
        {
            await Assert.That(values[i]).IsEqualTo(i == 3 ? 0L : -257L - (7 * i));
        }
    }

    private static unsafe (long[] Values, bool Intact) RoundTrip()
    {
        // Skew a packed record by one byte. Windows records retain their required alignment.
        var offset = SDL_AudioCVT.NativeAlignment;
        var size = SDL_AudioCVT.NativeSize;
        byte* memory = stackalloc byte[(3 * 136) + 8];
        var bytes = new Span<byte>(memory, (3 * 136) + 8);
        bytes.Fill(0x5a);
        var middle = (SDL_AudioCVTNative*)(memory + offset + size);
        var writer = new SDL_AudioCVT(middle) { needed = 1, filter_index = 2 };

        for (var i = 0; i < 10; i++)
        {
            var bits = i == 3 ? 0 : -257 - (7 * i);
            writer[i] = new SDL_AudioFilter((delegate* unmanaged[Cdecl]<SDL_AudioCVTNative*, ushort, void>)(nint)bits);
        }

        var reader = new SDL_AudioCVT(middle);
        var values = new long[10];

        for (var i = 0; i < values.Length; i++)
        {
            values[i] = (nint)reader[i].Value;
        }

        bytes.Slice(offset + size, size).Fill(0x5a);

        foreach (var value in bytes)
        {
            if (value != 0x5a)
            {
                return (values, false);
            }
        }

        return (values, true);
    }
}
