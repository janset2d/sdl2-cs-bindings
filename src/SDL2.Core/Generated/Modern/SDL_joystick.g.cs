using System;
using System.Runtime.InteropServices;
using System.Runtime.CompilerServices;

namespace Janset.SDL2
{
    [StructLayout(LayoutKind.Sequential)]
    public readonly partial struct SDL_VirtualJoystickDesc_Rumble
    {
        private readonly void* _value;

        public unsafe SDL_VirtualJoystickDesc_Rumble(delegate* unmanaged[Cdecl]<nint, ushort, ushort, int> value)
        {
            unsafe
            {
                _value = value;
            }
        }

        public delegate* unmanaged[Cdecl]<nint, ushort, ushort, int> Value
        {
            get
            {
                unsafe
                {
                    return (delegate* unmanaged[Cdecl]<nint, ushort, ushort, int>)_value;
                }
            }
        }

        public static unsafe implicit operator SDL_VirtualJoystickDesc_Rumble(delegate* unmanaged[Cdecl]<nint, ushort, ushort, int> value)
        {
            unsafe
            {
                return new SDL_VirtualJoystickDesc_Rumble(value);
            }
        }

        public static implicit operator delegate* unmanaged[Cdecl]<nint, ushort, ushort, int>(SDL_VirtualJoystickDesc_Rumble value)
        {
            unsafe
            {
                return value.Value;
            }
        }
    }

    [StructLayout(LayoutKind.Sequential)]
    public readonly partial struct SDL_VirtualJoystickDesc_RumbleTriggers
    {
        private readonly void* _value;

        public unsafe SDL_VirtualJoystickDesc_RumbleTriggers(delegate* unmanaged[Cdecl]<nint, ushort, ushort, int> value)
        {
            unsafe
            {
                _value = value;
            }
        }

        public delegate* unmanaged[Cdecl]<nint, ushort, ushort, int> Value
        {
            get
            {
                unsafe
                {
                    return (delegate* unmanaged[Cdecl]<nint, ushort, ushort, int>)_value;
                }
            }
        }

        public static unsafe implicit operator SDL_VirtualJoystickDesc_RumbleTriggers(delegate* unmanaged[Cdecl]<nint, ushort, ushort, int> value)
        {
            unsafe
            {
                return new SDL_VirtualJoystickDesc_RumbleTriggers(value);
            }
        }

        public static implicit operator delegate* unmanaged[Cdecl]<nint, ushort, ushort, int>(SDL_VirtualJoystickDesc_RumbleTriggers value)
        {
            unsafe
            {
                return value.Value;
            }
        }
    }

    [StructLayout(LayoutKind.Sequential)]
    public readonly partial struct SDL_VirtualJoystickDesc_SendEffect
    {
        private readonly void* _value;

        public unsafe SDL_VirtualJoystickDesc_SendEffect(delegate* unmanaged[Cdecl]<nint, nint, int, int> value)
        {
            unsafe
            {
                _value = value;
            }
        }

        public delegate* unmanaged[Cdecl]<nint, nint, int, int> Value
        {
            get
            {
                unsafe
                {
                    return (delegate* unmanaged[Cdecl]<nint, nint, int, int>)_value;
                }
            }
        }

        public static unsafe implicit operator SDL_VirtualJoystickDesc_SendEffect(delegate* unmanaged[Cdecl]<nint, nint, int, int> value)
        {
            unsafe
            {
                return new SDL_VirtualJoystickDesc_SendEffect(value);
            }
        }

        public static implicit operator delegate* unmanaged[Cdecl]<nint, nint, int, int>(SDL_VirtualJoystickDesc_SendEffect value)
        {
            unsafe
            {
                return value.Value;
            }
        }
    }

    [StructLayout(LayoutKind.Sequential)]
    public readonly partial struct SDL_VirtualJoystickDesc_SetLED
    {
        private readonly void* _value;

        public unsafe SDL_VirtualJoystickDesc_SetLED(delegate* unmanaged[Cdecl]<nint, byte, byte, byte, int> value)
        {
            unsafe
            {
                _value = value;
            }
        }

        public delegate* unmanaged[Cdecl]<nint, byte, byte, byte, int> Value
        {
            get
            {
                unsafe
                {
                    return (delegate* unmanaged[Cdecl]<nint, byte, byte, byte, int>)_value;
                }
            }
        }

        public static unsafe implicit operator SDL_VirtualJoystickDesc_SetLED(delegate* unmanaged[Cdecl]<nint, byte, byte, byte, int> value)
        {
            unsafe
            {
                return new SDL_VirtualJoystickDesc_SetLED(value);
            }
        }

        public static implicit operator delegate* unmanaged[Cdecl]<nint, byte, byte, byte, int>(SDL_VirtualJoystickDesc_SetLED value)
        {
            unsafe
            {
                return value.Value;
            }
        }
    }

    [StructLayout(LayoutKind.Sequential)]
    public readonly partial struct SDL_VirtualJoystickDesc_SetPlayerIndex
    {
        private readonly void* _value;

        public unsafe SDL_VirtualJoystickDesc_SetPlayerIndex(delegate* unmanaged[Cdecl]<nint, int, void> value)
        {
            unsafe
            {
                _value = value;
            }
        }

        public delegate* unmanaged[Cdecl]<nint, int, void> Value
        {
            get
            {
                unsafe
                {
                    return (delegate* unmanaged[Cdecl]<nint, int, void>)_value;
                }
            }
        }

        public static unsafe implicit operator SDL_VirtualJoystickDesc_SetPlayerIndex(delegate* unmanaged[Cdecl]<nint, int, void> value)
        {
            unsafe
            {
                return new SDL_VirtualJoystickDesc_SetPlayerIndex(value);
            }
        }

        public static implicit operator delegate* unmanaged[Cdecl]<nint, int, void>(SDL_VirtualJoystickDesc_SetPlayerIndex value)
        {
            unsafe
            {
                return value.Value;
            }
        }
    }

    [StructLayout(LayoutKind.Sequential)]
    public readonly partial struct SDL_VirtualJoystickDesc_Update
    {
        private readonly void* _value;

        public unsafe SDL_VirtualJoystickDesc_Update(delegate* unmanaged[Cdecl]<nint, void> value)
        {
            unsafe
            {
                _value = value;
            }
        }

        public delegate* unmanaged[Cdecl]<nint, void> Value
        {
            get
            {
                unsafe
                {
                    return (delegate* unmanaged[Cdecl]<nint, void>)_value;
                }
            }
        }

        public static unsafe implicit operator SDL_VirtualJoystickDesc_Update(delegate* unmanaged[Cdecl]<nint, void> value)
        {
            unsafe
            {
                return new SDL_VirtualJoystickDesc_Update(value);
            }
        }

        public static implicit operator delegate* unmanaged[Cdecl]<nint, void>(SDL_VirtualJoystickDesc_Update value)
        {
            unsafe
            {
                return value.Value;
            }
        }
    }


    public enum SDL_JoystickType : int
    {
        SDL_JOYSTICK_TYPE_UNKNOWN,
        SDL_JOYSTICK_TYPE_GAMECONTROLLER,
        SDL_JOYSTICK_TYPE_WHEEL,
        SDL_JOYSTICK_TYPE_ARCADE_STICK,
        SDL_JOYSTICK_TYPE_FLIGHT_STICK,
        SDL_JOYSTICK_TYPE_DANCE_PAD,
        SDL_JOYSTICK_TYPE_GUITAR,
        SDL_JOYSTICK_TYPE_DRUM_KIT,
        SDL_JOYSTICK_TYPE_ARCADE_PAD,
        SDL_JOYSTICK_TYPE_THROTTLE,
    }

    public enum SDL_JoystickPowerLevel : int
    {
        SDL_JOYSTICK_POWER_UNKNOWN = -1,
        SDL_JOYSTICK_POWER_EMPTY,
        SDL_JOYSTICK_POWER_LOW,
        SDL_JOYSTICK_POWER_MEDIUM,
        SDL_JOYSTICK_POWER_FULL,
        SDL_JOYSTICK_POWER_WIRED,
        SDL_JOYSTICK_POWER_MAX,
    }

    [StructLayout(LayoutKind.Sequential)]
    public partial struct SDL_VirtualJoystickDesc
    {
        [NativeTypeName("Uint16")]
        public ushort version;

        [NativeTypeName("Uint16")]
        public ushort type;

        [NativeTypeName("Uint16")]
        public ushort naxes;

        [NativeTypeName("Uint16")]
        public ushort nbuttons;

        [NativeTypeName("Uint16")]
        public ushort nhats;

        [NativeTypeName("Uint16")]
        public ushort vendor_id;

        [NativeTypeName("Uint16")]
        public ushort product_id;

        [NativeTypeName("Uint16")]
        public ushort padding;

        [NativeTypeName("Uint32")]
        public uint button_mask;

        [NativeTypeName("Uint32")]
        public uint axis_mask;

        [NativeTypeName("const char *")]
        public unsafe byte* name;

        [NativeTypeName("void*")]
        public nint userdata;

        [NativeTypeName("void (*)(void *) __attribute__((cdecl))")]
        public SDL_VirtualJoystickDesc_Update Update;

        [NativeTypeName("void (*)(void *, int) __attribute__((cdecl))")]
        public SDL_VirtualJoystickDesc_SetPlayerIndex SetPlayerIndex;

        [NativeTypeName("int (*)(void *, Uint16, Uint16) __attribute__((cdecl))")]
        public SDL_VirtualJoystickDesc_Rumble Rumble;

        [NativeTypeName("int (*)(void *, Uint16, Uint16) __attribute__((cdecl))")]
        public SDL_VirtualJoystickDesc_RumbleTriggers RumbleTriggers;

        [NativeTypeName("int (*)(void *, Uint8, Uint8, Uint8) __attribute__((cdecl))")]
        public SDL_VirtualJoystickDesc_SetLED SetLED;

        [NativeTypeName("int (*)(void *, const void *, int) __attribute__((cdecl))")]
        public SDL_VirtualJoystickDesc_SendEffect SendEffect;
    }

    #nullable enable
    public static partial class SDL
    {
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial void SDL_LockJoysticks();

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial void SDL_UnlockJoysticks();

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial int SDL_NumJoysticks();

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("const char *")]
        public static safe partial byte* SDL_JoystickNameForIndex(int device_index);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("const char *")]
        public static safe partial byte* SDL_JoystickPathForIndex(int device_index);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial int SDL_JoystickGetDevicePlayerIndex(int device_index);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("SDL_JoystickGUID")]
        public static safe partial Guid SDL_JoystickGetDeviceGUID(int device_index);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("Uint16")]
        public static safe partial ushort SDL_JoystickGetDeviceVendor(int device_index);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("Uint16")]
        public static safe partial ushort SDL_JoystickGetDeviceProduct(int device_index);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("Uint16")]
        public static safe partial ushort SDL_JoystickGetDeviceProductVersion(int device_index);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial SDL_JoystickType SDL_JoystickGetDeviceType(int device_index);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("SDL_JoystickID")]
        public static safe partial int SDL_JoystickGetDeviceInstanceID(int device_index);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial SDL_Joystick SDL_JoystickOpen(int device_index);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial SDL_Joystick SDL_JoystickFromInstanceID([NativeTypeName("SDL_JoystickID")] int instance_id);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial SDL_Joystick SDL_JoystickFromPlayerIndex(int player_index);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial int SDL_JoystickAttachVirtual(SDL_JoystickType type, int naxes, int nbuttons, int nhats);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static unsafe partial int SDL_JoystickAttachVirtualEx([NativeTypeName("const SDL_VirtualJoystickDesc *")] SDL_VirtualJoystickDesc* desc);

        public static int SDL_JoystickAttachVirtualEx(in SDL_VirtualJoystickDesc desc)
        {
            unsafe
            {
                fixed (SDL_VirtualJoystickDesc* descPointer = &desc)
                {
                    return SDL_JoystickAttachVirtualEx(descPointer);
                }
            }
        }

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial int SDL_JoystickDetachVirtual(int device_index);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial SDL_bool SDL_JoystickIsVirtual(int device_index);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial int SDL_JoystickSetVirtualAxis(SDL_Joystick joystick, int axis, [NativeTypeName("Sint16")] short value);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial int SDL_JoystickSetVirtualButton(SDL_Joystick joystick, int button, [NativeTypeName("Uint8")] byte value);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial int SDL_JoystickSetVirtualHat(SDL_Joystick joystick, int hat, [NativeTypeName("Uint8")] byte value);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("const char *")]
        public static safe partial byte* SDL_JoystickName(SDL_Joystick joystick);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("const char *")]
        public static safe partial byte* SDL_JoystickPath(SDL_Joystick joystick);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial int SDL_JoystickGetPlayerIndex(SDL_Joystick joystick);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial void SDL_JoystickSetPlayerIndex(SDL_Joystick joystick, int player_index);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("SDL_JoystickGUID")]
        public static safe partial Guid SDL_JoystickGetGUID(SDL_Joystick joystick);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("Uint16")]
        public static safe partial ushort SDL_JoystickGetVendor(SDL_Joystick joystick);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("Uint16")]
        public static safe partial ushort SDL_JoystickGetProduct(SDL_Joystick joystick);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("Uint16")]
        public static safe partial ushort SDL_JoystickGetProductVersion(SDL_Joystick joystick);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("Uint16")]
        public static safe partial ushort SDL_JoystickGetFirmwareVersion(SDL_Joystick joystick);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("const char *")]
        public static safe partial byte* SDL_JoystickGetSerial(SDL_Joystick joystick);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial SDL_JoystickType SDL_JoystickGetType(SDL_Joystick joystick);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static unsafe partial void SDL_JoystickGetGUIDString([NativeTypeName("SDL_JoystickGUID")] Guid guid, [NativeTypeName("char *")] byte* pszGUID, int cbGUID);

        public static void SDL_JoystickGetGUIDString(Guid guid, Span<byte> pszGUID)
        {
            unsafe
            {
                byte pszGUIDEmpty = default;
                fixed (byte* pszGUIDPointer = pszGUID)
                {
                    SDL_JoystickGetGUIDString(guid, pszGUIDPointer != null ? pszGUIDPointer : &pszGUIDEmpty, pszGUID.Length);
                }
            }
        }

        [LibraryImport("SDL2", EntryPoint = "SDL_JoystickGetGUIDFromString")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("SDL_JoystickGUID")]
        public static unsafe partial Guid SDL_JoystickGetGUIDFromStringPtr([NativeTypeName("const char *")] byte* pchGUID);

        [System.Runtime.CompilerServices.OverloadResolutionPriority(1)]
        public static Guid SDL_JoystickGetGUIDFromString(string pchGUID)
        {
            unsafe
            {
                using var pchGUIDText = new NativeText(pchGUID ?? throw new ArgumentNullException(nameof(pchGUID)), stackalloc byte[NativeText.StackSize]);
                fixed (byte* pchGUIDPointer = pchGUIDText)
                {
                    return SDL_JoystickGetGUIDFromStringPtr(pchGUIDPointer);
                }
            }
        }

        public static Guid SDL_JoystickGetGUIDFromString(ReadOnlySpan<byte> pchGUID)
        {
            unsafe
            {
                using var pchGUIDText = new NativeText(pchGUID, stackalloc byte[NativeText.StackSize]);
                fixed (byte* pchGUIDPointer = pchGUIDText)
                {
                    return SDL_JoystickGetGUIDFromStringPtr(pchGUIDPointer);
                }
            }
        }

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static unsafe partial void SDL_GetJoystickGUIDInfo([NativeTypeName("SDL_JoystickGUID")] Guid guid, [NativeTypeName("Uint16 *")] ushort* vendor, [NativeTypeName("Uint16 *")] ushort* product, [NativeTypeName("Uint16 *")] ushort* version, [NativeTypeName("Uint16 *")] ushort* crc16);

        public static void SDL_GetJoystickGUIDInfo(Guid guid, out ushort vendor, out ushort product, out ushort version, out ushort crc16)
        {
            unsafe
            {
                ushort vendorValue = default;
                ushort productValue = default;
                ushort versionValue = default;
                ushort crc16Value = default;
                SDL_GetJoystickGUIDInfo(guid, &vendorValue, &productValue, &versionValue, &crc16Value);
                vendor = vendorValue;
                product = productValue;
                version = versionValue;
                crc16 = crc16Value;
            }
        }

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial SDL_bool SDL_JoystickGetAttached(SDL_Joystick joystick);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("SDL_JoystickID")]
        public static safe partial int SDL_JoystickInstanceID(SDL_Joystick joystick);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial int SDL_JoystickNumAxes(SDL_Joystick joystick);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial int SDL_JoystickNumBalls(SDL_Joystick joystick);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial int SDL_JoystickNumHats(SDL_Joystick joystick);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial int SDL_JoystickNumButtons(SDL_Joystick joystick);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial void SDL_JoystickUpdate();

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial int SDL_JoystickEventState(int state);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("Sint16")]
        public static safe partial short SDL_JoystickGetAxis(SDL_Joystick joystick, int axis);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static unsafe partial SDL_bool SDL_JoystickGetAxisInitialState(SDL_Joystick joystick, int axis, [NativeTypeName("Sint16 *")] short* state);

        public static SDL_bool SDL_JoystickGetAxisInitialState(SDL_Joystick joystick, int axis, out short state)
        {
            unsafe
            {
                short stateValue = default;
                var result = SDL_JoystickGetAxisInitialState(joystick, axis, &stateValue);
                state = stateValue;
                return result;
            }
        }

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("Uint8")]
        public static safe partial byte SDL_JoystickGetHat(SDL_Joystick joystick, int hat);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static unsafe partial int SDL_JoystickGetBall(SDL_Joystick joystick, int ball, int* dx, int* dy);

        public static int SDL_JoystickGetBall(SDL_Joystick joystick, int ball, out int dx, out int dy)
        {
            unsafe
            {
                int dxValue = default;
                int dyValue = default;
                var result = SDL_JoystickGetBall(joystick, ball, &dxValue, &dyValue);
                dx = dxValue;
                dy = dyValue;
                return result;
            }
        }

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("Uint8")]
        public static safe partial byte SDL_JoystickGetButton(SDL_Joystick joystick, int button);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial int SDL_JoystickRumble(SDL_Joystick joystick, [NativeTypeName("Uint16")] ushort low_frequency_rumble, [NativeTypeName("Uint16")] ushort high_frequency_rumble, [NativeTypeName("Uint32")] uint duration_ms);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial int SDL_JoystickRumbleTriggers(SDL_Joystick joystick, [NativeTypeName("Uint16")] ushort left_rumble, [NativeTypeName("Uint16")] ushort right_rumble, [NativeTypeName("Uint32")] uint duration_ms);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial SDL_bool SDL_JoystickHasLED(SDL_Joystick joystick);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial SDL_bool SDL_JoystickHasRumble(SDL_Joystick joystick);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial SDL_bool SDL_JoystickHasRumbleTriggers(SDL_Joystick joystick);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial int SDL_JoystickSetLED(SDL_Joystick joystick, [NativeTypeName("Uint8")] byte red, [NativeTypeName("Uint8")] byte green, [NativeTypeName("Uint8")] byte blue);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static unsafe partial int SDL_JoystickSendEffect(SDL_Joystick joystick, [NativeTypeName("const void *")] nint data, int size);

        public static int SDL_JoystickSendEffect(SDL_Joystick joystick, ReadOnlySpan<byte> data)
        {
            unsafe
            {
                byte dataEmpty = default;
                fixed (byte* dataPointer = data)
                {
                    return SDL_JoystickSendEffect(joystick, (nint)(dataPointer != null ? dataPointer : &dataEmpty), data.Length);
                }
            }
        }

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static unsafe partial void SDL_JoystickClose(SDL_Joystick joystick);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial SDL_JoystickPowerLevel SDL_JoystickCurrentPowerLevel(SDL_Joystick joystick);

        [NativeTypeName("#define SDL_IPHONE_MAX_GFORCE 5.0")]
        public const double SDL_IPHONE_MAX_GFORCE = 5.0;

        [NativeTypeName("#define SDL_VIRTUAL_JOYSTICK_DESC_VERSION 1")]
        public const int SDL_VIRTUAL_JOYSTICK_DESC_VERSION = 1;

        [NativeTypeName("#define SDL_JOYSTICK_AXIS_MAX 32767")]
        public const int SDL_JOYSTICK_AXIS_MAX = 32767;

        [NativeTypeName("#define SDL_JOYSTICK_AXIS_MIN -32768")]
        public const int SDL_JOYSTICK_AXIS_MIN = -32768;

        [NativeTypeName("#define SDL_HAT_CENTERED 0x00")]
        public const int SDL_HAT_CENTERED = 0x00;

        [NativeTypeName("#define SDL_HAT_UP 0x01")]
        public const int SDL_HAT_UP = 0x01;

        [NativeTypeName("#define SDL_HAT_RIGHT 0x02")]
        public const int SDL_HAT_RIGHT = 0x02;

        [NativeTypeName("#define SDL_HAT_DOWN 0x04")]
        public const int SDL_HAT_DOWN = 0x04;

        [NativeTypeName("#define SDL_HAT_LEFT 0x08")]
        public const int SDL_HAT_LEFT = 0x08;

        [NativeTypeName("#define SDL_HAT_RIGHTUP (SDL_HAT_RIGHT|SDL_HAT_UP)")]
        public const int SDL_HAT_RIGHTUP = (0x02 | 0x01);

        [NativeTypeName("#define SDL_HAT_RIGHTDOWN (SDL_HAT_RIGHT|SDL_HAT_DOWN)")]
        public const int SDL_HAT_RIGHTDOWN = (0x02 | 0x04);

        [NativeTypeName("#define SDL_HAT_LEFTUP (SDL_HAT_LEFT|SDL_HAT_UP)")]
        public const int SDL_HAT_LEFTUP = (0x08 | 0x01);

        [NativeTypeName("#define SDL_HAT_LEFTDOWN (SDL_HAT_LEFT|SDL_HAT_DOWN)")]
        public const int SDL_HAT_LEFTDOWN = (0x08 | 0x04);
    }
    #nullable restore
}
