using Janset.SDL2.AbiTests.Infrastructure.Assets;
using Janset.SDL2.AbiTests.Infrastructure.Classification;
using Janset.SDL2.AbiTests.Infrastructure.Sdl.Requirements;
using Janset.SDL2.AbiTests.Infrastructure.Sdl.Scopes;
using Janset.SDL2.Image;
using TUnit.Assertions.Enums;
using static Janset.SDL2.SDL;

namespace Janset.SDL2.AbiTests;

/// <summary>The types over the records that SDL owns, against the real library. No member of this class is unsafe.</summary>
public sealed class RecordTypesAbiTests
{
    [Test]
    [Category(AbiCategories.Mechanical)]
    [Category(AbiCategories.SdlSurface)]
    public async Task Surface_Should_Read_What_SDL_Holds_Now()
    {
        var surface = SDL_CreateRGBSurfaceWithFormat(0, 40, 30, 32, SDL_PixelFormatEnum.SDL_PIXELFORMAT_ARGB8888);

        try
        {
            var size = (surface.w, surface.h, surface.pitch, (int)surface.format.BytesPerPixel);
            var clipped = SDL_SetClipRect(surface, new SDL_Rect { x = 4, y = 5, w = 6, h = 7 });
            var clip = surface.clip_rect;
            surface.userdata = 42;
            SDL_GetRGB(SDL_MapRGB(surface.format, 10, 20, 30), surface.format, out var red, out var green, out var blue);

            await Assert.That(size).IsEqualTo((40, 30, 160, 4));
            await Assert.That(clipped).IsEqualTo(SDL_bool.SDL_TRUE);
            await Assert.That((clip.x, clip.y, clip.w, clip.h)).IsEqualTo((4, 5, 6, 7)).Because("the type reads the record and keeps no copy");
            await Assert.That(surface.userdata).IsEqualTo(42);
            await Assert.That((red, green, blue)).IsEqualTo(((byte)10, (byte)20, (byte)30));
        }
        finally
        {
            SDL_FreeSurface(surface);
        }
    }

    [Test]
    [Category(AbiCategories.Mechanical)]
    [Category(AbiCategories.SdlSurface)]
    public async Task Blit_Should_Give_Back_The_Clipped_Target_Or_Go_Without_One()
    {
        var source = SDL_CreateRGBSurfaceWithFormat(0, 20, 20, 32, SDL_PixelFormatEnum.SDL_PIXELFORMAT_ARGB8888);
        var target = SDL_CreateRGBSurfaceWithFormat(0, 30, 30, 32, SDL_PixelFormatEnum.SDL_PIXELFORMAT_ARGB8888);
        var place = new SDL_Rect { x = 25, y = -5 };

        var toPlace = SDL_UpperBlit(source, srcrect: null, target, ref place);
        var toCorner = SDL_UpperBlit(source, srcrect: null, target);
        SDL_FreeSurface(source);
        SDL_FreeSurface(target);

        await Assert.That((toPlace, toCorner)).IsEqualTo((0, 0));
        await Assert.That((place.x, place.y, place.w, place.h)).IsEqualTo((25, 0, 5, 15));
    }

    [Test]
    [Category(AbiCategories.Mechanical)]
    public async Task Palette_Should_Show_Its_Colors_In_Place()
    {
        // SDL makes the palette of a picture with one bit for each pixel itself: white, then black.
        var surface = SDL_CreateRGBSurfaceWithFormat(0, 8, 8, 1, SDL_PixelFormatEnum.SDL_PIXELFORMAT_INDEX1MSB);
        var reds = surface.format.palette.colors.ToArray().Select(color => color.r).ToArray();
        SDL_FreeSurface(surface);

        await Assert.That(reds).IsEquivalentTo(new byte[] { 255, 0 }, CollectionOrdering.Matching);
    }

    [Test]
    [Category(AbiCategories.Mechanical)]
    [Category(AbiCategories.Assets)]
    public async Task Animation_Should_Show_Its_Frames_As_Surfaces()
    {
        var animation = SDL_image.IMG_LoadAnimation(TestAssetFile.Path("animation", "red-green.gif"));
        var widths = animation.frames.ToArray().Select(frame => frame.w).ToArray();
        var delays = animation.delays.ToArray();
        SDL_image.IMG_FreeAnimation(animation);

        await Assert.That(widths).IsEquivalentTo([1, 1], CollectionOrdering.Matching);
        await Assert.That(delays).IsEquivalentTo([100, 200], CollectionOrdering.Matching);
    }

    [Test]
    [NotInParallel(AbiParallelKeys.SdlGlobalState)]
    [Category(AbiCategories.Mechanical)]
    [Category(AbiCategories.SdlRender)]
    public async Task Texture_Should_Hand_Out_Its_Pixels_As_A_Surface_Only_When_It_Can_Be_Locked()
    {
        var target = SDL_CreateRGBSurfaceWithFormat(0, 40, 30, 32, SDL_PixelFormatEnum.SDL_PIXELFORMAT_ARGB8888);
        var renderer = SDL_CreateSoftwareRenderer(target);
        const SDL_PixelFormatEnum format = SDL_PixelFormatEnum.SDL_PIXELFORMAT_ARGB8888;
        var streaming = SDL_CreateTexture(renderer, format, SDL_TextureAccess.SDL_TEXTUREACCESS_STREAMING, 16, 8);
        var fixedTexture = SDL_CreateTexture(renderer, format, SDL_TextureAccess.SDL_TEXTUREACCESS_STATIC, 16, 8);

        var locked = SDL_LockTextureToSurface(streaming, new SDL_Rect { x = 2, y = 1, w = 5, h = 3 }, out var pixels);
        var size = pixels.IsNull ? default : (pixels.w, pixels.h);
        SDL_UnlockTexture(streaming);
        var refused = SDL_LockTextureToSurface(fixedTexture, rect: null, out var nothing);
        SDL_DestroyRenderer(renderer);
        SDL_FreeSurface(target);

        await Assert.That(locked).IsEqualTo(0);
        await Assert.That(size).IsEqualTo((5, 3));
        await Assert.That(fixedTexture.IsNotNull).IsTrue();
        await Assert.That(refused).IsEqualTo(-1);
        await Assert.That(nothing.IsNull).IsTrue();
    }

    [Test]
    [NotInParallel(AbiParallelKeys.SdlGlobalState)]
    [RequiresVideoDummyDriver]
    [Category(AbiCategories.Mechanical)]
    [Category(AbiCategories.DummyDriver)]
    public async Task Small_Records_Should_Come_Back_As_Copies()
    {
        using SdlDriverScope videoDriver = new("SDL_VIDEODRIVER", "dummy");
        using SdlSubsystemScope video = new(SDL_INIT_VIDEO);
        var window = SDL_CreateWindow("records", 0, 0, 80, 60, SDL_WindowFlags.SDL_WINDOW_HIDDEN);
        SDL_SetWindowMouseRect(window, new SDL_Rect { x = 1, y = 2, w = 3, h = 4 });
        var held = SDL_GetWindowMouseRect(window);
        SDL_SetWindowMouseRect(window, rect: null);
        var released = SDL_GetWindowMouseRect(window);
        SDL_DestroyWindow(window);

        await Assert.That(held is { x: 1, y: 2, w: 3, h: 4 }).IsTrue();
        await Assert.That(released).IsNull();
        await Assert.That(SDL_image.IMG_Linked_Version().major).IsEqualTo((byte)2);
    }

    [Test]
    [Category(AbiCategories.Mechanical)]
    [Category(AbiCategories.Assets)]
    public async Task No_Record_Should_Be_Told_From_One()
    {
        var missing = SDL_image.IMG_Load("no-such-picture.png");

        await Assert.That(missing.IsNull).IsTrue();
        await Assert.That(missing).IsEqualTo((SDL_SurfacePtr)0);
        await Assert.That((nint)missing).IsEqualTo(0);
        await Assert.That(() => missing.w).Throws<NullReferenceException>();
    }
}
