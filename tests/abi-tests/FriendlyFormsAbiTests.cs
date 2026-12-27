using Janset.SDL2.AbiTests.Infrastructure.Classification;
using Janset.SDL2.AbiTests.Infrastructure.Sdl.Requirements;
using Janset.SDL2.AbiTests.Infrastructure.Sdl.Scopes;
using static Janset.SDL2.SDL;

namespace Janset.SDL2.AbiTests;

/// <summary>The forms without pointers against the real library. No member of this class is unsafe.</summary>
public sealed class FriendlyFormsAbiTests
{
    private const uint UserEvent = (uint)SDL_EventType.SDL_USEREVENT;

    private static readonly SDL_Point[] Points = [new() { x = 2, y = 3 }, new() { x = 6, y = 9 }, new() { x = 40, y = 50 }];

    [Test]
    [NotInParallel(AbiParallelKeys.SdlGlobalState)]
    [Category(AbiCategories.Mechanical)]
    [Category(AbiCategories.GlobalState)]
    [Category(AbiCategories.SdlEvents)]
    public async Task Events_Should_Go_In_By_Ref_And_Come_Out()
    {
        using SdlSubsystemScope events = new(SDL_INIT_EVENTS);
        SDL_FlushEvents((uint)SDL_EventType.SDL_FIRSTEVENT, (uint)SDL_EventType.SDL_LASTEVENT);
        var sent = new SDL_Event { user = new SDL_UserEvent { type = UserEvent, code = 42 } };

        var pushed = SDL_PushEvent(ref sent);
        var waiting = SDL_PeepEvents([], SDL_eventaction.SDL_PEEKEVENT, UserEvent, UserEvent);
        var polled = SDL_PollEvent(out var received);
        var polledAgain = SDL_PollEvent(out _);

        await Assert.That(pushed).IsEqualTo(1);
        await Assert.That(waiting).IsEqualTo(1).Because("an empty span asks how many events wait, as NULL does in C");
        await Assert.That(polled).IsEqualTo(1);
        await Assert.That(received.user.code).IsEqualTo(42);
        await Assert.That(polledAgain).IsEqualTo(0);
    }

    [Test]
    [Category(AbiCategories.Mechanical)]
    [Category(AbiCategories.Pure)]
    public async Task Rectangles_Should_Go_In_By_Value_And_No_Rectangle_As_Null()
    {
        var clip = new SDL_Rect { w = 20, h = 20 };

        var found = SDL_EnclosePoints(Points, clip: null, out var all);
        var foundInside = SDL_EnclosePoints(Points, clip, out var inside);
        var overlap = SDL_IntersectRect(all, clip, out var common);

        await Assert.That(found && foundInside && overlap).IsTrue();
        await Assert.That(Sides(all)).IsEqualTo((2, 3, 39, 48));
        await Assert.That(Sides(inside)).IsEqualTo((2, 3, 5, 7));
        await Assert.That(Sides(common)).IsEqualTo((2, 3, 18, 17));
    }

    [Test]
    [NotInParallel(AbiParallelKeys.SdlGlobalState)]
    [RequiresVideoDummyDriver]
    [Category(AbiCategories.Mechanical)]
    [Category(AbiCategories.DummyDriver)]
    [Category(AbiCategories.SdlRender)]
    public async Task Rendering_Should_Take_A_Batch_And_An_Empty_One()
    {
        using SdlDriverScope videoDriver = new("SDL_VIDEODRIVER", "dummy");
        using SdlHintScope renderDriver = new("SDL_RENDER_DRIVER", "software");
        using SdlSubsystemScope video = new(SDL_INIT_VIDEO);

        var created = SDL_CreateWindowAndRenderer(80, 60, SDL_WindowFlags.SDL_WINDOW_HIDDEN, out var window, out var renderer);
        var measured = SDL_GetRendererOutputSize(renderer, out var width, out var height);
        var batch = SDL_RenderDrawPoints(renderer, Points);
        var emptyBatch = SDL_RenderDrawPoints(renderer, []);
        var everything = SDL_RenderFillRect(renderer);
        var keys = SDL_GetKeyboardState().Length;
        SDL_DestroyRenderer(renderer);
        SDL_DestroyWindow(window);

        await Assert.That(created).IsEqualTo(0);
        await Assert.That(measured).IsEqualTo(0);
        await Assert.That((width, height)).IsEqualTo((80, 60));
        await Assert.That(batch).IsEqualTo(0);
        await Assert.That(emptyBatch).IsEqualTo(0).Because("nothing to draw is no error, although NULL is one");
        await Assert.That(everything).IsEqualTo(0);
        await Assert.That(keys).IsEqualTo((int)SDL_Scancode.SDL_NUM_SCANCODES);
    }

    [Test]
    [NotInParallel(AbiParallelKeys.Error)]
    [Category(AbiCategories.Mechanical)]
    [Category(AbiCategories.SdlError)]
    public async Task An_Output_Should_Not_Keep_An_Old_Value_When_SDL_Fails()
    {
        int[] size = [7, 7];
        SDL_GetWindowSize(SDL_Window.Null, out size[0], out size[1]);

        await Assert.That((size[0], size[1])).IsEqualTo((0, 0)).Because("SDL returns without a word about the size, and the caller cannot see that");
    }

    [Test]
    [Category(AbiCategories.Mechanical)]
    [Category(AbiCategories.Pure)]
    public async Task A_Buffer_Too_Short_For_SDL_Should_Not_Reach_It()
    {
        await Assert.That(() => SDL_MixAudio(new byte[4], new byte[2], volume: 128)).Throws<ArgumentException>().WithParameterName("src");
        await Assert.That(() => SDL_CalculateGammaRamp(1, new ushort[255])).Throws<ArgumentException>().WithParameterName("ramp");
        await Assert.That(() => SDL_SetWindowGammaRamp(default, [], new ushort[10], [])).Throws<ArgumentException>().WithParameterName("green");
    }

    private static (int X, int Y, int Width, int Height) Sides(SDL_Rect rect) => (rect.x, rect.y, rect.w, rect.h);
}
