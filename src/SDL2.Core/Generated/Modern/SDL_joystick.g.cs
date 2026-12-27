using System;
using System.Runtime.InteropServices;
using System.Runtime.CompilerServices;

namespace Janset.SDL2
{
    [StructLayout(LayoutKind.Sequential)]
    public readonly unsafe partial struct SDL_VirtualJoystickDesc_Rumble
    {
        private readonly void* _value;

        public SDL_VirtualJoystickDesc_Rumble(delegate* unmanaged[Cdecl]<nint, ushort, ushort, int> value) => _value = value;

        public delegate* unmanaged[Cdecl]<nint, ushort, ushort, int> Value => (delegate* unmanaged[Cdecl]<nint, ushort, ushort, int>)_value;

        public static implicit operator SDL_VirtualJoystickDesc_Rumble(delegate* unmanaged[Cdecl]<nint, ushort, ushort, int> value) => new SDL_VirtualJoystickDesc_Rumble(value);

        public static implicit operator delegate* unmanaged[Cdecl]<nint, ushort, ushort, int>(SDL_VirtualJoystickDesc_Rumble value) => value.Value;
    }

    [StructLayout(LayoutKind.Sequential)]
    public readonly unsafe partial struct SDL_VirtualJoystickDesc_RumbleTriggers
    {
        private readonly void* _value;

        public SDL_VirtualJoystickDesc_RumbleTriggers(delegate* unmanaged[Cdecl]<nint, ushort, ushort, int> value) => _value = value;

        public delegate* unmanaged[Cdecl]<nint, ushort, ushort, int> Value => (delegate* unmanaged[Cdecl]<nint, ushort, ushort, int>)_value;

        public static implicit operator SDL_VirtualJoystickDesc_RumbleTriggers(delegate* unmanaged[Cdecl]<nint, ushort, ushort, int> value) => new SDL_VirtualJoystickDesc_RumbleTriggers(value);

        public static implicit operator delegate* unmanaged[Cdecl]<nint, ushort, ushort, int>(SDL_VirtualJoystickDesc_RumbleTriggers value) => value.Value;
    }

    [StructLayout(LayoutKind.Sequential)]
    public readonly unsafe partial struct SDL_VirtualJoystickDesc_SendEffect
    {
        private readonly void* _value;

        public SDL_VirtualJoystickDesc_SendEffect(delegate* unmanaged[Cdecl]<nint, nint, int, int> value) => _value = value;

        public delegate* unmanaged[Cdecl]<nint, nint, int, int> Value => (delegate* unmanaged[Cdecl]<nint, nint, int, int>)_value;

        public static implicit operator SDL_VirtualJoystickDesc_SendEffect(delegate* unmanaged[Cdecl]<nint, nint, int, int> value) => new SDL_VirtualJoystickDesc_SendEffect(value);

        public static implicit operator delegate* unmanaged[Cdecl]<nint, nint, int, int>(SDL_VirtualJoystickDesc_SendEffect value) => value.Value;
    }

    [StructLayout(LayoutKind.Sequential)]
    public readonly unsafe partial struct SDL_VirtualJoystickDesc_SetLED
    {
        private readonly void* _value;

        public SDL_VirtualJoystickDesc_SetLED(delegate* unmanaged[Cdecl]<nint, byte, byte, byte, int> value) => _value = value;

        public delegate* unmanaged[Cdecl]<nint, byte, byte, byte, int> Value => (delegate* unmanaged[Cdecl]<nint, byte, byte, byte, int>)_value;

        public static implicit operator SDL_VirtualJoystickDesc_SetLED(delegate* unmanaged[Cdecl]<nint, byte, byte, byte, int> value) => new SDL_VirtualJoystickDesc_SetLED(value);

        public static implicit operator delegate* unmanaged[Cdecl]<nint, byte, byte, byte, int>(SDL_VirtualJoystickDesc_SetLED value) => value.Value;
    }

    [StructLayout(LayoutKind.Sequential)]
    public readonly unsafe partial struct SDL_VirtualJoystickDesc_SetPlayerIndex
    {
        private readonly void* _value;

        public SDL_VirtualJoystickDesc_SetPlayerIndex(delegate* unmanaged[Cdecl]<nint, int, void> value) => _value = value;

        public delegate* unmanaged[Cdecl]<nint, int, void> Value => (delegate* unmanaged[Cdecl]<nint, int, void>)_value;

        public static implicit operator SDL_VirtualJoystickDesc_SetPlayerIndex(delegate* unmanaged[Cdecl]<nint, int, void> value) => new SDL_VirtualJoystickDesc_SetPlayerIndex(value);

        public static implicit operator delegate* unmanaged[Cdecl]<nint, int, void>(SDL_VirtualJoystickDesc_SetPlayerIndex value) => value.Value;
    }

    [StructLayout(LayoutKind.Sequential)]
    public readonly unsafe partial struct SDL_VirtualJoystickDesc_Update
    {
        private readonly void* _value;

        public SDL_VirtualJoystickDesc_Update(delegate* unmanaged[Cdecl]<nint, void> value) => _value = value;

        public delegate* unmanaged[Cdecl]<nint, void> Value => (delegate* unmanaged[Cdecl]<nint, void>)_value;

        public static implicit operator SDL_VirtualJoystickDesc_Update(delegate* unmanaged[Cdecl]<nint, void> value) => new SDL_VirtualJoystickDesc_Update(value);

        public static implicit operator delegate* unmanaged[Cdecl]<nint, void>(SDL_VirtualJoystickDesc_Update value) => value.Value;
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

    #nullable enable
    /// <include file='../Documentation/SDL_joystick.xml' path='doc/member[@name="SDL_VirtualJoystickDesc"]/*'/>
    [StructLayout(LayoutKind.Sequential)]
    public unsafe partial struct SDL_VirtualJoystickDesc
    {
        /// <include file='../Documentation/SDL_joystick.xml' path='doc/member[@name="SDL_VirtualJoystickDesc.version"]/*'/>
        [NativeTypeName("Uint16")]
        public ushort version;

        private ushort _type;

        /// <include file='../Documentation/SDL_joystick.xml' path='doc/member[@name="SDL_VirtualJoystickDesc.type"]/*'/>
        [NativeTypeName("Uint16")]
        public SDL_JoystickType type
        {
            readonly get => (SDL_JoystickType)_type;
            set => _type = unchecked((ushort)value);
        }

        /// <include file='../Documentation/SDL_joystick.xml' path='doc/member[@name="SDL_VirtualJoystickDesc.naxes"]/*'/>
        [NativeTypeName("Uint16")]
        public ushort naxes;

        /// <include file='../Documentation/SDL_joystick.xml' path='doc/member[@name="SDL_VirtualJoystickDesc.nbuttons"]/*'/>
        [NativeTypeName("Uint16")]
        public ushort nbuttons;

        /// <include file='../Documentation/SDL_joystick.xml' path='doc/member[@name="SDL_VirtualJoystickDesc.nhats"]/*'/>
        [NativeTypeName("Uint16")]
        public ushort nhats;

        /// <include file='../Documentation/SDL_joystick.xml' path='doc/member[@name="SDL_VirtualJoystickDesc.vendor_id"]/*'/>
        [NativeTypeName("Uint16")]
        public ushort vendor_id;

        /// <include file='../Documentation/SDL_joystick.xml' path='doc/member[@name="SDL_VirtualJoystickDesc.product_id"]/*'/>
        [NativeTypeName("Uint16")]
        public ushort product_id;

        /// <include file='../Documentation/SDL_joystick.xml' path='doc/member[@name="SDL_VirtualJoystickDesc.padding"]/*'/>
        [NativeTypeName("Uint16")]
        public ushort padding;

        /// <include file='../Documentation/SDL_joystick.xml' path='doc/member[@name="SDL_VirtualJoystickDesc.button_mask"]/*'/>
        [NativeTypeName("Uint32")]
        public uint button_mask;

        /// <include file='../Documentation/SDL_joystick.xml' path='doc/member[@name="SDL_VirtualJoystickDesc.axis_mask"]/*'/>
        [NativeTypeName("Uint32")]
        public uint axis_mask;

        /// <include file='../Documentation/SDL_joystick.xml' path='doc/member[@name="SDL_VirtualJoystickDesc.name"]/*'/>
        [NativeTypeName("const char *")]
        public byte* name;

        /// <summary>Copies <c>name</c> into a string. NULL stays <see langword="null"/>.</summary>
        public readonly string? GetName() => name == null ? null : NativeText.Read((nint)name);

        /// <summary>The UTF-8 bytes of <c>name</c> where they are, without a copy. That memory has to stay alive and in its place. NULL has none.</summary>
        public readonly ReadOnlySpan<byte> GetNameBytes() => new ReadOnlySpan<byte>(name, NativeText.Length((nint)name));

        /// <include file='../Documentation/SDL_joystick.xml' path='doc/member[@name="SDL_VirtualJoystickDesc.userdata"]/*'/>
        [NativeTypeName("void*")]
        public nint userdata;

        /// <include file='../Documentation/SDL_joystick.xml' path='doc/member[@name="SDL_VirtualJoystickDesc.Update"]/*'/>
        [NativeTypeName("void (*)(void *) __attribute__((cdecl))")]
        public SDL_VirtualJoystickDesc_Update Update;

        /// <include file='../Documentation/SDL_joystick.xml' path='doc/member[@name="SDL_VirtualJoystickDesc.SetPlayerIndex"]/*'/>
        [NativeTypeName("void (*)(void *, int) __attribute__((cdecl))")]
        public SDL_VirtualJoystickDesc_SetPlayerIndex SetPlayerIndex;

        /// <include file='../Documentation/SDL_joystick.xml' path='doc/member[@name="SDL_VirtualJoystickDesc.Rumble"]/*'/>
        [NativeTypeName("int (*)(void *, Uint16, Uint16) __attribute__((cdecl))")]
        public SDL_VirtualJoystickDesc_Rumble Rumble;

        /// <include file='../Documentation/SDL_joystick.xml' path='doc/member[@name="SDL_VirtualJoystickDesc.RumbleTriggers"]/*'/>
        [NativeTypeName("int (*)(void *, Uint16, Uint16) __attribute__((cdecl))")]
        public SDL_VirtualJoystickDesc_RumbleTriggers RumbleTriggers;

        /// <include file='../Documentation/SDL_joystick.xml' path='doc/member[@name="SDL_VirtualJoystickDesc.SetLED"]/*'/>
        [NativeTypeName("int (*)(void *, Uint8, Uint8, Uint8) __attribute__((cdecl))")]
        public SDL_VirtualJoystickDesc_SetLED SetLED;

        /// <include file='../Documentation/SDL_joystick.xml' path='doc/member[@name="SDL_VirtualJoystickDesc.SendEffect"]/*'/>
        [NativeTypeName("int (*)(void *, const void *, int) __attribute__((cdecl))")]
        public SDL_VirtualJoystickDesc_SendEffect SendEffect;
    }
    #nullable restore

    #nullable enable
    public static unsafe partial class SDL
    {
        /// <include file='../Documentation/SDL_joystick.xml' path='doc/member[@name="SDL_LockJoysticks"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial void SDL_LockJoysticks();

        /// <include file='../Documentation/SDL_joystick.xml' path='doc/member[@name="SDL_UnlockJoysticks"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial void SDL_UnlockJoysticks();

        /// <include file='../Documentation/SDL_joystick.xml' path='doc/member[@name="SDL_NumJoysticks"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_NumJoysticks();

        /// <include file='../Documentation/SDL_joystick.xml' path='doc/member[@name="SDL_JoystickNameForIndex"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("const char *")]
        public static partial byte* SDL_JoystickNameForIndex(int device_index);

        /// <include file='../Documentation/SDL_joystick.xml' path='doc/member[@name="SDL_JoystickPathForIndex"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("const char *")]
        public static partial byte* SDL_JoystickPathForIndex(int device_index);

        /// <include file='../Documentation/SDL_joystick.xml' path='doc/member[@name="SDL_JoystickGetDevicePlayerIndex"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_JoystickGetDevicePlayerIndex(int device_index);

        /// <include file='../Documentation/SDL_joystick.xml' path='doc/member[@name="SDL_JoystickGetDeviceGUID"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("SDL_JoystickGUID")]
        public static partial Guid SDL_JoystickGetDeviceGUID(int device_index);

        /// <include file='../Documentation/SDL_joystick.xml' path='doc/member[@name="SDL_JoystickGetDeviceVendor"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("Uint16")]
        public static partial ushort SDL_JoystickGetDeviceVendor(int device_index);

        /// <include file='../Documentation/SDL_joystick.xml' path='doc/member[@name="SDL_JoystickGetDeviceProduct"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("Uint16")]
        public static partial ushort SDL_JoystickGetDeviceProduct(int device_index);

        /// <include file='../Documentation/SDL_joystick.xml' path='doc/member[@name="SDL_JoystickGetDeviceProductVersion"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("Uint16")]
        public static partial ushort SDL_JoystickGetDeviceProductVersion(int device_index);

        /// <include file='../Documentation/SDL_joystick.xml' path='doc/member[@name="SDL_JoystickGetDeviceType"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_JoystickType SDL_JoystickGetDeviceType(int device_index);

        /// <include file='../Documentation/SDL_joystick.xml' path='doc/member[@name="SDL_JoystickGetDeviceInstanceID"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("SDL_JoystickID")]
        public static partial int SDL_JoystickGetDeviceInstanceID(int device_index);

        /// <include file='../Documentation/SDL_joystick.xml' path='doc/member[@name="SDL_JoystickOpen"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_Joystick SDL_JoystickOpen(int device_index);

        /// <include file='../Documentation/SDL_joystick.xml' path='doc/member[@name="SDL_JoystickFromInstanceID"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_Joystick SDL_JoystickFromInstanceID([NativeTypeName("SDL_JoystickID")] int instance_id);

        /// <include file='../Documentation/SDL_joystick.xml' path='doc/member[@name="SDL_JoystickFromPlayerIndex"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_Joystick SDL_JoystickFromPlayerIndex(int player_index);

        /// <include file='../Documentation/SDL_joystick.xml' path='doc/member[@name="SDL_JoystickAttachVirtual"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_JoystickAttachVirtual(SDL_JoystickType type, int naxes, int nbuttons, int nhats);

        /// <include file='../Documentation/SDL_joystick.xml' path='doc/member[@name="SDL_JoystickAttachVirtualEx"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_JoystickAttachVirtualEx([NativeTypeName("const SDL_VirtualJoystickDesc *")] SDL_VirtualJoystickDesc* desc);

        /// <include file='../Documentation/SDL_joystick.xml' path='doc/member[@name="SDL_JoystickAttachVirtualEx(in SDL_VirtualJoystickDesc)"]/*'/>
        public static int SDL_JoystickAttachVirtualEx(in SDL_VirtualJoystickDesc desc)
        {
            fixed (SDL_VirtualJoystickDesc* descPointer = &desc)
            {
                return SDL_JoystickAttachVirtualEx(descPointer);
            }
        }

        /// <include file='../Documentation/SDL_joystick.xml' path='doc/member[@name="SDL_JoystickDetachVirtual"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_JoystickDetachVirtual(int device_index);

        /// <include file='../Documentation/SDL_joystick.xml' path='doc/member[@name="SDL_JoystickIsVirtual"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_bool SDL_JoystickIsVirtual(int device_index);

        /// <include file='../Documentation/SDL_joystick.xml' path='doc/member[@name="SDL_JoystickSetVirtualAxis"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_JoystickSetVirtualAxis(SDL_Joystick joystick, int axis, [NativeTypeName("Sint16")] short value);

        /// <include file='../Documentation/SDL_joystick.xml' path='doc/member[@name="SDL_JoystickSetVirtualButton"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_JoystickSetVirtualButton(SDL_Joystick joystick, int button, [NativeTypeName("Uint8")] byte value);

        /// <include file='../Documentation/SDL_joystick.xml' path='doc/member[@name="SDL_JoystickSetVirtualHat"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_JoystickSetVirtualHat(SDL_Joystick joystick, int hat, [NativeTypeName("Uint8")] byte value);

        /// <include file='../Documentation/SDL_joystick.xml' path='doc/member[@name="SDL_JoystickName"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("const char *")]
        public static partial byte* SDL_JoystickName(SDL_Joystick joystick);

        /// <include file='../Documentation/SDL_joystick.xml' path='doc/member[@name="SDL_JoystickPath"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("const char *")]
        public static partial byte* SDL_JoystickPath(SDL_Joystick joystick);

        /// <include file='../Documentation/SDL_joystick.xml' path='doc/member[@name="SDL_JoystickGetPlayerIndex"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_JoystickGetPlayerIndex(SDL_Joystick joystick);

        /// <include file='../Documentation/SDL_joystick.xml' path='doc/member[@name="SDL_JoystickSetPlayerIndex"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial void SDL_JoystickSetPlayerIndex(SDL_Joystick joystick, int player_index);

        /// <include file='../Documentation/SDL_joystick.xml' path='doc/member[@name="SDL_JoystickGetGUID"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("SDL_JoystickGUID")]
        public static partial Guid SDL_JoystickGetGUID(SDL_Joystick joystick);

        /// <include file='../Documentation/SDL_joystick.xml' path='doc/member[@name="SDL_JoystickGetVendor"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("Uint16")]
        public static partial ushort SDL_JoystickGetVendor(SDL_Joystick joystick);

        /// <include file='../Documentation/SDL_joystick.xml' path='doc/member[@name="SDL_JoystickGetProduct"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("Uint16")]
        public static partial ushort SDL_JoystickGetProduct(SDL_Joystick joystick);

        /// <include file='../Documentation/SDL_joystick.xml' path='doc/member[@name="SDL_JoystickGetProductVersion"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("Uint16")]
        public static partial ushort SDL_JoystickGetProductVersion(SDL_Joystick joystick);

        /// <include file='../Documentation/SDL_joystick.xml' path='doc/member[@name="SDL_JoystickGetFirmwareVersion"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("Uint16")]
        public static partial ushort SDL_JoystickGetFirmwareVersion(SDL_Joystick joystick);

        /// <include file='../Documentation/SDL_joystick.xml' path='doc/member[@name="SDL_JoystickGetSerial"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("const char *")]
        public static partial byte* SDL_JoystickGetSerial(SDL_Joystick joystick);

        /// <include file='../Documentation/SDL_joystick.xml' path='doc/member[@name="SDL_JoystickGetType"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_JoystickType SDL_JoystickGetType(SDL_Joystick joystick);

        /// <include file='../Documentation/SDL_joystick.xml' path='doc/member[@name="SDL_JoystickGetGUIDString"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial void SDL_JoystickGetGUIDString([NativeTypeName("SDL_JoystickGUID")] Guid guid, [NativeTypeName("char *")] byte* pszGUID, int cbGUID);

        /// <include file='../Documentation/SDL_joystick.xml' path='doc/member[@name="SDL_JoystickGetGUIDString(Guid, Span{byte})"]/*'/>
        public static void SDL_JoystickGetGUIDString(Guid guid, Span<byte> pszGUID)
        {
            byte pszGUIDEmpty = default;
            fixed (byte* pszGUIDPointer = pszGUID)
            {
                SDL_JoystickGetGUIDString(guid, pszGUIDPointer != null ? pszGUIDPointer : &pszGUIDEmpty, pszGUID.Length);
            }
        }

        /// <include file='../Documentation/SDL_joystick.xml' path='doc/member[@name="SDL_JoystickGetGUIDFromString"]/*'/>
        [LibraryImport("SDL2", EntryPoint = "SDL_JoystickGetGUIDFromString")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("SDL_JoystickGUID")]
        public static partial Guid SDL_JoystickGetGUIDFromStringPtr([NativeTypeName("const char *")] byte* pchGUID);

        /// <include file='../Documentation/SDL_joystick.xml' path='doc/member[@name="SDL_JoystickGetGUIDFromString(string)"]/*'/>
        [System.Runtime.CompilerServices.OverloadResolutionPriority(1)]
        public static Guid SDL_JoystickGetGUIDFromString(string pchGUID)
        {
            using var pchGUIDText = new NativeText(pchGUID ?? throw new ArgumentNullException(nameof(pchGUID)), stackalloc byte[NativeText.StackSize]);
            fixed (byte* pchGUIDPointer = pchGUIDText)
            {
                return SDL_JoystickGetGUIDFromStringPtr(pchGUIDPointer);
            }
        }

        /// <inheritdoc cref="SDL_JoystickGetGUIDFromString(string)"/>
        public static Guid SDL_JoystickGetGUIDFromString(ReadOnlySpan<byte> pchGUID)
        {
            using var pchGUIDText = new NativeText(pchGUID, stackalloc byte[NativeText.StackSize]);
            fixed (byte* pchGUIDPointer = pchGUIDText)
            {
                return SDL_JoystickGetGUIDFromStringPtr(pchGUIDPointer);
            }
        }

        /// <include file='../Documentation/SDL_joystick.xml' path='doc/member[@name="SDL_GetJoystickGUIDInfo"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial void SDL_GetJoystickGUIDInfo([NativeTypeName("SDL_JoystickGUID")] Guid guid, [NativeTypeName("Uint16 *")] ushort* vendor, [NativeTypeName("Uint16 *")] ushort* product, [NativeTypeName("Uint16 *")] ushort* version, [NativeTypeName("Uint16 *")] ushort* crc16);

        /// <include file='../Documentation/SDL_joystick.xml' path='doc/member[@name="SDL_GetJoystickGUIDInfo(Guid, out ushort, out ushort, out ushort, out ushort)"]/*'/>
        public static void SDL_GetJoystickGUIDInfo(Guid guid, out ushort vendor, out ushort product, out ushort version, out ushort crc16)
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

        /// <include file='../Documentation/SDL_joystick.xml' path='doc/member[@name="SDL_JoystickGetAttached"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_bool SDL_JoystickGetAttached(SDL_Joystick joystick);

        /// <include file='../Documentation/SDL_joystick.xml' path='doc/member[@name="SDL_JoystickInstanceID"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("SDL_JoystickID")]
        public static partial int SDL_JoystickInstanceID(SDL_Joystick joystick);

        /// <include file='../Documentation/SDL_joystick.xml' path='doc/member[@name="SDL_JoystickNumAxes"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_JoystickNumAxes(SDL_Joystick joystick);

        /// <include file='../Documentation/SDL_joystick.xml' path='doc/member[@name="SDL_JoystickNumBalls"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_JoystickNumBalls(SDL_Joystick joystick);

        /// <include file='../Documentation/SDL_joystick.xml' path='doc/member[@name="SDL_JoystickNumHats"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_JoystickNumHats(SDL_Joystick joystick);

        /// <include file='../Documentation/SDL_joystick.xml' path='doc/member[@name="SDL_JoystickNumButtons"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_JoystickNumButtons(SDL_Joystick joystick);

        /// <include file='../Documentation/SDL_joystick.xml' path='doc/member[@name="SDL_JoystickUpdate"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial void SDL_JoystickUpdate();

        /// <include file='../Documentation/SDL_joystick.xml' path='doc/member[@name="SDL_JoystickEventState"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_JoystickEventState(int state);

        /// <include file='../Documentation/SDL_joystick.xml' path='doc/member[@name="SDL_JoystickGetAxis"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("Sint16")]
        public static partial short SDL_JoystickGetAxis(SDL_Joystick joystick, int axis);

        /// <include file='../Documentation/SDL_joystick.xml' path='doc/member[@name="SDL_JoystickGetAxisInitialState"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_bool SDL_JoystickGetAxisInitialState(SDL_Joystick joystick, int axis, [NativeTypeName("Sint16 *")] short* state);

        /// <include file='../Documentation/SDL_joystick.xml' path='doc/member[@name="SDL_JoystickGetAxisInitialState(SDL_Joystick, int, out short)"]/*'/>
        public static SDL_bool SDL_JoystickGetAxisInitialState(SDL_Joystick joystick, int axis, out short state)
        {
            short stateValue = default;
            var result = SDL_JoystickGetAxisInitialState(joystick, axis, &stateValue);
            state = stateValue;
            return result;
        }

        /// <include file='../Documentation/SDL_joystick.xml' path='doc/member[@name="SDL_JoystickGetHat"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("Uint8")]
        public static partial byte SDL_JoystickGetHat(SDL_Joystick joystick, int hat);

        /// <include file='../Documentation/SDL_joystick.xml' path='doc/member[@name="SDL_JoystickGetBall"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_JoystickGetBall(SDL_Joystick joystick, int ball, int* dx, int* dy);

        /// <include file='../Documentation/SDL_joystick.xml' path='doc/member[@name="SDL_JoystickGetBall(SDL_Joystick, int, out int, out int)"]/*'/>
        public static int SDL_JoystickGetBall(SDL_Joystick joystick, int ball, out int dx, out int dy)
        {
            int dxValue = default;
            int dyValue = default;
            var result = SDL_JoystickGetBall(joystick, ball, &dxValue, &dyValue);
            dx = dxValue;
            dy = dyValue;
            return result;
        }

        /// <include file='../Documentation/SDL_joystick.xml' path='doc/member[@name="SDL_JoystickGetButton"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("Uint8")]
        public static partial byte SDL_JoystickGetButton(SDL_Joystick joystick, int button);

        /// <include file='../Documentation/SDL_joystick.xml' path='doc/member[@name="SDL_JoystickRumble"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_JoystickRumble(SDL_Joystick joystick, [NativeTypeName("Uint16")] ushort low_frequency_rumble, [NativeTypeName("Uint16")] ushort high_frequency_rumble, [NativeTypeName("Uint32")] uint duration_ms);

        /// <include file='../Documentation/SDL_joystick.xml' path='doc/member[@name="SDL_JoystickRumbleTriggers"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_JoystickRumbleTriggers(SDL_Joystick joystick, [NativeTypeName("Uint16")] ushort left_rumble, [NativeTypeName("Uint16")] ushort right_rumble, [NativeTypeName("Uint32")] uint duration_ms);

        /// <include file='../Documentation/SDL_joystick.xml' path='doc/member[@name="SDL_JoystickHasLED"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_bool SDL_JoystickHasLED(SDL_Joystick joystick);

        /// <include file='../Documentation/SDL_joystick.xml' path='doc/member[@name="SDL_JoystickHasRumble"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_bool SDL_JoystickHasRumble(SDL_Joystick joystick);

        /// <include file='../Documentation/SDL_joystick.xml' path='doc/member[@name="SDL_JoystickHasRumbleTriggers"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_bool SDL_JoystickHasRumbleTriggers(SDL_Joystick joystick);

        /// <include file='../Documentation/SDL_joystick.xml' path='doc/member[@name="SDL_JoystickSetLED"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_JoystickSetLED(SDL_Joystick joystick, [NativeTypeName("Uint8")] byte red, [NativeTypeName("Uint8")] byte green, [NativeTypeName("Uint8")] byte blue);

        /// <include file='../Documentation/SDL_joystick.xml' path='doc/member[@name="SDL_JoystickSendEffect"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_JoystickSendEffect(SDL_Joystick joystick, [NativeTypeName("const void *")] nint data, int size);

        /// <include file='../Documentation/SDL_joystick.xml' path='doc/member[@name="SDL_JoystickSendEffect(SDL_Joystick, ReadOnlySpan{byte})"]/*'/>
        public static int SDL_JoystickSendEffect(SDL_Joystick joystick, ReadOnlySpan<byte> data)
        {
            byte dataEmpty = default;
            fixed (byte* dataPointer = data)
            {
                return SDL_JoystickSendEffect(joystick, (nint)(dataPointer != null ? dataPointer : &dataEmpty), data.Length);
            }
        }

        /// <include file='../Documentation/SDL_joystick.xml' path='doc/member[@name="SDL_JoystickClose"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial void SDL_JoystickClose(SDL_Joystick joystick);

        /// <include file='../Documentation/SDL_joystick.xml' path='doc/member[@name="SDL_JoystickCurrentPowerLevel"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_JoystickPowerLevel SDL_JoystickCurrentPowerLevel(SDL_Joystick joystick);

        [NativeTypeName("#define SDL_IPHONE_MAX_GFORCE 5.0")]
        public const double SDL_IPHONE_MAX_GFORCE = 5.0;

        /// <include file='../Documentation/SDL_joystick.xml' path='doc/member[@name="SDL_VIRTUAL_JOYSTICK_DESC_VERSION"]/*'/>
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
