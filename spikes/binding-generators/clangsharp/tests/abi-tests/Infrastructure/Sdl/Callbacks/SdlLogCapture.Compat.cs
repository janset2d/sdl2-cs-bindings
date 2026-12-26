#if NETFRAMEWORK
using System.Runtime.InteropServices;
using SDL2;

namespace Janset.SDL2.AbiTests.Infrastructure.Sdl.Callbacks;

internal sealed unsafe partial class SdlLogCapture
{
    /// <summary>Static, because the delegate has to outlive every call that SDL can still make.</summary>
    private static readonly LogOutputCallback RootedCallback = CaptureEntry;

    private static delegate* unmanaged[Cdecl]<nint, int, SDL_LogPriority, byte*, void> Callback =>
        (delegate* unmanaged[Cdecl]<nint, int, SDL_LogPriority, byte*, void>)Marshal.GetFunctionPointerForDelegate(RootedCallback);
}
#endif
