using System.Text;
using Janset.SDL2.AbiTests.Infrastructure.Assets;
using Janset.SDL2.AbiTests.Infrastructure.Classification;
using Janset.SDL2.AbiTests.Infrastructure.Sdl.Scopes;
using Janset.SDL2.Image;
using Janset.SDL2.Mixer;
using Janset.SDL2.Ttf;
using TUnit.Assertions.Enums;
using static Janset.SDL2.SDL;

namespace Janset.SDL2.AbiTests;

/// <summary>
/// The macros that call SDL. The others only calculate, and the layout proof compares them with C. No member of this class is unsafe.
/// </summary>
public sealed class MacroAbiTests
{
    [Test]
    [Category(AbiCategories.Mechanical)]
    [Category(AbiCategories.SdlSurface)]
    public async Task Bitmap_Should_Come_Back_From_Its_File_And_Copy_To_Another_Surface()
    {
        using var directory = new AbiTempDirectory();
        var file = directory.GetFilePath("çizim.bmp");
        var drawn = SDL_CreateRGBSurfaceWithFormat(0, 4, 2, 32, SDL_PixelFormatEnum.SDL_PIXELFORMAT_ARGB8888);
        _ = SDL_FillRect(drawn, rect: null, SDL_MapRGB(drawn.format, 10, 20, 30));

        var saved = SDL_SaveBMP(drawn, file);
        var savedAgain = SDL_SaveBMP(drawn, Encoding.UTF8.GetBytes(file));
        var loaded = SDL_LoadBMP(file);
        var loadedAgain = SDL_LoadBMP(Encoding.UTF8.GetBytes(file));
        var size = (loaded.w, loaded.h, loadedAgain.w, loadedAgain.h);
        var place = new SDL_Rect { x = 3, y = 1 };
        var target = SDL_CreateRGBSurfaceWithFormat(0, 8, 8, 32, SDL_PixelFormatEnum.SDL_PIXELFORMAT_ARGB8888);
        var copied = SDL_BlitSurface(loaded, srcrect: null, target, ref place);
        var scaled = SDL_BlitScaled(loaded, srcrect: null, target);
        var locks = SDL_MUSTLOCK(target);
        _ = SDL_SetSurfaceRLE(target, 1);
        _ = SDL_BlitSurface(target, srcrect: null, drawn);
        var locksPacked = SDL_MUSTLOCK(target);

        foreach (var surface in (SDL_SurfacePtr[])[drawn, loaded, loadedAgain, target])
        {
            SDL_FreeSurface(surface);
        }

        await Assert.That((saved, savedAgain, copied, scaled)).IsEqualTo((0, 0, 0, 0));
        await Assert.That(size).IsEqualTo((4, 2, 4, 2));
        await Assert.That((place.x, place.y, place.w, place.h)).IsEqualTo((3, 1, 4, 2));
        await Assert.That(((bool)locks, (bool)locksPacked)).IsEqualTo((false, true));
    }

    [Test]
    [Category(AbiCategories.Mechanical)]
    public async Task Missing_File_Should_Give_Null_And_The_Error_Of_SDL()
    {
        using var directory = new AbiTempDirectory();
        var missing = directory.GetFilePath("missing.bmp");
        SDL_ClearError();

        var surface = SDL_LoadBMP(missing);
        var mappings = SDL_GameControllerAddMappingsFromFile(missing);
        var error = SDL_GetError();

        await Assert.That(surface.IsNull).IsTrue();
        await Assert.That(mappings).IsEqualTo(-1);
        await Assert.That(error).IsNotEmpty();
    }

    [Test]
    [NotInParallel(AbiParallelKeys.SdlGlobalState)]
    [Category(AbiCategories.Mechanical)]
    public async Task Mappings_Of_A_File_Should_Be_Added()
    {
        using var directory = new AbiTempDirectory();
        var pad = $",Janset Test Pad,a:b0,platform:{SDL_GetPlatform()},\n";
        var first = await directory.WriteAsciiFileAsync("first.txt", "0300abcd5e0400008e02000000010000" + pad);
        var second = await directory.WriteAsciiFileAsync("second.txt", "0300abce5e0400008e02000000010000" + pad);
        using SdlSubsystemScope controller = new(SDL_INIT_GAMECONTROLLER);

        var added = SDL_GameControllerAddMappingsFromFile(first);
        var addedAgain = SDL_GameControllerAddMappingsFromFile(Encoding.UTF8.GetBytes(second));

        await Assert.That((added, addedAgain)).IsEqualTo((1, 1));
    }

    [Test]
    [NotInParallel(AbiParallelKeys.Error)]
    [Category(AbiCategories.Mechanical)]
    [Category(AbiCategories.SdlError)]
    public async Task Errors_Should_Be_The_Texts_Of_SDL_In_Every_Family()
    {
        int[] results =
        [
            SDL_InvalidParamError("100%s"), Text(out var invalid), SDL_OutOfMemory(), Text(out var memory), SDL_Unsupported(), Text(out var unsupported),
            SDL_image.IMG_SetError("image"), Text(out var image), SDL_mixer.Mix_SetError("mixer"), Text(out var mixer),
            SDL_ttf.TTF_SetError("font"), Text(out var font),
        ];
        var same = (SDL_image.IMG_GetError(), SDL_mixer.Mix_GetError(), SDL_ttf.TTF_GetError());
        SDL_mixer.Mix_ClearError();
        var cleared = SDL_GetError();
        _ = SDL_mixer.Mix_OutOfMemory();
        var mixerMemory = SDL_GetError();

        await Assert.That(results).IsEquivalentTo(Enumerable.Repeat(-1, results.Length), CollectionOrdering.Matching);
        string[] texts = [invalid, memory, unsupported, image, mixer, font, cleared, mixerMemory];
        await Assert.That(texts).IsEquivalentTo(
            ["Parameter '100%s' is invalid", "Out of memory", "That operation is not supported", "image", "mixer", "font", "", "Out of memory"], CollectionOrdering.Matching);
        await Assert.That(same).IsEqualTo(("font", "font", "font"));

        static int Text(out string error)
        {
            error = SDL_GetError();
            return -1;
        }
    }

    [Test]
    [NotInParallel(AbiParallelKeys.SdlGlobalState)]
    [Category(AbiCategories.Mechanical)]
    public async Task Quit_Event_Should_Be_Seen_And_Stay_In_The_Queue()
    {
        using SdlSubsystemScope events = new(SDL_INIT_EVENTS);
        var quit = new SDL_Event { type = (uint)SDL_EventType.SDL_QUIT };
        SDL_FlushEvent(quit.type);

        var before = SDL_QuitRequested();
        var pushed = SDL_PushEvent(ref quit);
        var after = SDL_QuitRequested();
        var still = SDL_QuitRequested();
        var state = SDL_GetEventState(quit.type);
        SDL_FlushEvent(quit.type);

        await Assert.That(((bool)before, pushed, (bool)after, (bool)still)).IsEqualTo((false, 1, true, true));
        await Assert.That(state).IsEqualTo((byte)SDL_ENABLE);
    }

    [Test]
    [Category(AbiCategories.Mechanical)]
    public async Task Reference_Count_And_Versions_Should_Agree_With_SDL()
    {
        var count = default(SDL_atomic_t);
        var added = (SDL_AtomicIncRef(ref count), SDL_AtomicIncRef(ref count));
        var last = ((bool)SDL_AtomicDecRef(ref count), (bool)SDL_AtomicDecRef(ref count));

        SDL_VERSION(out var compiled);
        SDL_GetVersion(out var linked);
        SDL_image.SDL_IMAGE_VERSION(out var image);
        SDL_mixer.SDL_MIXER_VERSION(out var mixer);
        SDL_ttf.SDL_TTF_VERSION(out var font);

        await Assert.That(added).IsEqualTo((0, 1));
        await Assert.That(last).IsEqualTo((false, true));
        await Assert.That((compiled.major, compiled.minor, compiled.patch)).IsEqualTo((linked.major, linked.minor, linked.patch));
        await Assert.That(SDL_VERSIONNUM(image.major, image.minor, image.patch)).IsEqualTo(SDL_image.SDL_IMAGE_COMPILEDVERSION);
        await Assert.That(SDL_VERSIONNUM(mixer.major, mixer.minor, mixer.patch)).IsEqualTo(SDL_mixer.SDL_MIXER_COMPILEDVERSION);
        await Assert.That(SDL_VERSIONNUM(font.major, font.minor, font.patch)).IsEqualTo(SDL_ttf.SDL_TTF_COMPILEDVERSION);
    }
}
