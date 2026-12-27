using System;
using System.Runtime.InteropServices;
using System.Runtime.CompilerServices;

namespace Janset.SDL2
{

    public enum SDL_GameControllerType : int
    {
        SDL_CONTROLLER_TYPE_UNKNOWN = 0,
        SDL_CONTROLLER_TYPE_XBOX360,
        SDL_CONTROLLER_TYPE_XBOXONE,
        SDL_CONTROLLER_TYPE_PS3,
        SDL_CONTROLLER_TYPE_PS4,
        SDL_CONTROLLER_TYPE_NINTENDO_SWITCH_PRO,
        SDL_CONTROLLER_TYPE_VIRTUAL,
        SDL_CONTROLLER_TYPE_PS5,
        SDL_CONTROLLER_TYPE_AMAZON_LUNA,
        SDL_CONTROLLER_TYPE_GOOGLE_STADIA,
        SDL_CONTROLLER_TYPE_NVIDIA_SHIELD,
        SDL_CONTROLLER_TYPE_NINTENDO_SWITCH_JOYCON_LEFT,
        SDL_CONTROLLER_TYPE_NINTENDO_SWITCH_JOYCON_RIGHT,
        SDL_CONTROLLER_TYPE_NINTENDO_SWITCH_JOYCON_PAIR,
        SDL_CONTROLLER_TYPE_MAX,
    }

    public enum SDL_GameControllerBindType : int
    {
        SDL_CONTROLLER_BINDTYPE_NONE = 0,
        SDL_CONTROLLER_BINDTYPE_BUTTON,
        SDL_CONTROLLER_BINDTYPE_AXIS,
        SDL_CONTROLLER_BINDTYPE_HAT,
    }

    [StructLayout(LayoutKind.Sequential)]
    public partial struct SDL_GameControllerButtonBind
    {
        public SDL_GameControllerBindType bindType;

        [NativeTypeName("__AnonymousRecord_SDL_gamecontroller_L96_C5")]
        public _value_e__Union value;

        [StructLayout(LayoutKind.Explicit)]
        public partial struct _value_e__Union
        {
            [FieldOffset(0)]
            public safe int button;

            [FieldOffset(0)]
            public safe int axis;

            [FieldOffset(0)]
            [NativeTypeName("__AnonymousRecord_SDL_gamecontroller_L100_C9")]
            public safe _hat_e__Struct hat;

            [StructLayout(LayoutKind.Sequential)]
            public partial struct _hat_e__Struct
            {
                public int hat;

                public int hat_mask;
            }
        }
    }

    public enum SDL_GameControllerAxis : int
    {
        SDL_CONTROLLER_AXIS_INVALID = -1,
        SDL_CONTROLLER_AXIS_LEFTX,
        SDL_CONTROLLER_AXIS_LEFTY,
        SDL_CONTROLLER_AXIS_RIGHTX,
        SDL_CONTROLLER_AXIS_RIGHTY,
        SDL_CONTROLLER_AXIS_TRIGGERLEFT,
        SDL_CONTROLLER_AXIS_TRIGGERRIGHT,
        SDL_CONTROLLER_AXIS_MAX,
    }

    public enum SDL_GameControllerButton : int
    {
        SDL_CONTROLLER_BUTTON_INVALID = -1,
        SDL_CONTROLLER_BUTTON_A,
        SDL_CONTROLLER_BUTTON_B,
        SDL_CONTROLLER_BUTTON_X,
        SDL_CONTROLLER_BUTTON_Y,
        SDL_CONTROLLER_BUTTON_BACK,
        SDL_CONTROLLER_BUTTON_GUIDE,
        SDL_CONTROLLER_BUTTON_START,
        SDL_CONTROLLER_BUTTON_LEFTSTICK,
        SDL_CONTROLLER_BUTTON_RIGHTSTICK,
        SDL_CONTROLLER_BUTTON_LEFTSHOULDER,
        SDL_CONTROLLER_BUTTON_RIGHTSHOULDER,
        SDL_CONTROLLER_BUTTON_DPAD_UP,
        SDL_CONTROLLER_BUTTON_DPAD_DOWN,
        SDL_CONTROLLER_BUTTON_DPAD_LEFT,
        SDL_CONTROLLER_BUTTON_DPAD_RIGHT,
        SDL_CONTROLLER_BUTTON_MISC1,
        SDL_CONTROLLER_BUTTON_PADDLE1,
        SDL_CONTROLLER_BUTTON_PADDLE2,
        SDL_CONTROLLER_BUTTON_PADDLE3,
        SDL_CONTROLLER_BUTTON_PADDLE4,
        SDL_CONTROLLER_BUTTON_TOUCHPAD,
        SDL_CONTROLLER_BUTTON_MAX,
    }

    #nullable enable
    public static partial class SDL
    {
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static unsafe partial int SDL_GameControllerAddMappingsFromRW(SDL_RWops rw, int freerw);

        [LibraryImport("SDL2", EntryPoint = "SDL_GameControllerAddMapping")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static unsafe partial int SDL_GameControllerAddMappingPtr([NativeTypeName("const char *")] byte* mappingString);

        [System.Runtime.CompilerServices.OverloadResolutionPriority(1)]
        public static int SDL_GameControllerAddMapping(string mappingString)
        {
            unsafe
            {
                using var mappingStringText = new NativeText(mappingString ?? throw new ArgumentNullException(nameof(mappingString)), stackalloc byte[NativeText.StackSize]);
                fixed (byte* mappingStringPointer = mappingStringText)
                {
                    return SDL_GameControllerAddMappingPtr(mappingStringPointer);
                }
            }
        }

        public static int SDL_GameControllerAddMapping(ReadOnlySpan<byte> mappingString)
        {
            unsafe
            {
                using var mappingStringText = new NativeText(mappingString, stackalloc byte[NativeText.StackSize]);
                fixed (byte* mappingStringPointer = mappingStringText)
                {
                    return SDL_GameControllerAddMappingPtr(mappingStringPointer);
                }
            }
        }

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial int SDL_GameControllerNumMappings();

        [LibraryImport("SDL2", EntryPoint = "SDL_GameControllerMappingForIndex")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("char *")]
        public static safe partial byte* SDL_GameControllerMappingForIndexPtr(int mapping_index);

        public static string? SDL_GameControllerMappingForIndex(int mapping_index)
        {
            unsafe
            {
                var result = (nint)SDL_GameControllerMappingForIndexPtr(mapping_index);
                return result == 0 ? null : NativeText.ReadAndFree(result);
            }
        }

        [LibraryImport("SDL2", EntryPoint = "SDL_GameControllerMappingForGUID")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("char *")]
        public static safe partial byte* SDL_GameControllerMappingForGUIDPtr([NativeTypeName("SDL_JoystickGUID")] Guid guid);

        public static string? SDL_GameControllerMappingForGUID(Guid guid)
        {
            unsafe
            {
                var result = (nint)SDL_GameControllerMappingForGUIDPtr(guid);
                return result == 0 ? null : NativeText.ReadAndFree(result);
            }
        }

        [LibraryImport("SDL2", EntryPoint = "SDL_GameControllerMapping")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("char *")]
        public static safe partial byte* SDL_GameControllerMappingPtr(SDL_GameController gamecontroller);

        public static string? SDL_GameControllerMapping(SDL_GameController gamecontroller)
        {
            unsafe
            {
                var result = (nint)SDL_GameControllerMappingPtr(gamecontroller);
                return result == 0 ? null : NativeText.ReadAndFree(result);
            }
        }

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial SDL_bool SDL_IsGameController(int joystick_index);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("const char *")]
        public static safe partial byte* SDL_GameControllerNameForIndex(int joystick_index);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("const char *")]
        public static safe partial byte* SDL_GameControllerPathForIndex(int joystick_index);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial SDL_GameControllerType SDL_GameControllerTypeForIndex(int joystick_index);

        [LibraryImport("SDL2", EntryPoint = "SDL_GameControllerMappingForDeviceIndex")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("char *")]
        public static safe partial byte* SDL_GameControllerMappingForDeviceIndexPtr(int joystick_index);

        public static string? SDL_GameControllerMappingForDeviceIndex(int joystick_index)
        {
            unsafe
            {
                var result = (nint)SDL_GameControllerMappingForDeviceIndexPtr(joystick_index);
                return result == 0 ? null : NativeText.ReadAndFree(result);
            }
        }

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial SDL_GameController SDL_GameControllerOpen(int joystick_index);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial SDL_GameController SDL_GameControllerFromInstanceID([NativeTypeName("SDL_JoystickID")] int joyid);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial SDL_GameController SDL_GameControllerFromPlayerIndex(int player_index);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("const char *")]
        public static safe partial byte* SDL_GameControllerName(SDL_GameController gamecontroller);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("const char *")]
        public static safe partial byte* SDL_GameControllerPath(SDL_GameController gamecontroller);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial SDL_GameControllerType SDL_GameControllerGetType(SDL_GameController gamecontroller);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial int SDL_GameControllerGetPlayerIndex(SDL_GameController gamecontroller);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial void SDL_GameControllerSetPlayerIndex(SDL_GameController gamecontroller, int player_index);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("Uint16")]
        public static safe partial ushort SDL_GameControllerGetVendor(SDL_GameController gamecontroller);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("Uint16")]
        public static safe partial ushort SDL_GameControllerGetProduct(SDL_GameController gamecontroller);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("Uint16")]
        public static safe partial ushort SDL_GameControllerGetProductVersion(SDL_GameController gamecontroller);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("Uint16")]
        public static safe partial ushort SDL_GameControllerGetFirmwareVersion(SDL_GameController gamecontroller);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("const char *")]
        public static safe partial byte* SDL_GameControllerGetSerial(SDL_GameController gamecontroller);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("Uint64")]
        public static safe partial ulong SDL_GameControllerGetSteamHandle(SDL_GameController gamecontroller);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial SDL_bool SDL_GameControllerGetAttached(SDL_GameController gamecontroller);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial SDL_Joystick SDL_GameControllerGetJoystick(SDL_GameController gamecontroller);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial int SDL_GameControllerEventState(int state);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial void SDL_GameControllerUpdate();

        [LibraryImport("SDL2", EntryPoint = "SDL_GameControllerGetAxisFromString")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static unsafe partial SDL_GameControllerAxis SDL_GameControllerGetAxisFromStringPtr([NativeTypeName("const char *")] byte* str);

        [System.Runtime.CompilerServices.OverloadResolutionPriority(1)]
        public static SDL_GameControllerAxis SDL_GameControllerGetAxisFromString(string str)
        {
            unsafe
            {
                using var strText = new NativeText(str ?? throw new ArgumentNullException(nameof(str)), stackalloc byte[NativeText.StackSize]);
                fixed (byte* strPointer = strText)
                {
                    return SDL_GameControllerGetAxisFromStringPtr(strPointer);
                }
            }
        }

        public static SDL_GameControllerAxis SDL_GameControllerGetAxisFromString(ReadOnlySpan<byte> str)
        {
            unsafe
            {
                using var strText = new NativeText(str, stackalloc byte[NativeText.StackSize]);
                fixed (byte* strPointer = strText)
                {
                    return SDL_GameControllerGetAxisFromStringPtr(strPointer);
                }
            }
        }

        [LibraryImport("SDL2", EntryPoint = "SDL_GameControllerGetStringForAxis")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("const char *")]
        public static safe partial byte* SDL_GameControllerGetStringForAxisPtr(SDL_GameControllerAxis axis);

        public static string? SDL_GameControllerGetStringForAxis(SDL_GameControllerAxis axis)
        {
            unsafe
            {
                var result = (nint)SDL_GameControllerGetStringForAxisPtr(axis);
                return result == 0 ? null : NativeText.Read(result);
            }
        }

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial SDL_GameControllerButtonBind SDL_GameControllerGetBindForAxis(SDL_GameController gamecontroller, SDL_GameControllerAxis axis);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial SDL_bool SDL_GameControllerHasAxis(SDL_GameController gamecontroller, SDL_GameControllerAxis axis);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("Sint16")]
        public static safe partial short SDL_GameControllerGetAxis(SDL_GameController gamecontroller, SDL_GameControllerAxis axis);

        [LibraryImport("SDL2", EntryPoint = "SDL_GameControllerGetButtonFromString")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static unsafe partial SDL_GameControllerButton SDL_GameControllerGetButtonFromStringPtr([NativeTypeName("const char *")] byte* str);

        [System.Runtime.CompilerServices.OverloadResolutionPriority(1)]
        public static SDL_GameControllerButton SDL_GameControllerGetButtonFromString(string str)
        {
            unsafe
            {
                using var strText = new NativeText(str ?? throw new ArgumentNullException(nameof(str)), stackalloc byte[NativeText.StackSize]);
                fixed (byte* strPointer = strText)
                {
                    return SDL_GameControllerGetButtonFromStringPtr(strPointer);
                }
            }
        }

        public static SDL_GameControllerButton SDL_GameControllerGetButtonFromString(ReadOnlySpan<byte> str)
        {
            unsafe
            {
                using var strText = new NativeText(str, stackalloc byte[NativeText.StackSize]);
                fixed (byte* strPointer = strText)
                {
                    return SDL_GameControllerGetButtonFromStringPtr(strPointer);
                }
            }
        }

        [LibraryImport("SDL2", EntryPoint = "SDL_GameControllerGetStringForButton")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("const char *")]
        public static safe partial byte* SDL_GameControllerGetStringForButtonPtr(SDL_GameControllerButton button);

        public static string? SDL_GameControllerGetStringForButton(SDL_GameControllerButton button)
        {
            unsafe
            {
                var result = (nint)SDL_GameControllerGetStringForButtonPtr(button);
                return result == 0 ? null : NativeText.Read(result);
            }
        }

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial SDL_GameControllerButtonBind SDL_GameControllerGetBindForButton(SDL_GameController gamecontroller, SDL_GameControllerButton button);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial SDL_bool SDL_GameControllerHasButton(SDL_GameController gamecontroller, SDL_GameControllerButton button);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("Uint8")]
        public static safe partial byte SDL_GameControllerGetButton(SDL_GameController gamecontroller, SDL_GameControllerButton button);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial int SDL_GameControllerGetNumTouchpads(SDL_GameController gamecontroller);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial int SDL_GameControllerGetNumTouchpadFingers(SDL_GameController gamecontroller, int touchpad);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static unsafe partial int SDL_GameControllerGetTouchpadFinger(SDL_GameController gamecontroller, int touchpad, int finger, [NativeTypeName("Uint8 *")] byte* state, float* x, float* y, float* pressure);

        public static int SDL_GameControllerGetTouchpadFinger(SDL_GameController gamecontroller, int touchpad, int finger, out byte state, out float x, out float y, out float pressure)
        {
            unsafe
            {
                byte stateValue = default;
                float xValue = default;
                float yValue = default;
                float pressureValue = default;
                var result = SDL_GameControllerGetTouchpadFinger(gamecontroller, touchpad, finger, &stateValue, &xValue, &yValue, &pressureValue);
                state = stateValue;
                x = xValue;
                y = yValue;
                pressure = pressureValue;
                return result;
            }
        }

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial SDL_bool SDL_GameControllerHasSensor(SDL_GameController gamecontroller, SDL_SensorType type);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial int SDL_GameControllerSetSensorEnabled(SDL_GameController gamecontroller, SDL_SensorType type, SDL_bool enabled);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial SDL_bool SDL_GameControllerIsSensorEnabled(SDL_GameController gamecontroller, SDL_SensorType type);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial float SDL_GameControllerGetSensorDataRate(SDL_GameController gamecontroller, SDL_SensorType type);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static unsafe partial int SDL_GameControllerGetSensorData(SDL_GameController gamecontroller, SDL_SensorType type, float* data, int num_values);

        public static int SDL_GameControllerGetSensorData(SDL_GameController gamecontroller, SDL_SensorType type, Span<float> data)
        {
            unsafe
            {
                float dataEmpty = default;
                fixed (float* dataPointer = data)
                {
                    return SDL_GameControllerGetSensorData(gamecontroller, type, dataPointer != null ? dataPointer : &dataEmpty, data.Length);
                }
            }
        }

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static unsafe partial int SDL_GameControllerGetSensorDataWithTimestamp(SDL_GameController gamecontroller, SDL_SensorType type, [NativeTypeName("Uint64 *")] ulong* timestamp, float* data, int num_values);

        public static int SDL_GameControllerGetSensorDataWithTimestamp(SDL_GameController gamecontroller, SDL_SensorType type, out ulong timestamp, Span<float> data)
        {
            unsafe
            {
                ulong timestampValue = default;
                float dataEmpty = default;
                fixed (float* dataPointer = data)
                {
                    var result = SDL_GameControllerGetSensorDataWithTimestamp(gamecontroller, type, &timestampValue, dataPointer != null ? dataPointer : &dataEmpty, data.Length);
                    timestamp = timestampValue;
                    return result;
                }
            }
        }

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial int SDL_GameControllerRumble(SDL_GameController gamecontroller, [NativeTypeName("Uint16")] ushort low_frequency_rumble, [NativeTypeName("Uint16")] ushort high_frequency_rumble, [NativeTypeName("Uint32")] uint duration_ms);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial int SDL_GameControllerRumbleTriggers(SDL_GameController gamecontroller, [NativeTypeName("Uint16")] ushort left_rumble, [NativeTypeName("Uint16")] ushort right_rumble, [NativeTypeName("Uint32")] uint duration_ms);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial SDL_bool SDL_GameControllerHasLED(SDL_GameController gamecontroller);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial SDL_bool SDL_GameControllerHasRumble(SDL_GameController gamecontroller);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial SDL_bool SDL_GameControllerHasRumbleTriggers(SDL_GameController gamecontroller);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial int SDL_GameControllerSetLED(SDL_GameController gamecontroller, [NativeTypeName("Uint8")] byte red, [NativeTypeName("Uint8")] byte green, [NativeTypeName("Uint8")] byte blue);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static unsafe partial int SDL_GameControllerSendEffect(SDL_GameController gamecontroller, [NativeTypeName("const void *")] nint data, int size);

        public static int SDL_GameControllerSendEffect(SDL_GameController gamecontroller, ReadOnlySpan<byte> data)
        {
            unsafe
            {
                byte dataEmpty = default;
                fixed (byte* dataPointer = data)
                {
                    return SDL_GameControllerSendEffect(gamecontroller, (nint)(dataPointer != null ? dataPointer : &dataEmpty), data.Length);
                }
            }
        }

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static unsafe partial void SDL_GameControllerClose(SDL_GameController gamecontroller);

        [LibraryImport("SDL2", EntryPoint = "SDL_GameControllerGetAppleSFSymbolsNameForButton")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("const char *")]
        public static safe partial byte* SDL_GameControllerGetAppleSFSymbolsNameForButtonPtr(SDL_GameController gamecontroller, SDL_GameControllerButton button);

        public static string? SDL_GameControllerGetAppleSFSymbolsNameForButton(SDL_GameController gamecontroller, SDL_GameControllerButton button)
        {
            unsafe
            {
                var result = (nint)SDL_GameControllerGetAppleSFSymbolsNameForButtonPtr(gamecontroller, button);
                return result == 0 ? null : NativeText.Read(result);
            }
        }

        [LibraryImport("SDL2", EntryPoint = "SDL_GameControllerGetAppleSFSymbolsNameForAxis")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("const char *")]
        public static safe partial byte* SDL_GameControllerGetAppleSFSymbolsNameForAxisPtr(SDL_GameController gamecontroller, SDL_GameControllerAxis axis);

        public static string? SDL_GameControllerGetAppleSFSymbolsNameForAxis(SDL_GameController gamecontroller, SDL_GameControllerAxis axis)
        {
            unsafe
            {
                var result = (nint)SDL_GameControllerGetAppleSFSymbolsNameForAxisPtr(gamecontroller, axis);
                return result == 0 ? null : NativeText.Read(result);
            }
        }
    }
    #nullable restore
}
