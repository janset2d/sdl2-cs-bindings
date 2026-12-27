using System.Runtime.InteropServices;
using Janset.SDL2.AbiTests.Infrastructure;
using Janset.SDL2.AbiTests.Infrastructure.Classification;
using Janset.SDL2.AbiTests.Infrastructure.Sdl.Scopes;
using static Janset.SDL2.SDL;

namespace Janset.SDL2.AbiTests;

/// <summary>
/// A delegate that only SDL still knows lives until SDL gives it up, and not longer. The garbage collector runs between the registration and
/// the call, and after the removal the object behind the delegate has to be gone. The mixer has <see cref="MixerCallbackTests"/>.
/// </summary>
[NotInParallel(AbiParallelKeys.SdlGlobalState)]
[Category(AbiCategories.Mechanical)]
[Category(AbiCategories.GlobalState)]
public sealed class CallbackLifetimeTests
{
    [Test]
    public async Task A_Delegate_That_Only_Native_Code_Knows_Should_Be_Collected()
    {
        var listener = Listener.Register([], listener => _ = Marshal.GetFunctionPointerForDelegate<NativeCallback>(listener.OnNative));

        await Assert.That(listener.IsAlive).IsFalse().Because("otherwise the other cases would pass without keeping anything alive");
    }

    [Test]
    [Category(AbiCategories.SdlEvents)]
    public async Task SdlAddEventWatch_Should_Keep_Each_Callback_Until_SdlDelEventWatch()
    {
        using SdlSubsystemScope events = new(SDL_INIT_EVENTS);
        List<string> seen = [];
        var twice = Listener.Register(seen, listener =>
        {
            SDL_AddEventWatch(listener.OnEvent);
            SDL_AddEventWatch(listener.OnEvent);
        });

        Push(1);
        twice.With(listener => SDL_DelEventWatch(listener.OnEvent));
        Push(2);
        twice.With(listener => SDL_DelEventWatch(listener.OnEvent));
        Push(3);

        await Assert.That(string.Join(' ', seen)).IsEqualTo("event1 event1 event2").Because("SDL counts two registrations of the same method");
        await Assert.That(twice.IsAlive).IsFalse();
    }

    /// <summary>The end of the first scope frees the watches of SDL and tells nobody, so the binding still has the first one.</summary>
    [Test]
    [Category(AbiCategories.SdlEvents)]
    public async Task SdlDelEventWatch_Should_End_The_Watch_That_Sdl_Knows_After_A_Restart()
    {
        List<string> seen = [];
        Listener listener = new(seen);

        using (new SdlSubsystemScope(SDL_INIT_EVENTS))
        {
            SDL_AddEventWatch(listener.OnEvent);
        }

        using SdlSubsystemScope events = new(SDL_INIT_EVENTS);
        Push(1);
        SDL_AddEventWatch(listener.OnEvent);
        Push(2);
        SDL_DelEventWatch(listener.OnEvent);
        Push(3);
        SDL_DelEventWatch(listener.OnEvent);

        await Assert.That(string.Join(' ', seen)).IsEqualTo("event2");
    }

    /// <summary><c>SDL_RemoveTimer(0)</c> does nothing in C. A callback calls it when it runs before the caller has the number.</summary>
    [Test]
    [Category(AbiCategories.SdlTimer)]
    public async Task A_Timer_Without_Its_Number_Should_Not_End_With_Number_Zero()
    {
        CallbackTable<SDL_TimerCallback> timers = new();
        SDL_TimerCallback callback = interval => interval;
        var entry = timers.Add(callback);

        timers.Remove(timers.NumberOf(0));
        var isKept = timers.Find(entry) == callback;
        timers.SetOwner(entry, 7);
        timers.Remove(timers.NumberOf(7));

        await Assert.That(isKept).IsTrue();
        await Assert.That(timers.Find(entry)).IsNull();
    }

    [Test]
    [Category(AbiCategories.SdlEvents)]
    public async Task SdlDelEventWatch_Should_Work_Inside_The_Callback()
    {
        using SdlSubsystemScope events = new(SDL_INIT_EVENTS);
        var calls = 0;
        SDL_EventFilter once = null!;
        once = (ref _) =>
        {
            calls++;
            SDL_DelEventWatch(once);
            return true;
        };
        SDL_AddEventWatch(once);

        Push(1);
        Push(2);

        await Assert.That(calls).IsEqualTo(1);
    }

    /// <summary>
    /// SDL is busy with the first watch when the second one goes. The removal has let the delegate go and waits for the lock of SDL, and SDL
    /// calls the second watch once more.
    /// </summary>
    [Test]
    [Category(AbiCategories.SdlEvents)]
    public async Task A_Call_After_The_Removal_Should_Find_Nothing()
    {
        using SdlSubsystemScope events = new(SDL_INIT_EVENTS);
        using ManualResetEventSlim entered = new();
        using ManualResetEventSlim release = new();
        var late = 0;
        SDL_EventFilter first = (ref _) =>
        {
            entered.Set();
            return release.Wait(TimeSpan.FromSeconds(10));
        };
        SDL_EventFilter second = (ref _) => Interlocked.Increment(ref late) > 0;
        SDL_AddEventWatch(first);
        SDL_AddEventWatch(second);

        var push = Task.Run(() => Push(1));
        var hasEntered = entered.Wait(TimeSpan.FromSeconds(10));
        Task[] removals = [Task.Run(() => SDL_DelEventWatch(second)), Task.Run(() => SDL_DelEventWatch(second))];
        // The removal that finds no entry returns at once, and it proves that the other one has taken it.
        await Task.WhenAny(removals);
        release.Set();
        await push;
        await Task.WhenAll(removals);
        SDL_DelEventWatch(first);

        await Assert.That(hasEntered).IsTrue();
        await Assert.That(late).IsEqualTo(0);
    }

    [Test]
    [Category(AbiCategories.SdlEvents)]
    public async Task SdlSetEventFilter_Should_Drop_Events_Until_Null_And_SdlFilterEvents_Should_Drop_Queued_Ones()
    {
        using SdlSubsystemScope events = new(SDL_INIT_EVENTS);
        List<string> seen = [];
        var filter = Listener.Register(seen, listener => SDL_SetEventFilter(listener.OnEvent));

        var dropped = Push(-1);
        var kept = Push(1);
        SDL_SetEventFilter(null);
        var unfiltered = Push(-2);
        SDL_FilterEvents((ref @event) => @event.user.code != 1);
        SDL_PumpEvents();
        var left = SDL_PollEvent(out var next) == 1 ? next.user.code : 0;

        await Assert.That((dropped, kept, unfiltered)).IsEqualTo((0, 1, 1));
        await Assert.That(string.Join(' ', seen)).IsEqualTo("event-1 event1");
        await Assert.That(left).IsEqualTo(-2);
        await Assert.That(filter.IsAlive).IsFalse();
    }

    [Test]
    [Category(AbiCategories.SdlTimer)]
    [Arguments(true)]
    [Arguments(false)]
    public async Task SdlAddTimer_Should_Keep_The_Callback_Until_It_Returns_Zero_Or_SdlRemoveTimer(bool endsItself)
    {
        using CountdownEvent calls = new(3);
        using ManualResetEventSlim hasAnswered = new();
        Listener.Reference listener;
        bool wasCalled;
        bool isKept;
        bool removed;

        // The end of the scope waits for the timer thread, so no call is under way behind it.
        using (new SdlSubsystemScope(SDL_INIT_TIMER))
        {
            var id = 0;
            listener = Listener.Register([], listener => id = SDL_AddTimer(200, interval => listener.OnTimer(calls, interval, endsItself)));
            wasCalled = calls.Wait(TimeSpan.FromSeconds(10));

            // One thread runs all timers, so this one comes after SDL has seen what the last call answered.
            _ = SDL_AddTimer(1, _ =>
            {
                hasAnswered.Set();
                return 0;
            });
            wasCalled &= hasAnswered.Wait(TimeSpan.FromSeconds(10));
            isKept = listener.IsAlive;
            removed = SDL_RemoveTimer(id);
        }

        await Assert.That(wasCalled).IsTrue();
        await Assert.That((isKept, removed)).IsEqualTo((!endsItself, !endsItself));
        await Assert.That(listener.IsAlive).IsFalse();
    }

    [Test]
    [Category(AbiCategories.SdlHints)]
    public async Task SdlAddHintCallback_Should_Take_A_Callback_Once_And_Keep_It_For_Its_Hint()
    {
        List<string> seen = [];
        var listener = Listener.Register(seen, listener =>
        {
            SDL_AddHintCallback("JANSET_CALLBACK", listener.OnHint);
            SDL_AddHintCallback("JANSET_CALLBACK"u8, listener.OnHint);
            SDL_AddHintCallback("JANSET_OTHER", listener.OnHint);
        });
        SDL_SetHint("JANSET_CALLBACK", "é");
        listener.With(listener => SDL_DelHintCallback("JANSET_CALLBACK"u8, listener.OnHint));
        SDL_SetHint("JANSET_CALLBACK", "unseen");
        SDL_SetHint("JANSET_OTHER", "o");
        listener.With(listener => SDL_DelHintCallback("JANSET_OTHER", listener.OnHint));

        // SDL calls a new callback once with the value that the hint has.
        await Assert.That(string.Join(' ', seen)).IsEqualTo(
            "JANSET_CALLBACK:null>null JANSET_CALLBACK:null>null JANSET_OTHER:null>null JANSET_CALLBACK:null>é JANSET_OTHER:null>o");
    }

    [Test]
    [NotInParallel]
    [Category(AbiCategories.SdlError)]
    public async Task SdlLogSetOutputFunction_Should_Keep_The_Callback_Until_Another_One()
    {
        using var restored = Infrastructure.Sdl.Callbacks.SdlLogCapture.AtEveryPriority();
        List<string> seen = [];
        var first = Listener.Register(seen, listener => SDL_LogSetOutputFunction(listener.OnLog));
        SDL_LogWarn(SDL_LogCategory.SDL_LOG_CATEGORY_ERROR, "ğ 100%");
        _ = Listener.Register(seen, listener => SDL_LogSetOutputFunction(listener.OnLog));
        var isReplaced = !first.IsAlive;
        SDL_LogError(SDL_LogCategory.SDL_LOG_CATEGORY_CUSTOM + 1, "b");
        SDL_LogSetOutputFunction(null);
        SDL_LogError(SDL_LogCategory.SDL_LOG_CATEGORY_SYSTEM, "silent");

        await Assert.That(string.Join('|', seen)).IsEqualTo("SDL_LOG_CATEGORY_ERROR SDL_LOG_PRIORITY_WARN ğ 100%|20 SDL_LOG_PRIORITY_ERROR b");
        await Assert.That(isReplaced).IsTrue();
    }

    [Test]
    public async Task A_Missing_Callback_Should_Be_Refused_Before_The_Call_And_Ignored_By_A_Removal()
    {
        await Assert.That(() => SDL_AddEventWatch(null!)).Throws<ArgumentNullException>();
        await Assert.That(() => SDL_AddTimer(1, null!)).Throws<ArgumentNullException>();
        await Assert.That(() => SDL_FilterEvents(null!)).Throws<ArgumentNullException>();
        await Assert.That(() => SDL_AddHintCallback("JANSET_CALLBACK", null!)).Throws<ArgumentNullException>();
        await Assert.That(() => SDL_AddHintCallback(null!, (_, _, _) => { })).Throws<ArgumentNullException>();
        await Assert.That(() => SDL_DelEventWatch(null!)).ThrowsNothing();
    }

    [Test]
    public async Task An_Exception_In_A_Callback_Should_End_The_Process()
    {
        var (output, error, exitCode) = await ChildProcess.RunAsync(CallbackCrash.Argument);

        await Assert.That(exitCode).IsNotEqualTo(0);
        await Assert.That(output).IsEmpty();
        await Assert.That(error).Contains("An exception left the callback of SDL_AddEventWatch.");
        await Assert.That(error).Contains("System.InvalidOperationException: from the callback");
    }

    private static int Push(int code)
    {
        SDL_Event @event = default;
        @event.type = SDL_EventType.SDL_USEREVENT;
        @event.user.code = code;
        return SDL_PushEvent(ref @event);
    }

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    private delegate void NativeCallback(int number);
}
