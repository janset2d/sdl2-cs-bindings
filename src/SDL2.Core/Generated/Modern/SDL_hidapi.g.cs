using System.Runtime.InteropServices;
using System.Runtime.CompilerServices;

namespace Janset.SDL2
{

    /// <include file='../Documentation/SDL_hidapi.xml' path='doc/member[@name="SDL_hid_device_info"]/*'/>
    [StructLayout(LayoutKind.Sequential)]
    public unsafe partial struct SDL_hid_device_info
    {
        /// <include file='../Documentation/SDL_hidapi.xml' path='doc/member[@name="SDL_hid_device_info.path"]/*'/>
        [NativeTypeName("char *")]
        public byte* path;

        /// <include file='../Documentation/SDL_hidapi.xml' path='doc/member[@name="SDL_hid_device_info.vendor_id"]/*'/>
        [NativeTypeName("unsigned short")]
        public ushort vendor_id;

        /// <include file='../Documentation/SDL_hidapi.xml' path='doc/member[@name="SDL_hid_device_info.product_id"]/*'/>
        [NativeTypeName("unsigned short")]
        public ushort product_id;

        /// <include file='../Documentation/SDL_hidapi.xml' path='doc/member[@name="SDL_hid_device_info.serial_number"]/*'/>
        [NativeTypeName("wchar_t *")]
        public nint serial_number;

        /// <include file='../Documentation/SDL_hidapi.xml' path='doc/member[@name="SDL_hid_device_info.release_number"]/*'/>
        [NativeTypeName("unsigned short")]
        public ushort release_number;

        /// <include file='../Documentation/SDL_hidapi.xml' path='doc/member[@name="SDL_hid_device_info.manufacturer_string"]/*'/>
        [NativeTypeName("wchar_t *")]
        public nint manufacturer_string;

        /// <include file='../Documentation/SDL_hidapi.xml' path='doc/member[@name="SDL_hid_device_info.product_string"]/*'/>
        [NativeTypeName("wchar_t *")]
        public nint product_string;

        /// <include file='../Documentation/SDL_hidapi.xml' path='doc/member[@name="SDL_hid_device_info.usage_page"]/*'/>
        [NativeTypeName("unsigned short")]
        public ushort usage_page;

        /// <include file='../Documentation/SDL_hidapi.xml' path='doc/member[@name="SDL_hid_device_info.usage"]/*'/>
        [NativeTypeName("unsigned short")]
        public ushort usage;

        /// <include file='../Documentation/SDL_hidapi.xml' path='doc/member[@name="SDL_hid_device_info.interface_number"]/*'/>
        public int interface_number;

        /// <include file='../Documentation/SDL_hidapi.xml' path='doc/member[@name="SDL_hid_device_info.interface_class"]/*'/>
        public int interface_class;

        public int interface_subclass;

        public int interface_protocol;

        /// <include file='../Documentation/SDL_hidapi.xml' path='doc/member[@name="SDL_hid_device_info.next"]/*'/>
        [NativeTypeName("struct SDL_hid_device_info *")]
        public SDL_hid_device_info* next;
    }

    #nullable enable
    /// <include file='../Documentation/SDL_hidapi.xml' path='doc/member[@name="SDL_hid_device_info"]/*'/>
    [StructLayout(LayoutKind.Sequential)]
    public readonly unsafe partial struct SDL_hid_device_infoPtr : IEquatable<SDL_hid_device_infoPtr>
    {
        private readonly nint _value;

        public SDL_hid_device_infoPtr(SDL_hid_device_info* value) => _value = (nint)value;

        public static SDL_hid_device_infoPtr Null => default;

        public SDL_hid_device_info* Value => (SDL_hid_device_info*)_value;

        public bool IsNull => _value == 0;

        public bool IsNotNull => _value != 0;

        /// <include file='../Documentation/SDL_hidapi.xml' path='doc/member[@name="SDL_hid_device_info.path"]/*'/>
        public ReadOnlySpan<byte> path => new ReadOnlySpan<byte>(Value->path, NativeText.Length((nint)Value->path));

        public string? GetPath() => Value->path == null ? null : NativeText.Read((nint)Value->path);

        /// <include file='../Documentation/SDL_hidapi.xml' path='doc/member[@name="SDL_hid_device_info.vendor_id"]/*'/>
        public ushort vendor_id => Value->vendor_id;

        /// <include file='../Documentation/SDL_hidapi.xml' path='doc/member[@name="SDL_hid_device_info.product_id"]/*'/>
        public ushort product_id => Value->product_id;

        /// <include file='../Documentation/SDL_hidapi.xml' path='doc/member[@name="SDL_hid_device_info.serial_number"]/*'/>
        public nint serial_number => Value->serial_number;

        /// <include file='../Documentation/SDL_hidapi.xml' path='doc/member[@name="SDL_hid_device_info.release_number"]/*'/>
        public ushort release_number => Value->release_number;

        /// <include file='../Documentation/SDL_hidapi.xml' path='doc/member[@name="SDL_hid_device_info.manufacturer_string"]/*'/>
        public nint manufacturer_string => Value->manufacturer_string;

        /// <include file='../Documentation/SDL_hidapi.xml' path='doc/member[@name="SDL_hid_device_info.product_string"]/*'/>
        public nint product_string => Value->product_string;

        /// <include file='../Documentation/SDL_hidapi.xml' path='doc/member[@name="SDL_hid_device_info.usage_page"]/*'/>
        public ushort usage_page => Value->usage_page;

        /// <include file='../Documentation/SDL_hidapi.xml' path='doc/member[@name="SDL_hid_device_info.usage"]/*'/>
        public ushort usage => Value->usage;

        /// <include file='../Documentation/SDL_hidapi.xml' path='doc/member[@name="SDL_hid_device_info.interface_number"]/*'/>
        public int interface_number => Value->interface_number;

        /// <include file='../Documentation/SDL_hidapi.xml' path='doc/member[@name="SDL_hid_device_info.interface_class"]/*'/>
        public int interface_class => Value->interface_class;

        public int interface_subclass => Value->interface_subclass;

        public int interface_protocol => Value->interface_protocol;

        /// <include file='../Documentation/SDL_hidapi.xml' path='doc/member[@name="SDL_hid_device_info.next"]/*'/>
        public SDL_hid_device_infoPtr next => Value->next;

        public bool Equals(SDL_hid_device_infoPtr other) => _value == other._value;

        public override bool Equals(object? obj) => obj is SDL_hid_device_infoPtr other && Equals(other);

        public override int GetHashCode() => _value.GetHashCode();

        public static bool operator ==(SDL_hid_device_infoPtr left, SDL_hid_device_infoPtr right) => left.Equals(right);

        public static bool operator !=(SDL_hid_device_infoPtr left, SDL_hid_device_infoPtr right) => !left.Equals(right);

        public static implicit operator SDL_hid_device_infoPtr(SDL_hid_device_info* value) => new SDL_hid_device_infoPtr(value);

        public static implicit operator SDL_hid_device_info*(SDL_hid_device_infoPtr value) => value.Value;

        public static explicit operator SDL_hid_device_infoPtr(nint value) => new SDL_hid_device_infoPtr((SDL_hid_device_info*)value);

        public static explicit operator nint(SDL_hid_device_infoPtr value) => value._value;
    }
    #nullable restore

    public static unsafe partial class SDL
    {
        /// <include file='../Documentation/SDL_hidapi.xml' path='doc/member[@name="SDL_hid_init"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_hid_init();

        /// <include file='../Documentation/SDL_hidapi.xml' path='doc/member[@name="SDL_hid_exit"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_hid_exit();

        /// <include file='../Documentation/SDL_hidapi.xml' path='doc/member[@name="SDL_hid_device_change_count"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("Uint32")]
        public static partial uint SDL_hid_device_change_count();

        /// <include file='../Documentation/SDL_hidapi.xml' path='doc/member[@name="SDL_hid_enumerate"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_hid_device_infoPtr SDL_hid_enumerate([NativeTypeName("unsigned short")] ushort vendor_id, [NativeTypeName("unsigned short")] ushort product_id);

        /// <include file='../Documentation/SDL_hidapi.xml' path='doc/member[@name="SDL_hid_free_enumeration"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial void SDL_hid_free_enumeration(SDL_hid_device_infoPtr devs);

        /// <include file='../Documentation/SDL_hidapi.xml' path='doc/member[@name="SDL_hid_open"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_hid_device SDL_hid_open([NativeTypeName("unsigned short")] ushort vendor_id, [NativeTypeName("unsigned short")] ushort product_id, [NativeTypeName("const wchar_t *")] nint serial_number);

        /// <include file='../Documentation/SDL_hidapi.xml' path='doc/member[@name="SDL_hid_open_path"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_hid_device SDL_hid_open_path([NativeTypeName("const char *")] byte* path, int bExclusive);

        /// <include file='../Documentation/SDL_hidapi.xml' path='doc/member[@name="SDL_hid_write"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_hid_write(SDL_hid_device dev, [NativeTypeName("const unsigned char *")] byte* data, [NativeTypeName("size_t")] nuint length);

        /// <include file='../Documentation/SDL_hidapi.xml' path='doc/member[@name="SDL_hid_read_timeout"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_hid_read_timeout(SDL_hid_device dev, [NativeTypeName("unsigned char *")] byte* data, [NativeTypeName("size_t")] nuint length, int milliseconds);

        /// <include file='../Documentation/SDL_hidapi.xml' path='doc/member[@name="SDL_hid_read"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_hid_read(SDL_hid_device dev, [NativeTypeName("unsigned char *")] byte* data, [NativeTypeName("size_t")] nuint length);

        /// <include file='../Documentation/SDL_hidapi.xml' path='doc/member[@name="SDL_hid_set_nonblocking"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_hid_set_nonblocking(SDL_hid_device dev, int nonblock);

        /// <include file='../Documentation/SDL_hidapi.xml' path='doc/member[@name="SDL_hid_send_feature_report"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_hid_send_feature_report(SDL_hid_device dev, [NativeTypeName("const unsigned char *")] byte* data, [NativeTypeName("size_t")] nuint length);

        /// <include file='../Documentation/SDL_hidapi.xml' path='doc/member[@name="SDL_hid_get_feature_report"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_hid_get_feature_report(SDL_hid_device dev, [NativeTypeName("unsigned char *")] byte* data, [NativeTypeName("size_t")] nuint length);

        /// <include file='../Documentation/SDL_hidapi.xml' path='doc/member[@name="SDL_hid_close"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial void SDL_hid_close(SDL_hid_device dev);

        /// <include file='../Documentation/SDL_hidapi.xml' path='doc/member[@name="SDL_hid_get_manufacturer_string"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_hid_get_manufacturer_string(SDL_hid_device dev, [NativeTypeName("wchar_t *")] nint @string, [NativeTypeName("size_t")] nuint maxlen);

        /// <include file='../Documentation/SDL_hidapi.xml' path='doc/member[@name="SDL_hid_get_product_string"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_hid_get_product_string(SDL_hid_device dev, [NativeTypeName("wchar_t *")] nint @string, [NativeTypeName("size_t")] nuint maxlen);

        /// <include file='../Documentation/SDL_hidapi.xml' path='doc/member[@name="SDL_hid_get_serial_number_string"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_hid_get_serial_number_string(SDL_hid_device dev, [NativeTypeName("wchar_t *")] nint @string, [NativeTypeName("size_t")] nuint maxlen);

        /// <include file='../Documentation/SDL_hidapi.xml' path='doc/member[@name="SDL_hid_get_indexed_string"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_hid_get_indexed_string(SDL_hid_device dev, int string_index, [NativeTypeName("wchar_t *")] nint @string, [NativeTypeName("size_t")] nuint maxlen);

        /// <include file='../Documentation/SDL_hidapi.xml' path='doc/member[@name="SDL_hid_ble_scan"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial void SDL_hid_ble_scan(SDL_bool active);
    }
}
