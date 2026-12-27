using System.Globalization;
using Janset.SDL2.AbiTests.Infrastructure.Classification;
using Janset.SDL2.AbiTests.Infrastructure.Sdl.Requirements;
using Janset.SDL2.AbiTests.Infrastructure.Sdl.Scopes;
using TUnit.Assertions.Enums;
using static Janset.SDL2.SDL;
using static Janset.SDL2.SDL_PixelFormatEnum;

namespace Janset.SDL2.AbiTests;

/// <summary>Pixels as spans of bytes, against textures of 5 x 3 pixels. No member of this class is unsafe.</summary>
[NotInParallel(AbiParallelKeys.SdlGlobalState)]
[RequiresVideoDummyDriver]
[Category(AbiCategories.Mechanical)]
[Category(AbiCategories.DummyDriver)]
[Category(AbiCategories.SdlRender)]
public sealed class PixelBufferAbiTests
{
    private const int Width = 5;
    private const int Height = 3;

    /// <summary>It begins a column and a row outside, so 3 x 2 pixels remain.</summary>
    private static readonly SDL_Rect PartlyOutside = new() { x = -1, y = -1, w = 4, h = 3 };

    [Test]
    [Arguments(SDL_PIXELFORMAT_ARGB8888, 24, 68, 36)] // 2 * 24 + 5 * 4, and 24 + 3 * 4
    [Arguments(SDL_PIXELFORMAT_YUY2, 14, 40, 22)] // 2 * 14 + 12, and 14 + 8: an odd width takes one pixel more
    [Arguments(SDL_PIXELFORMAT_YV12, 7, 37, 22)] // 3 * 7 + 2 planes of 2 * 4, and 2 * 7 + 2 planes of 1 * 4
    [Arguments(SDL_PIXELFORMAT_IYUV, 7, 37, 22)]
    [Arguments(SDL_PIXELFORMAT_NV12, 7, 37, 22)] // the same bytes in one plane of 2 * 8, or 1 * 8
    [Arguments(SDL_PIXELFORMAT_NV21, 7, 37, 22)]
    public async Task SDL_UpdateTexture_Should_Refuse_A_Buffer_That_Is_One_Byte_Short(SDL_PixelFormatEnum format, int pitch, int whole, int part)
    {
        using var screen = new Screen(format);

        foreach (var (rect, needed) in new (SDL_Rect?, int)[] { (null, whole), (PartlyOutside, part) })
        {
            await Assert.That(SDL_UpdateTexture(screen.Texture, rect, new byte[needed], pitch)).IsEqualTo(0).Because(SDL_GetError());
            var refusal = Assert.Throws<ArgumentException>(() => SDL_UpdateTexture(screen.Texture, rect, new byte[needed - 1], pitch));
            await Assert.That(refusal.Message).Contains($"needs {Text(needed)} bytes").And.Contains($"has {Text(needed - 1)}.");
        }
    }

    /// <summary>That a shorter plane is not enough stands in the guarded buffers.</summary>
    [Test]
    public async Task Each_Plane_Should_Need_No_More_Than_Its_Own_Rows()
    {
        using var yuv = new Screen(SDL_PIXELFORMAT_IYUV);
        await Assert.That(SDL_UpdateYUVTexture(yuv.Texture, rect: null, new byte[17], 6, new byte[7], 4, new byte[8], 5)).IsEqualTo(0).Because(SDL_GetError());
        await Assert.That(SDL_UpdateYUVTexture(yuv.Texture, new SDL_Rect { x = 9, w = 5, h = 3 }, [], 5, [], 3, [], 3)).IsEqualTo(0).Because("nothing lies in the texture");

        using var nv = new Screen(SDL_PIXELFORMAT_NV12);
        await Assert.That(SDL_UpdateNVTexture(nv.Texture, rect: null, new byte[17], 6, new byte[14], 8)).IsEqualTo(0).Because(SDL_GetError());
    }

    [Test]
    public async Task SDL_RenderReadPixels_Should_Keep_The_Place_Of_What_Lies_In_The_Viewport()
    {
        using var screen = new Screen(SDL_PIXELFORMAT_ARGB8888);
        var colors = Enumerable.Range(1, Width * Height * 4).Select(value => (byte)(value % 4 == 0 ? 0 : value)).ToArray();
        _ = SDL_UpdateTexture(screen.Texture, rect: null, colors, Width * 4);
        _ = SDL_RenderSetViewport(screen.Renderer, new SDL_Rect { w = Width, h = Height });
        _ = SDL_RenderCopy(screen.Renderer, screen.Texture);
        _ = SDL_RenderSetScale(screen.Renderer, 1.7F, 1.7F);

        // One row and one pixel lie outside: 16 + 4 bytes, then a row of 16 and three pixels.
        var pixels = new byte[48];
        var read = SDL_RenderReadPixels(screen.Renderer, PartlyOutside, SDL_PIXELFORMAT_UNKNOWN, pixels, pitch: 16);
        SDL_RenderGetScale(screen.Renderer, out var scale, out _);

        await Assert.That(read).IsEqualTo(0).Because(SDL_GetError());
        await Assert.That(pixels.Skip(20).Take(12)).IsEquivalentTo(colors.Take(12), CollectionOrdering.Matching);
        await Assert.That(pixels.Skip(36)).IsEquivalentTo(colors.Skip(Width * 4).Take(12), CollectionOrdering.Matching);
        await Assert.That(pixels.Take(20).Concat(pixels.Skip(32).Take(4))).ContainsOnly(value => value == 0);
        await Assert.That(scale).IsEqualTo(1.7F);
    }

    [Test]
    [Arguments(5, 3, -20)] // C walks backwards from the start
    [Arguments(5, 3, 4)] // SDL writes the second row four gigabytes further
    [Arguments(-5, 3, 20)]
    [Arguments(5, 0, 20)] // SDL's loop never ends
    public async Task SDL_ConvertPixels_Should_Refuse_What_Leads_SDL_Out_Of_The_Buffer(int width, int height, int pitch)
    {
        await Assert.That(() => SDL_ConvertPixels(width, height, SDL_PIXELFORMAT_ARGB8888, new byte[60], 20, SDL_PIXELFORMAT_IYUV, new byte[99], pitch))
            .Throws<ArgumentOutOfRangeException>();
    }

    private static string Text(int number) => number.ToString(CultureInfo.InvariantCulture);

    private sealed class Screen : IDisposable
    {
        private readonly SdlDriverScope _video = new("SDL_VIDEODRIVER", "dummy");
        private readonly SdlHintScope _render = new("SDL_RENDER_DRIVER", "software");
        private readonly SdlSubsystemScope _subsystem = new(SDL_INIT_VIDEO);
        private readonly SDL_Window _window;

        public Screen(SDL_PixelFormatEnum format)
        {
            _ = SDL_CreateWindowAndRenderer(80, 60, SDL_WindowFlags.SDL_WINDOW_HIDDEN, out _window, out var renderer);
            Renderer = renderer;
            Texture = SDL_CreateTexture(renderer, format, SDL_TextureAccess.SDL_TEXTUREACCESS_STATIC, Width, Height);
        }

        public SDL_Renderer Renderer { get; }

        public SDL_Texture Texture { get; }

        public void Dispose()
        {
            SDL_DestroyRenderer(Renderer);
            SDL_DestroyWindow(_window);
            _subsystem.Dispose();
            _render.Dispose();
            _video.Dispose();
        }
    }
}
