using System.Runtime.InteropServices;
using System.Runtime.CompilerServices;

namespace Janset.SDL2
{
    [StructLayout(LayoutKind.Sequential)]
    public partial struct SDL_Surface
    {
        [NativeTypeName("Uint32")]
        public uint flags;

        public unsafe SDL_PixelFormat* format;

        public int w;

        public int h;

        public int pitch;

        [NativeTypeName("void*")]
        public unsafe nint pixels;

        [NativeTypeName("void*")]
        public nint userdata;

        public int locked;

        [NativeTypeName("void*")]
        public unsafe nint list_blitmap;

        public SDL_Rect clip_rect;

        [NativeTypeName("SDL_BlitMap*")]
        public unsafe nint map;

        public int refcount;
    }

    #nullable enable
    [StructLayout(LayoutKind.Sequential)]
    public readonly partial struct SDL_SurfacePtr : IEquatable<SDL_SurfacePtr>
    {
        private readonly nint _value;

        public unsafe SDL_SurfacePtr(SDL_Surface* value)
        {
            unsafe
            {
                _value = (nint)value;
            }
        }

        public static SDL_SurfacePtr Null => default;

        public SDL_Surface* Value
        {
            get
            {
                unsafe
                {
                    return (SDL_Surface*)_value;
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

        public uint flags
        {
            get
            {
                unsafe
                {
                    return Value->flags;
                }
            }
        }

        public SDL_PixelFormatPtr format
        {
            get
            {
                unsafe
                {
                    return Value->format;
                }
            }
        }

        public int w
        {
            get
            {
                unsafe
                {
                    return Value->w;
                }
            }
        }

        public int h
        {
            get
            {
                unsafe
                {
                    return Value->h;
                }
            }
        }

        public int pitch
        {
            get
            {
                unsafe
                {
                    return Value->pitch;
                }
            }
        }

        public nint pixels
        {
            get
            {
                unsafe
                {
                    return Value->pixels;
                }
            }
        }

        public nint userdata
        {
            get
            {
                unsafe
                {
                    return Value->userdata;
                }
            }
            set
            {
                unsafe
                {
                    Value->userdata = value;
                }
            }
        }

        public int locked
        {
            get
            {
                unsafe
                {
                    return Value->locked;
                }
            }
        }

        public SDL_Rect clip_rect
        {
            get
            {
                unsafe
                {
                    return Value->clip_rect;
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

        public bool Equals(SDL_SurfacePtr other)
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
                return obj is SDL_SurfacePtr other && Equals(other);
            }
        }

        public override int GetHashCode()
        {
            unsafe
            {
                return _value.GetHashCode();
            }
        }

        public static bool operator ==(SDL_SurfacePtr left, SDL_SurfacePtr right) => left.Equals(right);

        public static bool operator !=(SDL_SurfacePtr left, SDL_SurfacePtr right) => !left.Equals(right);

        public static unsafe implicit operator SDL_SurfacePtr(SDL_Surface* value)
        {
            unsafe
            {
                return new SDL_SurfacePtr(value);
            }
        }

        public static implicit operator SDL_Surface*(SDL_SurfacePtr value)
        {
            unsafe
            {
                return value.Value;
            }
        }

        public static unsafe explicit operator SDL_SurfacePtr(nint value)
        {
            unsafe
            {
                return new SDL_SurfacePtr((SDL_Surface*)value);
            }
        }

        public static explicit operator nint(SDL_SurfacePtr value)
        {
            unsafe
            {
                return value._value;
            }
        }
    }
    #nullable restore

    public enum SDL_YUV_CONVERSION_MODE : int
    {
        SDL_YUV_CONVERSION_JPEG,
        SDL_YUV_CONVERSION_BT601,
        SDL_YUV_CONVERSION_BT709,
        SDL_YUV_CONVERSION_AUTOMATIC,
    }

    #nullable enable
    public static partial class SDL
    {
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial SDL_SurfacePtr SDL_CreateRGBSurface([NativeTypeName("Uint32")] uint flags, int width, int height, int depth, [NativeTypeName("Uint32")] uint Rmask, [NativeTypeName("Uint32")] uint Gmask, [NativeTypeName("Uint32")] uint Bmask, [NativeTypeName("Uint32")] uint Amask);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial SDL_SurfacePtr SDL_CreateRGBSurfaceWithFormat([NativeTypeName("Uint32")] uint flags, int width, int height, int depth, [NativeTypeName("Uint32")] SDL_PixelFormatEnum format);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static unsafe partial SDL_SurfacePtr SDL_CreateRGBSurfaceFrom([NativeTypeName("void*")] nint pixels, int width, int height, int depth, int pitch, [NativeTypeName("Uint32")] uint Rmask, [NativeTypeName("Uint32")] uint Gmask, [NativeTypeName("Uint32")] uint Bmask, [NativeTypeName("Uint32")] uint Amask);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static unsafe partial SDL_SurfacePtr SDL_CreateRGBSurfaceWithFormatFrom([NativeTypeName("void*")] nint pixels, int width, int height, int depth, int pitch, [NativeTypeName("Uint32")] SDL_PixelFormatEnum format);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static unsafe partial void SDL_FreeSurface(SDL_SurfacePtr surface);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial int SDL_SetSurfacePalette(SDL_SurfacePtr surface, SDL_PalettePtr palette);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial int SDL_LockSurface(SDL_SurfacePtr surface);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial void SDL_UnlockSurface(SDL_SurfacePtr surface);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static unsafe partial SDL_SurfacePtr SDL_LoadBMP_RW(SDL_RWops src, int freesrc);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static unsafe partial int SDL_SaveBMP_RW(SDL_SurfacePtr surface, SDL_RWops dst, int freedst);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial int SDL_SetSurfaceRLE(SDL_SurfacePtr surface, int flag);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial SDL_bool SDL_HasSurfaceRLE(SDL_SurfacePtr surface);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial int SDL_SetColorKey(SDL_SurfacePtr surface, int flag, [NativeTypeName("Uint32")] uint key);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial SDL_bool SDL_HasColorKey(SDL_SurfacePtr surface);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static unsafe partial int SDL_GetColorKey(SDL_SurfacePtr surface, [NativeTypeName("Uint32 *")] uint* key);

        public static int SDL_GetColorKey(SDL_SurfacePtr surface, out uint key)
        {
            unsafe
            {
                uint keyValue = default;
                var result = SDL_GetColorKey(surface, &keyValue);
                key = keyValue;
                return result;
            }
        }

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial int SDL_SetSurfaceColorMod(SDL_SurfacePtr surface, [NativeTypeName("Uint8")] byte r, [NativeTypeName("Uint8")] byte g, [NativeTypeName("Uint8")] byte b);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static unsafe partial int SDL_GetSurfaceColorMod(SDL_SurfacePtr surface, [NativeTypeName("Uint8 *")] byte* r, [NativeTypeName("Uint8 *")] byte* g, [NativeTypeName("Uint8 *")] byte* b);

        public static int SDL_GetSurfaceColorMod(SDL_SurfacePtr surface, out byte r, out byte g, out byte b)
        {
            unsafe
            {
                byte rValue = default;
                byte gValue = default;
                byte bValue = default;
                var result = SDL_GetSurfaceColorMod(surface, &rValue, &gValue, &bValue);
                r = rValue;
                g = gValue;
                b = bValue;
                return result;
            }
        }

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial int SDL_SetSurfaceAlphaMod(SDL_SurfacePtr surface, [NativeTypeName("Uint8")] byte alpha);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static unsafe partial int SDL_GetSurfaceAlphaMod(SDL_SurfacePtr surface, [NativeTypeName("Uint8 *")] byte* alpha);

        public static int SDL_GetSurfaceAlphaMod(SDL_SurfacePtr surface, out byte alpha)
        {
            unsafe
            {
                byte alphaValue = default;
                var result = SDL_GetSurfaceAlphaMod(surface, &alphaValue);
                alpha = alphaValue;
                return result;
            }
        }

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial int SDL_SetSurfaceBlendMode(SDL_SurfacePtr surface, SDL_BlendMode blendMode);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static unsafe partial int SDL_GetSurfaceBlendMode(SDL_SurfacePtr surface, SDL_BlendMode* blendMode);

        public static int SDL_GetSurfaceBlendMode(SDL_SurfacePtr surface, out SDL_BlendMode blendMode)
        {
            unsafe
            {
                SDL_BlendMode blendModeValue = default;
                var result = SDL_GetSurfaceBlendMode(surface, &blendModeValue);
                blendMode = blendModeValue;
                return result;
            }
        }

        [LibraryImport("SDL2", EntryPoint = "SDL_SetClipRect")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static unsafe partial SDL_bool SDL_SetClipRectPtr(SDL_SurfacePtr surface, [NativeTypeName("const SDL_Rect *")] SDL_Rect* rect);

        public static SDL_bool SDL_SetClipRect(SDL_SurfacePtr surface, SDL_Rect? rect = null)
        {
            unsafe
            {
                var rectValue = rect.GetValueOrDefault();
                return SDL_SetClipRectPtr(surface, rect.HasValue ? &rectValue : null);
            }
        }

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static unsafe partial void SDL_GetClipRect(SDL_SurfacePtr surface, SDL_Rect* rect);

        public static void SDL_GetClipRect(SDL_SurfacePtr surface, out SDL_Rect rect)
        {
            unsafe
            {
                SDL_Rect rectValue = default;
                SDL_GetClipRect(surface, &rectValue);
                rect = rectValue;
            }
        }

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial SDL_SurfacePtr SDL_DuplicateSurface(SDL_SurfacePtr surface);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial SDL_SurfacePtr SDL_ConvertSurface(SDL_SurfacePtr src, [NativeTypeName("const SDL_PixelFormat *")] SDL_PixelFormatPtr fmt, [NativeTypeName("Uint32")] uint flags);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial SDL_SurfacePtr SDL_ConvertSurfaceFormat(SDL_SurfacePtr src, [NativeTypeName("Uint32")] SDL_PixelFormatEnum pixel_format, [NativeTypeName("Uint32")] uint flags);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static unsafe partial int SDL_ConvertPixels(int width, int height, [NativeTypeName("Uint32")] SDL_PixelFormatEnum src_format, [NativeTypeName("const void *")] nint src, int src_pitch, [NativeTypeName("Uint32")] SDL_PixelFormatEnum dst_format, [NativeTypeName("void*")] nint dst, int dst_pitch);

        public static int SDL_ConvertPixels(int width, int height, SDL_PixelFormatEnum src_format, ReadOnlySpan<byte> src, int src_pitch, SDL_PixelFormatEnum dst_format, Span<byte> dst, int dst_pitch)
        {
            unsafe
            {
                PixelBuffer.Require(src.Length, PixelBuffer.Pixels(src_format, width, height, src_pitch), nameof(src));
                PixelBuffer.Require(dst.Length, PixelBuffer.Pixels(dst_format, width, height, dst_pitch), nameof(dst));
                byte srcEmpty = default;
                byte dstEmpty = default;
                fixed (byte* srcPointer = src)
                fixed (byte* dstPointer = dst)
                {
                    return SDL_ConvertPixels(width, height, src_format, (nint)(srcPointer != null ? srcPointer : &srcEmpty), src_pitch, dst_format, (nint)(dstPointer != null ? dstPointer : &dstEmpty), dst_pitch);
                }
            }
        }

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static unsafe partial int SDL_PremultiplyAlpha(int width, int height, [NativeTypeName("Uint32")] SDL_PixelFormatEnum src_format, [NativeTypeName("const void *")] nint src, int src_pitch, [NativeTypeName("Uint32")] SDL_PixelFormatEnum dst_format, [NativeTypeName("void*")] nint dst, int dst_pitch);

        public static int SDL_PremultiplyAlpha(int width, int height, SDL_PixelFormatEnum src_format, ReadOnlySpan<byte> src, int src_pitch, SDL_PixelFormatEnum dst_format, Span<byte> dst, int dst_pitch)
        {
            unsafe
            {
                PixelBuffer.Require(src.Length, PixelBuffer.Pixels(src_format, width, height, src_pitch), nameof(src));
                PixelBuffer.Require(dst.Length, PixelBuffer.Pixels(dst_format, width, height, dst_pitch), nameof(dst));
                byte srcEmpty = default;
                byte dstEmpty = default;
                fixed (byte* srcPointer = src)
                fixed (byte* dstPointer = dst)
                {
                    return SDL_PremultiplyAlpha(width, height, src_format, (nint)(srcPointer != null ? srcPointer : &srcEmpty), src_pitch, dst_format, (nint)(dstPointer != null ? dstPointer : &dstEmpty), dst_pitch);
                }
            }
        }

        [LibraryImport("SDL2", EntryPoint = "SDL_FillRect")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static unsafe partial int SDL_FillRectPtr(SDL_SurfacePtr dst, [NativeTypeName("const SDL_Rect *")] SDL_Rect* rect, [NativeTypeName("Uint32")] uint color);

        public static int SDL_FillRect(SDL_SurfacePtr dst, SDL_Rect? rect, uint color)
        {
            unsafe
            {
                var rectValue = rect.GetValueOrDefault();
                return SDL_FillRectPtr(dst, rect.HasValue ? &rectValue : null, color);
            }
        }

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static unsafe partial int SDL_FillRects(SDL_SurfacePtr dst, [NativeTypeName("const SDL_Rect *")] SDL_Rect* rects, int count, [NativeTypeName("Uint32")] uint color);

        public static int SDL_FillRects(SDL_SurfacePtr dst, ReadOnlySpan<SDL_Rect> rects, uint color)
        {
            unsafe
            {
                SDL_Rect rectsEmpty = default;
                fixed (SDL_Rect* rectsPointer = rects)
                {
                    return SDL_FillRects(dst, rectsPointer != null ? rectsPointer : &rectsEmpty, rects.Length, color);
                }
            }
        }

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static unsafe partial int SDL_UpperBlit(SDL_SurfacePtr src, [NativeTypeName("const SDL_Rect *")] SDL_Rect* srcrect, SDL_SurfacePtr dst, SDL_Rect* dstrect);

        public static int SDL_UpperBlit(SDL_SurfacePtr src, SDL_Rect? srcrect, SDL_SurfacePtr dst, ref SDL_Rect dstrect)
        {
            unsafe
            {
                var srcrectValue = srcrect.GetValueOrDefault();
                fixed (SDL_Rect* dstrectPointer = &dstrect)
                {
                    return SDL_UpperBlit(src, srcrect.HasValue ? &srcrectValue : null, dst, dstrectPointer);
                }
            }
        }

        public static int SDL_UpperBlit(SDL_SurfacePtr src, SDL_Rect? srcrect, SDL_SurfacePtr dst)
        {
            unsafe
            {
                var srcrectValue = srcrect.GetValueOrDefault();
                return SDL_UpperBlit(src, srcrect.HasValue ? &srcrectValue : null, dst, null);
            }
        }

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static unsafe partial int SDL_LowerBlit(SDL_SurfacePtr src, SDL_Rect* srcrect, SDL_SurfacePtr dst, SDL_Rect* dstrect);

        [LibraryImport("SDL2", EntryPoint = "SDL_SoftStretch")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static unsafe partial int SDL_SoftStretchPtr(SDL_SurfacePtr src, [NativeTypeName("const SDL_Rect *")] SDL_Rect* srcrect, SDL_SurfacePtr dst, [NativeTypeName("const SDL_Rect *")] SDL_Rect* dstrect);

        public static int SDL_SoftStretch(SDL_SurfacePtr src, SDL_Rect? srcrect, SDL_SurfacePtr dst, SDL_Rect? dstrect = null)
        {
            unsafe
            {
                var srcrectValue = srcrect.GetValueOrDefault();
                var dstrectValue = dstrect.GetValueOrDefault();
                return SDL_SoftStretchPtr(src, srcrect.HasValue ? &srcrectValue : null, dst, dstrect.HasValue ? &dstrectValue : null);
            }
        }

        [LibraryImport("SDL2", EntryPoint = "SDL_SoftStretchLinear")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static unsafe partial int SDL_SoftStretchLinearPtr(SDL_SurfacePtr src, [NativeTypeName("const SDL_Rect *")] SDL_Rect* srcrect, SDL_SurfacePtr dst, [NativeTypeName("const SDL_Rect *")] SDL_Rect* dstrect);

        public static int SDL_SoftStretchLinear(SDL_SurfacePtr src, SDL_Rect? srcrect, SDL_SurfacePtr dst, SDL_Rect? dstrect = null)
        {
            unsafe
            {
                var srcrectValue = srcrect.GetValueOrDefault();
                var dstrectValue = dstrect.GetValueOrDefault();
                return SDL_SoftStretchLinearPtr(src, srcrect.HasValue ? &srcrectValue : null, dst, dstrect.HasValue ? &dstrectValue : null);
            }
        }

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static unsafe partial int SDL_UpperBlitScaled(SDL_SurfacePtr src, [NativeTypeName("const SDL_Rect *")] SDL_Rect* srcrect, SDL_SurfacePtr dst, SDL_Rect* dstrect);

        public static int SDL_UpperBlitScaled(SDL_SurfacePtr src, SDL_Rect? srcrect, SDL_SurfacePtr dst, ref SDL_Rect dstrect)
        {
            unsafe
            {
                var srcrectValue = srcrect.GetValueOrDefault();
                fixed (SDL_Rect* dstrectPointer = &dstrect)
                {
                    return SDL_UpperBlitScaled(src, srcrect.HasValue ? &srcrectValue : null, dst, dstrectPointer);
                }
            }
        }

        public static int SDL_UpperBlitScaled(SDL_SurfacePtr src, SDL_Rect? srcrect, SDL_SurfacePtr dst)
        {
            unsafe
            {
                var srcrectValue = srcrect.GetValueOrDefault();
                return SDL_UpperBlitScaled(src, srcrect.HasValue ? &srcrectValue : null, dst, null);
            }
        }

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static unsafe partial int SDL_LowerBlitScaled(SDL_SurfacePtr src, SDL_Rect* srcrect, SDL_SurfacePtr dst, SDL_Rect* dstrect);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial void SDL_SetYUVConversionMode(SDL_YUV_CONVERSION_MODE mode);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial SDL_YUV_CONVERSION_MODE SDL_GetYUVConversionMode();

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial SDL_YUV_CONVERSION_MODE SDL_GetYUVConversionModeForResolution(int width, int height);

        [NativeTypeName("#define SDL_SWSURFACE 0")]
        public const int SDL_SWSURFACE = 0;

        [NativeTypeName("#define SDL_PREALLOC 0x00000001")]
        public const int SDL_PREALLOC = 0x00000001;

        [NativeTypeName("#define SDL_RLEACCEL 0x00000002")]
        public const int SDL_RLEACCEL = 0x00000002;

        [NativeTypeName("#define SDL_DONTFREE 0x00000004")]
        public const int SDL_DONTFREE = 0x00000004;

        [NativeTypeName("#define SDL_SIMD_ALIGNED 0x00000008")]
        public const int SDL_SIMD_ALIGNED = 0x00000008;
    }
    #nullable restore
}
