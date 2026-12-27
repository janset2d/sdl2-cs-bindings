using System.Runtime.InteropServices;
using System.Runtime.CompilerServices;

namespace Janset.SDL2
{

    [StructLayout(LayoutKind.Sequential)]
    public unsafe partial struct SDL_hid_device_info
    {
        [NativeTypeName("char *")]
        public byte* path;

        [NativeTypeName("unsigned short")]
        public ushort vendor_id;

        [NativeTypeName("unsigned short")]
        public ushort product_id;

        [NativeTypeName("wchar_t *")]
        public nint serial_number;

        [NativeTypeName("unsigned short")]
        public ushort release_number;

        [NativeTypeName("wchar_t *")]
        public nint manufacturer_string;

        [NativeTypeName("wchar_t *")]
        public nint product_string;

        [NativeTypeName("unsigned short")]
        public ushort usage_page;

        [NativeTypeName("unsigned short")]
        public ushort usage;

        public int interface_number;

        public int interface_class;

        public int interface_subclass;

        public int interface_protocol;

        [NativeTypeName("struct SDL_hid_device_info *")]
        public SDL_hid_device_info* next;
    }

    #nullable enable
    [StructLayout(LayoutKind.Sequential)]
    public readonly unsafe partial struct SDL_hid_device_infoPtr : IEquatable<SDL_hid_device_infoPtr>
    {
        private readonly SDL_hid_device_info* _value;

        public SDL_hid_device_infoPtr(SDL_hid_device_info* value) => _value = value;

        public static SDL_hid_device_infoPtr Null => default;

        public SDL_hid_device_info* Value => _value;

        public bool IsNull => _value == null;

        public bool IsNotNull => _value != null;

        public ReadOnlySpan<byte> path => new ReadOnlySpan<byte>(_value->path, NativeText.Length((nint)_value->path));

        public string GetPath() => _value->path == null ? string.Empty : NativeText.Read((nint)_value->path);

        public ushort vendor_id => _value->vendor_id;

        public ushort product_id => _value->product_id;

        public nint serial_number => _value->serial_number;

        public ushort release_number => _value->release_number;

        public nint manufacturer_string => _value->manufacturer_string;

        public nint product_string => _value->product_string;

        public ushort usage_page => _value->usage_page;

        public ushort usage => _value->usage;

        public int interface_number => _value->interface_number;

        public int interface_class => _value->interface_class;

        public int interface_subclass => _value->interface_subclass;

        public int interface_protocol => _value->interface_protocol;

        public SDL_hid_device_infoPtr next => _value->next;

        public bool Equals(SDL_hid_device_infoPtr other) => _value == other._value;

        public override bool Equals(object? obj) => obj is SDL_hid_device_infoPtr other && Equals(other);

        public override int GetHashCode() => ((nint)_value).GetHashCode();

        public static bool operator ==(SDL_hid_device_infoPtr left, SDL_hid_device_infoPtr right) => left.Equals(right);

        public static bool operator !=(SDL_hid_device_infoPtr left, SDL_hid_device_infoPtr right) => !left.Equals(right);

        public static implicit operator SDL_hid_device_infoPtr(SDL_hid_device_info* value) => new SDL_hid_device_infoPtr(value);

        public static implicit operator SDL_hid_device_info*(SDL_hid_device_infoPtr value) => value._value;
    }
    #nullable restore

    #nullable enable
    public static unsafe partial class SDL
    {
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_hid_init();

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_hid_exit();

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("Uint32")]
        public static partial uint SDL_hid_device_change_count();

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_hid_device_infoPtr SDL_hid_enumerate([NativeTypeName("unsigned short")] ushort vendor_id, [NativeTypeName("unsigned short")] ushort product_id);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial void SDL_hid_free_enumeration(SDL_hid_device_infoPtr devs);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_hid_device SDL_hid_open([NativeTypeName("unsigned short")] ushort vendor_id, [NativeTypeName("unsigned short")] ushort product_id, [NativeTypeName("const wchar_t *")] nint serial_number);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_hid_device SDL_hid_open_path([NativeTypeName("const char *")] byte* path, int bExclusive);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_hid_write(SDL_hid_device dev, [NativeTypeName("const unsigned char *")] byte* data, [NativeTypeName("size_t")] nuint length);

        public static int SDL_hid_write(SDL_hid_device dev, ReadOnlySpan<byte> data)
        {
            byte dataEmpty = default;
            fixed (byte* dataPointer = data)
            {
                return SDL_hid_write(dev, dataPointer != null ? dataPointer : &dataEmpty, (nuint)data.Length);
            }
        }

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_hid_read_timeout(SDL_hid_device dev, [NativeTypeName("unsigned char *")] byte* data, [NativeTypeName("size_t")] nuint length, int milliseconds);

        public static int SDL_hid_read_timeout(SDL_hid_device dev, Span<byte> data, int milliseconds)
        {
            byte dataEmpty = default;
            fixed (byte* dataPointer = data)
            {
                return SDL_hid_read_timeout(dev, dataPointer != null ? dataPointer : &dataEmpty, (nuint)data.Length, milliseconds);
            }
        }

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_hid_read(SDL_hid_device dev, [NativeTypeName("unsigned char *")] byte* data, [NativeTypeName("size_t")] nuint length);

        public static int SDL_hid_read(SDL_hid_device dev, Span<byte> data)
        {
            byte dataEmpty = default;
            fixed (byte* dataPointer = data)
            {
                return SDL_hid_read(dev, dataPointer != null ? dataPointer : &dataEmpty, (nuint)data.Length);
            }
        }

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_hid_set_nonblocking(SDL_hid_device dev, int nonblock);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_hid_send_feature_report(SDL_hid_device dev, [NativeTypeName("const unsigned char *")] byte* data, [NativeTypeName("size_t")] nuint length);

        public static int SDL_hid_send_feature_report(SDL_hid_device dev, ReadOnlySpan<byte> data)
        {
            byte dataEmpty = default;
            fixed (byte* dataPointer = data)
            {
                return SDL_hid_send_feature_report(dev, dataPointer != null ? dataPointer : &dataEmpty, (nuint)data.Length);
            }
        }

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_hid_get_feature_report(SDL_hid_device dev, [NativeTypeName("unsigned char *")] byte* data, [NativeTypeName("size_t")] nuint length);

        public static int SDL_hid_get_feature_report(SDL_hid_device dev, Span<byte> data)
        {
            byte dataEmpty = default;
            fixed (byte* dataPointer = data)
            {
                return SDL_hid_get_feature_report(dev, dataPointer != null ? dataPointer : &dataEmpty, (nuint)data.Length);
            }
        }

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial void SDL_hid_close(SDL_hid_device dev);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_hid_get_manufacturer_string(SDL_hid_device dev, [NativeTypeName("wchar_t *")] nint @string, [NativeTypeName("size_t")] nuint maxlen);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_hid_get_product_string(SDL_hid_device dev, [NativeTypeName("wchar_t *")] nint @string, [NativeTypeName("size_t")] nuint maxlen);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_hid_get_serial_number_string(SDL_hid_device dev, [NativeTypeName("wchar_t *")] nint @string, [NativeTypeName("size_t")] nuint maxlen);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_hid_get_indexed_string(SDL_hid_device dev, int string_index, [NativeTypeName("wchar_t *")] nint @string, [NativeTypeName("size_t")] nuint maxlen);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial void SDL_hid_ble_scan(SDL_bool active);
    }
    #nullable restore
}
