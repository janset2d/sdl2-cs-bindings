#if !NETFRAMEWORK
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using SDL2;

namespace Janset.SDL2.AbiTests.Infrastructure.Sdl.Callbacks;

internal sealed unsafe partial class SdlLogCapture
{
    private static delegate* unmanaged[Cdecl]<nint, int, SDL_LogPriority, byte*, void> Callback => &LogCallback;

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    private static void LogCallback(nint userdata, int category, SDL_LogPriority priority, byte* message)
        => CaptureEntry(userdata, category, priority, message);
}
#endif
