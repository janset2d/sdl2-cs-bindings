using System.Runtime.InteropServices;
using System.Runtime.CompilerServices;

namespace Janset.SDL2
{
    public enum SDL_TouchDeviceType : int
    {
        SDL_TOUCH_DEVICE_INVALID = -1,
        SDL_TOUCH_DEVICE_DIRECT,
        SDL_TOUCH_DEVICE_INDIRECT_ABSOLUTE,
        SDL_TOUCH_DEVICE_INDIRECT_RELATIVE,
    }

    [StructLayout(LayoutKind.Sequential)]
    public partial struct SDL_Finger
    {
        private PointerAligned64 _id;

        [NativeTypeName("SDL_FingerID")]
        public long id
        {
            readonly get => unsafe((long)_id.Value);
            set 
            {
                unsafe
                {
                    _id.Value = (ulong)value;
                }
            }
        }

        public float x;

        public float y;

        public float pressure;
    }

    #nullable enable
    [StructLayout(LayoutKind.Sequential)]
    public readonly partial struct SDL_FingerPtr : IEquatable<SDL_FingerPtr>
    {
        private readonly unsafe nint _value;

        public unsafe SDL_FingerPtr(SDL_Finger* value) 
        {
            unsafe
            {
                _value = (nint)value;
            }
        }

        public static SDL_FingerPtr Null => default;

        public SDL_Finger* Value => unsafe((SDL_Finger*)_value);

        public bool IsNull => unsafe(_value == 0);

        public bool IsNotNull => unsafe(_value != 0);

        public long id => unsafe(Value->id);

        public float x => unsafe(Value->x);

        public float y => unsafe(Value->y);

        public float pressure => unsafe(Value->pressure);

        public bool Equals(SDL_FingerPtr other) => unsafe(_value == other._value);

        public override bool Equals(object? obj) => unsafe(obj is SDL_FingerPtr other && Equals(other));

        public override int GetHashCode() => unsafe(_value.GetHashCode());

        public static bool operator ==(SDL_FingerPtr left, SDL_FingerPtr right) => left.Equals(right);

        public static bool operator !=(SDL_FingerPtr left, SDL_FingerPtr right) => !left.Equals(right);

        public static unsafe implicit operator SDL_FingerPtr(SDL_Finger* value) => unsafe(new SDL_FingerPtr(value));

        public static implicit operator SDL_Finger*(SDL_FingerPtr value) => unsafe(value.Value);

        public static unsafe explicit operator SDL_FingerPtr(nint value) => unsafe(new SDL_FingerPtr((SDL_Finger*)value));

        public static explicit operator nint(SDL_FingerPtr value) => unsafe(value._value);
    }
    #nullable restore

    public static partial class SDL
    {
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial int SDL_GetNumTouchDevices();

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("SDL_TouchID")]
        public static safe partial long SDL_GetTouchDevice(int index);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("const char *")]
        public static safe partial byte* SDL_GetTouchName(int index);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial SDL_TouchDeviceType SDL_GetTouchDeviceType([NativeTypeName("SDL_TouchID")] long touchID);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial int SDL_GetNumTouchFingers([NativeTypeName("SDL_TouchID")] long touchID);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial SDL_FingerPtr SDL_GetTouchFinger([NativeTypeName("SDL_TouchID")] long touchID, int index);

        [NativeTypeName("#define SDL_TOUCH_MOUSEID ((Uint32)-1)")]
        public const uint SDL_TOUCH_MOUSEID = unchecked((uint)(-1));

        [NativeTypeName("#define SDL_MOUSE_TOUCHID ((Sint64)-1)")]
        public const long SDL_MOUSE_TOUCHID = ((long)(-1));
    }
}
