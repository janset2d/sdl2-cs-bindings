using System.Runtime.InteropServices;
using SDL2;
using static SDL2.SDL;

namespace Janset.SDL2.FrameworkCallbacks.Tests;

/// <summary>Function pointers as parameters and through a pointer slot, which .NET Framework marshals on its own path.</summary>
public sealed class FrameworkCallbackTests
{
    private const string LogOutputKey = "SDL.LogOutput";

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    private delegate int CompareCallback(nint left, nint right);

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    private delegate void LogOutputCallback(nint userdata, int category, int priority, nint message);

    [Before(Test)]
    public async Task LoadNativeLibrary() => await ProcessNativeLibrary.LoadAsync();

    [Test]
    public async Task SdlQsort_Should_Sort_Through_A_Typed_Cdecl_Comparer()
    {
        int[] values = [5, 3, 9, 1, 7];

        Sort(values);

        await Assert.That(string.Join(",", values)).IsEqualTo("1,3,5,7,9");
    }

    [Test]
    [NotInParallel(LogOutputKey)]
    public async Task SdlLogGetOutputFunction_Should_Return_The_Registered_Callback_Through_Its_Slot()
    {
        string? observed = null;
        LogOutputCallback log = (userdata, category, priority, message) =>
            observed = FormattableString.Invariant($"{(long)userdata}:{category}:{priority}:{Marshal.PtrToStringAnsi(message)}");
        var registered = Marshal.GetFunctionPointerForDelegate(log);
        var original = GetLogOutput();
        (nint Callback, nint Userdata) slot;

        try
        {
            SetLogOutput(registered, 42);
            slot = GetLogOutput();
            CallLogOutput(slot.Callback, slot.Userdata);
        }
        finally
        {
            SetLogOutput(original.Callback, original.Userdata);
            GC.KeepAlive(log);
        }

        await Assert.That(slot).IsEqualTo((registered, 42));
        await Assert.That(observed).IsEqualTo("42:1:3:hi");
        await Assert.That(GetLogOutput()).IsEqualTo(original);
    }

    private static unsafe void Sort(int[] values)
    {
        CompareCallback compare = static (left, right) => Marshal.ReadInt32(left).CompareTo(Marshal.ReadInt32(right));
        var pointer = (delegate* unmanaged[Cdecl]<nint, nint, int>)Marshal.GetFunctionPointerForDelegate(compare);

        fixed (int* first = values)
        {
            SDL_qsort((nint)first, (nuint)values.Length, (nuint)sizeof(int), pointer);
        }

        GC.KeepAlive(compare);
    }

    private static unsafe (nint Callback, nint Userdata) GetLogOutput()
    {
        delegate* unmanaged[Cdecl]<nint, int, SDL_LogPriority, byte*, void> callback;
        nint userdata;
        SDL_LogGetOutputFunction(&callback, &userdata);
        return ((nint)callback, userdata);
    }

    private static unsafe void SetLogOutput(nint callback, nint userdata) =>
        SDL_LogSetOutputFunction((delegate* unmanaged[Cdecl]<nint, int, SDL_LogPriority, byte*, void>)callback, userdata);

    private static unsafe void CallLogOutput(nint callback, nint userdata)
    {
        fixed (byte* message = "hi"u8)
        {
            ((delegate* unmanaged[Cdecl]<nint, int, SDL_LogPriority, byte*, void>)callback)(userdata, 1, SDL_LogPriority.SDL_LOG_PRIORITY_INFO, message);
        }
    }
}
