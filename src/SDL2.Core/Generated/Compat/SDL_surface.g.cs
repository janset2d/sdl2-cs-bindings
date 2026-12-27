using System.Runtime.InteropServices;

namespace Janset.SDL2
{
    /// <include file='../Documentation/SDL_surface.xml' path='doc/member[@name="SDL_Surface"]/*'/>
    [StructLayout(LayoutKind.Sequential)]
    public unsafe partial struct SDL_Surface
    {
        /// <include file='../Documentation/SDL_surface.xml' path='doc/member[@name="SDL_Surface.flags"]/*'/>
        [NativeTypeName("Uint32")]
        public uint flags;

        /// <include file='../Documentation/SDL_surface.xml' path='doc/member[@name="SDL_Surface.format"]/*'/>
        public SDL_PixelFormat* format;

        /// <include file='../Documentation/SDL_surface.xml' path='doc/member[@name="SDL_Surface.w"]/*'/>
        public int w;

        /// <include file='../Documentation/SDL_surface.xml' path='doc/member[@name="SDL_Surface.h"]/*'/>
        public int h;

        /// <include file='../Documentation/SDL_surface.xml' path='doc/member[@name="SDL_Surface.pitch"]/*'/>
        public int pitch;

        /// <include file='../Documentation/SDL_surface.xml' path='doc/member[@name="SDL_Surface.pixels"]/*'/>
        [NativeTypeName("void*")]
        public nint pixels;

        /// <include file='../Documentation/SDL_surface.xml' path='doc/member[@name="SDL_Surface.userdata"]/*'/>
        [NativeTypeName("void*")]
        public nint userdata;

        /// <include file='../Documentation/SDL_surface.xml' path='doc/member[@name="SDL_Surface.locked"]/*'/>
        public int locked;

        /// <include file='../Documentation/SDL_surface.xml' path='doc/member[@name="SDL_Surface.list_blitmap"]/*'/>
        [NativeTypeName("void*")]
        public nint list_blitmap;

        /// <include file='../Documentation/SDL_surface.xml' path='doc/member[@name="SDL_Surface.clip_rect"]/*'/>
        public SDL_Rect clip_rect;

        /// <include file='../Documentation/SDL_surface.xml' path='doc/member[@name="SDL_Surface.map"]/*'/>
        [NativeTypeName("SDL_BlitMap*")]
        public nint map;

        /// <include file='../Documentation/SDL_surface.xml' path='doc/member[@name="SDL_Surface.refcount"]/*'/>
        public int refcount;
    }

    #nullable enable
    /// <include file='../Documentation/SDL_surface.xml' path='doc/member[@name="SDL_Surface"]/*'/>
    [StructLayout(LayoutKind.Sequential)]
    public readonly unsafe partial struct SDL_SurfacePtr : IEquatable<SDL_SurfacePtr>
    {
        private readonly nint _value;

        public SDL_SurfacePtr(SDL_Surface* value) => _value = (nint)value;

        public static SDL_SurfacePtr Null => default;

        public SDL_Surface* Value => (SDL_Surface*)_value;

        public bool IsNull => _value == 0;

        public bool IsNotNull => _value != 0;

        /// <include file='../Documentation/SDL_surface.xml' path='doc/member[@name="SDL_Surface.flags"]/*'/>
        public uint flags => Value->flags;

        /// <include file='../Documentation/SDL_surface.xml' path='doc/member[@name="SDL_Surface.format"]/*'/>
        public SDL_PixelFormatPtr format => Value->format;

        /// <include file='../Documentation/SDL_surface.xml' path='doc/member[@name="SDL_Surface.w"]/*'/>
        public int w => Value->w;

        /// <include file='../Documentation/SDL_surface.xml' path='doc/member[@name="SDL_Surface.h"]/*'/>
        public int h => Value->h;

        /// <include file='../Documentation/SDL_surface.xml' path='doc/member[@name="SDL_Surface.pitch"]/*'/>
        public int pitch => Value->pitch;

        /// <include file='../Documentation/SDL_surface.xml' path='doc/member[@name="SDL_Surface.pixels"]/*'/>
        public nint pixels => Value->pixels;

        /// <include file='../Documentation/SDL_surface.xml' path='doc/member[@name="SDL_Surface.userdata"]/*'/>
        public nint userdata
        {
            get => Value->userdata;
            set => Value->userdata = value;
        }

        /// <include file='../Documentation/SDL_surface.xml' path='doc/member[@name="SDL_Surface.locked"]/*'/>
        public int locked => Value->locked;

        /// <include file='../Documentation/SDL_surface.xml' path='doc/member[@name="SDL_Surface.clip_rect"]/*'/>
        public SDL_Rect clip_rect => Value->clip_rect;

        /// <include file='../Documentation/SDL_surface.xml' path='doc/member[@name="SDL_Surface.refcount"]/*'/>
        public int refcount => Value->refcount;

        public bool Equals(SDL_SurfacePtr other) => _value == other._value;

        public override bool Equals(object? obj) => obj is SDL_SurfacePtr other && Equals(other);

        public override int GetHashCode() => _value.GetHashCode();

        public static bool operator ==(SDL_SurfacePtr left, SDL_SurfacePtr right) => left.Equals(right);

        public static bool operator !=(SDL_SurfacePtr left, SDL_SurfacePtr right) => !left.Equals(right);

        public static implicit operator SDL_SurfacePtr(SDL_Surface* value) => new SDL_SurfacePtr(value);

        public static implicit operator SDL_Surface*(SDL_SurfacePtr value) => value.Value;

        public static explicit operator SDL_SurfacePtr(nint value) => new SDL_SurfacePtr((SDL_Surface*)value);

        public static explicit operator nint(SDL_SurfacePtr value) => value._value;
    }
    #nullable restore

    /// <include file='../Documentation/SDL_surface.xml' path='doc/member[@name="SDL_YUV_CONVERSION_MODE"]/*'/>
    public enum SDL_YUV_CONVERSION_MODE : int
    {
        /// <include file='../Documentation/SDL_surface.xml' path='doc/member[@name="SDL_YUV_CONVERSION_MODE.SDL_YUV_CONVERSION_JPEG"]/*'/>
        SDL_YUV_CONVERSION_JPEG,
        /// <include file='../Documentation/SDL_surface.xml' path='doc/member[@name="SDL_YUV_CONVERSION_MODE.SDL_YUV_CONVERSION_BT601"]/*'/>
        SDL_YUV_CONVERSION_BT601,
        /// <include file='../Documentation/SDL_surface.xml' path='doc/member[@name="SDL_YUV_CONVERSION_MODE.SDL_YUV_CONVERSION_BT709"]/*'/>
        SDL_YUV_CONVERSION_BT709,
        /// <include file='../Documentation/SDL_surface.xml' path='doc/member[@name="SDL_YUV_CONVERSION_MODE.SDL_YUV_CONVERSION_AUTOMATIC"]/*'/>
        SDL_YUV_CONVERSION_AUTOMATIC,
    }

    #nullable enable
    public static unsafe partial class SDL
    {
        /// <include file='../Documentation/SDL_surface.xml' path='doc/member[@name="SDL_CreateRGBSurface"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_SurfacePtr SDL_CreateRGBSurface([NativeTypeName("Uint32")] uint flags, int width, int height, int depth, [NativeTypeName("Uint32")] uint Rmask, [NativeTypeName("Uint32")] uint Gmask, [NativeTypeName("Uint32")] uint Bmask, [NativeTypeName("Uint32")] uint Amask);

        /// <include file='../Documentation/SDL_surface.xml' path='doc/member[@name="SDL_CreateRGBSurfaceWithFormat"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_SurfacePtr SDL_CreateRGBSurfaceWithFormat([NativeTypeName("Uint32")] uint flags, int width, int height, int depth, [NativeTypeName("Uint32")] SDL_PixelFormatEnum format);

        /// <include file='../Documentation/SDL_surface.xml' path='doc/member[@name="SDL_CreateRGBSurfaceFrom"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_SurfacePtr SDL_CreateRGBSurfaceFrom([NativeTypeName("void*")] nint pixels, int width, int height, int depth, int pitch, [NativeTypeName("Uint32")] uint Rmask, [NativeTypeName("Uint32")] uint Gmask, [NativeTypeName("Uint32")] uint Bmask, [NativeTypeName("Uint32")] uint Amask);

        /// <include file='../Documentation/SDL_surface.xml' path='doc/member[@name="SDL_CreateRGBSurfaceWithFormatFrom"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_SurfacePtr SDL_CreateRGBSurfaceWithFormatFrom([NativeTypeName("void*")] nint pixels, int width, int height, int depth, int pitch, [NativeTypeName("Uint32")] SDL_PixelFormatEnum format);

        /// <include file='../Documentation/SDL_surface.xml' path='doc/member[@name="SDL_FreeSurface"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SDL_FreeSurface(SDL_SurfacePtr surface);

        /// <include file='../Documentation/SDL_surface.xml' path='doc/member[@name="SDL_SetSurfacePalette"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_SetSurfacePalette(SDL_SurfacePtr surface, SDL_PalettePtr palette);

        /// <include file='../Documentation/SDL_surface.xml' path='doc/member[@name="SDL_LockSurface"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_LockSurface(SDL_SurfacePtr surface);

        /// <include file='../Documentation/SDL_surface.xml' path='doc/member[@name="SDL_UnlockSurface"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SDL_UnlockSurface(SDL_SurfacePtr surface);

        /// <include file='../Documentation/SDL_surface.xml' path='doc/member[@name="SDL_LoadBMP_RW"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_SurfacePtr SDL_LoadBMP_RW(SDL_RWops src, int freesrc);

        /// <include file='../Documentation/SDL_surface.xml' path='doc/member[@name="SDL_SaveBMP_RW"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_SaveBMP_RW(SDL_SurfacePtr surface, SDL_RWops dst, int freedst);

        /// <include file='../Documentation/SDL_surface.xml' path='doc/member[@name="SDL_SetSurfaceRLE"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_SetSurfaceRLE(SDL_SurfacePtr surface, int flag);

        /// <include file='../Documentation/SDL_surface.xml' path='doc/member[@name="SDL_HasSurfaceRLE"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_bool SDL_HasSurfaceRLE(SDL_SurfacePtr surface);

        /// <include file='../Documentation/SDL_surface.xml' path='doc/member[@name="SDL_SetColorKey"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_SetColorKey(SDL_SurfacePtr surface, int flag, [NativeTypeName("Uint32")] uint key);

        /// <include file='../Documentation/SDL_surface.xml' path='doc/member[@name="SDL_HasColorKey"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_bool SDL_HasColorKey(SDL_SurfacePtr surface);

        /// <include file='../Documentation/SDL_surface.xml' path='doc/member[@name="SDL_GetColorKey"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_GetColorKey(SDL_SurfacePtr surface, [NativeTypeName("Uint32 *")] uint* key);

        /// <include file='../Documentation/SDL_surface.xml' path='doc/member[@name="SDL_GetColorKey(SDL_SurfacePtr, out uint)"]/*'/>
        public static int SDL_GetColorKey(SDL_SurfacePtr surface, out uint key)
        {
            uint keyValue = default;
            var result = SDL_GetColorKey(surface, &keyValue);
            key = keyValue;
            return result;
        }

        /// <include file='../Documentation/SDL_surface.xml' path='doc/member[@name="SDL_SetSurfaceColorMod"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_SetSurfaceColorMod(SDL_SurfacePtr surface, [NativeTypeName("Uint8")] byte r, [NativeTypeName("Uint8")] byte g, [NativeTypeName("Uint8")] byte b);

        /// <include file='../Documentation/SDL_surface.xml' path='doc/member[@name="SDL_GetSurfaceColorMod"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_GetSurfaceColorMod(SDL_SurfacePtr surface, [NativeTypeName("Uint8 *")] byte* r, [NativeTypeName("Uint8 *")] byte* g, [NativeTypeName("Uint8 *")] byte* b);

        /// <include file='../Documentation/SDL_surface.xml' path='doc/member[@name="SDL_GetSurfaceColorMod(SDL_SurfacePtr, out byte, out byte, out byte)"]/*'/>
        public static int SDL_GetSurfaceColorMod(SDL_SurfacePtr surface, out byte r, out byte g, out byte b)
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

        /// <include file='../Documentation/SDL_surface.xml' path='doc/member[@name="SDL_SetSurfaceAlphaMod"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_SetSurfaceAlphaMod(SDL_SurfacePtr surface, [NativeTypeName("Uint8")] byte alpha);

        /// <include file='../Documentation/SDL_surface.xml' path='doc/member[@name="SDL_GetSurfaceAlphaMod"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_GetSurfaceAlphaMod(SDL_SurfacePtr surface, [NativeTypeName("Uint8 *")] byte* alpha);

        /// <include file='../Documentation/SDL_surface.xml' path='doc/member[@name="SDL_GetSurfaceAlphaMod(SDL_SurfacePtr, out byte)"]/*'/>
        public static int SDL_GetSurfaceAlphaMod(SDL_SurfacePtr surface, out byte alpha)
        {
            byte alphaValue = default;
            var result = SDL_GetSurfaceAlphaMod(surface, &alphaValue);
            alpha = alphaValue;
            return result;
        }

        /// <include file='../Documentation/SDL_surface.xml' path='doc/member[@name="SDL_SetSurfaceBlendMode"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_SetSurfaceBlendMode(SDL_SurfacePtr surface, SDL_BlendMode blendMode);

        /// <include file='../Documentation/SDL_surface.xml' path='doc/member[@name="SDL_GetSurfaceBlendMode"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_GetSurfaceBlendMode(SDL_SurfacePtr surface, SDL_BlendMode* blendMode);

        /// <include file='../Documentation/SDL_surface.xml' path='doc/member[@name="SDL_GetSurfaceBlendMode(SDL_SurfacePtr, out SDL_BlendMode)"]/*'/>
        public static int SDL_GetSurfaceBlendMode(SDL_SurfacePtr surface, out SDL_BlendMode blendMode)
        {
            SDL_BlendMode blendModeValue = default;
            var result = SDL_GetSurfaceBlendMode(surface, &blendModeValue);
            blendMode = blendModeValue;
            return result;
        }

        /// <include file='../Documentation/SDL_surface.xml' path='doc/member[@name="SDL_SetClipRect"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, EntryPoint = "SDL_SetClipRect")]
        public static extern SDL_bool SDL_SetClipRectPtr(SDL_SurfacePtr surface, [NativeTypeName("const SDL_Rect *")] SDL_Rect* rect);

        /// <include file='../Documentation/SDL_surface.xml' path='doc/member[@name="SDL_SetClipRect(SDL_SurfacePtr, SDL_Rect?)"]/*'/>
        public static SDL_bool SDL_SetClipRect(SDL_SurfacePtr surface, SDL_Rect? rect = null)
        {
            var rectValue = rect.GetValueOrDefault();
            return SDL_SetClipRectPtr(surface, rect.HasValue ? &rectValue : null);
        }

        /// <include file='../Documentation/SDL_surface.xml' path='doc/member[@name="SDL_GetClipRect"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SDL_GetClipRect(SDL_SurfacePtr surface, SDL_Rect* rect);

        /// <include file='../Documentation/SDL_surface.xml' path='doc/member[@name="SDL_GetClipRect(SDL_SurfacePtr, out SDL_Rect)"]/*'/>
        public static void SDL_GetClipRect(SDL_SurfacePtr surface, out SDL_Rect rect)
        {
            SDL_Rect rectValue = default;
            SDL_GetClipRect(surface, &rectValue);
            rect = rectValue;
        }

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_SurfacePtr SDL_DuplicateSurface(SDL_SurfacePtr surface);

        /// <include file='../Documentation/SDL_surface.xml' path='doc/member[@name="SDL_ConvertSurface"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_SurfacePtr SDL_ConvertSurface(SDL_SurfacePtr src, [NativeTypeName("const SDL_PixelFormat *")] SDL_PixelFormatPtr fmt, [NativeTypeName("Uint32")] uint flags);

        /// <include file='../Documentation/SDL_surface.xml' path='doc/member[@name="SDL_ConvertSurfaceFormat"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_SurfacePtr SDL_ConvertSurfaceFormat(SDL_SurfacePtr src, [NativeTypeName("Uint32")] SDL_PixelFormatEnum pixel_format, [NativeTypeName("Uint32")] uint flags);

        /// <include file='../Documentation/SDL_surface.xml' path='doc/member[@name="SDL_ConvertPixels"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_ConvertPixels(int width, int height, [NativeTypeName("Uint32")] SDL_PixelFormatEnum src_format, [NativeTypeName("const void *")] nint src, int src_pitch, [NativeTypeName("Uint32")] SDL_PixelFormatEnum dst_format, [NativeTypeName("void*")] nint dst, int dst_pitch);

        /// <include file='../Documentation/SDL_surface.xml' path='doc/member[@name="SDL_ConvertPixels(int, int, SDL_PixelFormatEnum, ReadOnlySpan{byte}, int, SDL_PixelFormatEnum, Span{byte}, int)"]/*'/>
        public static int SDL_ConvertPixels(int width, int height, SDL_PixelFormatEnum src_format, ReadOnlySpan<byte> src, int src_pitch, SDL_PixelFormatEnum dst_format, Span<byte> dst, int dst_pitch)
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

        /// <include file='../Documentation/SDL_surface.xml' path='doc/member[@name="SDL_PremultiplyAlpha"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_PremultiplyAlpha(int width, int height, [NativeTypeName("Uint32")] SDL_PixelFormatEnum src_format, [NativeTypeName("const void *")] nint src, int src_pitch, [NativeTypeName("Uint32")] SDL_PixelFormatEnum dst_format, [NativeTypeName("void*")] nint dst, int dst_pitch);

        /// <include file='../Documentation/SDL_surface.xml' path='doc/member[@name="SDL_PremultiplyAlpha(int, int, SDL_PixelFormatEnum, ReadOnlySpan{byte}, int, SDL_PixelFormatEnum, Span{byte}, int)"]/*'/>
        public static int SDL_PremultiplyAlpha(int width, int height, SDL_PixelFormatEnum src_format, ReadOnlySpan<byte> src, int src_pitch, SDL_PixelFormatEnum dst_format, Span<byte> dst, int dst_pitch)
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

        /// <include file='../Documentation/SDL_surface.xml' path='doc/member[@name="SDL_FillRect"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, EntryPoint = "SDL_FillRect")]
        public static extern int SDL_FillRectPtr(SDL_SurfacePtr dst, [NativeTypeName("const SDL_Rect *")] SDL_Rect* rect, [NativeTypeName("Uint32")] uint color);

        /// <include file='../Documentation/SDL_surface.xml' path='doc/member[@name="SDL_FillRect(SDL_SurfacePtr, SDL_Rect?, uint)"]/*'/>
        public static int SDL_FillRect(SDL_SurfacePtr dst, SDL_Rect? rect, uint color)
        {
            var rectValue = rect.GetValueOrDefault();
            return SDL_FillRectPtr(dst, rect.HasValue ? &rectValue : null, color);
        }

        /// <include file='../Documentation/SDL_surface.xml' path='doc/member[@name="SDL_FillRects"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_FillRects(SDL_SurfacePtr dst, [NativeTypeName("const SDL_Rect *")] SDL_Rect* rects, int count, [NativeTypeName("Uint32")] uint color);

        /// <include file='../Documentation/SDL_surface.xml' path='doc/member[@name="SDL_FillRects(SDL_SurfacePtr, ReadOnlySpan{SDL_Rect}, uint)"]/*'/>
        public static int SDL_FillRects(SDL_SurfacePtr dst, ReadOnlySpan<SDL_Rect> rects, uint color)
        {
            SDL_Rect rectsEmpty = default;
            fixed (SDL_Rect* rectsPointer = rects)
            {
                return SDL_FillRects(dst, rectsPointer != null ? rectsPointer : &rectsEmpty, rects.Length, color);
            }
        }

        /// <include file='../Documentation/SDL_surface.xml' path='doc/member[@name="SDL_UpperBlit"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_UpperBlit(SDL_SurfacePtr src, [NativeTypeName("const SDL_Rect *")] SDL_Rect* srcrect, SDL_SurfacePtr dst, SDL_Rect* dstrect);

        /// <include file='../Documentation/SDL_surface.xml' path='doc/member[@name="SDL_UpperBlit(SDL_SurfacePtr, SDL_Rect?, SDL_SurfacePtr, ref SDL_Rect)"]/*'/>
        public static int SDL_UpperBlit(SDL_SurfacePtr src, SDL_Rect? srcrect, SDL_SurfacePtr dst, ref SDL_Rect dstrect)
        {
            var srcrectValue = srcrect.GetValueOrDefault();
            fixed (SDL_Rect* dstrectPointer = &dstrect)
            {
                return SDL_UpperBlit(src, srcrect.HasValue ? &srcrectValue : null, dst, dstrectPointer);
            }
        }

        /// <include file='../Documentation/SDL_surface.xml' path='doc/member[@name="SDL_UpperBlit(SDL_SurfacePtr, SDL_Rect?, SDL_SurfacePtr)"]/*'/>
        public static int SDL_UpperBlit(SDL_SurfacePtr src, SDL_Rect? srcrect, SDL_SurfacePtr dst)
        {
            var srcrectValue = srcrect.GetValueOrDefault();
            return SDL_UpperBlit(src, srcrect.HasValue ? &srcrectValue : null, dst, null);
        }

        /// <include file='../Documentation/SDL_surface.xml' path='doc/member[@name="SDL_LowerBlit"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_LowerBlit(SDL_SurfacePtr src, SDL_Rect* srcrect, SDL_SurfacePtr dst, SDL_Rect* dstrect);

        /// <include file='../Documentation/SDL_surface.xml' path='doc/member[@name="SDL_SoftStretch"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, EntryPoint = "SDL_SoftStretch")]
        public static extern int SDL_SoftStretchPtr(SDL_SurfacePtr src, [NativeTypeName("const SDL_Rect *")] SDL_Rect* srcrect, SDL_SurfacePtr dst, [NativeTypeName("const SDL_Rect *")] SDL_Rect* dstrect);

        /// <include file='../Documentation/SDL_surface.xml' path='doc/member[@name="SDL_SoftStretch(SDL_SurfacePtr, SDL_Rect?, SDL_SurfacePtr, SDL_Rect?)"]/*'/>
        public static int SDL_SoftStretch(SDL_SurfacePtr src, SDL_Rect? srcrect, SDL_SurfacePtr dst, SDL_Rect? dstrect = null)
        {
            var srcrectValue = srcrect.GetValueOrDefault();
            var dstrectValue = dstrect.GetValueOrDefault();
            return SDL_SoftStretchPtr(src, srcrect.HasValue ? &srcrectValue : null, dst, dstrect.HasValue ? &dstrectValue : null);
        }

        /// <include file='../Documentation/SDL_surface.xml' path='doc/member[@name="SDL_SoftStretchLinear"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, EntryPoint = "SDL_SoftStretchLinear")]
        public static extern int SDL_SoftStretchLinearPtr(SDL_SurfacePtr src, [NativeTypeName("const SDL_Rect *")] SDL_Rect* srcrect, SDL_SurfacePtr dst, [NativeTypeName("const SDL_Rect *")] SDL_Rect* dstrect);

        /// <include file='../Documentation/SDL_surface.xml' path='doc/member[@name="SDL_SoftStretchLinear(SDL_SurfacePtr, SDL_Rect?, SDL_SurfacePtr, SDL_Rect?)"]/*'/>
        public static int SDL_SoftStretchLinear(SDL_SurfacePtr src, SDL_Rect? srcrect, SDL_SurfacePtr dst, SDL_Rect? dstrect = null)
        {
            var srcrectValue = srcrect.GetValueOrDefault();
            var dstrectValue = dstrect.GetValueOrDefault();
            return SDL_SoftStretchLinearPtr(src, srcrect.HasValue ? &srcrectValue : null, dst, dstrect.HasValue ? &dstrectValue : null);
        }

        /// <include file='../Documentation/SDL_surface.xml' path='doc/member[@name="SDL_UpperBlitScaled"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_UpperBlitScaled(SDL_SurfacePtr src, [NativeTypeName("const SDL_Rect *")] SDL_Rect* srcrect, SDL_SurfacePtr dst, SDL_Rect* dstrect);

        /// <include file='../Documentation/SDL_surface.xml' path='doc/member[@name="SDL_UpperBlitScaled(SDL_SurfacePtr, SDL_Rect?, SDL_SurfacePtr, ref SDL_Rect)"]/*'/>
        public static int SDL_UpperBlitScaled(SDL_SurfacePtr src, SDL_Rect? srcrect, SDL_SurfacePtr dst, ref SDL_Rect dstrect)
        {
            var srcrectValue = srcrect.GetValueOrDefault();
            fixed (SDL_Rect* dstrectPointer = &dstrect)
            {
                return SDL_UpperBlitScaled(src, srcrect.HasValue ? &srcrectValue : null, dst, dstrectPointer);
            }
        }

        /// <include file='../Documentation/SDL_surface.xml' path='doc/member[@name="SDL_UpperBlitScaled(SDL_SurfacePtr, SDL_Rect?, SDL_SurfacePtr)"]/*'/>
        public static int SDL_UpperBlitScaled(SDL_SurfacePtr src, SDL_Rect? srcrect, SDL_SurfacePtr dst)
        {
            var srcrectValue = srcrect.GetValueOrDefault();
            return SDL_UpperBlitScaled(src, srcrect.HasValue ? &srcrectValue : null, dst, null);
        }

        /// <include file='../Documentation/SDL_surface.xml' path='doc/member[@name="SDL_LowerBlitScaled"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_LowerBlitScaled(SDL_SurfacePtr src, SDL_Rect* srcrect, SDL_SurfacePtr dst, SDL_Rect* dstrect);

        /// <include file='../Documentation/SDL_surface.xml' path='doc/member[@name="SDL_SetYUVConversionMode"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SDL_SetYUVConversionMode(SDL_YUV_CONVERSION_MODE mode);

        /// <include file='../Documentation/SDL_surface.xml' path='doc/member[@name="SDL_GetYUVConversionMode"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_YUV_CONVERSION_MODE SDL_GetYUVConversionMode();

        /// <include file='../Documentation/SDL_surface.xml' path='doc/member[@name="SDL_GetYUVConversionModeForResolution"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_YUV_CONVERSION_MODE SDL_GetYUVConversionModeForResolution(int width, int height);

        /// <include file='../Documentation/SDL_surface.xml' path='doc/member[@name="SDL_SWSURFACE"]/*'/>
        [NativeTypeName("#define SDL_SWSURFACE 0")]
        public const int SDL_SWSURFACE = 0;

        /// <include file='../Documentation/SDL_surface.xml' path='doc/member[@name="SDL_PREALLOC"]/*'/>
        [NativeTypeName("#define SDL_PREALLOC 0x00000001")]
        public const int SDL_PREALLOC = 0x00000001;

        /// <include file='../Documentation/SDL_surface.xml' path='doc/member[@name="SDL_RLEACCEL"]/*'/>
        [NativeTypeName("#define SDL_RLEACCEL 0x00000002")]
        public const int SDL_RLEACCEL = 0x00000002;

        /// <include file='../Documentation/SDL_surface.xml' path='doc/member[@name="SDL_DONTFREE"]/*'/>
        [NativeTypeName("#define SDL_DONTFREE 0x00000004")]
        public const int SDL_DONTFREE = 0x00000004;

        /// <include file='../Documentation/SDL_surface.xml' path='doc/member[@name="SDL_SIMD_ALIGNED"]/*'/>
        [NativeTypeName("#define SDL_SIMD_ALIGNED 0x00000008")]
        public const int SDL_SIMD_ALIGNED = 0x00000008;
    }
    #nullable restore
}
