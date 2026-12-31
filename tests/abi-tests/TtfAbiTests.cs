using Janset.SDL2.AbiTests.Infrastructure.Assets;
using Janset.SDL2.AbiTests.Infrastructure.Classification;
using Janset.SDL2.AbiTests.Infrastructure.Sdl;
using Janset.SDL2.Ttf;
using static Janset.SDL2.SDL;
using static Janset.SDL2.Ttf.SDL_ttf;

namespace Janset.SDL2.AbiTests;

/// <summary>
/// SDL_ttf's C long face index and face count. FreeType masks positive face indices to
/// 31 bits. The Windows binding checks the signed 32-bit C long range before calling SDL_ttf.
/// </summary>
public sealed class TtfAbiTests
{
    private const int PointSize = 12;
    private const string ErrorBeforeRefusal = "error set before the refused call";
    private const string FirstFaceFamily = "Test TTF";
    private const string SecondFaceFamily = "Test TTF Face1";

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
    [Arguments("TTF_OpenFontIndex", 0L, FirstFaceFamily)]
    [Arguments("TTF_OpenFontIndex", 1L, SecondFaceFamily)]
    [Arguments("TTF_OpenFontIndexDPI", 0L, FirstFaceFamily)]
    [Arguments("TTF_OpenFontIndexDPI", 1L, SecondFaceFamily)]
    [Arguments("TTF_OpenFontIndexRW", 0L, FirstFaceFamily)]
    [Arguments("TTF_OpenFontIndexRW", 1L, SecondFaceFamily)]
    [Arguments("TTF_OpenFontIndexDPIRW", 0L, FirstFaceFamily)]
    [Arguments("TTF_OpenFontIndexDPIRW", 1L, SecondFaceFamily)]
    [Arguments("TTF_OpenFontIndexDPIRW", -1L, FirstFaceFamily)] // stock SDL_ttf 2.24.0 ends the process here
    public async Task TTFOpenFontIndex_Should_Open_Each_Face(string variant, long index, string family)
    {
        (bool opened, long faces, string openedFamily, _) = WithTtf(() => OpenFace(variant, index));

        await Assert.That(opened).IsTrue();
        await Assert.That(faces).IsEqualTo(2L);
        await Assert.That(openedFamily).IsEqualTo(family);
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
        (bool opened, _, _, string error) = WithTtf(() => OpenFace(variant, int.MaxValue));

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
    public async Task TTFOpenFontIndex_Should_Reject_Windows_Overflow_And_Open_The_Masked_Unix_Face(string variant)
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
            // On Unix the binding accepts this index and FreeType's 31-bit mask selects face 1.
            (bool opened, long faces, string family, _) = WithTtf(() => OpenFace(variant, (1L << 32) + 1));

            await Assert.That(opened).IsTrue();
            await Assert.That(faces).IsEqualTo(2L);
            await Assert.That(family).IsEqualTo(SecondFaceFamily);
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
        TTF_Font font = TTF_OpenFontPtr(file.Pointer, PointSize);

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

    private static unsafe (bool Opened, long Faces, string Family, string Error) OpenFace(string variant, long index)
    {
        SdlError.Clear();
        TTF_Font font = Open(variant, index);

        if (font.IsNull)
        {
            return (false, 0, string.Empty, SdlError.Current);
        }

        try
        {
            return (true, TTF_FontFaces(font), SdlUtf8.FromNullTerminated(TTF_FontFaceFamilyNamePtr(font)), SdlError.Current);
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
            "TTF_OpenFontIndex" => TTF_OpenFontIndexPtr(file.Pointer, PointSize, index),
            "TTF_OpenFontIndexDPI" => TTF_OpenFontIndexDPIPtr(file.Pointer, PointSize, index, 0, 0),
            "TTF_OpenFontIndexRW" => OpenFromRWops(file, source => TTF_OpenFontIndexRW(source, 1, PointSize, index)),
            "TTF_OpenFontIndexDPIRW" => OpenFromRWops(file, source => TTF_OpenFontIndexDPIRW(source, 1, PointSize, index, 0, 0)),
            _ => throw new ArgumentOutOfRangeException(nameof(variant), variant, "Unknown TTF_OpenFontIndex variant."),
        };
    }

    private static unsafe TTF_Font OpenFromRWops(PinnedUtf8 file, Func<SDL_RWops, TTF_Font> open)
    {
        using PinnedUtf8 mode = SdlUtf8.Pin("rb");
        SDL_RWops source = SDL_RWFromFilePtr(file.Pointer, mode.Pointer);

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
