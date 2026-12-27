using System.Text;
using Janset.SDL2.AbiTests.Infrastructure.Assets;
using Janset.SDL2.AbiTests.Infrastructure.Classification;
using Janset.SDL2.AbiTests.Infrastructure.Sdl.Requirements;
using Janset.SDL2.AbiTests.Infrastructure.Sdl.Scopes;
using TUnit.Assertions.Enums;
using static Janset.SDL2.SDL;

namespace Janset.SDL2.AbiTests;

/// <summary>Bytes that SDL allocates for the caller. No member of this class is unsafe or frees anything.</summary>
public sealed class AllocatedBytesAbiTests
{
    private static readonly byte[] Samples = [128, 200, 0, 7, 255];

    [Test]
    [NotInParallel(AbiParallelKeys.Error)]
    [Category(AbiCategories.Mechanical)]
    [Category(AbiCategories.SdlAudio)]
    public async Task Wav_Should_Give_Its_Samples_Or_Say_Why_It_Does_Not()
    {
        using var directory = new AbiTempDirectory();
        var good = await directory.WriteBytesAsync("göod.wav", Wav(Samples));
        var empty = await directory.WriteBytesAsync("empty.wav", Wav([]));
        var broken = await directory.WriteAsciiFileAsync("broken.wav", "This is no sound, only a text.");

        var loaded = SDL_LoadWAV(good, out var spec, out var samples);
        _ = SDL_LoadWAV(Encoding.UTF8.GetBytes(good), out _, out var again);
        var nothing = SDL_LoadWAV(empty, out _, out var none);
        var refused = SDL_LoadWAV(broken, out var untouched, out var noSamples);
        var error = SDL_GetError();
        var missing = SDL_LoadWAV(directory.GetFilePath("missing.wav"), out _, out var alsoNone);
        var missingError = SDL_GetError();

        await Assert.That((spec.freq, spec.format, spec.channels, loaded?.freq)).IsEqualTo((11025, (ushort)AUDIO_U8, (byte)1, 11025));
        await Assert.That(samples).IsEquivalentTo(Samples, CollectionOrdering.Matching);
        await Assert.That(again).IsEquivalentTo(Samples, CollectionOrdering.Matching);
        await Assert.That((nothing.HasValue, none?.Length)).IsEqualTo((true, 0)).Because("a file without samples is no failure");
        await Assert.That((refused.HasValue, untouched.freq, noSamples, error)).IsEqualTo((false, 0, null, "Could not find RIFF or WAVE identifiers (not a Waveform file)"));
        await Assert.That((missing.HasValue, alsoNone)).IsEqualTo((false, null));
        await Assert.That(missingError).Contains("missing.wav");
    }

    [Test]
    [NotInParallel(AbiParallelKeys.Error)]
    [Category(AbiCategories.Mechanical)]
    [Category(AbiCategories.SdlRwops)]
    public async Task File_Should_Come_Back_Whole_From_A_Path_And_From_A_Stream()
    {
        using var directory = new AbiTempDirectory();
        var content = Enumerable.Range(0, 3000).Select(i => (byte)i).ToArray();
        var path = await directory.WriteBytesAsync("dosya ğ.bin", content);
        var empty = await directory.WriteBytesAsync("empty.bin", []);

        var byText = SDL_LoadFile(path);
        var byBytes = SDL_LoadFile(Encoding.UTF8.GetBytes(path));
        var byStream = SDL_LoadFile_RW(SDL_RWFromFile(path, "rb"), freesrc: 1);
        var nothing = SDL_LoadFile(empty);
        var missing = SDL_LoadFile(directory.GetFilePath("missing.bin"));

        // The address stays for a file that is too large for a copy.
        var address = SDL_LoadFile(path, out var size);
        SDL_free(address);

        await Assert.That(byText).IsEquivalentTo(content, CollectionOrdering.Matching);
        await Assert.That(byBytes).IsEquivalentTo(content, CollectionOrdering.Matching);
        await Assert.That(byStream).IsEquivalentTo(content, CollectionOrdering.Matching);
        await Assert.That((nothing?.Length, missing)).IsEqualTo((0, null));
        await Assert.That((address != 0, size)).IsEqualTo((true, (nuint)3000));
    }

    /// <summary>It runs alone, because SDL counts the allocations of the whole process.</summary>
    [Test]
    [NotInParallel]
    [Category(AbiCategories.Mechanical)]
    public async Task No_Load_Should_Leave_Memory_Behind()
    {
        using var directory = new AbiTempDirectory();
        string[] files =
        [
            await directory.WriteBytesAsync("good.wav", Wav(Samples)), await directory.WriteBytesAsync("empty.wav", Wav([])),
            await directory.WriteAsciiFileAsync("broken.wav", "This is no sound, only a text."), directory.GetFilePath("missing.wav"),
        ];

        // The first round leaves the error text of the thread behind.
        Load(files);
        var before = SDL_GetNumAllocations();

        for (var i = 0; i < 20; i++)
        {
            Load(files);
        }

        await Assert.That(before).IsGreaterThan(0).Because("a build of SDL that counts nothing would prove nothing");
        await Assert.That(SDL_GetNumAllocations() - before).IsEqualTo(0);
    }

    [Test]
    [NotInParallel(AbiParallelKeys.SdlGlobalState)]
    [RequiresVideoDummyDriver]
    [Category(AbiCategories.Mechanical)]
    [Category(AbiCategories.DummyDriver)]
    public async Task Color_Profile_Should_Be_Null_When_The_Driver_Has_None()
    {
        using SdlDriverScope videoDriver = new("SDL_VIDEODRIVER", "dummy");
        using SdlSubsystemScope video = new(SDL_INIT_VIDEO);
        var window = SDL_CreateWindow("profile", 0, 0, 16, 16, SDL_WindowFlags.SDL_WINDOW_HIDDEN);
        var profile = SDL_GetWindowICCProfile(window);
        SDL_DestroyWindow(window);

        await Assert.That(profile).IsNull();
    }

    private static void Load(string[] files)
    {
        foreach (var file in files)
        {
            var bytes = Encoding.UTF8.GetBytes(file);
            _ = SDL_LoadWAV(file, out _, out _);
            _ = SDL_LoadWAV(bytes, out _, out _);
            _ = SDL_LoadFile(file);
            _ = SDL_LoadFile(bytes);
            _ = SDL_LoadFile_RW(SDL_RWFromFile(file, "rb"), freesrc: 1);
        }
    }

    /// <summary>One channel of unsigned 8-bit samples at 11025 Hz.</summary>
    private static byte[] Wav(byte[] samples) =>
    [
        .. "RIFF"u8, .. BitConverter.GetBytes(36 + samples.Length), .. "WAVEfmt "u8, .. BitConverter.GetBytes(16),
        1, 0, 1, 0, .. BitConverter.GetBytes(11025), .. BitConverter.GetBytes(11025), 1, 0, 8, 0,
        .. "data"u8, .. BitConverter.GetBytes(samples.Length), .. samples,
    ];
}
