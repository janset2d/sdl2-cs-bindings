using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Janset.SDL2
{
    /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_RendererFlags"]/*'/>
    [System.Flags]
    public enum SDL_RendererFlags : int
    {
        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_RendererFlags.SDL_RENDERER_SOFTWARE"]/*'/>
        SDL_RENDERER_SOFTWARE = 0x00000001,
        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_RendererFlags.SDL_RENDERER_ACCELERATED"]/*'/>
        SDL_RENDERER_ACCELERATED = 0x00000002,
        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_RendererFlags.SDL_RENDERER_PRESENTVSYNC"]/*'/>
        SDL_RENDERER_PRESENTVSYNC = 0x00000004,
        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_RendererFlags.SDL_RENDERER_TARGETTEXTURE"]/*'/>
        SDL_RENDERER_TARGETTEXTURE = 0x00000008,
    }

    #nullable enable
    /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_RendererInfo"]/*'/>
    [StructLayout(LayoutKind.Sequential)]
    public unsafe partial struct SDL_RendererInfo
    {
        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_RendererInfo.name"]/*'/>
        [NativeTypeName("const char *")]
        public byte* name;

        /// <summary>Copies <c>name</c> into a string. NULL stays <see langword="null"/>.</summary>
        public readonly string? GetName() => name == null ? null : NativeText.Read((nint)name);

        /// <summary>The UTF-8 bytes of <c>name</c> where they are, without a copy. That memory has to stay alive and in its place. NULL has none.</summary>
        public readonly ReadOnlySpan<byte> GetNameBytes() => new ReadOnlySpan<byte>(name, NativeText.Length((nint)name));

        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_RendererInfo.flags"]/*'/>
        [NativeTypeName("Uint32")]
        public SDL_RendererFlags flags;

        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_RendererInfo.num_texture_formats"]/*'/>
        [NativeTypeName("Uint32")]
        public uint num_texture_formats;

        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_RendererInfo.texture_formats"]/*'/>
        [NativeTypeName("Uint32[16]")]
        public _texture_formats_e__FixedBuffer texture_formats;

        [StructLayout(LayoutKind.Sequential)]
        public partial struct _texture_formats_e__FixedBuffer
        {
            public SDL_PixelFormatEnum e0;
            public SDL_PixelFormatEnum e1;
            public SDL_PixelFormatEnum e2;
            public SDL_PixelFormatEnum e3;
            public SDL_PixelFormatEnum e4;
            public SDL_PixelFormatEnum e5;
            public SDL_PixelFormatEnum e6;
            public SDL_PixelFormatEnum e7;
            public SDL_PixelFormatEnum e8;
            public SDL_PixelFormatEnum e9;
            public SDL_PixelFormatEnum e10;
            public SDL_PixelFormatEnum e11;
            public SDL_PixelFormatEnum e12;
            public SDL_PixelFormatEnum e13;
            public SDL_PixelFormatEnum e14;
            public SDL_PixelFormatEnum e15;

            public unsafe SDL_PixelFormatEnum this[int index]
            {
                readonly get
                {
                    fixed (SDL_PixelFormatEnum* first = &e0)
                    {
                        return first[(uint)index < 16 ? index : throw new System.ArgumentOutOfRangeException(nameof(index))];
                    }
                }

                set
                {
                    fixed (SDL_PixelFormatEnum* first = &e0)
                    {
                        first[(uint)index < 16 ? index : throw new System.ArgumentOutOfRangeException(nameof(index))] = value;
                    }
                }
            }
        }

        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_RendererInfo.max_texture_width"]/*'/>
        public int max_texture_width;

        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_RendererInfo.max_texture_height"]/*'/>
        public int max_texture_height;
    }
    #nullable restore

    /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_Vertex"]/*'/>
    [StructLayout(LayoutKind.Sequential)]
    public partial struct SDL_Vertex
    {
        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_Vertex.position"]/*'/>
        public SDL_FPoint position;

        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_Vertex.color"]/*'/>
        public SDL_Color color;

        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_Vertex.tex_coord"]/*'/>
        public SDL_FPoint tex_coord;
    }

    /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_ScaleMode"]/*'/>
    public enum SDL_ScaleMode : int
    {
        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_ScaleMode.SDL_ScaleModeNearest"]/*'/>
        SDL_ScaleModeNearest,
        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_ScaleMode.SDL_ScaleModeLinear"]/*'/>
        SDL_ScaleModeLinear,
        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_ScaleMode.SDL_ScaleModeBest"]/*'/>
        SDL_ScaleModeBest,
    }

    /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_TextureAccess"]/*'/>
    public enum SDL_TextureAccess : int
    {
        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_TextureAccess.SDL_TEXTUREACCESS_STATIC"]/*'/>
        SDL_TEXTUREACCESS_STATIC,
        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_TextureAccess.SDL_TEXTUREACCESS_STREAMING"]/*'/>
        SDL_TEXTUREACCESS_STREAMING,
        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_TextureAccess.SDL_TEXTUREACCESS_TARGET"]/*'/>
        SDL_TEXTUREACCESS_TARGET,
    }

    /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_TextureModulate"]/*'/>
    [System.Flags]
    public enum SDL_TextureModulate : int
    {
        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_TextureModulate.SDL_TEXTUREMODULATE_NONE"]/*'/>
        SDL_TEXTUREMODULATE_NONE = 0x00000000,
        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_TextureModulate.SDL_TEXTUREMODULATE_COLOR"]/*'/>
        SDL_TEXTUREMODULATE_COLOR = 0x00000001,
        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_TextureModulate.SDL_TEXTUREMODULATE_ALPHA"]/*'/>
        SDL_TEXTUREMODULATE_ALPHA = 0x00000002,
    }

    /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_RendererFlip"]/*'/>
    [System.Flags]
    public enum SDL_RendererFlip : int
    {
        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_RendererFlip.SDL_FLIP_NONE"]/*'/>
        SDL_FLIP_NONE = 0x00000000,
        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_RendererFlip.SDL_FLIP_HORIZONTAL"]/*'/>
        SDL_FLIP_HORIZONTAL = 0x00000001,
        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_RendererFlip.SDL_FLIP_VERTICAL"]/*'/>
        SDL_FLIP_VERTICAL = 0x00000002,
    }

    #nullable enable
    public static unsafe partial class SDL
    {
        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_GetNumRenderDrivers"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_GetNumRenderDrivers();

        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_GetRenderDriverInfo"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_GetRenderDriverInfo(int index, SDL_RendererInfo* info);

        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_GetRenderDriverInfo(int, out SDL_RendererInfo)"]/*'/>
        public static int SDL_GetRenderDriverInfo(int index, out SDL_RendererInfo info)
        {
            SDL_RendererInfo infoValue = default;
            var result = SDL_GetRenderDriverInfo(index, &infoValue);
            info = infoValue;
            return result;
        }

        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_CreateWindowAndRenderer"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_CreateWindowAndRenderer(int width, int height, [NativeTypeName("Uint32")] SDL_WindowFlags window_flags, SDL_Window* window, SDL_Renderer* renderer);

        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_CreateWindowAndRenderer(int, int, SDL_WindowFlags, out SDL_Window, out SDL_Renderer)"]/*'/>
        public static int SDL_CreateWindowAndRenderer(int width, int height, SDL_WindowFlags window_flags, out SDL_Window window, out SDL_Renderer renderer)
        {
            SDL_Window windowValue = default;
            SDL_Renderer rendererValue = default;
            var result = SDL_CreateWindowAndRenderer(width, height, window_flags, &windowValue, &rendererValue);
            window = windowValue;
            renderer = rendererValue;
            return result;
        }

        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_CreateRenderer"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_Renderer SDL_CreateRenderer(SDL_Window window, int index, [NativeTypeName("Uint32")] SDL_RendererFlags flags);

        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_CreateSoftwareRenderer"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_Renderer SDL_CreateSoftwareRenderer(SDL_SurfacePtr surface);

        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_GetRenderer"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_Renderer SDL_GetRenderer(SDL_Window window);

        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_RenderGetWindow"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_Window SDL_RenderGetWindow(SDL_Renderer renderer);

        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_GetRendererInfo"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_GetRendererInfo(SDL_Renderer renderer, SDL_RendererInfo* info);

        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_GetRendererInfo(SDL_Renderer, out SDL_RendererInfo)"]/*'/>
        public static int SDL_GetRendererInfo(SDL_Renderer renderer, out SDL_RendererInfo info)
        {
            SDL_RendererInfo infoValue = default;
            var result = SDL_GetRendererInfo(renderer, &infoValue);
            info = infoValue;
            return result;
        }

        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_GetRendererOutputSize"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_GetRendererOutputSize(SDL_Renderer renderer, int* w, int* h);

        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_GetRendererOutputSize(SDL_Renderer, out int, out int)"]/*'/>
        public static int SDL_GetRendererOutputSize(SDL_Renderer renderer, out int w, out int h)
        {
            int wValue = default;
            int hValue = default;
            var result = SDL_GetRendererOutputSize(renderer, &wValue, &hValue);
            w = wValue;
            h = hValue;
            return result;
        }

        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_CreateTexture"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_Texture SDL_CreateTexture(SDL_Renderer renderer, [NativeTypeName("Uint32")] SDL_PixelFormatEnum format, SDL_TextureAccess access, int w, int h);

        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_CreateTextureFromSurface"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_Texture SDL_CreateTextureFromSurface(SDL_Renderer renderer, SDL_SurfacePtr surface);

        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_QueryTexture"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_QueryTexture(SDL_Texture texture, [NativeTypeName("Uint32 *")] SDL_PixelFormatEnum* format, SDL_TextureAccess* access, int* w, int* h);

        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_QueryTexture(SDL_Texture, out SDL_PixelFormatEnum, out SDL_TextureAccess, out int, out int)"]/*'/>
        public static int SDL_QueryTexture(SDL_Texture texture, out SDL_PixelFormatEnum format, out SDL_TextureAccess access, out int w, out int h)
        {
            SDL_PixelFormatEnum formatValue = default;
            SDL_TextureAccess accessValue = default;
            int wValue = default;
            int hValue = default;
            var result = SDL_QueryTexture(texture, &formatValue, &accessValue, &wValue, &hValue);
            format = formatValue;
            access = accessValue;
            w = wValue;
            h = hValue;
            return result;
        }

        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_SetTextureColorMod"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_SetTextureColorMod(SDL_Texture texture, [NativeTypeName("Uint8")] byte r, [NativeTypeName("Uint8")] byte g, [NativeTypeName("Uint8")] byte b);

        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_GetTextureColorMod"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_GetTextureColorMod(SDL_Texture texture, [NativeTypeName("Uint8 *")] byte* r, [NativeTypeName("Uint8 *")] byte* g, [NativeTypeName("Uint8 *")] byte* b);

        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_GetTextureColorMod(SDL_Texture, out byte, out byte, out byte)"]/*'/>
        public static int SDL_GetTextureColorMod(SDL_Texture texture, out byte r, out byte g, out byte b)
        {
            byte rValue = default;
            byte gValue = default;
            byte bValue = default;
            var result = SDL_GetTextureColorMod(texture, &rValue, &gValue, &bValue);
            r = rValue;
            g = gValue;
            b = bValue;
            return result;
        }

        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_SetTextureAlphaMod"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_SetTextureAlphaMod(SDL_Texture texture, [NativeTypeName("Uint8")] byte alpha);

        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_GetTextureAlphaMod"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_GetTextureAlphaMod(SDL_Texture texture, [NativeTypeName("Uint8 *")] byte* alpha);

        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_GetTextureAlphaMod(SDL_Texture, out byte)"]/*'/>
        public static int SDL_GetTextureAlphaMod(SDL_Texture texture, out byte alpha)
        {
            byte alphaValue = default;
            var result = SDL_GetTextureAlphaMod(texture, &alphaValue);
            alpha = alphaValue;
            return result;
        }

        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_SetTextureBlendMode"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_SetTextureBlendMode(SDL_Texture texture, SDL_BlendMode blendMode);

        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_GetTextureBlendMode"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_GetTextureBlendMode(SDL_Texture texture, SDL_BlendMode* blendMode);

        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_GetTextureBlendMode(SDL_Texture, out SDL_BlendMode)"]/*'/>
        public static int SDL_GetTextureBlendMode(SDL_Texture texture, out SDL_BlendMode blendMode)
        {
            SDL_BlendMode blendModeValue = default;
            var result = SDL_GetTextureBlendMode(texture, &blendModeValue);
            blendMode = blendModeValue;
            return result;
        }

        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_SetTextureScaleMode"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_SetTextureScaleMode(SDL_Texture texture, SDL_ScaleMode scaleMode);

        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_GetTextureScaleMode"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_GetTextureScaleMode(SDL_Texture texture, SDL_ScaleMode* scaleMode);

        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_GetTextureScaleMode(SDL_Texture, out SDL_ScaleMode)"]/*'/>
        public static int SDL_GetTextureScaleMode(SDL_Texture texture, out SDL_ScaleMode scaleMode)
        {
            SDL_ScaleMode scaleModeValue = default;
            var result = SDL_GetTextureScaleMode(texture, &scaleModeValue);
            scaleMode = scaleModeValue;
            return result;
        }

        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_SetTextureUserData"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_SetTextureUserData(SDL_Texture texture, [NativeTypeName("void*")] nint userdata);

        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_GetTextureUserData"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("void*")]
        public static partial nint SDL_GetTextureUserData(SDL_Texture texture);

        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_UpdateTexture"]/*'/>
        [LibraryImport("SDL2", EntryPoint = "SDL_UpdateTexture")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_UpdateTexturePtr(SDL_Texture texture, [NativeTypeName("const SDL_Rect *")] SDL_Rect* rect, [NativeTypeName("const void *")] nint pixels, int pitch);

        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_UpdateTexture(SDL_Texture, SDL_Rect?, nint, int)"]/*'/>
        public static int SDL_UpdateTexture(SDL_Texture texture, SDL_Rect? rect, nint pixels, int pitch)
        {
            var rectValue = rect.GetValueOrDefault();
            return SDL_UpdateTexturePtr(texture, rect.HasValue ? &rectValue : null, pixels, pitch);
        }

        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_UpdateTexture(SDL_Texture, SDL_Rect?, ReadOnlySpan{byte}, int)"]/*'/>
        public static int SDL_UpdateTexture(SDL_Texture texture, SDL_Rect? rect, ReadOnlySpan<byte> pixels, int pitch)
        {
            PixelBuffer.Require(pixels.Length, PixelBuffer.Pixels(texture, ref rect, pitch), nameof(pixels));
            var rectValue = rect.GetValueOrDefault();
            byte pixelsEmpty = default;
            fixed (byte* pixelsPointer = pixels)
            {
                return SDL_UpdateTexturePtr(texture, rect.HasValue ? &rectValue : null, (nint)(pixelsPointer != null ? pixelsPointer : &pixelsEmpty), pitch);
            }
        }

        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_UpdateYUVTexture"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_UpdateYUVTexture(SDL_Texture texture, [NativeTypeName("const SDL_Rect *")] SDL_Rect* rect, [NativeTypeName("const Uint8 *")] byte* Yplane, int Ypitch, [NativeTypeName("const Uint8 *")] byte* Uplane, int Upitch, [NativeTypeName("const Uint8 *")] byte* Vplane, int Vpitch);

        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_UpdateYUVTexture(SDL_Texture, SDL_Rect?, ReadOnlySpan{byte}, int, ReadOnlySpan{byte}, int, ReadOnlySpan{byte}, int)"]/*'/>
        public static int SDL_UpdateYUVTexture(SDL_Texture texture, SDL_Rect? rect, ReadOnlySpan<byte> Yplane, int Ypitch, ReadOnlySpan<byte> Uplane, int Upitch, ReadOnlySpan<byte> Vplane, int Vpitch)
        {
            PixelBuffer.Require(Yplane.Length, PixelBuffer.LumaPlane(texture, ref rect, Ypitch), nameof(Yplane));
            PixelBuffer.Require(Uplane.Length, PixelBuffer.ChromaPlane(texture, ref rect, Upitch), nameof(Uplane));
            PixelBuffer.Require(Vplane.Length, PixelBuffer.ChromaPlane(texture, ref rect, Vpitch), nameof(Vplane));
            var rectValue = rect.GetValueOrDefault();
            byte YplaneEmpty = default;
            byte UplaneEmpty = default;
            byte VplaneEmpty = default;
            fixed (byte* YplanePointer = Yplane)
            fixed (byte* UplanePointer = Uplane)
            fixed (byte* VplanePointer = Vplane)
            {
                return SDL_UpdateYUVTexture(texture, rect.HasValue ? &rectValue : null, YplanePointer != null ? YplanePointer : &YplaneEmpty, Ypitch, UplanePointer != null ? UplanePointer : &UplaneEmpty, Upitch, VplanePointer != null ? VplanePointer : &VplaneEmpty, Vpitch);
            }
        }

        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_UpdateNVTexture"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_UpdateNVTexture(SDL_Texture texture, [NativeTypeName("const SDL_Rect *")] SDL_Rect* rect, [NativeTypeName("const Uint8 *")] byte* Yplane, int Ypitch, [NativeTypeName("const Uint8 *")] byte* UVplane, int UVpitch);

        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_UpdateNVTexture(SDL_Texture, SDL_Rect?, ReadOnlySpan{byte}, int, ReadOnlySpan{byte}, int)"]/*'/>
        public static int SDL_UpdateNVTexture(SDL_Texture texture, SDL_Rect? rect, ReadOnlySpan<byte> Yplane, int Ypitch, ReadOnlySpan<byte> UVplane, int UVpitch)
        {
            PixelBuffer.Require(Yplane.Length, PixelBuffer.LumaPlane(texture, ref rect, Ypitch), nameof(Yplane));
            PixelBuffer.Require(UVplane.Length, PixelBuffer.ChromaPairs(texture, ref rect, UVpitch), nameof(UVplane));
            var rectValue = rect.GetValueOrDefault();
            byte YplaneEmpty = default;
            byte UVplaneEmpty = default;
            fixed (byte* YplanePointer = Yplane)
            fixed (byte* UVplanePointer = UVplane)
            {
                return SDL_UpdateNVTexture(texture, rect.HasValue ? &rectValue : null, YplanePointer != null ? YplanePointer : &YplaneEmpty, Ypitch, UVplanePointer != null ? UVplanePointer : &UVplaneEmpty, UVpitch);
            }
        }

        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_LockTexture"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_LockTexture(SDL_Texture texture, [NativeTypeName("const SDL_Rect *")] SDL_Rect* rect, [NativeTypeName("void **")] nint* pixels, int* pitch);

        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_LockTexture(SDL_Texture, SDL_Rect?, out nint, out int)"]/*'/>
        public static int SDL_LockTexture(SDL_Texture texture, SDL_Rect? rect, out nint pixels, out int pitch)
        {
            var rectValue = rect.GetValueOrDefault();
            nint pixelsValue = default;
            int pitchValue = default;
            var result = SDL_LockTexture(texture, rect.HasValue ? &rectValue : null, &pixelsValue, &pitchValue);
            pixels = pixelsValue;
            pitch = pitchValue;
            return result;
        }

        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_LockTextureToSurface"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_LockTextureToSurface(SDL_Texture texture, [NativeTypeName("const SDL_Rect *")] SDL_Rect* rect, SDL_SurfacePtr* surface);

        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_LockTextureToSurface(SDL_Texture, SDL_Rect?, out SDL_SurfacePtr)"]/*'/>
        public static int SDL_LockTextureToSurface(SDL_Texture texture, SDL_Rect? rect, out SDL_SurfacePtr surface)
        {
            var rectValue = rect.GetValueOrDefault();
            SDL_SurfacePtr surfaceValue = default;
            var result = SDL_LockTextureToSurface(texture, rect.HasValue ? &rectValue : null, &surfaceValue);
            surface = surfaceValue;
            return result;
        }

        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_UnlockTexture"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial void SDL_UnlockTexture(SDL_Texture texture);

        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_RenderTargetSupported"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_bool SDL_RenderTargetSupported(SDL_Renderer renderer);

        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_SetRenderTarget"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_SetRenderTarget(SDL_Renderer renderer, SDL_Texture texture);

        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_GetRenderTarget"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_Texture SDL_GetRenderTarget(SDL_Renderer renderer);

        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_RenderSetLogicalSize"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_RenderSetLogicalSize(SDL_Renderer renderer, int w, int h);

        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_RenderGetLogicalSize"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial void SDL_RenderGetLogicalSize(SDL_Renderer renderer, int* w, int* h);

        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_RenderGetLogicalSize(SDL_Renderer, out int, out int)"]/*'/>
        public static void SDL_RenderGetLogicalSize(SDL_Renderer renderer, out int w, out int h)
        {
            int wValue = default;
            int hValue = default;
            SDL_RenderGetLogicalSize(renderer, &wValue, &hValue);
            w = wValue;
            h = hValue;
        }

        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_RenderSetIntegerScale"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_RenderSetIntegerScale(SDL_Renderer renderer, SDL_bool enable);

        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_RenderGetIntegerScale"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_bool SDL_RenderGetIntegerScale(SDL_Renderer renderer);

        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_RenderSetViewport"]/*'/>
        [LibraryImport("SDL2", EntryPoint = "SDL_RenderSetViewport")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_RenderSetViewportPtr(SDL_Renderer renderer, [NativeTypeName("const SDL_Rect *")] SDL_Rect* rect);

        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_RenderSetViewport(SDL_Renderer, SDL_Rect?)"]/*'/>
        public static int SDL_RenderSetViewport(SDL_Renderer renderer, SDL_Rect? rect = null)
        {
            var rectValue = rect.GetValueOrDefault();
            return SDL_RenderSetViewportPtr(renderer, rect.HasValue ? &rectValue : null);
        }

        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_RenderGetViewport"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial void SDL_RenderGetViewport(SDL_Renderer renderer, SDL_Rect* rect);

        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_RenderGetViewport(SDL_Renderer, out SDL_Rect)"]/*'/>
        public static void SDL_RenderGetViewport(SDL_Renderer renderer, out SDL_Rect rect)
        {
            SDL_Rect rectValue = default;
            SDL_RenderGetViewport(renderer, &rectValue);
            rect = rectValue;
        }

        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_RenderSetClipRect"]/*'/>
        [LibraryImport("SDL2", EntryPoint = "SDL_RenderSetClipRect")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_RenderSetClipRectPtr(SDL_Renderer renderer, [NativeTypeName("const SDL_Rect *")] SDL_Rect* rect);

        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_RenderSetClipRect(SDL_Renderer, SDL_Rect?)"]/*'/>
        public static int SDL_RenderSetClipRect(SDL_Renderer renderer, SDL_Rect? rect = null)
        {
            var rectValue = rect.GetValueOrDefault();
            return SDL_RenderSetClipRectPtr(renderer, rect.HasValue ? &rectValue : null);
        }

        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_RenderGetClipRect"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial void SDL_RenderGetClipRect(SDL_Renderer renderer, SDL_Rect* rect);

        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_RenderGetClipRect(SDL_Renderer, out SDL_Rect)"]/*'/>
        public static void SDL_RenderGetClipRect(SDL_Renderer renderer, out SDL_Rect rect)
        {
            SDL_Rect rectValue = default;
            SDL_RenderGetClipRect(renderer, &rectValue);
            rect = rectValue;
        }

        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_RenderIsClipEnabled"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_bool SDL_RenderIsClipEnabled(SDL_Renderer renderer);

        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_RenderSetScale"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_RenderSetScale(SDL_Renderer renderer, float scaleX, float scaleY);

        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_RenderGetScale"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial void SDL_RenderGetScale(SDL_Renderer renderer, float* scaleX, float* scaleY);

        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_RenderGetScale(SDL_Renderer, out float, out float)"]/*'/>
        public static void SDL_RenderGetScale(SDL_Renderer renderer, out float scaleX, out float scaleY)
        {
            float scaleXValue = default;
            float scaleYValue = default;
            SDL_RenderGetScale(renderer, &scaleXValue, &scaleYValue);
            scaleX = scaleXValue;
            scaleY = scaleYValue;
        }

        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_RenderWindowToLogical"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial void SDL_RenderWindowToLogical(SDL_Renderer renderer, int windowX, int windowY, float* logicalX, float* logicalY);

        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_RenderWindowToLogical(SDL_Renderer, int, int, out float, out float)"]/*'/>
        public static void SDL_RenderWindowToLogical(SDL_Renderer renderer, int windowX, int windowY, out float logicalX, out float logicalY)
        {
            float logicalXValue = default;
            float logicalYValue = default;
            SDL_RenderWindowToLogical(renderer, windowX, windowY, &logicalXValue, &logicalYValue);
            logicalX = logicalXValue;
            logicalY = logicalYValue;
        }

        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_RenderLogicalToWindow"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial void SDL_RenderLogicalToWindow(SDL_Renderer renderer, float logicalX, float logicalY, int* windowX, int* windowY);

        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_RenderLogicalToWindow(SDL_Renderer, float, float, out int, out int)"]/*'/>
        public static void SDL_RenderLogicalToWindow(SDL_Renderer renderer, float logicalX, float logicalY, out int windowX, out int windowY)
        {
            int windowXValue = default;
            int windowYValue = default;
            SDL_RenderLogicalToWindow(renderer, logicalX, logicalY, &windowXValue, &windowYValue);
            windowX = windowXValue;
            windowY = windowYValue;
        }

        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_SetRenderDrawColor"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_SetRenderDrawColor(SDL_Renderer renderer, [NativeTypeName("Uint8")] byte r, [NativeTypeName("Uint8")] byte g, [NativeTypeName("Uint8")] byte b, [NativeTypeName("Uint8")] byte a);

        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_GetRenderDrawColor"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_GetRenderDrawColor(SDL_Renderer renderer, [NativeTypeName("Uint8 *")] byte* r, [NativeTypeName("Uint8 *")] byte* g, [NativeTypeName("Uint8 *")] byte* b, [NativeTypeName("Uint8 *")] byte* a);

        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_GetRenderDrawColor(SDL_Renderer, out byte, out byte, out byte, out byte)"]/*'/>
        public static int SDL_GetRenderDrawColor(SDL_Renderer renderer, out byte r, out byte g, out byte b, out byte a)
        {
            byte rValue = default;
            byte gValue = default;
            byte bValue = default;
            byte aValue = default;
            var result = SDL_GetRenderDrawColor(renderer, &rValue, &gValue, &bValue, &aValue);
            r = rValue;
            g = gValue;
            b = bValue;
            a = aValue;
            return result;
        }

        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_SetRenderDrawBlendMode"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_SetRenderDrawBlendMode(SDL_Renderer renderer, SDL_BlendMode blendMode);

        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_GetRenderDrawBlendMode"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_GetRenderDrawBlendMode(SDL_Renderer renderer, SDL_BlendMode* blendMode);

        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_GetRenderDrawBlendMode(SDL_Renderer, out SDL_BlendMode)"]/*'/>
        public static int SDL_GetRenderDrawBlendMode(SDL_Renderer renderer, out SDL_BlendMode blendMode)
        {
            SDL_BlendMode blendModeValue = default;
            var result = SDL_GetRenderDrawBlendMode(renderer, &blendModeValue);
            blendMode = blendModeValue;
            return result;
        }

        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_RenderClear"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_RenderClear(SDL_Renderer renderer);

        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_RenderDrawPoint"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_RenderDrawPoint(SDL_Renderer renderer, int x, int y);

        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_RenderDrawPoints"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_RenderDrawPoints(SDL_Renderer renderer, [NativeTypeName("const SDL_Point *")] SDL_Point* points, int count);

        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_RenderDrawPoints(SDL_Renderer, ReadOnlySpan{SDL_Point})"]/*'/>
        public static int SDL_RenderDrawPoints(SDL_Renderer renderer, ReadOnlySpan<SDL_Point> points)
        {
            SDL_Point pointsEmpty = default;
            fixed (SDL_Point* pointsPointer = points)
            {
                return SDL_RenderDrawPoints(renderer, pointsPointer != null ? pointsPointer : &pointsEmpty, points.Length);
            }
        }

        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_RenderDrawLine"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_RenderDrawLine(SDL_Renderer renderer, int x1, int y1, int x2, int y2);

        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_RenderDrawLines"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_RenderDrawLines(SDL_Renderer renderer, [NativeTypeName("const SDL_Point *")] SDL_Point* points, int count);

        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_RenderDrawLines(SDL_Renderer, ReadOnlySpan{SDL_Point})"]/*'/>
        public static int SDL_RenderDrawLines(SDL_Renderer renderer, ReadOnlySpan<SDL_Point> points)
        {
            SDL_Point pointsEmpty = default;
            fixed (SDL_Point* pointsPointer = points)
            {
                return SDL_RenderDrawLines(renderer, pointsPointer != null ? pointsPointer : &pointsEmpty, points.Length);
            }
        }

        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_RenderDrawRect"]/*'/>
        [LibraryImport("SDL2", EntryPoint = "SDL_RenderDrawRect")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_RenderDrawRectPtr(SDL_Renderer renderer, [NativeTypeName("const SDL_Rect *")] SDL_Rect* rect);

        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_RenderDrawRect(SDL_Renderer, SDL_Rect?)"]/*'/>
        public static int SDL_RenderDrawRect(SDL_Renderer renderer, SDL_Rect? rect = null)
        {
            var rectValue = rect.GetValueOrDefault();
            return SDL_RenderDrawRectPtr(renderer, rect.HasValue ? &rectValue : null);
        }

        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_RenderDrawRects"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_RenderDrawRects(SDL_Renderer renderer, [NativeTypeName("const SDL_Rect *")] SDL_Rect* rects, int count);

        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_RenderDrawRects(SDL_Renderer, ReadOnlySpan{SDL_Rect})"]/*'/>
        public static int SDL_RenderDrawRects(SDL_Renderer renderer, ReadOnlySpan<SDL_Rect> rects)
        {
            SDL_Rect rectsEmpty = default;
            fixed (SDL_Rect* rectsPointer = rects)
            {
                return SDL_RenderDrawRects(renderer, rectsPointer != null ? rectsPointer : &rectsEmpty, rects.Length);
            }
        }

        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_RenderFillRect"]/*'/>
        [LibraryImport("SDL2", EntryPoint = "SDL_RenderFillRect")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_RenderFillRectPtr(SDL_Renderer renderer, [NativeTypeName("const SDL_Rect *")] SDL_Rect* rect);

        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_RenderFillRect(SDL_Renderer, SDL_Rect?)"]/*'/>
        public static int SDL_RenderFillRect(SDL_Renderer renderer, SDL_Rect? rect = null)
        {
            var rectValue = rect.GetValueOrDefault();
            return SDL_RenderFillRectPtr(renderer, rect.HasValue ? &rectValue : null);
        }

        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_RenderFillRects"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_RenderFillRects(SDL_Renderer renderer, [NativeTypeName("const SDL_Rect *")] SDL_Rect* rects, int count);

        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_RenderFillRects(SDL_Renderer, ReadOnlySpan{SDL_Rect})"]/*'/>
        public static int SDL_RenderFillRects(SDL_Renderer renderer, ReadOnlySpan<SDL_Rect> rects)
        {
            SDL_Rect rectsEmpty = default;
            fixed (SDL_Rect* rectsPointer = rects)
            {
                return SDL_RenderFillRects(renderer, rectsPointer != null ? rectsPointer : &rectsEmpty, rects.Length);
            }
        }

        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_RenderCopy"]/*'/>
        [LibraryImport("SDL2", EntryPoint = "SDL_RenderCopy")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_RenderCopyPtr(SDL_Renderer renderer, SDL_Texture texture, [NativeTypeName("const SDL_Rect *")] SDL_Rect* srcrect, [NativeTypeName("const SDL_Rect *")] SDL_Rect* dstrect);

        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_RenderCopy(SDL_Renderer, SDL_Texture, SDL_Rect?, SDL_Rect?)"]/*'/>
        public static int SDL_RenderCopy(SDL_Renderer renderer, SDL_Texture texture, SDL_Rect? srcrect = null, SDL_Rect? dstrect = null)
        {
            var srcrectValue = srcrect.GetValueOrDefault();
            var dstrectValue = dstrect.GetValueOrDefault();
            return SDL_RenderCopyPtr(renderer, texture, srcrect.HasValue ? &srcrectValue : null, dstrect.HasValue ? &dstrectValue : null);
        }

        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_RenderCopyEx"]/*'/>
        [LibraryImport("SDL2", EntryPoint = "SDL_RenderCopyEx")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_RenderCopyExPtr(SDL_Renderer renderer, SDL_Texture texture, [NativeTypeName("const SDL_Rect *")] SDL_Rect* srcrect, [NativeTypeName("const SDL_Rect *")] SDL_Rect* dstrect, [NativeTypeName("const double")] double angle, [NativeTypeName("const SDL_Point *")] SDL_Point* center, [NativeTypeName("const SDL_RendererFlip")] SDL_RendererFlip flip);

        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_RenderCopyEx(SDL_Renderer, SDL_Texture, SDL_Rect?, SDL_Rect?, double, SDL_Point?, SDL_RendererFlip)"]/*'/>
        public static int SDL_RenderCopyEx(SDL_Renderer renderer, SDL_Texture texture, SDL_Rect? srcrect, SDL_Rect? dstrect, double angle, SDL_Point? center, SDL_RendererFlip flip)
        {
            var srcrectValue = srcrect.GetValueOrDefault();
            var dstrectValue = dstrect.GetValueOrDefault();
            var centerValue = center.GetValueOrDefault();
            return SDL_RenderCopyExPtr(renderer, texture, srcrect.HasValue ? &srcrectValue : null, dstrect.HasValue ? &dstrectValue : null, angle, center.HasValue ? &centerValue : null, flip);
        }

        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_RenderDrawPointF"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_RenderDrawPointF(SDL_Renderer renderer, float x, float y);

        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_RenderDrawPointsF"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_RenderDrawPointsF(SDL_Renderer renderer, [NativeTypeName("const SDL_FPoint *")] SDL_FPoint* points, int count);

        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_RenderDrawPointsF(SDL_Renderer, ReadOnlySpan{SDL_FPoint})"]/*'/>
        public static int SDL_RenderDrawPointsF(SDL_Renderer renderer, ReadOnlySpan<SDL_FPoint> points)
        {
            SDL_FPoint pointsEmpty = default;
            fixed (SDL_FPoint* pointsPointer = points)
            {
                return SDL_RenderDrawPointsF(renderer, pointsPointer != null ? pointsPointer : &pointsEmpty, points.Length);
            }
        }

        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_RenderDrawLineF"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_RenderDrawLineF(SDL_Renderer renderer, float x1, float y1, float x2, float y2);

        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_RenderDrawLinesF"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_RenderDrawLinesF(SDL_Renderer renderer, [NativeTypeName("const SDL_FPoint *")] SDL_FPoint* points, int count);

        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_RenderDrawLinesF(SDL_Renderer, ReadOnlySpan{SDL_FPoint})"]/*'/>
        public static int SDL_RenderDrawLinesF(SDL_Renderer renderer, ReadOnlySpan<SDL_FPoint> points)
        {
            SDL_FPoint pointsEmpty = default;
            fixed (SDL_FPoint* pointsPointer = points)
            {
                return SDL_RenderDrawLinesF(renderer, pointsPointer != null ? pointsPointer : &pointsEmpty, points.Length);
            }
        }

        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_RenderDrawRectF"]/*'/>
        [LibraryImport("SDL2", EntryPoint = "SDL_RenderDrawRectF")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_RenderDrawRectFPtr(SDL_Renderer renderer, [NativeTypeName("const SDL_FRect *")] SDL_FRect* rect);

        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_RenderDrawRectF(SDL_Renderer, SDL_FRect?)"]/*'/>
        public static int SDL_RenderDrawRectF(SDL_Renderer renderer, SDL_FRect? rect = null)
        {
            var rectValue = rect.GetValueOrDefault();
            return SDL_RenderDrawRectFPtr(renderer, rect.HasValue ? &rectValue : null);
        }

        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_RenderDrawRectsF"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_RenderDrawRectsF(SDL_Renderer renderer, [NativeTypeName("const SDL_FRect *")] SDL_FRect* rects, int count);

        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_RenderDrawRectsF(SDL_Renderer, ReadOnlySpan{SDL_FRect})"]/*'/>
        public static int SDL_RenderDrawRectsF(SDL_Renderer renderer, ReadOnlySpan<SDL_FRect> rects)
        {
            SDL_FRect rectsEmpty = default;
            fixed (SDL_FRect* rectsPointer = rects)
            {
                return SDL_RenderDrawRectsF(renderer, rectsPointer != null ? rectsPointer : &rectsEmpty, rects.Length);
            }
        }

        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_RenderFillRectF"]/*'/>
        [LibraryImport("SDL2", EntryPoint = "SDL_RenderFillRectF")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_RenderFillRectFPtr(SDL_Renderer renderer, [NativeTypeName("const SDL_FRect *")] SDL_FRect* rect);

        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_RenderFillRectF(SDL_Renderer, SDL_FRect?)"]/*'/>
        public static int SDL_RenderFillRectF(SDL_Renderer renderer, SDL_FRect? rect = null)
        {
            var rectValue = rect.GetValueOrDefault();
            return SDL_RenderFillRectFPtr(renderer, rect.HasValue ? &rectValue : null);
        }

        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_RenderFillRectsF"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_RenderFillRectsF(SDL_Renderer renderer, [NativeTypeName("const SDL_FRect *")] SDL_FRect* rects, int count);

        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_RenderFillRectsF(SDL_Renderer, ReadOnlySpan{SDL_FRect})"]/*'/>
        public static int SDL_RenderFillRectsF(SDL_Renderer renderer, ReadOnlySpan<SDL_FRect> rects)
        {
            SDL_FRect rectsEmpty = default;
            fixed (SDL_FRect* rectsPointer = rects)
            {
                return SDL_RenderFillRectsF(renderer, rectsPointer != null ? rectsPointer : &rectsEmpty, rects.Length);
            }
        }

        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_RenderCopyF"]/*'/>
        [LibraryImport("SDL2", EntryPoint = "SDL_RenderCopyF")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_RenderCopyFPtr(SDL_Renderer renderer, SDL_Texture texture, [NativeTypeName("const SDL_Rect *")] SDL_Rect* srcrect, [NativeTypeName("const SDL_FRect *")] SDL_FRect* dstrect);

        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_RenderCopyF(SDL_Renderer, SDL_Texture, SDL_Rect?, SDL_FRect?)"]/*'/>
        public static int SDL_RenderCopyF(SDL_Renderer renderer, SDL_Texture texture, SDL_Rect? srcrect = null, SDL_FRect? dstrect = null)
        {
            var srcrectValue = srcrect.GetValueOrDefault();
            var dstrectValue = dstrect.GetValueOrDefault();
            return SDL_RenderCopyFPtr(renderer, texture, srcrect.HasValue ? &srcrectValue : null, dstrect.HasValue ? &dstrectValue : null);
        }

        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_RenderCopyExF"]/*'/>
        [LibraryImport("SDL2", EntryPoint = "SDL_RenderCopyExF")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_RenderCopyExFPtr(SDL_Renderer renderer, SDL_Texture texture, [NativeTypeName("const SDL_Rect *")] SDL_Rect* srcrect, [NativeTypeName("const SDL_FRect *")] SDL_FRect* dstrect, [NativeTypeName("const double")] double angle, [NativeTypeName("const SDL_FPoint *")] SDL_FPoint* center, [NativeTypeName("const SDL_RendererFlip")] SDL_RendererFlip flip);

        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_RenderCopyExF(SDL_Renderer, SDL_Texture, SDL_Rect?, SDL_FRect?, double, SDL_FPoint?, SDL_RendererFlip)"]/*'/>
        public static int SDL_RenderCopyExF(SDL_Renderer renderer, SDL_Texture texture, SDL_Rect? srcrect, SDL_FRect? dstrect, double angle, SDL_FPoint? center, SDL_RendererFlip flip)
        {
            var srcrectValue = srcrect.GetValueOrDefault();
            var dstrectValue = dstrect.GetValueOrDefault();
            var centerValue = center.GetValueOrDefault();
            return SDL_RenderCopyExFPtr(renderer, texture, srcrect.HasValue ? &srcrectValue : null, dstrect.HasValue ? &dstrectValue : null, angle, center.HasValue ? &centerValue : null, flip);
        }

        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_RenderGeometry"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_RenderGeometry(SDL_Renderer renderer, SDL_Texture texture, [NativeTypeName("const SDL_Vertex *")] SDL_Vertex* vertices, int num_vertices, [NativeTypeName("const int *")] int* indices, int num_indices);

        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_RenderGeometry(SDL_Renderer, SDL_Texture, ReadOnlySpan{SDL_Vertex}, ReadOnlySpan{int})"]/*'/>
        public static int SDL_RenderGeometry(SDL_Renderer renderer, SDL_Texture texture, ReadOnlySpan<SDL_Vertex> vertices, ReadOnlySpan<int> indices)
        {
            SDL_Vertex verticesEmpty = default;
            fixed (SDL_Vertex* verticesPointer = vertices)
            fixed (int* indicesPointer = indices)
            {
                return SDL_RenderGeometry(renderer, texture, verticesPointer != null ? verticesPointer : &verticesEmpty, vertices.Length, indicesPointer, indices.Length);
            }
        }

        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_RenderGeometryRaw"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_RenderGeometryRaw(SDL_Renderer renderer, SDL_Texture texture, [NativeTypeName("const float *")] float* xy, int xy_stride, [NativeTypeName("const SDL_Color *")] SDL_Color* color, int color_stride, [NativeTypeName("const float *")] float* uv, int uv_stride, int num_vertices, [NativeTypeName("const void *")] nint indices, int num_indices, int size_indices);

        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_RenderReadPixels"]/*'/>
        [LibraryImport("SDL2", EntryPoint = "SDL_RenderReadPixels")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_RenderReadPixelsPtr(SDL_Renderer renderer, [NativeTypeName("const SDL_Rect *")] SDL_Rect* rect, [NativeTypeName("Uint32")] SDL_PixelFormatEnum format, [NativeTypeName("void*")] nint pixels, int pitch);

        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_RenderReadPixels(SDL_Renderer, SDL_Rect?, SDL_PixelFormatEnum, nint, int)"]/*'/>
        public static int SDL_RenderReadPixels(SDL_Renderer renderer, SDL_Rect? rect, SDL_PixelFormatEnum format, nint pixels, int pitch)
        {
            var rectValue = rect.GetValueOrDefault();
            return SDL_RenderReadPixelsPtr(renderer, rect.HasValue ? &rectValue : null, format, pixels, pitch);
        }

        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_RenderReadPixels(SDL_Renderer, SDL_Rect?, SDL_PixelFormatEnum, Span{byte}, int)"]/*'/>
        public static int SDL_RenderReadPixels(SDL_Renderer renderer, SDL_Rect? rect, SDL_PixelFormatEnum format, Span<byte> pixels, int pitch)
        {
            PixelBuffer.Require(pixels.Length, PixelBuffer.Pixels(renderer, ref rect, format, pitch), nameof(pixels));
            var rectValue = rect.GetValueOrDefault();
            byte pixelsEmpty = default;
            fixed (byte* pixelsPointer = pixels)
            {
                return SDL_RenderReadPixelsPtr(renderer, rect.HasValue ? &rectValue : null, format, (nint)(pixelsPointer != null ? pixelsPointer : &pixelsEmpty), pitch);
            }
        }

        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_RenderPresent"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial void SDL_RenderPresent(SDL_Renderer renderer);

        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_DestroyTexture"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial void SDL_DestroyTexture(SDL_Texture texture);

        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_DestroyRenderer"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial void SDL_DestroyRenderer(SDL_Renderer renderer);

        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_RenderFlush"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_RenderFlush(SDL_Renderer renderer);

        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_GL_BindTexture"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_GL_BindTexture(SDL_Texture texture, float* texw, float* texh);

        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_GL_BindTexture(SDL_Texture, out float, out float)"]/*'/>
        public static int SDL_GL_BindTexture(SDL_Texture texture, out float texw, out float texh)
        {
            float texwValue = default;
            float texhValue = default;
            var result = SDL_GL_BindTexture(texture, &texwValue, &texhValue);
            texw = texwValue;
            texh = texhValue;
            return result;
        }

        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_GL_UnbindTexture"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_GL_UnbindTexture(SDL_Texture texture);

        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_RenderGetMetalLayer"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("void*")]
        public static partial nint SDL_RenderGetMetalLayer(SDL_Renderer renderer);

        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_RenderGetMetalCommandEncoder"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("void*")]
        public static partial nint SDL_RenderGetMetalCommandEncoder(SDL_Renderer renderer);

        /// <include file='../Documentation/SDL_render.xml' path='doc/member[@name="SDL_RenderSetVSync"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_RenderSetVSync(SDL_Renderer renderer, int vsync);
    }
    #nullable restore
}
