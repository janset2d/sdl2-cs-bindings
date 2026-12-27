using System.Globalization;
using Janset.SDL2.AbiTests.Infrastructure.Classification;
using Janset.SDL2.AbiTests.Infrastructure.Sdl.Requirements;
using Janset.SDL2.AbiTests.Infrastructure.Sdl.Scopes;
using TUnit.Assertions.Enums;
using static Janset.SDL2.SDL;

namespace Janset.SDL2.AbiTests;

/// <summary>An event loop as a program writes it. No member of this class is unsafe, and none casts.</summary>
[NotInParallel(AbiParallelKeys.SdlGlobalState)]
public sealed class EventEnumAbiTests
{
    /// <summary>A number of our own is a constant of the enum, so it can stand in a <c>case</c>.</summary>
    private const SDL_EventType Scored = SDL_EventType.SDL_USEREVENT + 0x100;

    /// <summary>The second one is the highest bit of the two bytes that C has for them.</summary>
    private const SDL_Keymod Modifiers = SDL_Keymod.KMOD_LCTRL | SDL_Keymod.KMOD_SCROLL;

    [Test]
    [RequiresVideoDummyDriver]
    [Category(AbiCategories.Mechanical)]
    [Category(AbiCategories.DummyDriver)]
    [Category(AbiCategories.SdlEvents)]
    public async Task Events_Of_SDL_Should_Say_What_Happened_As_Enums()
    {
        using SdlDriverScope videoDriver = new("SDL_VIDEODRIVER", "dummy");
        using SdlDriverScope withoutFocus = new("SDL_JOYSTICK_ALLOW_BACKGROUND_EVENTS", "1");
        using SdlSubsystemScope subsystems = new(SDL_INIT_VIDEO | SDL_INIT_GAMECONTROLLER);
        var window = SDL_CreateWindow("events", 0, 0, 64, 64, SDL_WindowFlags.SDL_WINDOW_HIDDEN);
        var device = SDL_JoystickAttachVirtualEx(new SDL_VirtualJoystickDesc
        {
            version = SDL_VIRTUAL_JOYSTICK_DESC_VERSION,
            type = SDL_JoystickType.SDL_JOYSTICK_TYPE_GAMECONTROLLER,
            naxes = 6,
            nbuttons = 15,
        });
        var controller = SDL_GameControllerOpen(device);
        var joystick = SDL_GameControllerGetJoystick(controller);
        _ = Pump();

        SDL_SetWindowSize(window, 80, 90);
        _ = SDL_JoystickSetVirtualButton(joystick, 1, 1);
        _ = SDL_JoystickSetVirtualAxis(joystick, 2, 1234);
        SDL_GameControllerUpdate();
        var seen = Pump();
        var type = SDL_JoystickGetType(joystick);
        SDL_GameControllerClose(controller);
        _ = SDL_JoystickDetachVirtual(device);
        SDL_DestroyWindow(window);

        await Assert.That(seen).IsEquivalentTo(["button SDL_CONTROLLER_BUTTON_B", "right stick 1234", "size 80"], CollectionOrdering.Matching);
        await Assert.That(type).IsEqualTo(SDL_JoystickType.SDL_JOYSTICK_TYPE_GAMECONTROLLER);
    }

    [Test]
    [Category(AbiCategories.Mechanical)]
    [Category(AbiCategories.SdlEvents)]
    public async Task Numbers_Without_An_Enumerator_Should_Come_Back_Unchanged()
    {
        using SdlSubsystemScope events = new(SDL_INIT_EVENTS);
        SDL_FlushEvents(SDL_EventType.SDL_FIRSTEVENT, SDL_EventType.SDL_LASTEVENT);
        var key = new SDL_Event { type = SDL_EventType.SDL_KEYDOWN };
        key.key.keysym.mod = Modifiers;
        var own = new SDL_Event { user = new SDL_UserEvent { type = Scored, code = 7 } };
        SDL_PushEvent(ref key);
        SDL_PushEvent(ref own);

        await Assert.That(Pump()).IsEquivalentTo(["key with both modifiers", "scored 7"], CollectionOrdering.Matching);
        await Assert.That(SDL_RegisterEvents(100_000)).IsEqualTo((SDL_EventType)(-1)).Because("C gives (Uint32)-1 when no number is left");
    }

    private static List<string> Pump()
    {
        List<string> seen = [];

        while (SDL_PollEvent(out var e) != 0)
        {
            switch (e.type)
            {
                case SDL_EventType.SDL_WINDOWEVENT when e.window.@event == SDL_WindowEventID.SDL_WINDOWEVENT_SIZE_CHANGED:
                    seen.Add("size " + e.window.data1.ToString(CultureInfo.InvariantCulture));
                    break;
                case SDL_EventType.SDL_CONTROLLERBUTTONDOWN:
                    seen.Add($"button {e.cbutton.button}");
                    break;
                case SDL_EventType.SDL_CONTROLLERAXISMOTION when e.caxis.axis == SDL_GameControllerAxis.SDL_CONTROLLER_AXIS_RIGHTX:
                    seen.Add("right stick " + e.caxis.value.ToString(CultureInfo.InvariantCulture));
                    break;
                case SDL_EventType.SDL_KEYDOWN when e.key.keysym.mod == Modifiers:
                    seen.Add("key with both modifiers");
                    break;
                case Scored:
                    seen.Add("scored " + e.user.code.ToString(CultureInfo.InvariantCulture));
                    break;
            }
        }

        seen.Sort(StringComparer.Ordinal);
        return seen;
    }
}
