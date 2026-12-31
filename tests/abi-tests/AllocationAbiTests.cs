#if NET
using System.Globalization;
using System.Text;
using Janset.SDL2.AbiTests.Infrastructure.Classification;
using Janset.SDL2.AbiTests.Infrastructure.Sdl.Callbacks;
using Janset.SDL2.AbiTests.Infrastructure.Sdl.Scopes;
using Janset.SDL2.Image;
using Janset.SDL2.Ttf;
using static Janset.SDL2.SDL;

namespace Janset.SDL2.AbiTests;

/// <summary>What a warmed call leaves for the garbage collector, for each kind of friendly form that does work of its own.</summary>
public sealed class AllocationAbiTests
{
    private const int Calls = 100;
    private const string Text = "ğüş € λ 🌍";

    [Test]
    [NotInParallel]
    [Category(AbiCategories.Mechanical)]
    [Category(AbiCategories.GlobalState)]
    [MethodDataSource(nameof(Forms))]
    public async Task Friendly_Form_Should_Allocate_Nothing_But_The_Text_It_Returns(string form, Action call, string? returned)
    {
        ArgumentNullException.ThrowIfNull(call);
        var allocated = Allocated(call);

        await Assert.That(allocated)
            .IsEqualTo(Calls * SizeOf(returned))
            .Because(string.Create(CultureInfo.InvariantCulture,
                $"{Calls} calls of '{form}' allocated {allocated} bytes, and one may allocate {SizeOf(returned)}"));
    }

    /// <summary>One event reaches a slot and a table of delegates. A log line is one copy of its text.</summary>
    [Test]
    [NotInParallel]
    [Category(AbiCategories.Mechanical)]
    [Category(AbiCategories.GlobalState)]
    public async Task Callback_Should_Allocate_Nothing_But_The_Text_It_Gets()
    {
        using SdlSubsystemScope events = new(SDL_INIT_EVENTS);
        using var restored = SdlLogCapture.AtEveryPriority();
        var calls = 0;
        SDL_EventFilter count = (ref _) => ++calls < 0;
        SDL_EventFilter pass = (ref _) => ++calls > 0;
        SDL_SetEventFilter(count);
        var filtered = Allocated(PushEvent);
        SDL_SetEventFilter(null);
        SDL_AddEventWatch(pass);
        var watched = Allocated(PushEvent);
        SDL_DelEventWatch(pass);
        SDL_LogSetOutputFunction((_, _, _) => ++calls);
        var logged = Allocated(() => SDL_LogInfo(SDL_LogCategory.SDL_LOG_CATEGORY_APPLICATION, Text));

        await Assert.That((filtered, watched, logged)).IsEqualTo((0L, 0L, Calls * SizeOf(Text)));
        await Assert.That(calls).IsEqualTo(3 * (Calls + 1));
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

        yield return ("text in, a span that ends with a zero", () => SDL_utf8strlen("text\0"u8), null);

        // Without a font SDL_ttf refuses the call, after the form has converted the text.
        yield return ("text in, Latin-1", () => SDL_ttf.TTF_SizeText(default, "café", out _, out _), null);
        yield return ("text in, UTF-16", () => SDL_ttf.TTF_SizeUNICODE(default, Text, out _, out _), null);
        yield return ("optional text, given", () => SDL_SetHint("JANSET_ALLOCATION", Text), null);
        yield return ("optional text, left out", () => SDL_SetHint("JANSET_ALLOCATION_NONE", value: null), null);

        // SDL can lose a hint while another thread sets one, so the call sets its own. The environment would win over a lower priority.
        yield return ("text out, copied", () =>
        {
            SDL_SetHintWithPriority("JANSET_ALLOCATION_OUT", Text, SDL_HintPriority.SDL_HINT_OVERRIDE);
            _ = SDL_GetHint("JANSET_ALLOCATION_OUT") ?? throw new InvalidOperationException("SDL_GetHint returned no text.");
        }, Text);
        yield return ("text out, copied and freed", () => SDL_GetBasePath(), SDL_GetBasePath());

        // The drivers that a test may use name no device, so the output stays without a text.
        yield return ("freed output, without a text", () => SDL_GetDefaultAudioInfo(out _, out _, iscapture: 0), null);
        yield return ("text in a record, as bytes", ReadTextOfRecord, null);
        var typed = EventTextAbiTests.Typed(SDL_EventType.SDL_TEXTINPUT, Text).text;
        var target = new byte[32];
        yield return ("text inside an event, copied", () => typed.GetText(), Text);
        yield return ("text inside an event, as bytes", () => typed.GetTextBytes(target), null);

        yield return ("timer removed, given as a function pointer", () => SDL_RemoveTimer(0), null);
        yield return ("log call that SDL filters out", () => SDL_LogDebug(SDL_LogCategory.SDL_LOG_CATEGORY_APPLICATION, "100% done: %d %x %s %% é✓😀"), null);

        var points = new SDL_Point[] { new() { x = 2, y = 3 }, new() { x = 6, y = 9 } };
        var samples = new byte[64];
        var ramp = new ushort[256];
        var area = new SDL_Rect { x = 1, y = 2, w = 8, h = 8 };
        yield return ("span in, optional record", () => SDL_EnclosePoints(points, area, out _), null);
        yield return ("span in and out", () => SDL_MixAudioFormat(samples, samples, AUDIO_S16LSB, volume: 128), null);
        yield return ("span of a fixed length", () => SDL_CalculateGammaRamp(1, ramp), null);
        yield return ("span counted in units", () =>
        {
            var memory = SDL_calloc(1, 64);
            var file = SDL_RWFromConstMem(memory, 64);
            SDL_RWread(file, samples);
            _ = SDL_RWclose(file);
            SDL_free(memory);
        }, null);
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

    /// <summary>The first call borrows the array that the others find in the pool.</summary>
    private static long Allocated(Action call)
    {
        call();
        var before = GC.GetAllocatedBytesForCurrentThread();

        for (var i = 0; i < Calls; i++)
        {
            call();
        }

        return GC.GetAllocatedBytesForCurrentThread() - before;
    }

    private static void PushEvent()
    {
        SDL_Event @event = new() { type = SDL_EventType.SDL_USEREVENT };
        SDL_PushEvent(ref @event);
    }

    private static unsafe void ReadTextOfRecord()
    {
        fixed (byte* text = "text\0"u8)
        {
            var data = new SDL_AssertData { filename = text };
            _ = new SDL_AssertDataPtr(&data).filename.Length;
        }
    }

    /// <summary>Header, type, length, characters and their zero, in whole words.</summary>
    private static long SizeOf(string? text) =>
        text is null ? 0 : ((2 * IntPtr.Size) + sizeof(int) + (sizeof(char) * (text.Length + 1)) + IntPtr.Size - 1) / IntPtr.Size * IntPtr.Size;
}
#endif
