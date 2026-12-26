#if NETFRAMEWORK
using System.Runtime.InteropServices;

namespace Janset.SDL2.AbiTests.Infrastructure.Sdl.Callbacks;

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
internal unsafe delegate void HintChangedCallback(nint userdata, byte* name, byte* oldValue, byte* newValue);
#endif
