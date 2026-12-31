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
            await NeedsExactly(needed, "pixels", pixels => SDL_UpdateTexture(screen.Texture, rect, pixels, pitch));
        }
    }

    [Test]
    public async Task Each_Plane_Should_Have_A_Length_Of_Its_Own()
    {
        using var yuv = new Screen(SDL_PIXELFORMAT_IYUV);
        await NeedsExactly(17, "Yplane", plane => SDL_UpdateYUVTexture(yuv.Texture, rect: null, plane, 6, new byte[7], 4, new byte[8], 5));
        await NeedsExactly(7, "Uplane", plane => SDL_UpdateYUVTexture(yuv.Texture, rect: null, new byte[17], 6, plane, 4, new byte[8], 5));
        await NeedsExactly(8, "Vplane", plane => SDL_UpdateYUVTexture(yuv.Texture, rect: null, new byte[17], 6, new byte[7], 4, plane, 5));
        await Assert.That(SDL_UpdateYUVTexture(yuv.Texture, new SDL_Rect { x = 9, w = 5, h = 3 }, [], 5, [], 3, [], 3)).IsEqualTo(0).Because("nothing lies in the texture");

        using var nv = new Screen(SDL_PIXELFORMAT_NV12);
        await NeedsExactly(17, "Yplane", plane => SDL_UpdateNVTexture(nv.Texture, rect: null, plane, 6, new byte[14], 8));
        await NeedsExactly(14, "UVplane", plane => SDL_UpdateNVTexture(nv.Texture, rect: null, new byte[17], 6, plane, 8));
    }

    /// <summary>Stock SDL 2.32.10 colors other pixels, and near the end of a texture it writes behind its own memory.</summary>
    [Test]
    [Arguments(nameof(SDL_UpdateTexture))]
    [Arguments(nameof(SDL_UpdateNVTexture))]
    public async Task An_Odd_Start_In_NV12_Should_Color_The_Pixels_Around_It(string function)
    {
        using var screen = new Screen(SDL_PIXELFORMAT_NV12);
        _ = SDL_UpdateTexture(screen.Texture, rect: null, Enumerable.Repeat((byte)128, 27).ToArray(), Width);
        var pixel = new SDL_Rect { x = 1, y = 1, w = 1, h = 1 };
        byte[] red = [90, 240];

        _ = function == nameof(SDL_UpdateTexture)
            ? SDL_UpdateTexture(screen.Texture, pixel, [128, .. red], pitch: 1)
            : SDL_UpdateNVTexture(screen.Texture, pixel, [128], 1, red, 2);

        var shown = new byte[Width * Height * 4];
        _ = SDL_RenderCopy(screen.Renderer, screen.Texture, srcrect: null, new SDL_Rect { w = Width, h = Height });
        var read = SDL_RenderReadPixels(screen.Renderer, new SDL_Rect { w = Width, h = Height }, SDL_PIXELFORMAT_ARGB8888, shown, Width * 4);

        await Assert.That(read).IsEqualTo(0).Because(SDL_GetError());
        var colored = Enumerable.Range(0, Width * Height).Where(index => shown[(index * 4) + 2] != shown[index * 4]);
        await Assert.That(colored).IsEquivalentTo([0, 1, Width, Width + 1], CollectionOrdering.Matching);
    }

    [Test]
    public async Task Conversions_Should_Measure_Both_Buffers()
    {
        // It names one byte for a pixel and sixteen bits, and SDL goes by the bits.
        var contradiction = (SDL_PixelFormatEnum)(((uint)SDL_PIXELFORMAT_RGB565 & ~0xFFU) | 1);

        await NeedsExactly(47, "src", pixels => SDL_ConvertPixels(5, 3, SDL_PIXELFORMAT_RGB24, pixels, 16, SDL_PIXELFORMAT_YUY2, new byte[36], 12));
        await NeedsExactly(36, "dst", pixels => SDL_ConvertPixels(5, 3, SDL_PIXELFORMAT_RGB24, new byte[47], 16, SDL_PIXELFORMAT_YUY2, pixels, 12));
        await NeedsExactly(34, "dst", pixels => SDL_ConvertPixels(5, 3, SDL_PIXELFORMAT_RGB24, new byte[47], 16, contradiction, pixels, 12));
        await NeedsExactly(68, "src", pixels => SDL_PremultiplyAlpha(5, 3, SDL_PIXELFORMAT_ARGB8888, pixels, 24, SDL_PIXELFORMAT_ARGB8888, new byte[60], 20));
        await NeedsExactly(60, "dst", pixels => SDL_PremultiplyAlpha(5, 3, SDL_PIXELFORMAT_ARGB8888, new byte[68], 24, SDL_PIXELFORMAT_ARGB8888, pixels, 20));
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
        await NeedsExactly(48, "pixels", buffer => SDL_RenderReadPixels(screen.Renderer, PartlyOutside, SDL_PIXELFORMAT_UNKNOWN, buffer, pitch: 16));
        await NeedsExactly(68, "pixels", buffer => SDL_RenderReadPixels(screen.Renderer, rect: null, SDL_PIXELFORMAT_UNKNOWN, buffer, pitch: 24));

        _ = SDL_RenderSetViewport(screen.Renderer, new SDL_Rect { x = 100, y = 100 });
        await Assert.That(SDL_RenderReadPixels(screen.Renderer, rect: null, SDL_PIXELFORMAT_UNKNOWN, [], pitch: 16)).IsEqualTo(-1).Because("SDL calls that viewport an error");
    }

    [Test]
    [Arguments(5, 3, -20, "pitch")] // C walks backwards from the start
    [Arguments(5, 3, 4, "pitch")] // SDL writes the second row four gigabytes further
    [Arguments(-5, 3, 20, "width")]
    [Arguments(5, -3, 20, "height")]
    [Arguments(5, 0, 20, "height")] // where SDL reads YUV, its loop does not end
    public async Task SDL_ConvertPixels_Should_Refuse_What_Can_Lead_SDL_Out_Of_The_Buffer(int width, int height, int pitch, string parameter)
    {
        var refusal = Assert.Throws<ArgumentOutOfRangeException>(() =>
            SDL_ConvertPixels(width, height, SDL_PIXELFORMAT_ARGB8888, new byte[60], 20, SDL_PIXELFORMAT_IYUV, new byte[99], pitch));
        await Assert.That(refusal.ParamName).IsEqualTo(parameter);
    }

    private static async Task NeedsExactly(int needed, string parameter, Func<byte[], int> call)
    {
        await Assert.That(call(new byte[needed])).IsEqualTo(0).Because(SDL_GetError());
        var refusal = Assert.Throws<ArgumentException>(() => call(new byte[needed - 1]));
        await Assert.That(refusal.ParamName).IsEqualTo(parameter);
        await Assert.That(refusal.Message).Contains($"needs {Text(needed)} bytes").And.Contains($"has {Text(needed - 1)}.");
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
