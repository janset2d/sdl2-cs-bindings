using System.Runtime.InteropServices;
using Janset.SDL2.AbiTests.Infrastructure.Classification;
using Janset.SDL2.AbiTests.Infrastructure.Sdl.Scopes;
using SDL2;
using static SDL2.SDL;

namespace Janset.SDL2.AbiTests.Upstream.DummyDrivers;

public sealed class VirtualJoystickAbiTests
{
#if NETFRAMEWORK
    private static readonly JoystickUpdateCallback UpdateCallback = OnUpdate;
    private static readonly JoystickRumbleCallback RumbleCallback = OnRumble;
#endif

    [Test]
    [NotInParallel(AbiParallelKeys.SdlGlobalState)]
    [Category(AbiCategories.BehaviorCoverage)]
    public async Task SDLJoystickAttachVirtualEx_Should_Call_The_Managed_Descriptor_Callbacks()
    {
        using SdlSubsystemScope subsystem = new(SDL_INIT_JOYSTICK);
        var (index, result, updates, low, high) = UpdateAndRumble();

        await Assert.That(index).IsGreaterThanOrEqualTo(0);
        await Assert.That(updates).IsGreaterThan(0);
        await Assert.That(result).IsEqualTo(0);
        await Assert.That(low).IsEqualTo((ushort)0x1234);
        await Assert.That(high).IsEqualTo((ushort)0x5678);
    }

    private static unsafe (int Index, int Result, int Updates, ushort Low, ushort High) UpdateAndRumble()
    {
        (int Updates, ushort Low, ushort High) state = default;
        SDL_VirtualJoystickDesc descriptor = new()
        {
            version = SDL_VIRTUAL_JOYSTICK_DESC_VERSION,
            type = (ushort)SDL_JoystickType.SDL_JOYSTICK_TYPE_GAMECONTROLLER,
            userdata = (nint)(&state),
        };
#if NETFRAMEWORK
        descriptor.Update = (delegate* unmanaged[Cdecl]<nint, void>)Marshal.GetFunctionPointerForDelegate(UpdateCallback);
        descriptor.Rumble = (delegate* unmanaged[Cdecl]<nint, ushort, ushort, int>)Marshal.GetFunctionPointerForDelegate(RumbleCallback);
#else
        descriptor.Update = (delegate* unmanaged[Cdecl]<nint, void>)&OnUpdate;
        descriptor.Rumble = (delegate* unmanaged[Cdecl]<nint, ushort, ushort, int>)&OnRumble;
#endif
        int index = SDL_JoystickAttachVirtualEx(&descriptor);

        if (index < 0)
        {
            return (index, -1, 0, 0, 0);
        }

        SDL_Joystick joystick = SDL_JoystickOpen(index);

        try
        {
            state.Updates = 0;
            SDL_JoystickUpdate();
            int result = joystick.IsNull ? -1 : SDL_JoystickRumble(joystick, 0x1234, 0x5678, 100);
            return (index, result, state.Updates, state.Low, state.High);
        }
        finally
        {
            SDL_JoystickClose(joystick);
            _ = SDL_JoystickDetachVirtual(index);
        }
    }

#if NETFRAMEWORK
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    private delegate void JoystickUpdateCallback(nint userdata);

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    private delegate int JoystickRumbleCallback(nint userdata, ushort low, ushort high);
#else
    [UnmanagedCallersOnly(CallConvs = [typeof(System.Runtime.CompilerServices.CallConvCdecl)])]
#endif
    private static unsafe void OnUpdate(nint userdata) => (((int Updates, ushort Low, ushort High)*)userdata)->Updates++;

#if !NETFRAMEWORK
    [UnmanagedCallersOnly(CallConvs = [typeof(System.Runtime.CompilerServices.CallConvCdecl)])]
#endif
    private static unsafe int OnRumble(nint userdata, ushort low, ushort high)
    {
        var state = ((int Updates, ushort Low, ushort High)*)userdata;
        (state->Low, state->High) = (low, high);
        return 0;
    }
}
