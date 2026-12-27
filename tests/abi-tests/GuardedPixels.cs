using System.Globalization;
using Janset.SDL2.AbiTests.Infrastructure.Sdl;
using static Janset.SDL2.SDL;
using static Janset.SDL2.SDL_PixelFormatEnum;

namespace Janset.SDL2.AbiTests;

/// <summary>
/// Calls the functions with pixels through their form with a span. Each buffer has exactly the length that the form asks for and stands
/// at forbidden memory. The software renderer is the only one that runs without a screen. In SDL 2.32.10 the others keep to the length here:
/// SDL_render_d3d.c:505, SDL_render_d3d11.c:1312, SDL_render_d3d12.c:1799, SDL_render_gles.c:432 and SDL_render_gles2.c:1596 copy the bytes of
/// a row, SDL_render_gl.c:708-714, 740, 770-781 and 805-810 tell OpenGL the pitch, and SDL_render_metal.m:637 tells it Metal. What a renderer
/// reads back goes through SDL_ConvertPixels in each of them.
/// </summary>
internal static class GuardedPixels
{
    private static readonly SDL_PixelFormatEnum[] Yuv =
    [
        SDL_PIXELFORMAT_YV12, SDL_PIXELFORMAT_IYUV, SDL_PIXELFORMAT_NV12, SDL_PIXELFORMAT_NV21, SDL_PIXELFORMAT_YUY2, SDL_PIXELFORMAT_UYVY, SDL_PIXELFORMAT_YVYU,
    ];

    /// <summary>One, two, three and four bytes for a pixel, and those with a conversion of their own.</summary>
    private static readonly SDL_PixelFormatEnum[] Formats =
    [
        .. Yuv, SDL_PIXELFORMAT_RGB332, SDL_PIXELFORMAT_RGB565, SDL_PIXELFORMAT_ARGB4444, SDL_PIXELFORMAT_RGB24, SDL_PIXELFORMAT_BGR24,
        SDL_PIXELFORMAT_ARGB8888, SDL_PIXELFORMAT_RGB888, SDL_PIXELFORMAT_ABGR8888, SDL_PIXELFORMAT_RGBA8888, SDL_PIXELFORMAT_BGRA8888, SDL_PIXELFORMAT_ARGB2101010,
    ];

    /// <summary>Odd sizes, and those around the 32 pixels that the vector code takes at once.</summary>
    private static readonly (int Width, int Height)[] Sizes = [(1, 1), (2, 2), (3, 5), (17, 2), (31, 3), (32, 4), (33, 1), (64, 3), (65, 2)];

    /// <summary>Everything, a part, two that lie partly outside and one that lies beside a picture of 33 x 5 pixels.</summary>
    private static readonly SDL_Rect?[] Areas =
        [null, new() { x = 2, y = 2, w = 5, h = 2 }, new() { x = -3, y = -1, w = 9, h = 4 }, new() { x = 4, y = 2, w = 90, h = 90 }, new() { x = 90, y = 1, w = 5, h = 2 }];

    private delegate Span<byte> Buffers(string parameter);

    /// <returns>Whether SDL did its work in every case. A function without a case here did none.</returns>
    public static bool Run(string function, SDL_Renderer renderer) => function switch
    {
        nameof(SDL_ConvertPixels) => (from source in Formats from target in Formats from size in Sizes select (source, target, size)).All(Convert) &&
            (from source in Yuv.Take(4) from target in Yuv.Take(4) where source != target select (source, target)).All(ConvertInPlace),
        nameof(SDL_PremultiplyAlpha) => Sizes.All(size => Works(buffer => SDL_PremultiplyAlpha(
            size.Width, size.Height, SDL_PIXELFORMAT_ARGB8888, buffer("src"), size.Width * 4, SDL_PIXELFORMAT_ARGB8888, buffer("dst"), (size.Width * 4) + 4))),
        nameof(SDL_RenderReadPixels) => ReadPixels(renderer),
        nameof(SDL_UpdateTexture) => Formats.All(format => WithTextures(renderer, format, (texture, area, gap) => Works(buffer =>
            SDL_UpdateTexture(texture, area, buffer("pixels"), Row(format, 33) + gap)))),
        nameof(SDL_UpdateYUVTexture) => Yuv.Take(2).All(format => WithTextures(renderer, format, (texture, area, gap) => Works(buffer =>
            SDL_UpdateYUVTexture(texture, area, buffer("Yplane"), 33 + gap, buffer("Uplane"), 17 + gap, buffer("Vplane"), 18 + gap)))),
        nameof(SDL_UpdateNVTexture) => Yuv.Skip(2).Take(2).All(format => WithTextures(renderer, format, (texture, area, gap) => Works(buffer =>
            SDL_UpdateNVTexture(texture, area, buffer("Yplane"), 33 + gap, buffer("UVplane"), 34 + gap)))),
        _ => false,
    };

    private static bool Convert((SDL_PixelFormatEnum Source, SDL_PixelFormatEnum Target, (int Width, int Height) Size) row)
    {
        var (source, target, (width, height)) = row;
        return WithGap(0) && WithGap(7);

        bool WithGap(int gap) => Works(buffer => SDL_ConvertPixels(
            width, height, source, buffer("src"), Row(source, width) + gap, target, buffer("dst"), Row(target, width) + gap));
    }

    /// <summary>SDL copies the colors away first, and the last row of them up to its pitch.</summary>
    private static bool ConvertInPlace((SDL_PixelFormatEnum Source, SDL_PixelFormatEnum Target) formats) => Works(buffer =>
    {
        var pixels = buffer("src");
        return SDL_ConvertPixels(33, 5, formats.Source, pixels, 40, formats.Target, pixels, 40);
    });

    /// <summary>SDL cuts to the viewport in pixels, also when a scale stands between the two.</summary>
    private static bool ReadPixels(SDL_Renderer renderer)
    {
        var works = true;

        foreach (var scale in new[] { 1F, 1.7F })
        {
            _ = SDL_RenderSetScale(renderer, scale, scale);
            _ = SDL_RenderSetViewport(renderer, new SDL_Rect { x = 1, y = 1, w = 33, h = 5 });
            works &= Formats.Append(SDL_PIXELFORMAT_UNKNOWN).All(format => Areas.All(area => Works(buffer =>
                SDL_RenderReadPixels(renderer, area, format, buffer("pixels"), Row(SDL_PIXELFORMAT_ARGB8888, 90)))));
        }

        return works;
    }

    private static bool WithTextures(SDL_Renderer renderer, SDL_PixelFormatEnum format, Func<SDL_Texture, SDL_Rect?, int, bool> update)
    {
        var works = true;

        foreach (var access in new[] { SDL_TextureAccess.SDL_TEXTUREACCESS_STATIC, SDL_TextureAccess.SDL_TEXTUREACCESS_STREAMING })
        {
            var texture = SDL_CreateTexture(renderer, format, access, 33, 5);
            works &= texture.IsNotNull && Areas.All(area => update(texture, area, 0) && update(texture, area, 3));
            SDL_DestroyTexture(texture);
        }

        return works;
    }

    private static int Row(SDL_PixelFormatEnum format, int width) => Yuv.Skip(4).Contains(format) ? (width + 1) / 2 * 4 : width * SDL_BYTESPERPIXEL(format);

    private static bool Works(Func<Buffers, int> call) => Works(call, atEnd: true) && Works(call, atEnd: false);

    /// <summary>Starts with empty buffers and gives each one the length that the form asks for.</summary>
    private static unsafe bool Works(Func<Buffers, int> call, bool atEnd)
    {
        var lengths = new Dictionary<string, int>(StringComparer.Ordinal);

        while (true)
        {
            var memory = new List<GuardedMemory>();

            try
            {
                return call(parameter =>
                {
                    var length = lengths.TryGetValue(parameter, out var known) ? known : 0;
                    var buffer = new GuardedMemory(length);
                    memory.Add(buffer);
                    return new Span<byte>((void*)(atEnd ? buffer.Last(length) : buffer.First), length);
                }) == 0;
            }
            catch (ArgumentException exception) when (exception.Message.StartsWith("SDL needs", StringComparison.Ordinal) && !lengths.ContainsKey(exception.ParamName!))
            {
                // "SDL needs 1320 bytes here, ..."
                lengths.Add(exception.ParamName!, int.Parse(exception.Message.Split(' ')[2], CultureInfo.InvariantCulture));
            }
            finally
            {
                memory.ForEach(buffer => buffer.Dispose());
            }
        }
    }
}
