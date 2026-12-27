using System.Runtime.InteropServices;
using System.Runtime.CompilerServices;

namespace Janset.SDL2
{

    [StructLayout(LayoutKind.Sequential)]
    public partial struct SDL_hid_device_info
    {
        [NativeTypeName("char *")]
        public unsafe byte* path;

        [NativeTypeName("unsigned short")]
        public ushort vendor_id;

        [NativeTypeName("unsigned short")]
        public ushort product_id;

        [NativeTypeName("wchar_t *")]
        public unsafe nint serial_number;

        [NativeTypeName("unsigned short")]
        public ushort release_number;

        [NativeTypeName("wchar_t *")]
        public unsafe nint manufacturer_string;

        [NativeTypeName("wchar_t *")]
        public unsafe nint product_string;

        [NativeTypeName("unsigned short")]
        public ushort usage_page;

        [NativeTypeName("unsigned short")]
        public ushort usage;

        public int interface_number;

        public int interface_class;

        public int interface_subclass;

        public int interface_protocol;

        [NativeTypeName("struct SDL_hid_device_info *")]
        public unsafe SDL_hid_device_info* next;
    }

    #nullable enable
    [StructLayout(LayoutKind.Sequential)]
    public readonly partial struct SDL_hid_device_infoPtr : IEquatable<SDL_hid_device_infoPtr>
    {
        private readonly nint _value;

        public unsafe SDL_hid_device_infoPtr(SDL_hid_device_info* value)
        {
            unsafe
            {
                _value = (nint)value;
            }
        }

        public static SDL_hid_device_infoPtr Null => default;

        public SDL_hid_device_info* Value
        {
            get
            {
                unsafe
                {
                    return (SDL_hid_device_info*)_value;
                }
            }
        }

        public bool IsNull
        {
            get
            {
                unsafe
                {
                    return _value == 0;
                }
            }
        }

        public bool IsNotNull
        {
            get
            {
                unsafe
                {
                    return _value != 0;
                }
            }
        }

        public ReadOnlySpan<byte> path
        {
            get
            {
                unsafe
                {
                    return new ReadOnlySpan<byte>(Value->path, NativeText.Length((nint)Value->path));
                }
            }
        }

        public string? GetPath()
        {
            unsafe
            {
                return Value->path == null ? null : NativeText.Read((nint)Value->path);
            }
        }

        public ushort vendor_id
        {
            get
            {
                unsafe
                {
                    return Value->vendor_id;
                }
            }
        }

        public ushort product_id
        {
            get
            {
                unsafe
                {
                    return Value->product_id;
                }
            }
        }

        public nint serial_number
        {
            get
            {
                unsafe
                {
                    return Value->serial_number;
                }
            }
        }

        public ushort release_number
        {
            get
            {
                unsafe
                {
                    return Value->release_number;
                }
            }
        }

        public nint manufacturer_string
        {
            get
            {
                unsafe
                {
                    return Value->manufacturer_string;
                }
            }
        }

        public nint product_string
        {
            get
            {
                unsafe
                {
                    return Value->product_string;
                }
            }
        }

        public ushort usage_page
        {
            get
            {
                unsafe
                {
                    return Value->usage_page;
                }
            }
        }

        public ushort usage
        {
            get
            {
                unsafe
                {
                    return Value->usage;
                }
            }
        }

        public int interface_number
        {
            get
            {
                unsafe
                {
                    return Value->interface_number;
                }
            }
        }

        public int interface_class
        {
            get
            {
                unsafe
                {
                    return Value->interface_class;
                }
            }
        }

        public int interface_subclass
        {
            get
            {
                unsafe
                {
                    return Value->interface_subclass;
                }
            }
        }

        public int interface_protocol
        {
            get
            {
                unsafe
                {
                    return Value->interface_protocol;
                }
            }
        }

        public SDL_hid_device_infoPtr next
        {
            get
            {
                unsafe
                {
                    return Value->next;
                }
            }
        }

        public bool Equals(SDL_hid_device_infoPtr other)
        {
            unsafe
            {
                return _value == other._value;
            }
        }

        public override bool Equals(object? obj)
        {
            unsafe
            {
                return obj is SDL_hid_device_infoPtr other && Equals(other);
            }
        }

        public override int GetHashCode()
        {
            unsafe
            {
                return _value.GetHashCode();
            }
        }

        public static bool operator ==(SDL_hid_device_infoPtr left, SDL_hid_device_infoPtr right) => left.Equals(right);

        public static bool operator !=(SDL_hid_device_infoPtr left, SDL_hid_device_infoPtr right) => !left.Equals(right);

        public static unsafe implicit operator SDL_hid_device_infoPtr(SDL_hid_device_info* value)
        {
            unsafe
            {
                return new SDL_hid_device_infoPtr(value);
            }
        }

        public static implicit operator SDL_hid_device_info*(SDL_hid_device_infoPtr value)
        {
            unsafe
            {
                return value.Value;
            }
        }

        public static unsafe explicit operator SDL_hid_device_infoPtr(nint value)
        {
            unsafe
            {
                return new SDL_hid_device_infoPtr((SDL_hid_device_info*)value);
            }
        }

        public static explicit operator nint(SDL_hid_device_infoPtr value)
        {
            unsafe
            {
                return value._value;
            }
        }
    }
    #nullable restore

    public static partial class SDL
    {
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial int SDL_hid_init();

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial int SDL_hid_exit();

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("Uint32")]
        public static safe partial uint SDL_hid_device_change_count();

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial SDL_hid_device_infoPtr SDL_hid_enumerate([NativeTypeName("unsigned short")] ushort vendor_id, [NativeTypeName("unsigned short")] ushort product_id);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static unsafe partial void SDL_hid_free_enumeration(SDL_hid_device_infoPtr devs);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static unsafe partial SDL_hid_device SDL_hid_open([NativeTypeName("unsigned short")] ushort vendor_id, [NativeTypeName("unsigned short")] ushort product_id, [NativeTypeName("const wchar_t *")] nint serial_number);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static unsafe partial SDL_hid_device SDL_hid_open_path([NativeTypeName("const char *")] byte* path, int bExclusive);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static unsafe partial int SDL_hid_write(SDL_hid_device dev, [NativeTypeName("const unsigned char *")] byte* data, [NativeTypeName("size_t")] nuint length);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static unsafe partial int SDL_hid_read_timeout(SDL_hid_device dev, [NativeTypeName("unsigned char *")] byte* data, [NativeTypeName("size_t")] nuint length, int milliseconds);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static unsafe partial int SDL_hid_read(SDL_hid_device dev, [NativeTypeName("unsigned char *")] byte* data, [NativeTypeName("size_t")] nuint length);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial int SDL_hid_set_nonblocking(SDL_hid_device dev, int nonblock);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static unsafe partial int SDL_hid_send_feature_report(SDL_hid_device dev, [NativeTypeName("const unsigned char *")] byte* data, [NativeTypeName("size_t")] nuint length);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static unsafe partial int SDL_hid_get_feature_report(SDL_hid_device dev, [NativeTypeName("unsigned char *")] byte* data, [NativeTypeName("size_t")] nuint length);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static unsafe partial void SDL_hid_close(SDL_hid_device dev);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static unsafe partial int SDL_hid_get_manufacturer_string(SDL_hid_device dev, [NativeTypeName("wchar_t *")] nint @string, [NativeTypeName("size_t")] nuint maxlen);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static unsafe partial int SDL_hid_get_product_string(SDL_hid_device dev, [NativeTypeName("wchar_t *")] nint @string, [NativeTypeName("size_t")] nuint maxlen);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static unsafe partial int SDL_hid_get_serial_number_string(SDL_hid_device dev, [NativeTypeName("wchar_t *")] nint @string, [NativeTypeName("size_t")] nuint maxlen);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static unsafe partial int SDL_hid_get_indexed_string(SDL_hid_device dev, int string_index, [NativeTypeName("wchar_t *")] nint @string, [NativeTypeName("size_t")] nuint maxlen);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial void SDL_hid_ble_scan(SDL_bool active);
    }
}
