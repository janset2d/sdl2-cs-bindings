using System.Text;
using Janset.SDL2.AbiTests.Infrastructure.Assets;
using Janset.SDL2.AbiTests.Infrastructure.Classification;
using Janset.SDL2.AbiTests.Infrastructure.Sdl;
using Janset.SDL2.Mixer;
using Janset.SDL2.Ttf;
using TUnit.Assertions.Enums;
using static Janset.SDL2.SDL;

namespace Janset.SDL2.AbiTests;

/// <summary>The managed text forms against the real library: what SDL receives, and what a caller gets back.</summary>
public sealed class TextFormsAbiTests
{
    private const string Text = "ğüş € λ 🌍";

    private static readonly byte[] Content = [1, 2, 3, 250];

    [Test]
    [Category(AbiCategories.Mechanical)]
    [Category(AbiCategories.Assets)]
    public async Task SDLRWFromFile_Should_Open_The_Same_File_In_Every_Form()
    {
        using var directory = new AbiTempDirectory();
        var path = directory.GetFilePath(Text + ".bin");

        await Assert.That(Write(path)).IsEqualTo(Content.Length);
        await Assert.That(Read(() => SDL_RWFromFile(path, "rb"))).IsEquivalentTo(Content, CollectionOrdering.Matching);
        await Assert.That(Read(() => SDL_RWFromFile(Encoding.UTF8.GetBytes(path), "rb"u8))).IsEquivalentTo(Content, CollectionOrdering.Matching);
        await Assert.That(Read(() => OpenByPointer(path))).IsEquivalentTo(Content, CollectionOrdering.Matching);
    }

    [Test]
    [NotInParallel(AbiParallelKeys.SdlGlobalState)]
    [Category(AbiCategories.Mechanical)]
    [Category(AbiCategories.GlobalState)]
    public async Task SDLSetHint_Should_Tell_No_Value_From_An_Empty_One()
    {
        // A key of our own, so that no environment variable and no other test has a say.
        await Assert.That(SDL_SetHint("JANSET_TEXT_FORMS", Text)).IsEqualTo(SDL_bool.SDL_TRUE);
        await Assert.That(SDL_GetHint("JANSET_TEXT_FORMS"u8)).IsEqualTo(Text);

        await Assert.That(SDL_SetHint("JANSET_TEXT_FORMS"u8, string.Empty)).IsEqualTo(SDL_bool.SDL_TRUE);
        await Assert.That(SDL_GetHint("JANSET_TEXT_FORMS")).IsEqualTo(string.Empty);

        await Assert.That(SDL_SetHint("JANSET_TEXT_FORMS", value: null)).IsEqualTo(SDL_bool.SDL_TRUE);
        await Assert.That(SDL_GetHint("JANSET_TEXT_FORMS")).IsNull();
    }

    [Test]
    [Category(AbiCategories.Mechanical)]
    [Category(AbiCategories.Pure)]
    public async Task Keys_Should_Hold_The_Text_Of_The_Macro_Without_Its_Zero()
    {
        await Assert.That(SDL_HINT_ORIENTATIONS.ToArray()).IsEquivalentTo("SDL_IOS_ORIENTATIONS"u8.ToArray(), CollectionOrdering.Matching);
    }

    [Test]
    [NotInParallel(AbiParallelKeys.Error)]
    [Category(AbiCategories.Mechanical)]
    [Category(AbiCategories.GlobalState)]
    [Category(AbiCategories.SdlError)]
    public async Task SDLGetError_Should_Return_A_Copy_That_Outlives_The_Native_Text()
    {
        SDL_SetError(Text);
        var error = SDL_GetError();
        SDL_ClearError();
        var cleared = SDL_GetError();

        await Assert.That(error).IsEqualTo(Text);
        await Assert.That(cleared).IsEqualTo(string.Empty);
    }

    [Test]
    [Category(AbiCategories.Mechanical)]
    [Category(AbiCategories.Pure)]
    public async Task Text_Should_End_Where_The_Span_Ends_Or_At_Its_First_Zero()
    {
        var cut = (int)SDL_utf8strlen("abcdef"u8[..3]);
        var terminated = (int)SDL_utf8strlen("ab\0cd"u8);
        var empty = (int)SDL_utf8strlen(default(ReadOnlySpan<byte>));

        await Assert.That((cut, terminated, empty)).IsEqualTo((3, 2, 0));
    }

    /// <summary>The array of a long text comes from the pool with the bytes of the text before it.</summary>
    [Test]
    [NotInParallel]
    [Category(AbiCategories.Mechanical)]
    [Category(AbiCategories.Pure)]
    public async Task Long_Text_Should_End_Before_What_An_Earlier_One_Left()
    {
        var longer = new string('b', 5000);
        var text = new string('a', 4200);
        SDL_utf8strlen(longer);
        var fromString = (int)SDL_utf8strlen(text);
        SDL_utf8strlen(Encoding.UTF8.GetBytes(longer));
        var fromBytes = (int)SDL_utf8strlen(Encoding.UTF8.GetBytes(text));
        var asLongAsTheStack = (int)SDL_utf8strlen(Encoding.UTF8.GetBytes(new string('c', 256)));

        await Assert.That((fromString, fromBytes, asLongAsTheStack)).IsEqualTo((text.Length, text.Length, 256));
    }

    [Test]
    [Category(AbiCategories.Mechanical)]
    [Category(AbiCategories.Pure)]
    public async Task Text_That_C_Requires_Should_Be_Refused_Before_The_Call()
    {
        // On every framework this compiles only while the string form goes before the span form.
        await Assert.That(() => SDL_GetHintBoolean(null!, SDL_bool.SDL_FALSE)).Throws<ArgumentNullException>().WithParameterName("name");
        await Assert.That(() => SDL_RWFromFile("file", null!)).Throws<ArgumentNullException>().WithParameterName("mode");
    }

    [Test]
    [Category(AbiCategories.Mechanical)]
    [Category(AbiCategories.Pure)]
    public async Task MixGetChunkDecoder_Should_Return_Null_Where_SDL_Returns_None()
    {
        await Assert.That(SDL_mixer.Mix_GetChunkDecoder(-1)).IsNull();
    }

    [Test]
    [NotInParallel(AbiParallelKeys.SdlGlobalState)]
    [Category(AbiCategories.Mechanical)]
    [Category(AbiCategories.Assets)]
    public async Task TTFSizeText_Should_Take_Latin1_And_Refuse_What_It_Cannot_Hold()
    {
        // The font has none of these letters. Its box for a missing one still counts them, and UTF-8 bytes would be one more.
        await Assert.That(MeasureLatin1("caf\u00E9")).IsEqualTo(MeasureUtf8("caf\u00E9"));
        await Assert.That(MeasureUtf16("caf\u00E9")).IsEqualTo(MeasureUtf8("caf\u00E9"));
        await Assert.That(() => MeasureLatin1("\u011F")).Throws<ArgumentException>().WithParameterName("text");
    }

#if NET
    [Test]
    [NotInParallel]
    [Category(AbiCategories.Mechanical)]
    [Category(AbiCategories.Pure)]
    [Arguments(10)]
    [Arguments(255)]
    [Arguments(256)]
    [Arguments(5000)]
    public async Task Text_Should_Reach_SDL_Without_Garbage(int length)
    {
        var text = new string('a', length);
        var bytes = Encoding.UTF8.GetBytes(text);
        var before = 0L;

        for (var i = 0; i <= 100; i++)
        {
            // The first round borrows the array that the others find in the pool.
            before = i == 1 ? GC.GetAllocatedBytesForCurrentThread() : before;
            SDL_utf8strlen(text);
            SDL_utf8strlen(bytes);
        }

        await Assert.That(GC.GetAllocatedBytesForCurrentThread() - before).IsEqualTo(0L);
    }
#endif

    private static unsafe int Write(string path)
    {
        var file = Opened(SDL_RWFromFile(path, "wb"));

        fixed (byte* content = Content)
        {
            var written = (int)SDL_RWwrite(file, (nint)content, 1, (nuint)Content.Length);
            return SDL_RWclose(file) == 0 ? written : -1;
        }
    }

    private static unsafe byte[] Read(Func<SDL_RWops> open)
    {
        var file = Opened(open());
        var content = new byte[Content.Length];

        fixed (byte* target = content)
        {
            var read = (int)SDL_RWread(file, (nint)target, 1, (nuint)content.Length);
            return SDL_RWclose(file) == 0 ? [.. content.Take(read)] : [];
        }
    }

    private static SDL_RWops Opened(SDL_RWops file) => file.IsNull ? throw new InvalidOperationException(SDL_GetError()) : file;

    private static unsafe SDL_RWops OpenByPointer(string path)
    {
        using PinnedUtf8 file = SdlUtf8.Pin(path);
        using PinnedUtf8 mode = SdlUtf8.Pin("rb");
        return SDL_RWFromFilePtr(file.Pointer, mode.Pointer);
    }

    private static int MeasureLatin1(string text) => WithFont(font => Width(SDL_ttf.TTF_SizeText(font, text, out var width, out _), width));

    private static int MeasureUtf8(string text) => WithFont(font => Width(SDL_ttf.TTF_SizeUTF8(font, text, out var width, out _), width));

    private static int MeasureUtf16(string text) => WithFont(font => Width(SDL_ttf.TTF_SizeUNICODE(font, text, out var width, out _), width));

    private static int Width(int result, int width) => result == 0 ? width : throw new InvalidOperationException(SDL_GetError());

    private static int WithFont(Func<TTF_Font, int> measure)
    {
        if (SDL_ttf.TTF_Init() != 0)
        {
            throw new InvalidOperationException(SDL_GetError());
        }

        var font = SDL_ttf.TTF_OpenFont(TestAssetFile.Path("fonts", "TTC.ttc"), 24);

        try
        {
            return font.IsNull ? throw new InvalidOperationException(SDL_GetError()) : measure(font);
        }
        finally
        {
            SDL_ttf.TTF_CloseFont(font);
            SDL_ttf.TTF_Quit();
        }
    }
}
