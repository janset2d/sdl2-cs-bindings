using System.Globalization;
using static Janset.SDL2.SDL;
using static Janset.SDL2.SDL_PixelFormatEnum;

namespace Janset.SDL2;

/// <summary>
/// How many bytes SDL reads or writes behind an address and a pitch. C never learns how long such a buffer is, so the forms with a span
/// ask here before they call SDL. A rectangle comes back as the part that SDL works on: SDL 2.32.10 copies a negative number of bytes
/// for a YUV rectangle beside the texture, and it does not see a corner and a size whose sum is no <c>int</c>.
/// </summary>
internal static class PixelBuffer
{
    public static void Require(int length, long needed, string name)
    {
        if (length < needed)
        {
            throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "SDL needs {0} bytes here, and the span has {1}.", needed, length), name);
        }
    }

    public static long Pixels(SDL_PixelFormatEnum format, int width, int height, int pitch)
    {
        var isPlanar = format is SDL_PIXELFORMAT_YV12 or SDL_PIXELFORMAT_IYUV or SDL_PIXELFORMAT_NV12 or SDL_PIXELFORMAT_NV21;
        var isPacked = format is SDL_PIXELFORMAT_YUY2 or SDL_PIXELFORMAT_UYVY or SDL_PIXELFORMAT_YVYU;

        // SDL's loops over YUV stop at the size minus one, which is a huge unsigned number when the size is zero.
        var smallest = isPlanar || isPacked ? 1 : 0;

        if (width < smallest || height < smallest)
        {
            throw new ArgumentOutOfRangeException(nameof(width), string.Format(CultureInfo.InvariantCulture, "{0} x {1} is too small for {2}.", width, height, format));
        }

        // Two pixels share four bytes in the packed formats, so an odd width needs one pixel more.
        var rows = Rows(isPacked ? 4 * Half(width) : (long)width * SDL_BYTESPERPIXEL(format), height, pitch);

        // The planes with the colors stand behind whole rows, and a conversion in place copies their last row up to its pitch.
        return isPlanar ? ((long)height * pitch) + (2 * Half(height) * Half(pitch)) : rows;
    }

    public static long Pixels(SDL_Texture texture, ref SDL_Rect? rect, int pitch)
    {
        var area = Cut(texture, ref rect, out var format);
        return area.w == 0 ? 0 : Pixels(format, area.w, area.h, pitch);
    }

    /// <summary>The first pixel belongs to the corner of the given rectangle, also when that lies outside the viewport.</summary>
    public static long Pixels(SDL_Renderer renderer, ref SDL_Rect? rect, SDL_PixelFormatEnum format, int pitch)
    {
        // SDL cuts to the viewport in pixels, but it gives the viewport out divided by the scale and rounded.
        SDL_RenderGetScale(renderer, out var scaleX, out var scaleY);
        _ = SDL_RenderSetScale(renderer, 1, 1);
        SDL_RenderGetViewport(renderer, out var viewport);
        _ = SDL_RenderSetScale(renderer, scaleX, scaleY);

        if (format == SDL_PIXELFORMAT_UNKNOWN)
        {
            var target = SDL_GetRenderTarget(renderer);
            format = target.IsNull ? SDL_GetWindowPixelFormat(SDL_RenderGetWindow(renderer)) : FormatOf(target);
        }

        var corner = rect ?? viewport;
        var area = Cut(corner, viewport);

        if (area.w == 0)
        {
            rect = area;
            return 0;
        }

        var (left, top) = ((long)area.x - corner.x, (long)area.y - corner.y);
        rect = new SDL_Rect { x = corner.x, y = corner.y, w = (int)(left + area.w), h = (int)(top + area.h) };
        return (top * pitch) + (left * SDL_BYTESPERPIXEL(format)) + Pixels(format, area.w, area.h, pitch);
    }

    /// <summary>The brightness: one byte for each pixel.</summary>
    public static long LumaPlane(SDL_Texture texture, ref SDL_Rect? rect, int pitch)
    {
        var area = Cut(texture, ref rect, out _);
        return Rows(area.w, area.h, pitch);
    }

    /// <summary>One color: a byte for each square of four pixels.</summary>
    public static long ChromaPlane(SDL_Texture texture, ref SDL_Rect? rect, int pitch)
    {
        var area = Cut(texture, ref rect, out _);
        return Rows(Half(area.w), Half(area.h), pitch);
    }

    /// <summary>Both colors side by side: two bytes for each square of four pixels.</summary>
    public static long ChromaPairs(SDL_Texture texture, ref SDL_Rect? rect, int pitch)
    {
        var area = Cut(texture, ref rect, out _);
        return Rows(2 * Half(area.w), Half(area.h), pitch);
    }

    /// <summary>The rows stand a pitch apart, and the last one ends with its pixels.</summary>
    private static long Rows(long row, long rows, int pitch)
    {
        if (row == 0 || rows == 0)
        {
            return 0;
        }

        // SDL takes a shorter pitch, but then OpenGL reads whole rows and the conversion to YUV writes four gigabytes further.
        return pitch >= row
            ? ((rows - 1) * pitch) + row
            : throw new ArgumentOutOfRangeException(nameof(pitch), pitch, string.Format(CultureInfo.InvariantCulture, "A row needs {0} bytes.", row));
    }

    private static long Half(int size) => (size + 1L) / 2;

    private static SDL_PixelFormatEnum FormatOf(SDL_Texture texture)
    {
        _ = SDL_QueryTexture(texture, out var format, out _, out _, out _);
        return format;
    }

    private static SDL_Rect Cut(SDL_Texture texture, ref SDL_Rect? rect, out SDL_PixelFormatEnum format)
    {
        _ = SDL_QueryTexture(texture, out format, out _, out var width, out var height);
        var all = new SDL_Rect { w = width, h = height };
        var area = Cut(rect ?? all, all);
        rect = area;
        return area;
    }

    /// <summary>What both have in common, or an empty rectangle.</summary>
    private static SDL_Rect Cut(SDL_Rect rect, SDL_Rect area)
    {
        var (left, top) = (Math.Max(rect.x, area.x), Math.Max(rect.y, area.y));
        var width = Math.Min((long)rect.x + rect.w, (long)area.x + area.w) - left;
        var height = Math.Min((long)rect.y + rect.h, (long)area.y + area.h) - top;
        return width > 0 && height > 0 ? new SDL_Rect { x = left, y = top, w = (int)width, h = (int)height } : default;
    }
}
