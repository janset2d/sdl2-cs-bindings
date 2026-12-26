using Janset.SDL2.AbiTests.Infrastructure.Classification;
using Janset.SDL2.AbiTests.Infrastructure.Sdl;
using Janset.SDL2.Image;
using Janset.SDL2.Mixer;
using static Janset.SDL2.SDL;

namespace Janset.SDL2.AbiTests;

[NotInParallel(AbiParallelKeys.SdlGlobalState)]
public sealed class TypedEnumAbiTests
{
    [Test]
    [Category(AbiCategories.Mechanical)]
    [Category(AbiCategories.Pure)]
    [Category(AbiCategories.SdlRender)]
    public async Task SDL_GetRendererInfo_Should_Report_The_Software_Flag()
    {
        SDL_RendererFlags flags = GetSoftwareRendererFlags();

        await Assert.That(flags & SDL_RendererFlags.SDL_RENDERER_SOFTWARE).IsEqualTo(SDL_RendererFlags.SDL_RENDERER_SOFTWARE);
    }

    [Test]
    [Category(AbiCategories.Mechanical)]
    public async Task IMG_Init_Should_Return_The_Requested_Png_Flag()
    {
        try
        {
            IMG_InitFlags flags = SDL_image.IMG_Init(IMG_InitFlags.IMG_INIT_PNG);
            await Assert.That(flags).IsEqualTo(IMG_InitFlags.IMG_INIT_PNG);
            await Assert.That(SDL_image.IMG_Init(default)).IsEqualTo(IMG_InitFlags.IMG_INIT_PNG);
        }
        finally
        {
            SDL_image.IMG_Quit();
        }
    }

    [Test]
    [Category(AbiCategories.Mechanical)]
    public async Task Mix_Init_Should_Return_The_Requested_Opus_Flag()
    {
        try
        {
            MIX_InitFlags flags = SDL_mixer.Mix_Init(MIX_InitFlags.MIX_INIT_OPUS);
            await Assert.That(flags).IsEqualTo(MIX_InitFlags.MIX_INIT_OPUS);
            await Assert.That(SDL_mixer.Mix_Init(default)).IsEqualTo(MIX_InitFlags.MIX_INIT_OPUS);
        }
        finally
        {
            SDL_mixer.Mix_Quit();
        }
    }

    private static unsafe SDL_RendererFlags GetSoftwareRendererFlags()
    {
        SDL_Surface* surface = SDL_CreateRGBSurfaceWithFormat(0, 4, 4, 32, SDL_PixelFormatEnum.SDL_PIXELFORMAT_ARGB8888);

        if (surface is null)
        {
            throw new InvalidOperationException($"SDL_CreateRGBSurfaceWithFormat failed: {SdlError.Current}");
        }

        SDL_Renderer renderer = SDL_Renderer.Null;

        try
        {
            renderer = SDL_CreateSoftwareRenderer(surface);

            if (renderer.IsNull)
            {
                throw new InvalidOperationException($"SDL_CreateSoftwareRenderer failed: {SdlError.Current}");
            }

            SDL_RendererInfo info = default;

            if (SDL_GetRendererInfo(renderer, &info) != 0)
            {
                throw new InvalidOperationException($"SDL_GetRendererInfo failed: {SdlError.Current}");
            }

            return info.flags;
        }
        finally
        {
            if (renderer.IsNotNull)
            {
                SDL_DestroyRenderer(renderer);
            }

            SDL_FreeSurface(surface);
        }
    }
}
