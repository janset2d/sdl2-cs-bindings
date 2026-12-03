#if NETFRAMEWORK
using System.Runtime.InteropServices;
using SDL2;

namespace Janset.SDL2.AbiTests.Infrastructure.Sdl.Callbacks;

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
internal unsafe delegate void LogOutputCallback(nint userdata, int category, SDL_LogPriority priority, byte* message);
#endif
