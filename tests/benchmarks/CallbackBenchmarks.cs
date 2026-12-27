using System.Runtime.InteropServices;
using BenchmarkDotNet.Attributes;
#if NET
using System.Runtime.CompilerServices;
#endif
using static Janset.SDL2.SDL;

namespace Janset.SDL2.Benchmarks;

/// <summary>
/// SDL calls back: 256 queued events go through a filter that keeps them. The raw case is the fastest that a framework has, a static method with
/// <c>[UnmanagedCallersOnly]</c> on modern .NET and a rooted delegate on .NET Framework.
/// </summary>
public class CallbackBenchmarks
{
    private const int Events = 256;

    private static readonly SDL_EventFilter Keep = static (ref _) => true;

    [GlobalSetup]
    public void Setup()
    {
        if (SDL_InitSubSystem(SDL_INIT_EVENTS) != 0)
        {
            throw new InvalidOperationException(SDL_GetError());
        }

        for (var i = 0; i < Events; i++)
        {
            SDL_Event @event = new() { type = (uint)SDL_EventType.SDL_USEREVENT };
            SDL_PushEvent(ref @event);
        }
    }

    [GlobalCleanup]
    public void Cleanup() => SDL_QuitSubSystem(SDL_INIT_EVENTS);

    [Benchmark(Baseline = true, OperationsPerInvoke = Events)]
    public void Callback_Raw()
    {
        unsafe
        {
            SDL_FilterEvents(RawKeep, 0);
        }
    }

    [Benchmark(OperationsPerInvoke = Events)]
    public void Callback_Delegate() => SDL_FilterEvents(Keep);

#if NET
    private static unsafe delegate* unmanaged[Cdecl]<nint, SDL_Event*, int> RawKeep => &OnEvent;

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    private static unsafe int OnEvent(nint userdata, SDL_Event* @event) => 1;
#else
    private static readonly unsafe NativeFilter Rooted = OnEvent;

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    private unsafe delegate int NativeFilter(nint userdata, SDL_Event* @event);

    private static unsafe delegate* unmanaged[Cdecl]<nint, SDL_Event*, int> RawKeep =>
        (delegate* unmanaged[Cdecl]<nint, SDL_Event*, int>)Marshal.GetFunctionPointerForDelegate(Rooted);

    private static unsafe int OnEvent(nint userdata, SDL_Event* @event) => 1;
#endif
}
