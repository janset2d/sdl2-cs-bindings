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

    /// <include file='../Documentation/SDL_gamecontroller.xml' path='doc/member[@name="SDL_GameControllerButtonBind"]/*'/>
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
            public int button;

            [FieldOffset(0)]
            public int axis;

            [FieldOffset(0)]
            [NativeTypeName("__AnonymousRecord_SDL_gamecontroller_L100_C9")]
            public _hat_e__Struct hat;

            [StructLayout(LayoutKind.Sequential)]
            public partial struct _hat_e__Struct
            {
                public int hat;

                public int hat_mask;
            }
        }
    }

    /// <include file='../Documentation/SDL_gamecontroller.xml' path='doc/member[@name="SDL_GameControllerAxis"]/*'/>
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

    /// <include file='../Documentation/SDL_gamecontroller.xml' path='doc/member[@name="SDL_GameControllerButton"]/*'/>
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
    public static unsafe partial class SDL
    {
        /// <include file='../Documentation/SDL_gamecontroller.xml' path='doc/member[@name="SDL_GameControllerAddMappingsFromRW"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_GameControllerAddMappingsFromRW(SDL_RWops rw, int freerw);

        /// <include file='../Documentation/SDL_gamecontroller.xml' path='doc/member[@name="SDL_GameControllerAddMapping"]/*'/>
        [LibraryImport("SDL2", EntryPoint = "SDL_GameControllerAddMapping")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_GameControllerAddMappingPtr([NativeTypeName("const char *")] byte* mappingString);

        /// <include file='../Documentation/SDL_gamecontroller.xml' path='doc/member[@name="SDL_GameControllerAddMapping(string)"]/*'/>
        [System.Runtime.CompilerServices.OverloadResolutionPriority(1)]
        public static int SDL_GameControllerAddMapping(string mappingString)
        {
            using var mappingStringText = new NativeText(mappingString ?? throw new ArgumentNullException(nameof(mappingString)), stackalloc byte[NativeText.StackSize]);
            fixed (byte* mappingStringPointer = mappingStringText)
            {
                return SDL_GameControllerAddMappingPtr(mappingStringPointer);
            }
        }

        /// <inheritdoc cref="SDL_GameControllerAddMapping(string)"/>
        public static int SDL_GameControllerAddMapping(ReadOnlySpan<byte> mappingString)
        {
            using var mappingStringText = new NativeText(mappingString, stackalloc byte[NativeText.StackSize]);
            fixed (byte* mappingStringPointer = mappingStringText)
            {
                return SDL_GameControllerAddMappingPtr(mappingStringPointer);
            }
        }

        /// <include file='../Documentation/SDL_gamecontroller.xml' path='doc/member[@name="SDL_GameControllerNumMappings"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_GameControllerNumMappings();

        /// <include file='../Documentation/SDL_gamecontroller.xml' path='doc/member[@name="SDL_GameControllerMappingForIndex"]/*'/>
        [LibraryImport("SDL2", EntryPoint = "SDL_GameControllerMappingForIndex")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("char *")]
        public static partial byte* SDL_GameControllerMappingForIndexPtr(int mapping_index);

        /// <include file='../Documentation/SDL_gamecontroller.xml' path='doc/member[@name="SDL_GameControllerMappingForIndex(int)"]/*'/>
        public static string? SDL_GameControllerMappingForIndex(int mapping_index)
        {
            var result = (nint)SDL_GameControllerMappingForIndexPtr(mapping_index);
            return result == 0 ? null : NativeText.ReadAndFree(result);
        }

        /// <include file='../Documentation/SDL_gamecontroller.xml' path='doc/member[@name="SDL_GameControllerMappingForGUID"]/*'/>
        [LibraryImport("SDL2", EntryPoint = "SDL_GameControllerMappingForGUID")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("char *")]
        public static partial byte* SDL_GameControllerMappingForGUIDPtr([NativeTypeName("SDL_JoystickGUID")] Guid guid);

        /// <include file='../Documentation/SDL_gamecontroller.xml' path='doc/member[@name="SDL_GameControllerMappingForGUID(Guid)"]/*'/>
        public static string? SDL_GameControllerMappingForGUID(Guid guid)
        {
            var result = (nint)SDL_GameControllerMappingForGUIDPtr(guid);
            return result == 0 ? null : NativeText.ReadAndFree(result);
        }

        /// <include file='../Documentation/SDL_gamecontroller.xml' path='doc/member[@name="SDL_GameControllerMapping"]/*'/>
        [LibraryImport("SDL2", EntryPoint = "SDL_GameControllerMapping")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("char *")]
        public static partial byte* SDL_GameControllerMappingPtr(SDL_GameController gamecontroller);

        /// <include file='../Documentation/SDL_gamecontroller.xml' path='doc/member[@name="SDL_GameControllerMapping(SDL_GameController)"]/*'/>
        public static string? SDL_GameControllerMapping(SDL_GameController gamecontroller)
        {
            var result = (nint)SDL_GameControllerMappingPtr(gamecontroller);
            return result == 0 ? null : NativeText.ReadAndFree(result);
        }

        /// <include file='../Documentation/SDL_gamecontroller.xml' path='doc/member[@name="SDL_IsGameController"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_bool SDL_IsGameController(int joystick_index);

        /// <include file='../Documentation/SDL_gamecontroller.xml' path='doc/member[@name="SDL_GameControllerNameForIndex"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("const char *")]
        public static partial byte* SDL_GameControllerNameForIndex(int joystick_index);

        /// <include file='../Documentation/SDL_gamecontroller.xml' path='doc/member[@name="SDL_GameControllerPathForIndex"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("const char *")]
        public static partial byte* SDL_GameControllerPathForIndex(int joystick_index);

        /// <include file='../Documentation/SDL_gamecontroller.xml' path='doc/member[@name="SDL_GameControllerTypeForIndex"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_GameControllerType SDL_GameControllerTypeForIndex(int joystick_index);

        /// <include file='../Documentation/SDL_gamecontroller.xml' path='doc/member[@name="SDL_GameControllerMappingForDeviceIndex"]/*'/>
        [LibraryImport("SDL2", EntryPoint = "SDL_GameControllerMappingForDeviceIndex")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("char *")]
        public static partial byte* SDL_GameControllerMappingForDeviceIndexPtr(int joystick_index);

        /// <include file='../Documentation/SDL_gamecontroller.xml' path='doc/member[@name="SDL_GameControllerMappingForDeviceIndex(int)"]/*'/>
        public static string? SDL_GameControllerMappingForDeviceIndex(int joystick_index)
        {
            var result = (nint)SDL_GameControllerMappingForDeviceIndexPtr(joystick_index);
            return result == 0 ? null : NativeText.ReadAndFree(result);
        }

        /// <include file='../Documentation/SDL_gamecontroller.xml' path='doc/member[@name="SDL_GameControllerOpen"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_GameController SDL_GameControllerOpen(int joystick_index);

        /// <include file='../Documentation/SDL_gamecontroller.xml' path='doc/member[@name="SDL_GameControllerFromInstanceID"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_GameController SDL_GameControllerFromInstanceID([NativeTypeName("SDL_JoystickID")] int joyid);

        /// <include file='../Documentation/SDL_gamecontroller.xml' path='doc/member[@name="SDL_GameControllerFromPlayerIndex"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_GameController SDL_GameControllerFromPlayerIndex(int player_index);

        /// <include file='../Documentation/SDL_gamecontroller.xml' path='doc/member[@name="SDL_GameControllerName"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("const char *")]
        public static partial byte* SDL_GameControllerName(SDL_GameController gamecontroller);

        /// <include file='../Documentation/SDL_gamecontroller.xml' path='doc/member[@name="SDL_GameControllerPath"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("const char *")]
        public static partial byte* SDL_GameControllerPath(SDL_GameController gamecontroller);

        /// <include file='../Documentation/SDL_gamecontroller.xml' path='doc/member[@name="SDL_GameControllerGetType"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_GameControllerType SDL_GameControllerGetType(SDL_GameController gamecontroller);

        /// <include file='../Documentation/SDL_gamecontroller.xml' path='doc/member[@name="SDL_GameControllerGetPlayerIndex"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_GameControllerGetPlayerIndex(SDL_GameController gamecontroller);

        /// <include file='../Documentation/SDL_gamecontroller.xml' path='doc/member[@name="SDL_GameControllerSetPlayerIndex"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial void SDL_GameControllerSetPlayerIndex(SDL_GameController gamecontroller, int player_index);

        /// <include file='../Documentation/SDL_gamecontroller.xml' path='doc/member[@name="SDL_GameControllerGetVendor"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("Uint16")]
        public static partial ushort SDL_GameControllerGetVendor(SDL_GameController gamecontroller);

        /// <include file='../Documentation/SDL_gamecontroller.xml' path='doc/member[@name="SDL_GameControllerGetProduct"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("Uint16")]
        public static partial ushort SDL_GameControllerGetProduct(SDL_GameController gamecontroller);

        /// <include file='../Documentation/SDL_gamecontroller.xml' path='doc/member[@name="SDL_GameControllerGetProductVersion"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("Uint16")]
        public static partial ushort SDL_GameControllerGetProductVersion(SDL_GameController gamecontroller);

        /// <include file='../Documentation/SDL_gamecontroller.xml' path='doc/member[@name="SDL_GameControllerGetFirmwareVersion"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("Uint16")]
        public static partial ushort SDL_GameControllerGetFirmwareVersion(SDL_GameController gamecontroller);

        /// <include file='../Documentation/SDL_gamecontroller.xml' path='doc/member[@name="SDL_GameControllerGetSerial"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("const char *")]
        public static partial byte* SDL_GameControllerGetSerial(SDL_GameController gamecontroller);

        /// <include file='../Documentation/SDL_gamecontroller.xml' path='doc/member[@name="SDL_GameControllerGetSteamHandle"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("Uint64")]
        public static partial ulong SDL_GameControllerGetSteamHandle(SDL_GameController gamecontroller);

        /// <include file='../Documentation/SDL_gamecontroller.xml' path='doc/member[@name="SDL_GameControllerGetAttached"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_bool SDL_GameControllerGetAttached(SDL_GameController gamecontroller);

        /// <include file='../Documentation/SDL_gamecontroller.xml' path='doc/member[@name="SDL_GameControllerGetJoystick"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_Joystick SDL_GameControllerGetJoystick(SDL_GameController gamecontroller);

        /// <include file='../Documentation/SDL_gamecontroller.xml' path='doc/member[@name="SDL_GameControllerEventState"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_GameControllerEventState(int state);

        /// <include file='../Documentation/SDL_gamecontroller.xml' path='doc/member[@name="SDL_GameControllerUpdate"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial void SDL_GameControllerUpdate();

        /// <include file='../Documentation/SDL_gamecontroller.xml' path='doc/member[@name="SDL_GameControllerGetAxisFromString"]/*'/>
        [LibraryImport("SDL2", EntryPoint = "SDL_GameControllerGetAxisFromString")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_GameControllerAxis SDL_GameControllerGetAxisFromStringPtr([NativeTypeName("const char *")] byte* str);

        /// <include file='../Documentation/SDL_gamecontroller.xml' path='doc/member[@name="SDL_GameControllerGetAxisFromString(string)"]/*'/>
        [System.Runtime.CompilerServices.OverloadResolutionPriority(1)]
        public static SDL_GameControllerAxis SDL_GameControllerGetAxisFromString(string str)
        {
            using var strText = new NativeText(str ?? throw new ArgumentNullException(nameof(str)), stackalloc byte[NativeText.StackSize]);
            fixed (byte* strPointer = strText)
            {
                return SDL_GameControllerGetAxisFromStringPtr(strPointer);
            }
        }

        /// <inheritdoc cref="SDL_GameControllerGetAxisFromString(string)"/>
        public static SDL_GameControllerAxis SDL_GameControllerGetAxisFromString(ReadOnlySpan<byte> str)
        {
            using var strText = new NativeText(str, stackalloc byte[NativeText.StackSize]);
            fixed (byte* strPointer = strText)
            {
                return SDL_GameControllerGetAxisFromStringPtr(strPointer);
            }
        }

        /// <include file='../Documentation/SDL_gamecontroller.xml' path='doc/member[@name="SDL_GameControllerGetStringForAxis"]/*'/>
        [LibraryImport("SDL2", EntryPoint = "SDL_GameControllerGetStringForAxis")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("const char *")]
        public static partial byte* SDL_GameControllerGetStringForAxisPtr(SDL_GameControllerAxis axis);

        /// <include file='../Documentation/SDL_gamecontroller.xml' path='doc/member[@name="SDL_GameControllerGetStringForAxis(SDL_GameControllerAxis)"]/*'/>
        public static string? SDL_GameControllerGetStringForAxis(SDL_GameControllerAxis axis)
        {
            var result = (nint)SDL_GameControllerGetStringForAxisPtr(axis);
            return result == 0 ? null : NativeText.Read(result);
        }

        /// <include file='../Documentation/SDL_gamecontroller.xml' path='doc/member[@name="SDL_GameControllerGetBindForAxis"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_GameControllerButtonBind SDL_GameControllerGetBindForAxis(SDL_GameController gamecontroller, SDL_GameControllerAxis axis);

        /// <include file='../Documentation/SDL_gamecontroller.xml' path='doc/member[@name="SDL_GameControllerHasAxis"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_bool SDL_GameControllerHasAxis(SDL_GameController gamecontroller, SDL_GameControllerAxis axis);

        /// <include file='../Documentation/SDL_gamecontroller.xml' path='doc/member[@name="SDL_GameControllerGetAxis"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("Sint16")]
        public static partial short SDL_GameControllerGetAxis(SDL_GameController gamecontroller, SDL_GameControllerAxis axis);

        /// <include file='../Documentation/SDL_gamecontroller.xml' path='doc/member[@name="SDL_GameControllerGetButtonFromString"]/*'/>
        [LibraryImport("SDL2", EntryPoint = "SDL_GameControllerGetButtonFromString")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_GameControllerButton SDL_GameControllerGetButtonFromStringPtr([NativeTypeName("const char *")] byte* str);

        /// <include file='../Documentation/SDL_gamecontroller.xml' path='doc/member[@name="SDL_GameControllerGetButtonFromString(string)"]/*'/>
        [System.Runtime.CompilerServices.OverloadResolutionPriority(1)]
        public static SDL_GameControllerButton SDL_GameControllerGetButtonFromString(string str)
        {
            using var strText = new NativeText(str ?? throw new ArgumentNullException(nameof(str)), stackalloc byte[NativeText.StackSize]);
            fixed (byte* strPointer = strText)
            {
                return SDL_GameControllerGetButtonFromStringPtr(strPointer);
            }
        }

        /// <inheritdoc cref="SDL_GameControllerGetButtonFromString(string)"/>
        public static SDL_GameControllerButton SDL_GameControllerGetButtonFromString(ReadOnlySpan<byte> str)
        {
            using var strText = new NativeText(str, stackalloc byte[NativeText.StackSize]);
            fixed (byte* strPointer = strText)
            {
                return SDL_GameControllerGetButtonFromStringPtr(strPointer);
            }
        }

        /// <include file='../Documentation/SDL_gamecontroller.xml' path='doc/member[@name="SDL_GameControllerGetStringForButton"]/*'/>
        [LibraryImport("SDL2", EntryPoint = "SDL_GameControllerGetStringForButton")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("const char *")]
        public static partial byte* SDL_GameControllerGetStringForButtonPtr(SDL_GameControllerButton button);

        /// <include file='../Documentation/SDL_gamecontroller.xml' path='doc/member[@name="SDL_GameControllerGetStringForButton(SDL_GameControllerButton)"]/*'/>
        public static string? SDL_GameControllerGetStringForButton(SDL_GameControllerButton button)
        {
            var result = (nint)SDL_GameControllerGetStringForButtonPtr(button);
            return result == 0 ? null : NativeText.Read(result);
        }

        /// <include file='../Documentation/SDL_gamecontroller.xml' path='doc/member[@name="SDL_GameControllerGetBindForButton"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_GameControllerButtonBind SDL_GameControllerGetBindForButton(SDL_GameController gamecontroller, SDL_GameControllerButton button);

        /// <include file='../Documentation/SDL_gamecontroller.xml' path='doc/member[@name="SDL_GameControllerHasButton"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_bool SDL_GameControllerHasButton(SDL_GameController gamecontroller, SDL_GameControllerButton button);

        /// <include file='../Documentation/SDL_gamecontroller.xml' path='doc/member[@name="SDL_GameControllerGetButton"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("Uint8")]
        public static partial byte SDL_GameControllerGetButton(SDL_GameController gamecontroller, SDL_GameControllerButton button);

        /// <include file='../Documentation/SDL_gamecontroller.xml' path='doc/member[@name="SDL_GameControllerGetNumTouchpads"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_GameControllerGetNumTouchpads(SDL_GameController gamecontroller);

        /// <include file='../Documentation/SDL_gamecontroller.xml' path='doc/member[@name="SDL_GameControllerGetNumTouchpadFingers"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_GameControllerGetNumTouchpadFingers(SDL_GameController gamecontroller, int touchpad);

        /// <include file='../Documentation/SDL_gamecontroller.xml' path='doc/member[@name="SDL_GameControllerGetTouchpadFinger"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_GameControllerGetTouchpadFinger(SDL_GameController gamecontroller, int touchpad, int finger, [NativeTypeName("Uint8 *")] byte* state, float* x, float* y, float* pressure);

        /// <include file='../Documentation/SDL_gamecontroller.xml' path='doc/member[@name="SDL_GameControllerGetTouchpadFinger(SDL_GameController, int, int, out byte, out float, out float, out float)"]/*'/>
        public static int SDL_GameControllerGetTouchpadFinger(SDL_GameController gamecontroller, int touchpad, int finger, out byte state, out float x, out float y, out float pressure)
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

        /// <include file='../Documentation/SDL_gamecontroller.xml' path='doc/member[@name="SDL_GameControllerHasSensor"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_bool SDL_GameControllerHasSensor(SDL_GameController gamecontroller, SDL_SensorType type);

        /// <include file='../Documentation/SDL_gamecontroller.xml' path='doc/member[@name="SDL_GameControllerSetSensorEnabled"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_GameControllerSetSensorEnabled(SDL_GameController gamecontroller, SDL_SensorType type, SDL_bool enabled);

        /// <include file='../Documentation/SDL_gamecontroller.xml' path='doc/member[@name="SDL_GameControllerIsSensorEnabled"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_bool SDL_GameControllerIsSensorEnabled(SDL_GameController gamecontroller, SDL_SensorType type);

        /// <include file='../Documentation/SDL_gamecontroller.xml' path='doc/member[@name="SDL_GameControllerGetSensorDataRate"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial float SDL_GameControllerGetSensorDataRate(SDL_GameController gamecontroller, SDL_SensorType type);

        /// <include file='../Documentation/SDL_gamecontroller.xml' path='doc/member[@name="SDL_GameControllerGetSensorData"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_GameControllerGetSensorData(SDL_GameController gamecontroller, SDL_SensorType type, float* data, int num_values);

        /// <include file='../Documentation/SDL_gamecontroller.xml' path='doc/member[@name="SDL_GameControllerGetSensorData(SDL_GameController, SDL_SensorType, Span{float})"]/*'/>
        public static int SDL_GameControllerGetSensorData(SDL_GameController gamecontroller, SDL_SensorType type, Span<float> data)
        {
            float dataEmpty = default;
            fixed (float* dataPointer = data)
            {
                return SDL_GameControllerGetSensorData(gamecontroller, type, dataPointer != null ? dataPointer : &dataEmpty, data.Length);
            }
        }

        /// <include file='../Documentation/SDL_gamecontroller.xml' path='doc/member[@name="SDL_GameControllerGetSensorDataWithTimestamp"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_GameControllerGetSensorDataWithTimestamp(SDL_GameController gamecontroller, SDL_SensorType type, [NativeTypeName("Uint64 *")] ulong* timestamp, float* data, int num_values);

        /// <include file='../Documentation/SDL_gamecontroller.xml' path='doc/member[@name="SDL_GameControllerGetSensorDataWithTimestamp(SDL_GameController, SDL_SensorType, out ulong, Span{float})"]/*'/>
        public static int SDL_GameControllerGetSensorDataWithTimestamp(SDL_GameController gamecontroller, SDL_SensorType type, out ulong timestamp, Span<float> data)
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

        /// <include file='../Documentation/SDL_gamecontroller.xml' path='doc/member[@name="SDL_GameControllerRumble"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_GameControllerRumble(SDL_GameController gamecontroller, [NativeTypeName("Uint16")] ushort low_frequency_rumble, [NativeTypeName("Uint16")] ushort high_frequency_rumble, [NativeTypeName("Uint32")] uint duration_ms);

        /// <include file='../Documentation/SDL_gamecontroller.xml' path='doc/member[@name="SDL_GameControllerRumbleTriggers"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_GameControllerRumbleTriggers(SDL_GameController gamecontroller, [NativeTypeName("Uint16")] ushort left_rumble, [NativeTypeName("Uint16")] ushort right_rumble, [NativeTypeName("Uint32")] uint duration_ms);

        /// <include file='../Documentation/SDL_gamecontroller.xml' path='doc/member[@name="SDL_GameControllerHasLED"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_bool SDL_GameControllerHasLED(SDL_GameController gamecontroller);

        /// <include file='../Documentation/SDL_gamecontroller.xml' path='doc/member[@name="SDL_GameControllerHasRumble"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_bool SDL_GameControllerHasRumble(SDL_GameController gamecontroller);

        /// <include file='../Documentation/SDL_gamecontroller.xml' path='doc/member[@name="SDL_GameControllerHasRumbleTriggers"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_bool SDL_GameControllerHasRumbleTriggers(SDL_GameController gamecontroller);

        /// <include file='../Documentation/SDL_gamecontroller.xml' path='doc/member[@name="SDL_GameControllerSetLED"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_GameControllerSetLED(SDL_GameController gamecontroller, [NativeTypeName("Uint8")] byte red, [NativeTypeName("Uint8")] byte green, [NativeTypeName("Uint8")] byte blue);

        /// <include file='../Documentation/SDL_gamecontroller.xml' path='doc/member[@name="SDL_GameControllerSendEffect"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_GameControllerSendEffect(SDL_GameController gamecontroller, [NativeTypeName("const void *")] nint data, int size);

        /// <include file='../Documentation/SDL_gamecontroller.xml' path='doc/member[@name="SDL_GameControllerSendEffect(SDL_GameController, ReadOnlySpan{byte})"]/*'/>
        public static int SDL_GameControllerSendEffect(SDL_GameController gamecontroller, ReadOnlySpan<byte> data)
        {
            byte dataEmpty = default;
            fixed (byte* dataPointer = data)
            {
                return SDL_GameControllerSendEffect(gamecontroller, (nint)(dataPointer != null ? dataPointer : &dataEmpty), data.Length);
            }
        }

        /// <include file='../Documentation/SDL_gamecontroller.xml' path='doc/member[@name="SDL_GameControllerClose"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial void SDL_GameControllerClose(SDL_GameController gamecontroller);

        /// <include file='../Documentation/SDL_gamecontroller.xml' path='doc/member[@name="SDL_GameControllerGetAppleSFSymbolsNameForButton"]/*'/>
        [LibraryImport("SDL2", EntryPoint = "SDL_GameControllerGetAppleSFSymbolsNameForButton")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("const char *")]
        public static partial byte* SDL_GameControllerGetAppleSFSymbolsNameForButtonPtr(SDL_GameController gamecontroller, SDL_GameControllerButton button);

        /// <include file='../Documentation/SDL_gamecontroller.xml' path='doc/member[@name="SDL_GameControllerGetAppleSFSymbolsNameForButton(SDL_GameController, SDL_GameControllerButton)"]/*'/>
        public static string? SDL_GameControllerGetAppleSFSymbolsNameForButton(SDL_GameController gamecontroller, SDL_GameControllerButton button)
        {
            var result = (nint)SDL_GameControllerGetAppleSFSymbolsNameForButtonPtr(gamecontroller, button);
            return result == 0 ? null : NativeText.Read(result);
        }

        /// <include file='../Documentation/SDL_gamecontroller.xml' path='doc/member[@name="SDL_GameControllerGetAppleSFSymbolsNameForAxis"]/*'/>
        [LibraryImport("SDL2", EntryPoint = "SDL_GameControllerGetAppleSFSymbolsNameForAxis")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("const char *")]
        public static partial byte* SDL_GameControllerGetAppleSFSymbolsNameForAxisPtr(SDL_GameController gamecontroller, SDL_GameControllerAxis axis);

        /// <include file='../Documentation/SDL_gamecontroller.xml' path='doc/member[@name="SDL_GameControllerGetAppleSFSymbolsNameForAxis(SDL_GameController, SDL_GameControllerAxis)"]/*'/>
        public static string? SDL_GameControllerGetAppleSFSymbolsNameForAxis(SDL_GameController gamecontroller, SDL_GameControllerAxis axis)
        {
            var result = (nint)SDL_GameControllerGetAppleSFSymbolsNameForAxisPtr(gamecontroller, axis);
            return result == 0 ? null : NativeText.Read(result);
        }
    }
    #nullable restore
}
