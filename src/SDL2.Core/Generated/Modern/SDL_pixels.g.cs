using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using static Janset.SDL2.SDL_ArrayOrder;
using static Janset.SDL2.SDL_BitmapOrder;
using static Janset.SDL2.SDL_PackedLayout;
using static Janset.SDL2.SDL_PackedOrder;
using static Janset.SDL2.SDL_PixelType;

namespace Janset.SDL2
{
    public enum SDL_PixelType : int
    {
        SDL_PIXELTYPE_UNKNOWN,
        SDL_PIXELTYPE_INDEX1,
        SDL_PIXELTYPE_INDEX4,
        SDL_PIXELTYPE_INDEX8,
        SDL_PIXELTYPE_PACKED8,
        SDL_PIXELTYPE_PACKED16,
        SDL_PIXELTYPE_PACKED32,
        SDL_PIXELTYPE_ARRAYU8,
        SDL_PIXELTYPE_ARRAYU16,
        SDL_PIXELTYPE_ARRAYU32,
        SDL_PIXELTYPE_ARRAYF16,
        SDL_PIXELTYPE_ARRAYF32,
        SDL_PIXELTYPE_INDEX2,
    }

    public enum SDL_BitmapOrder : int
    {
        SDL_BITMAPORDER_NONE,
        SDL_BITMAPORDER_4321,
        SDL_BITMAPORDER_1234,
    }

    public enum SDL_PackedOrder : int
    {
        SDL_PACKEDORDER_NONE,
        SDL_PACKEDORDER_XRGB,
        SDL_PACKEDORDER_RGBX,
        SDL_PACKEDORDER_ARGB,
        SDL_PACKEDORDER_RGBA,
        SDL_PACKEDORDER_XBGR,
        SDL_PACKEDORDER_BGRX,
        SDL_PACKEDORDER_ABGR,
        SDL_PACKEDORDER_BGRA,
    }

    public enum SDL_ArrayOrder : int
    {
        SDL_ARRAYORDER_NONE,
        SDL_ARRAYORDER_RGB,
        SDL_ARRAYORDER_RGBA,
        SDL_ARRAYORDER_ARGB,
        SDL_ARRAYORDER_BGR,
        SDL_ARRAYORDER_BGRA,
        SDL_ARRAYORDER_ABGR,
    }

    public enum SDL_PackedLayout : int
    {
        SDL_PACKEDLAYOUT_NONE,
        SDL_PACKEDLAYOUT_332,
        SDL_PACKEDLAYOUT_4444,
        SDL_PACKEDLAYOUT_1555,
        SDL_PACKEDLAYOUT_5551,
        SDL_PACKEDLAYOUT_565,
        SDL_PACKEDLAYOUT_8888,
        SDL_PACKEDLAYOUT_2101010,
        SDL_PACKEDLAYOUT_1010102,
    }

    [NativeTypeName("int")]
    public enum SDL_PixelFormatEnum : uint
    {
        SDL_PIXELFORMAT_UNKNOWN,
        SDL_PIXELFORMAT_INDEX1LSB = ((1 << 28) | ((SDL_PIXELTYPE_INDEX1) << 24) | ((SDL_BITMAPORDER_4321) << 20) | ((0) << 16) | ((1) << 8) | ((0) << 0)),
        SDL_PIXELFORMAT_INDEX1MSB = ((1 << 28) | ((SDL_PIXELTYPE_INDEX1) << 24) | ((SDL_BITMAPORDER_1234) << 20) | ((0) << 16) | ((1) << 8) | ((0) << 0)),
        SDL_PIXELFORMAT_INDEX2LSB = ((1 << 28) | ((SDL_PIXELTYPE_INDEX2) << 24) | ((SDL_BITMAPORDER_4321) << 20) | ((0) << 16) | ((2) << 8) | ((0) << 0)),
        SDL_PIXELFORMAT_INDEX2MSB = ((1 << 28) | ((SDL_PIXELTYPE_INDEX2) << 24) | ((SDL_BITMAPORDER_1234) << 20) | ((0) << 16) | ((2) << 8) | ((0) << 0)),
        SDL_PIXELFORMAT_INDEX4LSB = ((1 << 28) | ((SDL_PIXELTYPE_INDEX4) << 24) | ((SDL_BITMAPORDER_4321) << 20) | ((0) << 16) | ((4) << 8) | ((0) << 0)),
        SDL_PIXELFORMAT_INDEX4MSB = ((1 << 28) | ((SDL_PIXELTYPE_INDEX4) << 24) | ((SDL_BITMAPORDER_1234) << 20) | ((0) << 16) | ((4) << 8) | ((0) << 0)),
        SDL_PIXELFORMAT_INDEX8 = ((1 << 28) | ((SDL_PIXELTYPE_INDEX8) << 24) | ((0) << 20) | ((0) << 16) | ((8) << 8) | ((1) << 0)),
        SDL_PIXELFORMAT_RGB332 = ((1 << 28) | ((SDL_PIXELTYPE_PACKED8) << 24) | ((SDL_PACKEDORDER_XRGB) << 20) | ((SDL_PACKEDLAYOUT_332) << 16) | ((8) << 8) | ((1) << 0)),
        SDL_PIXELFORMAT_XRGB4444 = ((1 << 28) | ((SDL_PIXELTYPE_PACKED16) << 24) | ((SDL_PACKEDORDER_XRGB) << 20) | ((SDL_PACKEDLAYOUT_4444) << 16) | ((12) << 8) | ((2) << 0)),
        SDL_PIXELFORMAT_RGB444 = SDL_PIXELFORMAT_XRGB4444,
        SDL_PIXELFORMAT_XBGR4444 = ((1 << 28) | ((SDL_PIXELTYPE_PACKED16) << 24) | ((SDL_PACKEDORDER_XBGR) << 20) | ((SDL_PACKEDLAYOUT_4444) << 16) | ((12) << 8) | ((2) << 0)),
        SDL_PIXELFORMAT_BGR444 = SDL_PIXELFORMAT_XBGR4444,
        SDL_PIXELFORMAT_XRGB1555 = ((1 << 28) | ((SDL_PIXELTYPE_PACKED16) << 24) | ((SDL_PACKEDORDER_XRGB) << 20) | ((SDL_PACKEDLAYOUT_1555) << 16) | ((15) << 8) | ((2) << 0)),
        SDL_PIXELFORMAT_RGB555 = SDL_PIXELFORMAT_XRGB1555,
        SDL_PIXELFORMAT_XBGR1555 = ((1 << 28) | ((SDL_PIXELTYPE_PACKED16) << 24) | ((SDL_PACKEDORDER_XBGR) << 20) | ((SDL_PACKEDLAYOUT_1555) << 16) | ((15) << 8) | ((2) << 0)),
        SDL_PIXELFORMAT_BGR555 = SDL_PIXELFORMAT_XBGR1555,
        SDL_PIXELFORMAT_ARGB4444 = ((1 << 28) | ((SDL_PIXELTYPE_PACKED16) << 24) | ((SDL_PACKEDORDER_ARGB) << 20) | ((SDL_PACKEDLAYOUT_4444) << 16) | ((16) << 8) | ((2) << 0)),
        SDL_PIXELFORMAT_RGBA4444 = ((1 << 28) | ((SDL_PIXELTYPE_PACKED16) << 24) | ((SDL_PACKEDORDER_RGBA) << 20) | ((SDL_PACKEDLAYOUT_4444) << 16) | ((16) << 8) | ((2) << 0)),
        SDL_PIXELFORMAT_ABGR4444 = ((1 << 28) | ((SDL_PIXELTYPE_PACKED16) << 24) | ((SDL_PACKEDORDER_ABGR) << 20) | ((SDL_PACKEDLAYOUT_4444) << 16) | ((16) << 8) | ((2) << 0)),
        SDL_PIXELFORMAT_BGRA4444 = ((1 << 28) | ((SDL_PIXELTYPE_PACKED16) << 24) | ((SDL_PACKEDORDER_BGRA) << 20) | ((SDL_PACKEDLAYOUT_4444) << 16) | ((16) << 8) | ((2) << 0)),
        SDL_PIXELFORMAT_ARGB1555 = ((1 << 28) | ((SDL_PIXELTYPE_PACKED16) << 24) | ((SDL_PACKEDORDER_ARGB) << 20) | ((SDL_PACKEDLAYOUT_1555) << 16) | ((16) << 8) | ((2) << 0)),
        SDL_PIXELFORMAT_RGBA5551 = ((1 << 28) | ((SDL_PIXELTYPE_PACKED16) << 24) | ((SDL_PACKEDORDER_RGBA) << 20) | ((SDL_PACKEDLAYOUT_5551) << 16) | ((16) << 8) | ((2) << 0)),
        SDL_PIXELFORMAT_ABGR1555 = ((1 << 28) | ((SDL_PIXELTYPE_PACKED16) << 24) | ((SDL_PACKEDORDER_ABGR) << 20) | ((SDL_PACKEDLAYOUT_1555) << 16) | ((16) << 8) | ((2) << 0)),
        SDL_PIXELFORMAT_BGRA5551 = ((1 << 28) | ((SDL_PIXELTYPE_PACKED16) << 24) | ((SDL_PACKEDORDER_BGRA) << 20) | ((SDL_PACKEDLAYOUT_5551) << 16) | ((16) << 8) | ((2) << 0)),
        SDL_PIXELFORMAT_RGB565 = ((1 << 28) | ((SDL_PIXELTYPE_PACKED16) << 24) | ((SDL_PACKEDORDER_XRGB) << 20) | ((SDL_PACKEDLAYOUT_565) << 16) | ((16) << 8) | ((2) << 0)),
        SDL_PIXELFORMAT_BGR565 = ((1 << 28) | ((SDL_PIXELTYPE_PACKED16) << 24) | ((SDL_PACKEDORDER_XBGR) << 20) | ((SDL_PACKEDLAYOUT_565) << 16) | ((16) << 8) | ((2) << 0)),
        SDL_PIXELFORMAT_RGB24 = ((1 << 28) | ((SDL_PIXELTYPE_ARRAYU8) << 24) | ((SDL_ARRAYORDER_RGB) << 20) | ((0) << 16) | ((24) << 8) | ((3) << 0)),
        SDL_PIXELFORMAT_BGR24 = ((1 << 28) | ((SDL_PIXELTYPE_ARRAYU8) << 24) | ((SDL_ARRAYORDER_BGR) << 20) | ((0) << 16) | ((24) << 8) | ((3) << 0)),
        SDL_PIXELFORMAT_XRGB8888 = ((1 << 28) | ((SDL_PIXELTYPE_PACKED32) << 24) | ((SDL_PACKEDORDER_XRGB) << 20) | ((SDL_PACKEDLAYOUT_8888) << 16) | ((24) << 8) | ((4) << 0)),
        SDL_PIXELFORMAT_RGB888 = SDL_PIXELFORMAT_XRGB8888,
        SDL_PIXELFORMAT_RGBX8888 = ((1 << 28) | ((SDL_PIXELTYPE_PACKED32) << 24) | ((SDL_PACKEDORDER_RGBX) << 20) | ((SDL_PACKEDLAYOUT_8888) << 16) | ((24) << 8) | ((4) << 0)),
        SDL_PIXELFORMAT_XBGR8888 = ((1 << 28) | ((SDL_PIXELTYPE_PACKED32) << 24) | ((SDL_PACKEDORDER_XBGR) << 20) | ((SDL_PACKEDLAYOUT_8888) << 16) | ((24) << 8) | ((4) << 0)),
        SDL_PIXELFORMAT_BGR888 = SDL_PIXELFORMAT_XBGR8888,
        SDL_PIXELFORMAT_BGRX8888 = ((1 << 28) | ((SDL_PIXELTYPE_PACKED32) << 24) | ((SDL_PACKEDORDER_BGRX) << 20) | ((SDL_PACKEDLAYOUT_8888) << 16) | ((24) << 8) | ((4) << 0)),
        SDL_PIXELFORMAT_ARGB8888 = ((1 << 28) | ((SDL_PIXELTYPE_PACKED32) << 24) | ((SDL_PACKEDORDER_ARGB) << 20) | ((SDL_PACKEDLAYOUT_8888) << 16) | ((32) << 8) | ((4) << 0)),
        SDL_PIXELFORMAT_RGBA8888 = ((1 << 28) | ((SDL_PIXELTYPE_PACKED32) << 24) | ((SDL_PACKEDORDER_RGBA) << 20) | ((SDL_PACKEDLAYOUT_8888) << 16) | ((32) << 8) | ((4) << 0)),
        SDL_PIXELFORMAT_ABGR8888 = ((1 << 28) | ((SDL_PIXELTYPE_PACKED32) << 24) | ((SDL_PACKEDORDER_ABGR) << 20) | ((SDL_PACKEDLAYOUT_8888) << 16) | ((32) << 8) | ((4) << 0)),
        SDL_PIXELFORMAT_BGRA8888 = ((1 << 28) | ((SDL_PIXELTYPE_PACKED32) << 24) | ((SDL_PACKEDORDER_BGRA) << 20) | ((SDL_PACKEDLAYOUT_8888) << 16) | ((32) << 8) | ((4) << 0)),
        SDL_PIXELFORMAT_ARGB2101010 = ((1 << 28) | ((SDL_PIXELTYPE_PACKED32) << 24) | ((SDL_PACKEDORDER_ARGB) << 20) | ((SDL_PACKEDLAYOUT_2101010) << 16) | ((32) << 8) | ((4) << 0)),
        SDL_PIXELFORMAT_RGBA32 = SDL_PIXELFORMAT_ABGR8888,
        SDL_PIXELFORMAT_ARGB32 = SDL_PIXELFORMAT_BGRA8888,
        SDL_PIXELFORMAT_BGRA32 = SDL_PIXELFORMAT_ARGB8888,
        SDL_PIXELFORMAT_ABGR32 = SDL_PIXELFORMAT_RGBA8888,
        SDL_PIXELFORMAT_RGBX32 = SDL_PIXELFORMAT_XBGR8888,
        SDL_PIXELFORMAT_XRGB32 = SDL_PIXELFORMAT_BGRX8888,
        SDL_PIXELFORMAT_BGRX32 = SDL_PIXELFORMAT_XRGB8888,
        SDL_PIXELFORMAT_XBGR32 = SDL_PIXELFORMAT_RGBX8888,
        SDL_PIXELFORMAT_YV12 = (unchecked(((uint)((byte)('Y')) << 0) | ((uint)((byte)('V')) << 8) | ((uint)((byte)('1')) << 16) | ((uint)((byte)('2')) << 24))),
        SDL_PIXELFORMAT_IYUV = (unchecked(((uint)((byte)('I')) << 0) | ((uint)((byte)('Y')) << 8) | ((uint)((byte)('U')) << 16) | ((uint)((byte)('V')) << 24))),
        SDL_PIXELFORMAT_YUY2 = (unchecked(((uint)((byte)('Y')) << 0) | ((uint)((byte)('U')) << 8) | ((uint)((byte)('Y')) << 16) | ((uint)((byte)('2')) << 24))),
        SDL_PIXELFORMAT_UYVY = (unchecked(((uint)((byte)('U')) << 0) | ((uint)((byte)('Y')) << 8) | ((uint)((byte)('V')) << 16) | ((uint)((byte)('Y')) << 24))),
        SDL_PIXELFORMAT_YVYU = (unchecked(((uint)((byte)('Y')) << 0) | ((uint)((byte)('V')) << 8) | ((uint)((byte)('Y')) << 16) | ((uint)((byte)('U')) << 24))),
        SDL_PIXELFORMAT_NV12 = (unchecked(((uint)((byte)('N')) << 0) | ((uint)((byte)('V')) << 8) | ((uint)((byte)('1')) << 16) | ((uint)((byte)('2')) << 24))),
        SDL_PIXELFORMAT_NV21 = (unchecked(((uint)((byte)('N')) << 0) | ((uint)((byte)('V')) << 8) | ((uint)((byte)('2')) << 16) | ((uint)((byte)('1')) << 24))),
        SDL_PIXELFORMAT_EXTERNAL_OES = (unchecked(((uint)((byte)('O')) << 0) | ((uint)((byte)('E')) << 8) | ((uint)((byte)('S')) << 16) | ((uint)((byte)(' ')) << 24))),
    }

    [StructLayout(LayoutKind.Sequential)]
    public partial struct SDL_Color
    {
        [NativeTypeName("Uint8")]
        public byte r;

        [NativeTypeName("Uint8")]
        public byte g;

        [NativeTypeName("Uint8")]
        public byte b;

        [NativeTypeName("Uint8")]
        public byte a;
    }

    [StructLayout(LayoutKind.Sequential)]
    public partial struct SDL_Palette
    {
        public int ncolors;

        public unsafe SDL_Color* colors;

        [NativeTypeName("Uint32")]
        public uint version;

        public int refcount;
    }

    #nullable enable
    [StructLayout(LayoutKind.Sequential)]
    public readonly partial struct SDL_PalettePtr : IEquatable<SDL_PalettePtr>
    {
        private readonly nint _value;

        public unsafe SDL_PalettePtr(SDL_Palette* value)
        {
            unsafe
            {
                _value = (nint)value;
            }
        }

        public static SDL_PalettePtr Null => default;

        public SDL_Palette* Value
        {
            get
            {
                unsafe
                {
                    return (SDL_Palette*)_value;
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

        public int ncolors
        {
            get
            {
                unsafe
                {
                    return Value->ncolors;
                }
            }
        }

        public ReadOnlySpan<SDL_Color> colors
        {
            get
            {
                unsafe
                {
                    return new ReadOnlySpan<SDL_Color>(Value->colors, checked((int)Value->ncolors));
                }
            }
        }

        public uint version
        {
            get
            {
                unsafe
                {
                    return Value->version;
                }
            }
        }

        public int refcount
        {
            get
            {
                unsafe
                {
                    return Value->refcount;
                }
            }
        }

        public bool Equals(SDL_PalettePtr other)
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
                return obj is SDL_PalettePtr other && Equals(other);
            }
        }

        public override int GetHashCode()
        {
            unsafe
            {
                return _value.GetHashCode();
            }
        }

        public static bool operator ==(SDL_PalettePtr left, SDL_PalettePtr right) => left.Equals(right);

        public static bool operator !=(SDL_PalettePtr left, SDL_PalettePtr right) => !left.Equals(right);

        public static unsafe implicit operator SDL_PalettePtr(SDL_Palette* value)
        {
            unsafe
            {
                return new SDL_PalettePtr(value);
            }
        }

        public static implicit operator SDL_Palette*(SDL_PalettePtr value)
        {
            unsafe
            {
                return value.Value;
            }
        }

        public static unsafe explicit operator SDL_PalettePtr(nint value)
        {
            unsafe
            {
                return new SDL_PalettePtr((SDL_Palette*)value);
            }
        }

        public static explicit operator nint(SDL_PalettePtr value)
        {
            unsafe
            {
                return value._value;
            }
        }
    }
    #nullable restore

    [StructLayout(LayoutKind.Sequential)]
    public partial struct SDL_PixelFormat
    {
        [NativeTypeName("Uint32")]
        public SDL_PixelFormatEnum format;

        public unsafe SDL_Palette* palette;

        [NativeTypeName("Uint8")]
        public byte BitsPerPixel;

        [NativeTypeName("Uint8")]
        public byte BytesPerPixel;

        [NativeTypeName("Uint8[2]")]
        public fixed byte padding[2];

        [NativeTypeName("Uint32")]
        public uint Rmask;

        [NativeTypeName("Uint32")]
        public uint Gmask;

        [NativeTypeName("Uint32")]
        public uint Bmask;

        [NativeTypeName("Uint32")]
        public uint Amask;

        [NativeTypeName("Uint8")]
        public byte Rloss;

        [NativeTypeName("Uint8")]
        public byte Gloss;

        [NativeTypeName("Uint8")]
        public byte Bloss;

        [NativeTypeName("Uint8")]
        public byte Aloss;

        [NativeTypeName("Uint8")]
        public byte Rshift;

        [NativeTypeName("Uint8")]
        public byte Gshift;

        [NativeTypeName("Uint8")]
        public byte Bshift;

        [NativeTypeName("Uint8")]
        public byte Ashift;

        public int refcount;

        [NativeTypeName("struct SDL_PixelFormat *")]
        public unsafe SDL_PixelFormat* next;
    }

    #nullable enable
    [StructLayout(LayoutKind.Sequential)]
    public readonly partial struct SDL_PixelFormatPtr : IEquatable<SDL_PixelFormatPtr>
    {
        private readonly nint _value;

        public unsafe SDL_PixelFormatPtr(SDL_PixelFormat* value)
        {
            unsafe
            {
                _value = (nint)value;
            }
        }

        public static SDL_PixelFormatPtr Null => default;

        public SDL_PixelFormat* Value
        {
            get
            {
                unsafe
                {
                    return (SDL_PixelFormat*)_value;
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

        public SDL_PixelFormatEnum format
        {
            get
            {
                unsafe
                {
                    return Value->format;
                }
            }
        }

        public SDL_PalettePtr palette
        {
            get
            {
                unsafe
                {
                    return Value->palette;
                }
            }
        }

        public byte BitsPerPixel
        {
            get
            {
                unsafe
                {
                    return Value->BitsPerPixel;
                }
            }
        }

        public byte BytesPerPixel
        {
            get
            {
                unsafe
                {
                    return Value->BytesPerPixel;
                }
            }
        }

        public uint Rmask
        {
            get
            {
                unsafe
                {
                    return Value->Rmask;
                }
            }
        }

        public uint Gmask
        {
            get
            {
                unsafe
                {
                    return Value->Gmask;
                }
            }
        }

        public uint Bmask
        {
            get
            {
                unsafe
                {
                    return Value->Bmask;
                }
            }
        }

        public uint Amask
        {
            get
            {
                unsafe
                {
                    return Value->Amask;
                }
            }
        }

        public byte Rloss
        {
            get
            {
                unsafe
                {
                    return Value->Rloss;
                }
            }
        }

        public byte Gloss
        {
            get
            {
                unsafe
                {
                    return Value->Gloss;
                }
            }
        }

        public byte Bloss
        {
            get
            {
                unsafe
                {
                    return Value->Bloss;
                }
            }
        }

        public byte Aloss
        {
            get
            {
                unsafe
                {
                    return Value->Aloss;
                }
            }
        }

        public byte Rshift
        {
            get
            {
                unsafe
                {
                    return Value->Rshift;
                }
            }
        }

        public byte Gshift
        {
            get
            {
                unsafe
                {
                    return Value->Gshift;
                }
            }
        }

        public byte Bshift
        {
            get
            {
                unsafe
                {
                    return Value->Bshift;
                }
            }
        }

        public byte Ashift
        {
            get
            {
                unsafe
                {
                    return Value->Ashift;
                }
            }
        }

        public int refcount
        {
            get
            {
                unsafe
                {
                    return Value->refcount;
                }
            }
        }

        public bool Equals(SDL_PixelFormatPtr other)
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
                return obj is SDL_PixelFormatPtr other && Equals(other);
            }
        }

        public override int GetHashCode()
        {
            unsafe
            {
                return _value.GetHashCode();
            }
        }

        public static bool operator ==(SDL_PixelFormatPtr left, SDL_PixelFormatPtr right) => left.Equals(right);

        public static bool operator !=(SDL_PixelFormatPtr left, SDL_PixelFormatPtr right) => !left.Equals(right);

        public static unsafe implicit operator SDL_PixelFormatPtr(SDL_PixelFormat* value)
        {
            unsafe
            {
                return new SDL_PixelFormatPtr(value);
            }
        }

        public static implicit operator SDL_PixelFormat*(SDL_PixelFormatPtr value)
        {
            unsafe
            {
                return value.Value;
            }
        }

        public static unsafe explicit operator SDL_PixelFormatPtr(nint value)
        {
            unsafe
            {
                return new SDL_PixelFormatPtr((SDL_PixelFormat*)value);
            }
        }

        public static explicit operator nint(SDL_PixelFormatPtr value)
        {
            unsafe
            {
                return value._value;
            }
        }
    }
    #nullable restore

    #nullable enable
    public static partial class SDL
    {
        [LibraryImport("SDL2", EntryPoint = "SDL_GetPixelFormatName")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("const char *")]
        public static safe partial byte* SDL_GetPixelFormatNamePtr([NativeTypeName("Uint32")] SDL_PixelFormatEnum format);

        public static string SDL_GetPixelFormatName(SDL_PixelFormatEnum format)
        {
            unsafe
            {
                var result = (nint)SDL_GetPixelFormatNamePtr(format);
                return result == 0 ? string.Empty : NativeText.Read(result);
            }
        }

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static unsafe partial SDL_bool SDL_PixelFormatEnumToMasks([NativeTypeName("Uint32")] SDL_PixelFormatEnum format, int* bpp, [NativeTypeName("Uint32 *")] uint* Rmask, [NativeTypeName("Uint32 *")] uint* Gmask, [NativeTypeName("Uint32 *")] uint* Bmask, [NativeTypeName("Uint32 *")] uint* Amask);

        public static SDL_bool SDL_PixelFormatEnumToMasks(SDL_PixelFormatEnum format, out int bpp, out uint Rmask, out uint Gmask, out uint Bmask, out uint Amask)
        {
            unsafe
            {
                int bppValue = default;
                uint RmaskValue = default;
                uint GmaskValue = default;
                uint BmaskValue = default;
                uint AmaskValue = default;
                var result = SDL_PixelFormatEnumToMasks(format, &bppValue, &RmaskValue, &GmaskValue, &BmaskValue, &AmaskValue);
                bpp = bppValue;
                Rmask = RmaskValue;
                Gmask = GmaskValue;
                Bmask = BmaskValue;
                Amask = AmaskValue;
                return result;
            }
        }

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("Uint32")]
        public static safe partial SDL_PixelFormatEnum SDL_MasksToPixelFormatEnum(int bpp, [NativeTypeName("Uint32")] uint Rmask, [NativeTypeName("Uint32")] uint Gmask, [NativeTypeName("Uint32")] uint Bmask, [NativeTypeName("Uint32")] uint Amask);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial SDL_PixelFormatPtr SDL_AllocFormat([NativeTypeName("Uint32")] SDL_PixelFormatEnum pixel_format);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static unsafe partial void SDL_FreeFormat(SDL_PixelFormatPtr format);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial SDL_PalettePtr SDL_AllocPalette(int ncolors);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial int SDL_SetPixelFormatPalette(SDL_PixelFormatPtr format, SDL_PalettePtr palette);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static unsafe partial int SDL_SetPaletteColors(SDL_PalettePtr palette, [NativeTypeName("const SDL_Color *")] SDL_Color* colors, int firstcolor, int ncolors);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static unsafe partial void SDL_FreePalette(SDL_PalettePtr palette);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("Uint32")]
        public static safe partial uint SDL_MapRGB([NativeTypeName("const SDL_PixelFormat *")] SDL_PixelFormatPtr format, [NativeTypeName("Uint8")] byte r, [NativeTypeName("Uint8")] byte g, [NativeTypeName("Uint8")] byte b);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("Uint32")]
        public static safe partial uint SDL_MapRGBA([NativeTypeName("const SDL_PixelFormat *")] SDL_PixelFormatPtr format, [NativeTypeName("Uint8")] byte r, [NativeTypeName("Uint8")] byte g, [NativeTypeName("Uint8")] byte b, [NativeTypeName("Uint8")] byte a);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static unsafe partial void SDL_GetRGB([NativeTypeName("Uint32")] uint pixel, [NativeTypeName("const SDL_PixelFormat *")] SDL_PixelFormatPtr format, [NativeTypeName("Uint8 *")] byte* r, [NativeTypeName("Uint8 *")] byte* g, [NativeTypeName("Uint8 *")] byte* b);

        public static void SDL_GetRGB(uint pixel, SDL_PixelFormatPtr format, out byte r, out byte g, out byte b)
        {
            unsafe
            {
                byte rValue = default;
                byte gValue = default;
                byte bValue = default;
                SDL_GetRGB(pixel, format, &rValue, &gValue, &bValue);
                r = rValue;
                g = gValue;
                b = bValue;
            }
        }

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static unsafe partial void SDL_GetRGBA([NativeTypeName("Uint32")] uint pixel, [NativeTypeName("const SDL_PixelFormat *")] SDL_PixelFormatPtr format, [NativeTypeName("Uint8 *")] byte* r, [NativeTypeName("Uint8 *")] byte* g, [NativeTypeName("Uint8 *")] byte* b, [NativeTypeName("Uint8 *")] byte* a);

        public static void SDL_GetRGBA(uint pixel, SDL_PixelFormatPtr format, out byte r, out byte g, out byte b, out byte a)
        {
            unsafe
            {
                byte rValue = default;
                byte gValue = default;
                byte bValue = default;
                byte aValue = default;
                SDL_GetRGBA(pixel, format, &rValue, &gValue, &bValue, &aValue);
                r = rValue;
                g = gValue;
                b = bValue;
                a = aValue;
            }
        }

        [LibraryImport("SDL2", EntryPoint = "SDL_CalculateGammaRamp")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static unsafe partial void SDL_CalculateGammaRampPtr(float gamma, [NativeTypeName("Uint16 *")] ushort* ramp);

        public static void SDL_CalculateGammaRamp(float gamma, Span<ushort> ramp)
        {
            unsafe
            {
                if (ramp.Length < 256)
                {
                    throw new ArgumentException("It needs 256 elements.", nameof(ramp));
                }

                fixed (ushort* rampPointer = ramp)
                {
                    SDL_CalculateGammaRampPtr(gamma, rampPointer);
                }
            }
        }

        [NativeTypeName("#define SDL_ALPHA_OPAQUE 255")]
        public const int SDL_ALPHA_OPAQUE = 255;

        [NativeTypeName("#define SDL_ALPHA_TRANSPARENT 0")]
        public const int SDL_ALPHA_TRANSPARENT = 0;
    }
    #nullable restore
}
