using Janset.SDL2.AbiTests.Infrastructure.Assets;
using Janset.SDL2.AbiTests.Infrastructure.Classification;
using Janset.SDL2.AbiTests.Infrastructure.Sdl.Requirements;
using Janset.SDL2.AbiTests.Infrastructure.Sdl.Scopes;
using TUnit.Assertions.Enums;
using static Janset.SDL2.SDL;

namespace Janset.SDL2.AbiTests;

/// <summary>Buffers that C declares as <c>void *</c>, as spans of bytes. No member of this class is unsafe.</summary>
public sealed class BufferAbiTests
{
    [Test]
    [Category(AbiCategories.Mechanical)]
    [Category(AbiCategories.SdlRwops)]
    public async Task File_Should_Count_Bytes_And_Stop_At_Its_End()
    {
        using var directory = new AbiTempDirectory();
        var file = SDL_RWFromFile(directory.GetFilePath("bytes.bin"), "w+b");
        await Assert.That(file.IsNotNull).IsTrue().Because(SDL_GetError());

        var written = SDL_RWwrite(file, [1, 2, 3, 4, 5]);
        var nothing = SDL_RWwrite(file, []);
        _ = SDL_RWseek(file, 1, RW_SEEK_SET);
        var buffer = new byte[6];
        var first = SDL_RWread(file, buffer.AsSpan(0, 2));
        var rest = SDL_RWread(file, buffer.AsSpan(3));
        var closed = SDL_RWclose(file);

        await Assert.That((written, nothing, first, rest, closed)).IsEqualTo(((nuint)5, (nuint)0, (nuint)2, (nuint)2, 0));
        await Assert.That(buffer).IsEquivalentTo(new byte[] { 2, 3, 0, 4, 5, 0 }, CollectionOrdering.Matching);
    }

    [Test]
    [NotInParallel(AbiParallelKeys.SdlGlobalState)]
    [RequiresAudioDummyDriver]
    [Category(AbiCategories.Mechanical)]
    [Category(AbiCategories.DummyDriver)]
    [Category(AbiCategories.SdlAudio)]
    public async Task Queue_Should_Hold_As_Many_Bytes_As_The_Span()
    {
        using SdlDriverScope audioDriver = new("SDL_AUDIODRIVER", "dummy");
        using SdlSubsystemScope audio = new(SDL_INIT_AUDIO);
        var desired = new SDL_AudioSpec { freq = 22050, format = AUDIO_S16LSB, channels = 1, samples = 512 };
        var device = SDL_OpenAudioDevice(null, iscapture: 0, desired, out _, allowed_changes: 0);
        var queued = SDL_QueueAudio(device, new byte[1000]);
        var size = SDL_GetQueuedAudioSize(device);
        SDL_CloseAudioDevice(device);

        await Assert.That((queued, size)).IsEqualTo((0, 1000U));
    }

    [Test]
    [Category(AbiCategories.Mechanical)]
    [Category(AbiCategories.SdlAudio)]
    public async Task Stream_Should_Give_Back_What_It_Took()
    {
        var stream = SDL_NewAudioStream(AUDIO_U8, 1, 22050, AUDIO_U8, 1, 22050);
        var put = SDL_AudioStreamPut(stream, [9, 8, 7]);
        var buffer = new byte[5];
        var first = SDL_AudioStreamGet(stream, buffer.AsSpan(0, 2));
        var rest = SDL_AudioStreamGet(stream, buffer.AsSpan(3));
        SDL_FreeAudioStream(stream);

        await Assert.That((put, first, rest)).IsEqualTo((0, 2, 1));
        await Assert.That(buffer).IsEquivalentTo(new byte[] { 9, 8, 0, 7, 0 }, CollectionOrdering.Matching);
    }

    [Test]
    [Category(AbiCategories.Mechanical)]
    public async Task Checksums_Should_Be_The_Published_Ones()
    {
        // The check values of CRC-32/ISO-HDLC and CRC-16/ARC for these nine digits.
        var digits = "123456789"u8.ToArray();

        await Assert.That((SDL_crc32(0, digits), SDL_crc16(0, digits))).IsEqualTo((0xCBF43926U, (ushort)0xBB3D));
    }
}
