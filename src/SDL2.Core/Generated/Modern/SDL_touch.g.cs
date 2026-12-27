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
            readonly get => (long)_id.Value;
            set => _id.Value = (ulong)value;
        }

        public float x;

        public float y;

        public float pressure;
    }

    #nullable enable
    [StructLayout(LayoutKind.Sequential)]
    public readonly unsafe partial struct SDL_FingerPtr : IEquatable<SDL_FingerPtr>
    {
        private readonly nint _value;

        public SDL_FingerPtr(SDL_Finger* value) => _value = (nint)value;

        public static SDL_FingerPtr Null => default;

        public SDL_Finger* Value => (SDL_Finger*)_value;

        public bool IsNull => _value == 0;

        public bool IsNotNull => _value != 0;

        public long id => Value->id;

        public float x => Value->x;

        public float y => Value->y;

        public float pressure => Value->pressure;

        public bool Equals(SDL_FingerPtr other) => _value == other._value;

        public override bool Equals(object? obj) => obj is SDL_FingerPtr other && Equals(other);

        public override int GetHashCode() => _value.GetHashCode();

        public static bool operator ==(SDL_FingerPtr left, SDL_FingerPtr right) => left.Equals(right);

        public static bool operator !=(SDL_FingerPtr left, SDL_FingerPtr right) => !left.Equals(right);

        public static implicit operator SDL_FingerPtr(SDL_Finger* value) => new SDL_FingerPtr(value);

        public static implicit operator SDL_Finger*(SDL_FingerPtr value) => value.Value;

        public static explicit operator SDL_FingerPtr(nint value) => new SDL_FingerPtr((SDL_Finger*)value);

        public static explicit operator nint(SDL_FingerPtr value) => value._value;
    }
    #nullable restore

    public static unsafe partial class SDL
    {
        /// <include file='../Documentation/SDL_touch.xml' path='doc/member[@name="SDL_GetNumTouchDevices"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_GetNumTouchDevices();

        /// <include file='../Documentation/SDL_touch.xml' path='doc/member[@name="SDL_GetTouchDevice"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("SDL_TouchID")]
        public static partial long SDL_GetTouchDevice(int index);

        /// <include file='../Documentation/SDL_touch.xml' path='doc/member[@name="SDL_GetTouchName"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("const char *")]
        public static partial byte* SDL_GetTouchName(int index);

        /// <include file='../Documentation/SDL_touch.xml' path='doc/member[@name="SDL_GetTouchDeviceType"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_TouchDeviceType SDL_GetTouchDeviceType([NativeTypeName("SDL_TouchID")] long touchID);

        /// <include file='../Documentation/SDL_touch.xml' path='doc/member[@name="SDL_GetNumTouchFingers"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_GetNumTouchFingers([NativeTypeName("SDL_TouchID")] long touchID);

        /// <include file='../Documentation/SDL_touch.xml' path='doc/member[@name="SDL_GetTouchFinger"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_FingerPtr SDL_GetTouchFinger([NativeTypeName("SDL_TouchID")] long touchID, int index);

        [NativeTypeName("#define SDL_TOUCH_MOUSEID ((Uint32)-1)")]
        public const uint SDL_TOUCH_MOUSEID = unchecked((uint)(-1));

        [NativeTypeName("#define SDL_MOUSE_TOUCHID ((Sint64)-1)")]
        public const long SDL_MOUSE_TOUCHID = ((long)(-1));
    }
}
