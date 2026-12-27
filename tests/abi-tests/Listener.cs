using System.Globalization;
using System.Runtime.CompilerServices;

namespace Janset.SDL2.AbiTests;

/// <summary>The object behind a callback. The test only has a <see cref="Reference"/> to it, so nothing but the binding can keep it alive.</summary>
internal sealed class Listener(List<string> seen)
{
    private readonly int _thread = Environment.CurrentManagedThreadId;

    /// <summary>Lets the garbage collector run behind the registration, so that the first call already needs what the binding holds.</summary>
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static Reference Register(List<string> seen, Action<Listener> register)
    {
        var reference = Create(seen, register);
        Collect();
        return reference;
    }

    public bool OnEvent(ref SDL_Event @event)
    {
        seen.Add("event" + Text(@event.user.code));
        return @event.user.code >= 0;
    }

    public void OnHint(string name, string? oldValue, string? newValue) => seen.Add($"{name}:{oldValue ?? "null"}>{newValue ?? "null"}");

    /// <summary>The output function is one for the process, and other tests log on their own threads.</summary>
    public void OnLog(SDL_LogCategory category, SDL_LogPriority priority, string message)
    {
        if (Environment.CurrentManagedThreadId == _thread)
        {
            seen.Add(string.Join(" ", category, priority, message));
        }
    }

    public void OnNative(int channel) => seen.Add("channel" + Text(channel));

    public void OnStream(ReadOnlySpan<byte> stream) => seen.Add("stream" + Text(stream.Length));

    public SDL_HitTestResult Answer(string name)
    {
        seen.Add(name);
        return SDL_HitTestResult.SDL_HITTEST_DRAGGABLE;
    }

    public void OnMusic() => seen.Add("music");

    /// <summary>A shorter interval each time. SDL can call once more after the last signal.</summary>
    public uint OnTimer(CountdownEvent calls, uint interval, bool endsItself)
    {
        if (!calls.IsSet)
        {
            calls.Signal();
        }

        seen.Add("timer");
        return calls.IsSet && endsItself ? 0 : Math.Max(interval / 4, 1);
    }

    private static string Text(int number) => number.ToString(CultureInfo.InvariantCulture);

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static Reference Create(List<string> seen, Action<Listener> register)
    {
        Listener listener = new(seen);
        register(listener);
        return new Reference(new WeakReference<Listener>(listener));
    }

    /// <summary>
    /// Allocates until the runtime has collected all generations by itself, as it does in a program. The first collection behind this call is
    /// complete when the second one begins.
    /// </summary>
    private static void Collect()
    {
        var before = GC.CollectionCount(GC.MaxGeneration);

        while (GC.CollectionCount(GC.MaxGeneration) < before + 2)
        {
            GC.KeepAlive(new byte[1_000_000]);
        }
    }

    internal sealed class Reference(WeakReference<Listener> target)
    {
        /// <summary>Whether the object survives a collection. Inlined, the answer would itself keep the object in the frame of the test on 32-bit .NET Framework.</summary>
        public bool IsAlive
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get
            {
                Collect();
                return target.TryGetTarget(out _);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void With(Action<Listener> action)
        {
            if (!target.TryGetTarget(out var listener))
            {
                throw new InvalidOperationException("The listener is gone.");
            }

            action(listener);
        }
    }
}
