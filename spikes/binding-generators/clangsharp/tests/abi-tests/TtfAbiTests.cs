using Janset.SDL2.AbiTests.Infrastructure.Assets;
using Janset.SDL2.AbiTests.Infrastructure.Classification;
using Janset.SDL2.AbiTests.Infrastructure.Sdl;
using SDL2;
using SDL2.Ttf;
using static SDL2.SDL;
using static SDL2.Ttf.SDL_ttf;

namespace Janset.SDL2.AbiTests;

/// <summary>
/// SDL_ttf's C long face index and face count. FreeType keeps the low 31 bits of a positive
/// index, so on Unix an index above 32 bits reaches native and opens the masked face; Windows
/// refuses it before the native call because C long is 32 bits there.
/// </summary>
public sealed class TtfAbiTests
{
    private const int PointSize = 12;
    private const string ErrorBeforeRefusal = "error set before the refused call";

    [Test]
    [NotInParallel(AbiParallelKeys.SdlGlobalState)]
    [Category(AbiCategories.Mechanical)]
    [Category(AbiCategories.Assets)]
    public async Task TTFFontFaces_Should_Count_Both_Faces_Of_The_Collection()
    {
        long faces = WithTtf(() => WithFirstFace(TTF_FontFaces));

        await Assert.That(faces).IsEqualTo(2L);
    }

    [Test]
    [NotInParallel(AbiParallelKeys.SdlGlobalState)]
    [Category(AbiCategories.Mechanical)]
    [Category(AbiCategories.Assets)]
    [Arguments("TTF_OpenFontIndex", 0L)]
    [Arguments("TTF_OpenFontIndex", 1L)]
    [Arguments("TTF_OpenFontIndexDPI", 0L)]
    [Arguments("TTF_OpenFontIndexDPI", 1L)]
    [Arguments("TTF_OpenFontIndexRW", 0L)]
    [Arguments("TTF_OpenFontIndexRW", 1L)]
    [Arguments("TTF_OpenFontIndexDPIRW", 0L)]
    [Arguments("TTF_OpenFontIndexDPIRW", 1L)]
    public async Task TTFOpenFontIndex_Should_Open_Each_Face(string variant, long index)
    {
        (bool opened, long faces, _) = WithTtf(() => OpenFace(variant, index));

        await Assert.That(opened).IsTrue();
        await Assert.That(faces).IsEqualTo(2L);
    }

    [Test]
    [NotInParallel(AbiParallelKeys.SdlGlobalState)]
    [Category(AbiCategories.Mechanical)]
    [Category(AbiCategories.Assets)]
    [Arguments("TTF_OpenFontIndex")]
    [Arguments("TTF_OpenFontIndexDPI")]
    [Arguments("TTF_OpenFontIndexRW")]
    [Arguments("TTF_OpenFontIndexDPIRW")]
    public async Task TTFOpenFontIndex_Should_Pass_The_Int32_Maximum_To_Native(string variant)
    {
        (bool opened, _, string error) = WithTtf(() => OpenFace(variant, int.MaxValue));

        await Assert.That(opened).IsFalse();
        await Assert.That(error).IsEqualTo("Couldn't load font file");
    }

    [Test]
    [NotInParallel(AbiParallelKeys.SdlGlobalState)]
    [Category(AbiCategories.Mechanical)]
    [Category(AbiCategories.Assets)]
    [Arguments("TTF_OpenFontIndex")]
    [Arguments("TTF_OpenFontIndexDPI")]
    [Arguments("TTF_OpenFontIndexRW")]
    [Arguments("TTF_OpenFontIndexDPIRW")]
    public async Task TTFOpenFontIndex_Should_Narrow_Only_On_Windows(string variant)
    {
        if (OperatingSystem.IsWindows())
        {
            foreach (long index in new[] { (1L << 32) + 1, int.MinValue - 1L })
            {
                (Exception? refusal, string error) = WithTtf(() => RefuseFace(variant, index));

                ArgumentOutOfRangeException? outOfRange = await Assert.That(refusal).IsTypeOf<ArgumentOutOfRangeException>();
                await Assert.That(outOfRange!.ParamName).IsEqualTo("index");
                await Assert.That(outOfRange.ActualValue).IsEqualTo(index);
                await Assert.That(outOfRange.Message).StartsWith("C long is 32 bits on Windows.");
                await Assert.That(error).IsEqualTo(ErrorBeforeRefusal);
            }
        }
        else
        {
            // Never a negative index on Unix: SDL_ttf 2.24.0 crashes the process on one.
            (bool opened, long faces, _) = WithTtf(() => OpenFace(variant, (1L << 32) + 1));

            await Assert.That(opened).IsTrue();
            await Assert.That(faces).IsEqualTo(2L);
        }
    }

    [Test]
    [NotInParallel(AbiParallelKeys.SdlGlobalState)]
    [Category(AbiCategories.Mechanical)]
    [Category(AbiCategories.Assets)]
    public async Task TTFSetFontSDF_Should_Round_Trip_A_Raw_Nonzero_SDL_bool()
    {
        (int result, SDL_bool sdf) = WithTtf(() => WithFirstFace(font => (TTF_SetFontSDF(font, new SDL_bool(2)), TTF_GetFontSDF(font))));

        await Assert.That(result).IsEqualTo(0);
        await Assert.That(SdlBoolStorage.Raw(sdf)).IsEqualTo(2);
        await Assert.That((bool)sdf).IsTrue();
        await Assert.That(sdf == SDL_bool.SDL_TRUE).IsTrue();
    }

    private static string FontPath => TestAssetFile.Path("fonts", "TTC.ttc");

    private static T WithTtf<T>(Func<T> work)
    {
        if (TTF_Init() != 0)
        {
            throw new InvalidOperationException($"TTF_Init failed: {SdlError.Current}");
        }

        try
        {
            return work();
        }
        finally
        {
            TTF_Quit();
        }
    }

    private static unsafe T WithFirstFace<T>(Func<TTF_Font, T> read)
    {
        using PinnedUtf8 file = SdlUtf8.Pin(FontPath);
        TTF_Font font = TTF_OpenFont(file.Pointer, PointSize);

        if (font.IsNull)
        {
            throw new InvalidOperationException($"TTF_OpenFont failed: {SdlError.Current}");
        }

        try
        {
            return read(font);
        }
        finally
        {
            TTF_CloseFont(font);
        }
    }

    private static (bool Opened, long Faces, string Error) OpenFace(string variant, long index)
    {
        SdlError.Clear();
        TTF_Font font = Open(variant, index);

        if (font.IsNull)
        {
            return (false, 0, SdlError.Current);
        }

        try
        {
            return (true, TTF_FontFaces(font), SdlError.Current);
        }
        finally
        {
            TTF_CloseFont(font);
        }
    }

    private static (Exception? Refusal, string Error) RefuseFace(string variant, long index)
    {
        SDL_SetError(ErrorBeforeRefusal);

        try
        {
            TTF_Font font = Open(variant, index);

            if (font.IsNotNull)
            {
                TTF_CloseFont(font);
            }

            return (null, SdlError.Current);
        }
        catch (Exception exception)
        {
            return (exception, SdlError.Current);
        }
    }

    private static unsafe TTF_Font Open(string variant, long index)
    {
        using PinnedUtf8 file = SdlUtf8.Pin(FontPath);

        return variant switch
        {
            "TTF_OpenFontIndex" => TTF_OpenFontIndex(file.Pointer, PointSize, index),
            "TTF_OpenFontIndexDPI" => TTF_OpenFontIndexDPI(file.Pointer, PointSize, index, 0, 0),
            "TTF_OpenFontIndexRW" => OpenFromRWops(file, source => TTF_OpenFontIndexRW(source, 1, PointSize, index)),
            "TTF_OpenFontIndexDPIRW" => OpenFromRWops(file, source => TTF_OpenFontIndexDPIRW(source, 1, PointSize, index, 0, 0)),
            _ => throw new ArgumentOutOfRangeException(nameof(variant), variant, "Unknown TTF_OpenFontIndex variant."),
        };
    }

    private static unsafe TTF_Font OpenFromRWops(PinnedUtf8 file, Func<SDL_RWops, TTF_Font> open)
    {
        using PinnedUtf8 mode = SdlUtf8.Pin("rb");
        SDL_RWops source = SDL_RWFromFile(file.Pointer, mode.Pointer);

        if (source.IsNull)
        {
            throw new InvalidOperationException($"SDL_RWFromFile failed: {SdlError.Current}");
        }

        try
        {
            // freesrc = 1 hands the stream to SDL_ttf only once the call reaches native code.
            return open(source);
        }
        catch (ArgumentOutOfRangeException)
        {
            _ = SDL_RWclose(source);
            throw;
        }
    }
}
