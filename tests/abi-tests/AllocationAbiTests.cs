#if NET
using System.Globalization;
using System.Text;
using Janset.SDL2.AbiTests.Infrastructure.Classification;
using Janset.SDL2.Image;
using Janset.SDL2.Ttf;
using static Janset.SDL2.SDL;

namespace Janset.SDL2.AbiTests;

/// <summary>What a warmed call leaves for the garbage collector, for each kind of friendly form that does work of its own.</summary>
public sealed class AllocationAbiTests
{
    private const int Calls = 100;
    private const string Text = "100% ğüş € λ 🌍";

    [Test]
    [NotInParallel]
    [Category(AbiCategories.Mechanical)]
    [Category(AbiCategories.GlobalState)]
    [MethodDataSource(nameof(Forms))]
    public async Task Friendly_Form_Should_Allocate_Nothing_But_The_Text_It_Returns(string form, Action call, string? returned)
    {
        ArgumentNullException.ThrowIfNull(call);

        // The first call borrows the array that the others find in the pool.
        call();
        var before = GC.GetAllocatedBytesForCurrentThread();

        for (var i = 0; i < Calls; i++)
        {
            call();
        }

        var allocated = GC.GetAllocatedBytesForCurrentThread() - before;

        await Assert.That(allocated)
            .IsEqualTo(Calls * SizeOf(returned))
            .Because(string.Create(CultureInfo.InvariantCulture,
                $"{Calls} calls of '{form}' allocated {allocated} bytes, and one may allocate {SizeOf(returned)}"));
    }

    public static IEnumerable<(string Form, Action Call, string? Returned)> Forms()
    {
        // Around the 256 bytes that a call has on its stack, and far above them.
        foreach (var length in new[] { "10", "255", "256", "5000" })
        {
            var text = new string('a', int.Parse(length, CultureInfo.InvariantCulture));
            var bytes = Encoding.UTF8.GetBytes(text);
            yield return ($"text in, a string of {length}", () => SDL_utf8strlen(text), null);
            yield return ($"text in, a span of {length}", () => SDL_utf8strlen(bytes), null);
        }

        // Without a font SDL_ttf refuses the call, after the form has converted the text.
        yield return ("text in, Latin-1", () => SDL_ttf.TTF_SizeText(default, "café", out _, out _), null);
        yield return ("text in, UTF-16", () => SDL_ttf.TTF_SizeUNICODE(default, Text, out _, out _), null);
        yield return ("optional text, given", () => SDL_SetHint("JANSET_ALLOCATION", Text), null);
        yield return ("optional text, left out", () => SDL_SetHint("JANSET_ALLOCATION_NONE", value: null), null);

        SDL_SetHint("JANSET_ALLOCATION_OUT", Text);
        yield return ("text out, copied", () => SDL_GetHint("JANSET_ALLOCATION_OUT"), Text);
        yield return ("text out, copied and freed", () => SDL_GetBasePath(), SDL_GetBasePath());

        yield return ("log call that SDL filters out", () => SDL_LogDebug(0, Text), null);

        var points = new SDL_Point[] { new() { x = 2, y = 3 }, new() { x = 6, y = 9 } };
        var samples = new byte[64];
        var area = new SDL_Rect { x = 1, y = 2, w = 8, h = 8 };
        yield return ("span in, optional record", () => SDL_EnclosePoints(points, area, out _), null);
        yield return ("span in and out", () => SDL_MixAudioFormat(samples, samples, AUDIO_S16LSB, volume: 128), null);
        yield return ("span returned", () => _ = SDL_GetKeyboardState().Length, null);
        yield return ("records by in and out", () => SDL_IntersectRect(area, area, out _), null);
        yield return ("record returned as a copy", () => SDL_image.IMG_Linked_Version(), null);
        yield return ("values by ref", () =>
        {
            var (x1, y1, x2, y2) = (0, 5, 100, 5);
            SDL_IntersectRectAndLine(area, ref x1, ref y1, ref x2, ref y2);
        }, null);
        yield return ("record read through its pointer type", () =>
        {
            var surface = SDL_CreateRGBSurfaceWithFormat(0, 8, 8, 8, SDL_PixelFormatEnum.SDL_PIXELFORMAT_INDEX8);
            _ = surface.w + surface.clip_rect.w + surface.format.palette.colors.Length;
            SDL_FreeSurface(surface);
        }, null);
    }

    /// <summary>Header, type, length, characters and their zero, in whole words.</summary>
    private static long SizeOf(string? text) =>
        text is null ? 0 : ((2 * IntPtr.Size) + sizeof(int) + (sizeof(char) * (text.Length + 1)) + IntPtr.Size - 1) / IntPtr.Size * IntPtr.Size;
}
#endif
