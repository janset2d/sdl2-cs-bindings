#if NETFRAMEWORK
using System.Runtime.InteropServices;
using SDL2;

namespace Janset.SDL2.AbiTests.Infrastructure.Sdl.Callbacks;

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
internal unsafe delegate int EventFilterCallback(nint userdata, SDL_Event* @event);
#endif
