using Janset.SDL2.AbiTests.Infrastructure.Classification;
using Janset.SDL2.AbiTests.Infrastructure.Sdl;
using Janset.SDL2.AbiTests.Infrastructure.Sdl.Requirements;
using Janset.SDL2.AbiTests.Infrastructure.Sdl.Scopes;
using SDL2;
using SDL2.Mixer;
using static SDL2.SDLNative;

namespace Janset.SDL2.AbiTests;

public sealed class SdlBoolAbiTests
{
    private const string UnsetHint = "JANSET_SDL2_ABI_SDL_BOOL_UNSET_HINT";

    [Test]
    [Category(AbiCategories.Mechanical)]
    [Category(AbiCategories.SdlHints)]
    [Arguments(2)]
    [Arguments(-1)]
    [Arguments(int.MinValue)]
    public async Task SDLGetHintBoolean_Should_Return_A_Nonzero_Raw_Default_That_Is_True(int raw)
    {
        SDL_bool result = GetHintBoolean(UnsetHint, new SDL_bool(raw));

        await Assert.That(SdlBoolStorage.Raw(result)).IsEqualTo(raw);
        await Assert.That((bool)result).IsTrue();
        await Assert.That(result == SDL_bool.SDL_TRUE).IsTrue();
        await Assert.That(result != SDL_bool.SDL_FALSE).IsTrue();
        await Assert.That(result.Equals((object)SDL_bool.SDL_TRUE)).IsTrue();
        await Assert.That(result.GetHashCode()).IsEqualTo(SDL_bool.SDL_TRUE.GetHashCode());
    }

    [Test]
    [Category(AbiCategories.Mechanical)]
    [Category(AbiCategories.SdlHints)]
    public async Task SDLGetHintBoolean_Should_Return_A_Zero_Raw_Default_That_Is_False()
    {
        SDL_bool result = GetHintBoolean(UnsetHint, new SDL_bool(0));

        await Assert.That(SdlBoolStorage.Raw(result)).IsEqualTo(0);
        await Assert.That((bool)result).IsFalse();
        await Assert.That(result == SDL_bool.SDL_FALSE).IsTrue();
        await Assert.That(result != SDL_bool.SDL_TRUE).IsTrue();
    }

    [Test]
    [Category(AbiCategories.Mechanical)]
    [Category(AbiCategories.SdlHints)]
    public async Task SDLGetHintBoolean_Should_Store_Converted_Bools_As_Zero_And_One()
    {
        await Assert.That(SdlBoolStorage.Raw(GetHintBoolean(UnsetHint, true))).IsEqualTo(1);
        await Assert.That(SdlBoolStorage.Raw(GetHintBoolean(UnsetHint, false))).IsEqualTo(0);
        await Assert.That(SdlBoolStorage.Raw(SDL_bool.SDL_TRUE)).IsEqualTo(1);
        await Assert.That(SdlBoolStorage.Raw(SDL_bool.SDL_FALSE)).IsEqualTo(0);
        await Assert.That(SdlBoolStorage.Raw(default)).IsEqualTo(0);
        await Assert.That(SdlBoolStorage.Size).IsEqualTo(sizeof(int));
    }

    [Test]
    [RequiresAudioDummyDriver]
    [NotInParallel(AbiParallelKeys.SdlGlobalState)]
    [Category(AbiCategories.Mechanical)]
    [Category(AbiCategories.DummyDriver)]
    [Category(AbiCategories.SdlAudio)]
    public async Task MixHasChunkDecoder_Should_Return_Satellite_SDL_bool_Values()
    {
        (SDL_bool wave, SDL_bool missing) = QueryChunkDecoders();

        await Assert.That(SdlBoolStorage.Raw(wave)).IsEqualTo(1);
        await Assert.That((bool)wave).IsTrue();
        await Assert.That(wave == SDL_bool.SDL_TRUE).IsTrue();
        await Assert.That(SdlBoolStorage.Raw(missing)).IsEqualTo(0);
        await Assert.That((bool)missing).IsFalse();
        await Assert.That(missing == SDL_bool.SDL_FALSE).IsTrue();
    }

    private static unsafe SDL_bool GetHintBoolean(string name, SDL_bool defaultValue)
    {
        using PinnedUtf8 pinnedName = SdlUtf8.Pin(name);
        return SDL_GetHintBoolean(pinnedName.Pointer, defaultValue);
    }

    private static unsafe (SDL_bool Wave, SDL_bool Missing) QueryChunkDecoders()
    {
        using SdlDriverScope audioDriver = new("SDL_AUDIODRIVER", "dummy");
        using SdlSubsystemScope audio = new(SDL_INIT_AUDIO);

        if (SDL_mixerNative.Mix_OpenAudio(22050, AUDIO_S16LSB, 2, 1024) != 0)
        {
            throw new InvalidOperationException($"Mix_OpenAudio failed: {SdlError.Current}");
        }

        try
        {
            using PinnedUtf8 wave = SdlUtf8.Pin("WAVE");
            using PinnedUtf8 missing = SdlUtf8.Pin("JANSET_NO_SUCH_DECODER");
            return (SDL_mixerNative.Mix_HasChunkDecoder(wave.Pointer), SDL_mixerNative.Mix_HasChunkDecoder(missing.Pointer));
        }
        finally
        {
            SDL_mixerNative.Mix_CloseAudio();
        }
    }
}
