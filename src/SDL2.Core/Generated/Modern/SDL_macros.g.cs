using static Janset.SDL2.SDL_ArrayOrder;
using static Janset.SDL2.SDL_PackedOrder;
using static Janset.SDL2.SDL_PixelFormatEnum;
using static Janset.SDL2.SDL_PixelType;
using static Janset.SDL2.SDL_bool;
using static Janset.SDL2.SDL_errorcode;
using static Janset.SDL2.WindowShapeMode;

namespace Janset.SDL2
{
    #nullable enable
    public static unsafe partial class SDL
    {
        /// <include file='../Documentation/SDL_atomic.xml' path='doc/member[@name="SDL_AtomicIncRef"]/*'/>
        public static int SDL_AtomicIncRef(SDL_atomic_t* a)
        {
            return SDL_AtomicAdd(a, 1);
        }

        /// <include file='../Documentation/SDL_atomic.xml' path='doc/member[@name="SDL_AtomicIncRef(ref SDL_atomic_t)"]/*'/>
        public static int SDL_AtomicIncRef(ref SDL_atomic_t a)
        {
            fixed (SDL_atomic_t* aPointer = &a)
            {
                return SDL_AtomicIncRef(aPointer);
            }
        }

        /// <include file='../Documentation/SDL_atomic.xml' path='doc/member[@name="SDL_AtomicDecRef"]/*'/>
        public static SDL_bool SDL_AtomicDecRef(SDL_atomic_t* a)
        {
            return (SDL_AtomicAdd(a, -1) == 1) ? SDL_TRUE : SDL_FALSE;
        }

        /// <include file='../Documentation/SDL_atomic.xml' path='doc/member[@name="SDL_AtomicDecRef(ref SDL_atomic_t)"]/*'/>
        public static SDL_bool SDL_AtomicDecRef(ref SDL_atomic_t a)
        {
            fixed (SDL_atomic_t* aPointer = &a)
            {
                return SDL_AtomicDecRef(aPointer);
            }
        }

        public static int SDL_AUDIO_BITSIZE([NativeTypeName("SDL_AudioFormat")] ushort x)
        {
            return (x & (0xFF));
        }

        public static SDL_bool SDL_AUDIO_ISFLOAT([NativeTypeName("SDL_AudioFormat")] ushort x)
        {
            return (x & (1 << 8)) != 0 ? SDL_TRUE : SDL_FALSE;
        }

        public static SDL_bool SDL_AUDIO_ISBIGENDIAN([NativeTypeName("SDL_AudioFormat")] ushort x)
        {
            return (x & (1 << 12)) != 0 ? SDL_TRUE : SDL_FALSE;
        }

        public static SDL_bool SDL_AUDIO_ISSIGNED([NativeTypeName("SDL_AudioFormat")] ushort x)
        {
            return (x & (1 << 15)) != 0 ? SDL_TRUE : SDL_FALSE;
        }

        public static SDL_bool SDL_AUDIO_ISINT([NativeTypeName("SDL_AudioFormat")] ushort x)
        {
            return ((x & (1 << 8)) == 0) ? SDL_TRUE : SDL_FALSE;
        }

        public static SDL_bool SDL_AUDIO_ISLITTLEENDIAN([NativeTypeName("SDL_AudioFormat")] ushort x)
        {
            return ((x & (1 << 12)) == 0) ? SDL_TRUE : SDL_FALSE;
        }

        public static SDL_bool SDL_AUDIO_ISUNSIGNED([NativeTypeName("SDL_AudioFormat")] ushort x)
        {
            return ((x & (1 << 15)) == 0) ? SDL_TRUE : SDL_FALSE;
        }

        public static int SDL_OutOfMemory()
        {
            return SDL_Error(SDL_ENOMEM);
        }

        public static int SDL_Unsupported()
        {
            return SDL_Error(SDL_UNSUPPORTED);
        }

        [return: NativeTypeName("Uint8")]
        public static byte SDL_GetEventState([NativeTypeName("Uint32")] SDL_EventType type)
        {
            return SDL_EventState(type, unchecked(-1));
        }

        public static SDL_KeyCode SDL_SCANCODE_TO_KEYCODE(SDL_Scancode X)
        {
            return (SDL_KeyCode)((int)(X) | (1 << 30));
        }

        /// <include file='../Documentation/SDL_mouse.xml' path='doc/member[@name="SDL_BUTTON"]/*'/>
        [return: NativeTypeName("Uint32")]
        public static SDL_MouseButtonFlags SDL_BUTTON(int X)
        {
            return (SDL_MouseButtonFlags)((uint)(1 << ((X) - 1)));
        }

        public static SDL_PixelFormatEnum SDL_DEFINE_PIXELFOURCC([NativeTypeName("Uint8")] byte A, [NativeTypeName("Uint8")] byte B, [NativeTypeName("Uint8")] byte C, [NativeTypeName("Uint8")] byte D)
        {
            return (SDL_PixelFormatEnum)unchecked(((uint)((byte)(A)) << 0) | ((uint)((byte)(B)) << 8) | ((uint)((byte)(C)) << 16) | ((uint)((byte)(D)) << 24));
        }

        public static SDL_PixelFormatEnum SDL_DEFINE_PIXELFORMAT(SDL_PixelType type, int order, SDL_PackedLayout layout, int bits, int bytes)
        {
            return (SDL_PixelFormatEnum)((1 << 28) | (((int)(type)) << 24) | ((order) << 20) | (((int)(layout)) << 16) | ((bits) << 8) | ((bytes) << 0));
        }

        public static int SDL_PIXELFLAG(SDL_PixelFormatEnum format)
        {
            return ((((int)(format)) >> 28) & 0x0F);
        }

        public static SDL_PixelType SDL_PIXELTYPE(SDL_PixelFormatEnum format)
        {
            return (SDL_PixelType)((((int)(format)) >> 24) & 0x0F);
        }

        public static int SDL_PIXELORDER(SDL_PixelFormatEnum format)
        {
            return ((((int)(format)) >> 20) & 0x0F);
        }

        public static SDL_PackedLayout SDL_PIXELLAYOUT(SDL_PixelFormatEnum format)
        {
            return (SDL_PackedLayout)((((int)(format)) >> 16) & 0x0F);
        }

        public static int SDL_BITSPERPIXEL(SDL_PixelFormatEnum format)
        {
            return ((((int)(format)) >> 8) & 0xFF);
        }

        public static int SDL_BYTESPERPIXEL(SDL_PixelFormatEnum format)
        {
            return ((((int)(format)) != 0 && (((((int)(format)) >> 28) & 0x0F) != 1)) ? ((((int)((int)(format)) == (int)SDL_PIXELFORMAT_YUY2) || ((int)((int)(format)) == (int)SDL_PIXELFORMAT_UYVY) || ((int)((int)(format)) == (int)SDL_PIXELFORMAT_YVYU)) ? 2 : 1) : ((((int)(format)) >> 0) & 0xFF));
        }

        public static SDL_bool SDL_ISPIXELFORMAT_INDEXED(SDL_PixelFormatEnum format)
        {
            return (!(((int)(format)) != 0 && (((((int)(format)) >> 28) & 0x0F) != 1)) && (((int)((((int)(format)) >> 24) & 0x0F) == (int)SDL_PIXELTYPE_INDEX1) || ((int)((((int)(format)) >> 24) & 0x0F) == (int)SDL_PIXELTYPE_INDEX2) || ((int)((((int)(format)) >> 24) & 0x0F) == (int)SDL_PIXELTYPE_INDEX4) || ((int)((((int)(format)) >> 24) & 0x0F) == (int)SDL_PIXELTYPE_INDEX8))) ? SDL_TRUE : SDL_FALSE;
        }

        public static SDL_bool SDL_ISPIXELFORMAT_PACKED(SDL_PixelFormatEnum format)
        {
            return (!(((int)(format)) != 0 && (((((int)(format)) >> 28) & 0x0F) != 1)) && (((int)((((int)(format)) >> 24) & 0x0F) == (int)SDL_PIXELTYPE_PACKED8) || ((int)((((int)(format)) >> 24) & 0x0F) == (int)SDL_PIXELTYPE_PACKED16) || ((int)((((int)(format)) >> 24) & 0x0F) == (int)SDL_PIXELTYPE_PACKED32))) ? SDL_TRUE : SDL_FALSE;
        }

        public static SDL_bool SDL_ISPIXELFORMAT_ARRAY(SDL_PixelFormatEnum format)
        {
            return (!(((int)(format)) != 0 && (((((int)(format)) >> 28) & 0x0F) != 1)) && (((int)((((int)(format)) >> 24) & 0x0F) == (int)SDL_PIXELTYPE_ARRAYU8) || ((int)((((int)(format)) >> 24) & 0x0F) == (int)SDL_PIXELTYPE_ARRAYU16) || ((int)((((int)(format)) >> 24) & 0x0F) == (int)SDL_PIXELTYPE_ARRAYU32) || ((int)((((int)(format)) >> 24) & 0x0F) == (int)SDL_PIXELTYPE_ARRAYF16) || ((int)((((int)(format)) >> 24) & 0x0F) == (int)SDL_PIXELTYPE_ARRAYF32))) ? SDL_TRUE : SDL_FALSE;
        }

        public static SDL_bool SDL_ISPIXELFORMAT_ALPHA(SDL_PixelFormatEnum format)
        {
            return (((!(((int)(format)) != 0 && (((((int)(format)) >> 28) & 0x0F) != 1)) && (((int)((((int)(format)) >> 24) & 0x0F) == (int)SDL_PIXELTYPE_PACKED8) || ((int)((((int)(format)) >> 24) & 0x0F) == (int)SDL_PIXELTYPE_PACKED16) || ((int)((((int)(format)) >> 24) & 0x0F) == (int)SDL_PIXELTYPE_PACKED32))) && (((int)((((int)(format)) >> 20) & 0x0F) == (int)SDL_PACKEDORDER_ARGB) || ((int)((((int)(format)) >> 20) & 0x0F) == (int)SDL_PACKEDORDER_RGBA) || ((int)((((int)(format)) >> 20) & 0x0F) == (int)SDL_PACKEDORDER_ABGR) || ((int)((((int)(format)) >> 20) & 0x0F) == (int)SDL_PACKEDORDER_BGRA))) || ((!(((int)(format)) != 0 && (((((int)(format)) >> 28) & 0x0F) != 1)) && (((int)((((int)(format)) >> 24) & 0x0F) == (int)SDL_PIXELTYPE_ARRAYU8) || ((int)((((int)(format)) >> 24) & 0x0F) == (int)SDL_PIXELTYPE_ARRAYU16) || ((int)((((int)(format)) >> 24) & 0x0F) == (int)SDL_PIXELTYPE_ARRAYU32) || ((int)((((int)(format)) >> 24) & 0x0F) == (int)SDL_PIXELTYPE_ARRAYF16) || ((int)((((int)(format)) >> 24) & 0x0F) == (int)SDL_PIXELTYPE_ARRAYF32))) && (((int)((((int)(format)) >> 20) & 0x0F) == (int)SDL_ARRAYORDER_ARGB) || ((int)((((int)(format)) >> 20) & 0x0F) == (int)SDL_ARRAYORDER_RGBA) || ((int)((((int)(format)) >> 20) & 0x0F) == (int)SDL_ARRAYORDER_ABGR) || ((int)((((int)(format)) >> 20) & 0x0F) == (int)SDL_ARRAYORDER_BGRA)))) ? SDL_TRUE : SDL_FALSE;
        }

        public static SDL_bool SDL_ISPIXELFORMAT_FOURCC(SDL_PixelFormatEnum format)
        {
            return (((int)(format)) != 0 && (((((int)(format)) >> 28) & 0x0F) != 1)) ? SDL_TRUE : SDL_FALSE;
        }

        public static SDL_bool SDL_SHAPEMODEALPHA(WindowShapeMode mode)
        {
            return ((int)mode == (int)ShapeModeDefault || (int)mode == (int)ShapeModeBinarizeAlpha || (int)mode == (int)ShapeModeReverseBinarizeAlpha) ? SDL_TRUE : SDL_FALSE;
        }

        [return: NativeTypeName("Uint32")]
        public static uint SDL_FOURCC([NativeTypeName("Uint8")] byte A, [NativeTypeName("Uint8")] byte B, [NativeTypeName("Uint8")] byte C, [NativeTypeName("Uint8")] byte D)
        {
            return (((uint)((byte)(A)) << 0) | ((uint)((byte)(B)) << 8) | ((uint)((byte)(C)) << 16) | ((uint)((byte)(D)) << 24));
        }

        /// <include file='../Documentation/SDL_surface.xml' path='doc/member[@name="SDL_MUSTLOCK"]/*'/>
        public static SDL_bool SDL_MUSTLOCK(SDL_SurfacePtr S)
        {
            return ((((SDL_Surface*)(S))->flags & 0x00000002) != 0) ? SDL_TRUE : SDL_FALSE;
        }

        /// <include file='../Documentation/SDL_surface.xml' path='doc/member[@name="SDL_BlitSurface"]/*'/>
        public static int SDL_BlitSurface(SDL_SurfacePtr src, [NativeTypeName("const SDL_Rect *")] SDL_Rect* srcrect, SDL_SurfacePtr dst, SDL_Rect* dstrect)
        {
            return SDL_UpperBlit(src, srcrect, dst, dstrect);
        }

        /// <include file='../Documentation/SDL_surface.xml' path='doc/member[@name="SDL_BlitSurface(SDL_SurfacePtr, SDL_Rect?, SDL_SurfacePtr, ref SDL_Rect)"]/*'/>
        public static int SDL_BlitSurface(SDL_SurfacePtr src, SDL_Rect? srcrect, SDL_SurfacePtr dst, ref SDL_Rect dstrect)
        {
            var srcrectValue = srcrect.GetValueOrDefault();
            fixed (SDL_Rect* dstrectPointer = &dstrect)
            {
                return SDL_BlitSurface(src, srcrect.HasValue ? &srcrectValue : null, dst, dstrectPointer);
            }
        }

        /// <include file='../Documentation/SDL_surface.xml' path='doc/member[@name="SDL_BlitSurface(SDL_SurfacePtr, SDL_Rect?, SDL_SurfacePtr)"]/*'/>
        public static int SDL_BlitSurface(SDL_SurfacePtr src, SDL_Rect? srcrect, SDL_SurfacePtr dst)
        {
            var srcrectValue = srcrect.GetValueOrDefault();
            return SDL_BlitSurface(src, srcrect.HasValue ? &srcrectValue : null, dst, null);
        }

        public static int SDL_BlitScaled(SDL_SurfacePtr src, [NativeTypeName("const SDL_Rect *")] SDL_Rect* srcrect, SDL_SurfacePtr dst, SDL_Rect* dstrect)
        {
            return SDL_UpperBlitScaled(src, srcrect, dst, dstrect);
        }

        public static int SDL_BlitScaled(SDL_SurfacePtr src, SDL_Rect? srcrect, SDL_SurfacePtr dst, ref SDL_Rect dstrect)
        {
            var srcrectValue = srcrect.GetValueOrDefault();
            fixed (SDL_Rect* dstrectPointer = &dstrect)
            {
                return SDL_BlitScaled(src, srcrect.HasValue ? &srcrectValue : null, dst, dstrectPointer);
            }
        }

        public static int SDL_BlitScaled(SDL_SurfacePtr src, SDL_Rect? srcrect, SDL_SurfacePtr dst)
        {
            var srcrectValue = srcrect.GetValueOrDefault();
            return SDL_BlitScaled(src, srcrect.HasValue ? &srcrectValue : null, dst, null);
        }

        /// <include file='../Documentation/SDL_timer.xml' path='doc/member[@name="SDL_TICKS_PASSED"]/*'/>
        public static SDL_bool SDL_TICKS_PASSED([NativeTypeName("Uint32")] uint A, [NativeTypeName("Uint32")] uint B)
        {
            return ((int)((B) - (A)) <= 0) ? SDL_TRUE : SDL_FALSE;
        }

        /// <include file='../Documentation/SDL_version.xml' path='doc/member[@name="SDL_VERSION"]/*'/>
        public static void SDL_VERSION(SDL_version* x)
        {
            {
                (x)->major = 2;
                (x)->minor = 32;
                (x)->patch = 10;
            };
        }

        /// <include file='../Documentation/SDL_version.xml' path='doc/member[@name="SDL_VERSION(out SDL_version)"]/*'/>
        public static void SDL_VERSION(out SDL_version x)
        {
            SDL_version xValue = default;
            SDL_VERSION(&xValue);
            x = xValue;
        }

        /// <include file='../Documentation/SDL_version.xml' path='doc/member[@name="SDL_VERSIONNUM"]/*'/>
        public static int SDL_VERSIONNUM(int X, int Y, int Z)
        {
            return ((X) * 1000 + (Y) * 100 + (Z));
        }

        /// <include file='../Documentation/SDL_version.xml' path='doc/member[@name="SDL_VERSION_ATLEAST"]/*'/>
        public static SDL_bool SDL_VERSION_ATLEAST(int X, int Y, int Z)
        {
            return ((2 >= X) && (2 > X || 32 >= Y) && (2 > X || 32 > Y || 10 >= Z)) ? SDL_TRUE : SDL_FALSE;
        }

        public static int SDL_WINDOWPOS_UNDEFINED_DISPLAY(int X)
        {
            return (int)unchecked(0x1FFF0000U | ((uint)(X)));
        }

        public static SDL_bool SDL_WINDOWPOS_ISUNDEFINED(int X)
        {
            return (((X) & 0xFFFF0000) == 0x1FFF0000U) ? SDL_TRUE : SDL_FALSE;
        }

        public static int SDL_WINDOWPOS_CENTERED_DISPLAY(int X)
        {
            return (int)unchecked(0x2FFF0000U | ((uint)(X)));
        }

        public static SDL_bool SDL_WINDOWPOS_ISCENTERED(int X)
        {
            return (((X) & 0xFFFF0000) == 0x2FFF0000U) ? SDL_TRUE : SDL_FALSE;
        }
    }
    #nullable restore
}
