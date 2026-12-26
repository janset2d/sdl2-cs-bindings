using System.Runtime.InteropServices;
using Janset.SDL2.AbiTests.Infrastructure.Assets;
using Janset.SDL2.AbiTests.Infrastructure.Classification;
using Janset.SDL2.AbiTests.Infrastructure.Sdl;
using Janset.SDL2.Image;
using TUnit.Assertions.Enums;
using static Janset.SDL2.Image.SDL_image;
using static Janset.SDL2.SDL;

namespace Janset.SDL2.AbiTests.Upstream.Assets;

public sealed class AnimationAbiTests
{
    [Test]
    [Category(AbiCategories.BehaviorCoverage)]
    [Category(AbiCategories.Assets)]
    public async Task LoadAnimation_Should_Visit_Both_Native_Frames()
    {
        var (dimensions, frames) = ReadAnimation(TestAssetFile.Path("animation", "red-green.gif"));
        (int, int, int, byte, byte, byte, byte)[] expected =
        [
            (1, 1, 100, 255, 0, 0, 255),
            (1, 1, 200, 0, 255, 0, 255)
        ];

        await Assert.That(dimensions).IsEqualTo((1, 1, 2));
        await Assert.That(frames.Select(frame => frame.Image)).IsEquivalentTo(expected, CollectionOrdering.Matching);
        await Assert.That(frames[1].Address).IsNotEqualTo(frames[0].Address);
    }

    private static unsafe ((int, int, int) Dimensions, (nint Address, (int, int, int, byte, byte, byte, byte) Image)[] Frames)
        ReadAnimation(string path)
    {
        using PinnedUtf8 input = SdlUtf8.Pin(path);
        IMG_Animation* animation = IMG_LoadAnimationPtr(input.Pointer);

        if (animation is null)
        {
            throw new InvalidOperationException($"IMG_LoadAnimation failed: {SdlError.Current}");
        }

        try
        {
            if (animation->count == 2 && (animation->frames is null || animation->delays is null))
            {
                throw new InvalidOperationException("IMG_LoadAnimation returned no frame or delay storage.");
            }

            var dimensions = (animation->w, animation->h, animation->count);
            return (dimensions, animation->count == 2
                ? [ReadFrame(animation->frames[0], animation->delays[0]), ReadFrame(animation->frames[1], animation->delays[1])]
                : []);
        }
        finally
        {
            IMG_FreeAnimation(animation);
        }
    }

    private static unsafe (nint, (int, int, int, byte, byte, byte, byte)) ReadFrame(SDL_Surface* surface, int delay)
    {
        if (surface is null || SDL_LockSurface(surface) != 0)
        {
            throw new InvalidOperationException($"Could not read animation frame: {SdlError.Current}");
        }

        try
        {
            uint pixel = MemoryMarshal.Read<uint>(new ReadOnlySpan<byte>((void*)surface->pixels, surface->pitch));
            byte r = 0;
            byte g = 0;
            byte b = 0;
            byte a = 0;
            SDL_GetRGBA(pixel, surface->format, &r, &g, &b, &a);
            return ((nint)surface, (surface->w, surface->h, delay, r, g, b, a));
        }
        finally
        {
            SDL_UnlockSurface(surface);
        }
    }
}
