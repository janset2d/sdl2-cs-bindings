using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using Janset.SDL2.AbiTests.Infrastructure.Classification;
using Janset.SDL2.AbiTests.Infrastructure.Sdl.Requirements;
using Janset.SDL2.AbiTests.Infrastructure.Sdl.Scopes;
using TUnit.Core.Enums;
using static Janset.SDL2.SDL;

namespace Janset.SDL2.AbiTests;

/// <summary>Callbacks that belong to a device or a window, and those that answer SDL.</summary>
[NotInParallel(AbiParallelKeys.SdlGlobalState)]
[Category(AbiCategories.Mechanical)]
[Category(AbiCategories.GlobalState)]
public sealed class OwnedCallbackTests
{
    private const int BufferSamples = 512;

    /// <summary>
    /// SDL gives the number of a closed device to the next one. The first device is closed, the second goes with the subsystem and tells nobody,
    /// and the third has the same number again: each one plays its own callback, and an older one never comes back.
    /// </summary>
    [Test]
    [RequiresAudioDummyDriver]
    [Category(AbiCategories.DummyDriver)]
    [Category(AbiCategories.SdlAudio)]
    public async Task SdlOpenAudioDevice_Should_Keep_Each_Callback_For_Its_Device()
    {
        using SdlDriverScope driver = new("SDL_AUDIODRIVER", "dummy");
        using ManualResetEventSlim played = new();
        Player closed;
        Player forgotten;

        using (new SdlSubsystemScope(SDL_INIT_AUDIO))
        {
            closed = Player.Open(played);
            await Assert.That(closed.Play(played)).IsTrue();
            SDL_CloseAudioDevice(closed.Device);
            await Assert.That(closed.Listener.IsAlive).IsFalse().Because("the close lets the callback go, and not the next device with the number");
            forgotten = Player.Open(played);
            await Assert.That(forgotten.Play(played)).IsTrue();
        }

        var calls = (closed.Seen.Count, forgotten.Seen.Count);
        using SdlSubsystemScope audio = new(SDL_INIT_AUDIO);
        var last = Player.Open(played);
        await Assert.That(last.Play(played)).IsTrue();
        SDL_CloseAudioDevice(last.Device);

        await Assert.That((forgotten.Device, last.Device)).IsEqualTo((closed.Device, closed.Device)).Because("the test is about a number that comes back");
        await Assert.That((closed.Seen[0], last.Seen[0])).IsEqualTo(($"stream{BufferSamples * sizeof(float)}", $"stream{BufferSamples * sizeof(float)}"));
        await Assert.That((closed.Seen.Count, forgotten.Seen.Count)).IsEqualTo(calls);
        await Assert.That((forgotten.Listener.IsAlive, last.Listener.IsAlive)).IsEqualTo((false, false));
    }

    [Test]
    [RequiresAudioDummyDriver]
    [Category(AbiCategories.DummyDriver)]
    [Category(AbiCategories.SdlAudio)]
    public async Task SdlOpenAudioDevice_Should_Keep_Nothing_When_It_Fails_And_Hide_Its_Entry()
    {
        using SdlDriverScope driver = new("SDL_AUDIODRIVER", "dummy");
        using SdlSubsystemScope audio = new(SDL_INIT_AUDIO);
        uint device = 1;
        var refused = Listener.Register([], listener => device = SDL_OpenAudioDevice(null, 0, new SDL_AudioSpec { channels = 99 }, out _, 0, stream => listener.OnStream(stream)));
        var opened = SDL_OpenAudioDevice(null, 0, Player.Spec, out var obtained, 0, _ => { });
        SDL_CloseAudioDevice(opened);

        await Assert.That(device).IsEqualTo(0U);
        await Assert.That(refused.IsAlive).IsFalse();
        await Assert.That((obtained.samples, obtained.userdata, HasCallback(obtained))).IsEqualTo(((ushort)BufferSamples, 0, false));
    }

    [Test]
    [Category(AbiCategories.SdlError)]
    public async Task SdlSetAssertionHandler_Should_Take_The_Answer_Until_Null()
    {
        List<string> seen = [];
        SDL_SetAssertionHandler(data =>
        {
            seen.Add(data.GetCondition());
            return SDL_AssertState.SDL_ASSERTION_IGNORE;
        });
        var answer = Report("ready"u8);
        SDL_SetAssertionHandler(null);
        var isRestored = HasDefaultHandler();

        await Assert.That((answer, string.Join(' ', seen), isRestored)).IsEqualTo((SDL_AssertState.SDL_ASSERTION_IGNORE, "ready", true));
    }

    /// <summary>The dummy driver refuses a hit test on every system, and a refused one leaves nothing behind.</summary>
    [Test]
    [RequiresVideoDummyDriver]
    [Category(AbiCategories.DummyDriver)]
    [Category(AbiCategories.SdlVideo)]
    public async Task SdlSetWindowHitTest_Should_Keep_Nothing_When_The_Driver_Refuses()
    {
        using SdlDriverScope driver = new("SDL_VIDEODRIVER", "dummy");
        using SdlSubsystemScope video = new(SDL_INIT_VIDEO);
        var window = SDL_CreateWindow("refused", 0, 0, 10, 10, default);
        var result = 0;
        var refused = Listener.Register([], listener => result = SDL_SetWindowHitTest(window, (SDL_Window _, in SDL_Point _) => listener.Answer(string.Empty)));
        SDL_DestroyWindow(window);

        await Assert.That(result).IsEqualTo(-1);
        await Assert.That(refused.IsAlive).IsFalse();
    }

    /// <summary>Windows asks a window what lies under a point, and a hidden window answers too. No headless driver of another system can be asked.</summary>
    [Test]
    [RunOn(OS.Windows)]
    [SupportedOSPlatform("windows")]
    [Category(AbiCategories.SdlVideo)]
    public async Task SdlSetWindowHitTest_Should_Keep_One_Callback_For_Each_Window_Until_It_Is_Destroyed()
    {
        using SdlDriverScope driver = new("SDL_VIDEODRIVER", "windows");
        using SdlSubsystemScope video = new(SDL_INIT_VIDEO);
        List<string> seen = [];
        List<string> messages = [];
        var (firstTitle, secondTitle) = ($"janset-{Guid.NewGuid()}", $"janset-{Guid.NewGuid()}");
        var (first, second) = (Create(firstTitle), Create(secondTitle));
        var replaced = HitTest(first, seen, "replaced");
        var kept = HitTest(first, seen, "first");
        var other = HitTest(second, seen, "second");
        SDL_SetWindowsMessageHook((_, message, _, _) => messages.Add(message == Application ? "hook" : "other"));

        var answer = Ask(firstTitle);
        _ = Ask(secondTitle);
        _ = PostMessageW(FindWindowW(null, firstTitle), Application, 0, 0);
        SDL_PumpEvents();
        SDL_SetWindowsMessageHook(null);
        _ = PostMessageW(FindWindowW(null, firstTitle), Application, 0, 0);
        SDL_PumpEvents();
        _ = SDL_SetWindowHitTest(second, null);
        _ = Ask(secondTitle);
        SDL_DestroyWindow(first);
        var isGone = (replaced.IsAlive, kept.IsAlive, other.IsAlive);
        SDL_DestroyWindow(second);

        await Assert.That(answer).IsEqualTo(Caption);
        await Assert.That(string.Join(' ', seen)).IsEqualTo("first second");
        await Assert.That(messages.Count(message => message == "hook")).IsEqualTo(1);
        await Assert.That(isGone).IsEqualTo((false, false, false));
    }

    private const uint HitTestMessage = 0x0084;
    private const uint Application = 0x8001;
    private const nint Caption = 2;

    private static SDL_Window Create(string title) =>
        SDL_CreateWindow(title, 100, 100, 200, 200, SDL_WindowFlags.SDL_WINDOW_HIDDEN | SDL_WindowFlags.SDL_WINDOW_BORDERLESS);

    private static Listener.Reference HitTest(SDL_Window window, List<string> seen, string name) =>
        Listener.Register(seen, listener => _ = SDL_SetWindowHitTest(window, (SDL_Window _, in SDL_Point _) => listener.Answer(name)));

    private static nint Ask(string title) => SendMessageW(FindWindowW(null, title), HitTestMessage, 0, 110 | (110 << 16));

    private static unsafe SDL_AssertState Report(ReadOnlySpan<byte> condition)
    {
        fixed (byte* text = condition)
        {
            SDL_AssertData data = new() { condition = text };
            var state = SDL_ReportAssertion(&data, text, text, 1);

            // SDL keeps the record in its report, and it stands on this stack.
            SDL_ResetAssertionReport();
            return state;
        }
    }

    private static unsafe bool HasCallback(in SDL_AudioSpec spec) => spec.callback.Value != null;

    private static unsafe bool HasDefaultHandler() => (nint)SDL_GetAssertionHandler(null) == (nint)SDL_GetDefaultAssertionHandler();

    [DllImport("user32", CharSet = CharSet.Unicode, ExactSpelling = true)]
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    private static extern nint FindWindowW(string? className, string title);

    [DllImport("user32", ExactSpelling = true)]
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    private static extern nint SendMessageW(nint window, uint message, nint wParam, nint lParam);

    [DllImport("user32", ExactSpelling = true)]
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    private static extern int PostMessageW(nint window, uint message, nint wParam, nint lParam);

    /// <summary>A device with a callback that only the binding holds.</summary>
    private sealed record Player(uint Device, List<string> Seen, Listener.Reference Listener)
    {
        public static SDL_AudioSpec Spec => new() { freq = 48000, format = AUDIO_F32SYS, channels = 1, samples = BufferSamples };

        public static Player Open(ManualResetEventSlim played)
        {
            List<string> seen = [];
            uint device = 0;
            var listener = AbiTests.Listener.Register(seen, listener => device = SDL_OpenAudioDevice(null, 0, Spec, out _, 0, stream =>
            {
                listener.OnStream(stream);
                played.Set();
            }));
            return new Player(device, seen, listener);
        }

        public bool Play(ManualResetEventSlim played)
        {
            played.Reset();
            SDL_PauseAudioDevice(Device, 0);
            return played.Wait(TimeSpan.FromSeconds(10));
        }
    }
}
