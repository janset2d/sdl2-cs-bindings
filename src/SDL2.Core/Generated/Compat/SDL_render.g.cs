using System.Runtime.InteropServices;

namespace Janset.SDL2
{
    [System.Flags]
    public enum SDL_RendererFlags : int
    {
        SDL_RENDERER_SOFTWARE = 0x00000001,
        SDL_RENDERER_ACCELERATED = 0x00000002,
        SDL_RENDERER_PRESENTVSYNC = 0x00000004,
        SDL_RENDERER_TARGETTEXTURE = 0x00000008,
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe partial struct SDL_RendererInfo
    {
        [NativeTypeName("const char *")]
        public byte* name;

        [NativeTypeName("Uint32")]
        public SDL_RendererFlags flags;

        [NativeTypeName("Uint32")]
        public uint num_texture_formats;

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

        public int max_texture_width;

        public int max_texture_height;
    }

    [StructLayout(LayoutKind.Sequential)]
    public partial struct SDL_Vertex
    {
        public SDL_FPoint position;

        public SDL_Color color;

        public SDL_FPoint tex_coord;
    }

    public enum SDL_ScaleMode : int
    {
        SDL_ScaleModeNearest,
        SDL_ScaleModeLinear,
        SDL_ScaleModeBest,
    }

    public enum SDL_TextureAccess : int
    {
        SDL_TEXTUREACCESS_STATIC,
        SDL_TEXTUREACCESS_STREAMING,
        SDL_TEXTUREACCESS_TARGET,
    }

    [System.Flags]
    public enum SDL_TextureModulate : int
    {
        SDL_TEXTUREMODULATE_NONE = 0x00000000,
        SDL_TEXTUREMODULATE_COLOR = 0x00000001,
        SDL_TEXTUREMODULATE_ALPHA = 0x00000002,
    }

    [System.Flags]
    public enum SDL_RendererFlip : int
    {
        SDL_FLIP_NONE = 0x00000000,
        SDL_FLIP_HORIZONTAL = 0x00000001,
        SDL_FLIP_VERTICAL = 0x00000002,
    }

    #nullable enable
    public static unsafe partial class SDL
    {
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_GetNumRenderDrivers();

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_GetRenderDriverInfo(int index, SDL_RendererInfo* info);

        public static int SDL_GetRenderDriverInfo(int index, out SDL_RendererInfo info)
        {
            SDL_RendererInfo infoValue = default;
            var result = SDL_GetRenderDriverInfo(index, &infoValue);
            info = infoValue;
            return result;
        }

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_CreateWindowAndRenderer(int width, int height, [NativeTypeName("Uint32")] SDL_WindowFlags window_flags, SDL_Window* window, SDL_Renderer* renderer);

        public static int SDL_CreateWindowAndRenderer(int width, int height, SDL_WindowFlags window_flags, out SDL_Window window, out SDL_Renderer renderer)
        {
            SDL_Window windowValue = default;
            SDL_Renderer rendererValue = default;
            var result = SDL_CreateWindowAndRenderer(width, height, window_flags, &windowValue, &rendererValue);
            window = windowValue;
            renderer = rendererValue;
            return result;
        }

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_Renderer SDL_CreateRenderer(SDL_Window window, int index, [NativeTypeName("Uint32")] SDL_RendererFlags flags);

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_Renderer SDL_CreateSoftwareRenderer(SDL_SurfacePtr surface);

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_Renderer SDL_GetRenderer(SDL_Window window);

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_Window SDL_RenderGetWindow(SDL_Renderer renderer);

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_GetRendererInfo(SDL_Renderer renderer, SDL_RendererInfo* info);

        public static int SDL_GetRendererInfo(SDL_Renderer renderer, out SDL_RendererInfo info)
        {
            SDL_RendererInfo infoValue = default;
            var result = SDL_GetRendererInfo(renderer, &infoValue);
            info = infoValue;
            return result;
        }

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_GetRendererOutputSize(SDL_Renderer renderer, int* w, int* h);

        public static int SDL_GetRendererOutputSize(SDL_Renderer renderer, out int w, out int h)
        {
            int wValue = default;
            int hValue = default;
            var result = SDL_GetRendererOutputSize(renderer, &wValue, &hValue);
            w = wValue;
            h = hValue;
            return result;
        }

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_Texture SDL_CreateTexture(SDL_Renderer renderer, [NativeTypeName("Uint32")] SDL_PixelFormatEnum format, SDL_TextureAccess access, int w, int h);

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_Texture SDL_CreateTextureFromSurface(SDL_Renderer renderer, SDL_SurfacePtr surface);

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_QueryTexture(SDL_Texture texture, [NativeTypeName("Uint32 *")] SDL_PixelFormatEnum* format, SDL_TextureAccess* access, int* w, int* h);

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

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_SetTextureColorMod(SDL_Texture texture, [NativeTypeName("Uint8")] byte r, [NativeTypeName("Uint8")] byte g, [NativeTypeName("Uint8")] byte b);

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_GetTextureColorMod(SDL_Texture texture, [NativeTypeName("Uint8 *")] byte* r, [NativeTypeName("Uint8 *")] byte* g, [NativeTypeName("Uint8 *")] byte* b);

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

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_SetTextureAlphaMod(SDL_Texture texture, [NativeTypeName("Uint8")] byte alpha);

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_GetTextureAlphaMod(SDL_Texture texture, [NativeTypeName("Uint8 *")] byte* alpha);

        public static int SDL_GetTextureAlphaMod(SDL_Texture texture, out byte alpha)
        {
            byte alphaValue = default;
            var result = SDL_GetTextureAlphaMod(texture, &alphaValue);
            alpha = alphaValue;
            return result;
        }

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_SetTextureBlendMode(SDL_Texture texture, SDL_BlendMode blendMode);

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_GetTextureBlendMode(SDL_Texture texture, SDL_BlendMode* blendMode);

        public static int SDL_GetTextureBlendMode(SDL_Texture texture, out SDL_BlendMode blendMode)
        {
            SDL_BlendMode blendModeValue = default;
            var result = SDL_GetTextureBlendMode(texture, &blendModeValue);
            blendMode = blendModeValue;
            return result;
        }

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_SetTextureScaleMode(SDL_Texture texture, SDL_ScaleMode scaleMode);

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_GetTextureScaleMode(SDL_Texture texture, SDL_ScaleMode* scaleMode);

        public static int SDL_GetTextureScaleMode(SDL_Texture texture, out SDL_ScaleMode scaleMode)
        {
            SDL_ScaleMode scaleModeValue = default;
            var result = SDL_GetTextureScaleMode(texture, &scaleModeValue);
            scaleMode = scaleModeValue;
            return result;
        }

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_SetTextureUserData(SDL_Texture texture, [NativeTypeName("void*")] nint userdata);

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        [return: NativeTypeName("void*")]
        public static extern nint SDL_GetTextureUserData(SDL_Texture texture);

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, EntryPoint = "SDL_UpdateTexture")]
        public static extern int SDL_UpdateTexturePtr(SDL_Texture texture, [NativeTypeName("const SDL_Rect *")] SDL_Rect* rect, [NativeTypeName("const void *")] nint pixels, int pitch);

        public static int SDL_UpdateTexture(SDL_Texture texture, SDL_Rect? rect, nint pixels, int pitch)
        {
            var rectValue = rect.GetValueOrDefault();
            return SDL_UpdateTexturePtr(texture, rect.HasValue ? &rectValue : null, pixels, pitch);
        }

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

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_UpdateYUVTexture(SDL_Texture texture, [NativeTypeName("const SDL_Rect *")] SDL_Rect* rect, [NativeTypeName("const Uint8 *")] byte* Yplane, int Ypitch, [NativeTypeName("const Uint8 *")] byte* Uplane, int Upitch, [NativeTypeName("const Uint8 *")] byte* Vplane, int Vpitch);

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

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_UpdateNVTexture(SDL_Texture texture, [NativeTypeName("const SDL_Rect *")] SDL_Rect* rect, [NativeTypeName("const Uint8 *")] byte* Yplane, int Ypitch, [NativeTypeName("const Uint8 *")] byte* UVplane, int UVpitch);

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

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_LockTexture(SDL_Texture texture, [NativeTypeName("const SDL_Rect *")] SDL_Rect* rect, [NativeTypeName("void **")] nint* pixels, int* pitch);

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

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_LockTextureToSurface(SDL_Texture texture, [NativeTypeName("const SDL_Rect *")] SDL_Rect* rect, SDL_SurfacePtr* surface);

        public static int SDL_LockTextureToSurface(SDL_Texture texture, SDL_Rect? rect, out SDL_SurfacePtr surface)
        {
            var rectValue = rect.GetValueOrDefault();
            SDL_SurfacePtr surfaceValue = default;
            var result = SDL_LockTextureToSurface(texture, rect.HasValue ? &rectValue : null, &surfaceValue);
            surface = surfaceValue;
            return result;
        }

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SDL_UnlockTexture(SDL_Texture texture);

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_bool SDL_RenderTargetSupported(SDL_Renderer renderer);

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_SetRenderTarget(SDL_Renderer renderer, SDL_Texture texture);

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_Texture SDL_GetRenderTarget(SDL_Renderer renderer);

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_RenderSetLogicalSize(SDL_Renderer renderer, int w, int h);

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SDL_RenderGetLogicalSize(SDL_Renderer renderer, int* w, int* h);

        public static void SDL_RenderGetLogicalSize(SDL_Renderer renderer, out int w, out int h)
        {
            int wValue = default;
            int hValue = default;
            SDL_RenderGetLogicalSize(renderer, &wValue, &hValue);
            w = wValue;
            h = hValue;
        }

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_RenderSetIntegerScale(SDL_Renderer renderer, SDL_bool enable);

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_bool SDL_RenderGetIntegerScale(SDL_Renderer renderer);

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, EntryPoint = "SDL_RenderSetViewport")]
        public static extern int SDL_RenderSetViewportPtr(SDL_Renderer renderer, [NativeTypeName("const SDL_Rect *")] SDL_Rect* rect);

        public static int SDL_RenderSetViewport(SDL_Renderer renderer, SDL_Rect? rect = null)
        {
            var rectValue = rect.GetValueOrDefault();
            return SDL_RenderSetViewportPtr(renderer, rect.HasValue ? &rectValue : null);
        }

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SDL_RenderGetViewport(SDL_Renderer renderer, SDL_Rect* rect);

        public static void SDL_RenderGetViewport(SDL_Renderer renderer, out SDL_Rect rect)
        {
            SDL_Rect rectValue = default;
            SDL_RenderGetViewport(renderer, &rectValue);
            rect = rectValue;
        }

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, EntryPoint = "SDL_RenderSetClipRect")]
        public static extern int SDL_RenderSetClipRectPtr(SDL_Renderer renderer, [NativeTypeName("const SDL_Rect *")] SDL_Rect* rect);

        public static int SDL_RenderSetClipRect(SDL_Renderer renderer, SDL_Rect? rect = null)
        {
            var rectValue = rect.GetValueOrDefault();
            return SDL_RenderSetClipRectPtr(renderer, rect.HasValue ? &rectValue : null);
        }

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SDL_RenderGetClipRect(SDL_Renderer renderer, SDL_Rect* rect);

        public static void SDL_RenderGetClipRect(SDL_Renderer renderer, out SDL_Rect rect)
        {
            SDL_Rect rectValue = default;
            SDL_RenderGetClipRect(renderer, &rectValue);
            rect = rectValue;
        }

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_bool SDL_RenderIsClipEnabled(SDL_Renderer renderer);

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_RenderSetScale(SDL_Renderer renderer, float scaleX, float scaleY);

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SDL_RenderGetScale(SDL_Renderer renderer, float* scaleX, float* scaleY);

        public static void SDL_RenderGetScale(SDL_Renderer renderer, out float scaleX, out float scaleY)
        {
            float scaleXValue = default;
            float scaleYValue = default;
            SDL_RenderGetScale(renderer, &scaleXValue, &scaleYValue);
            scaleX = scaleXValue;
            scaleY = scaleYValue;
        }

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SDL_RenderWindowToLogical(SDL_Renderer renderer, int windowX, int windowY, float* logicalX, float* logicalY);

        public static void SDL_RenderWindowToLogical(SDL_Renderer renderer, int windowX, int windowY, out float logicalX, out float logicalY)
        {
            float logicalXValue = default;
            float logicalYValue = default;
            SDL_RenderWindowToLogical(renderer, windowX, windowY, &logicalXValue, &logicalYValue);
            logicalX = logicalXValue;
            logicalY = logicalYValue;
        }

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SDL_RenderLogicalToWindow(SDL_Renderer renderer, float logicalX, float logicalY, int* windowX, int* windowY);

        public static void SDL_RenderLogicalToWindow(SDL_Renderer renderer, float logicalX, float logicalY, out int windowX, out int windowY)
        {
            int windowXValue = default;
            int windowYValue = default;
            SDL_RenderLogicalToWindow(renderer, logicalX, logicalY, &windowXValue, &windowYValue);
            windowX = windowXValue;
            windowY = windowYValue;
        }

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_SetRenderDrawColor(SDL_Renderer renderer, [NativeTypeName("Uint8")] byte r, [NativeTypeName("Uint8")] byte g, [NativeTypeName("Uint8")] byte b, [NativeTypeName("Uint8")] byte a);

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_GetRenderDrawColor(SDL_Renderer renderer, [NativeTypeName("Uint8 *")] byte* r, [NativeTypeName("Uint8 *")] byte* g, [NativeTypeName("Uint8 *")] byte* b, [NativeTypeName("Uint8 *")] byte* a);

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

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_SetRenderDrawBlendMode(SDL_Renderer renderer, SDL_BlendMode blendMode);

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_GetRenderDrawBlendMode(SDL_Renderer renderer, SDL_BlendMode* blendMode);

        public static int SDL_GetRenderDrawBlendMode(SDL_Renderer renderer, out SDL_BlendMode blendMode)
        {
            SDL_BlendMode blendModeValue = default;
            var result = SDL_GetRenderDrawBlendMode(renderer, &blendModeValue);
            blendMode = blendModeValue;
            return result;
        }

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_RenderClear(SDL_Renderer renderer);

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_RenderDrawPoint(SDL_Renderer renderer, int x, int y);

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_RenderDrawPoints(SDL_Renderer renderer, [NativeTypeName("const SDL_Point *")] SDL_Point* points, int count);

        public static int SDL_RenderDrawPoints(SDL_Renderer renderer, ReadOnlySpan<SDL_Point> points)
        {
            SDL_Point pointsEmpty = default;
            fixed (SDL_Point* pointsPointer = points)
            {
                return SDL_RenderDrawPoints(renderer, pointsPointer != null ? pointsPointer : &pointsEmpty, points.Length);
            }
        }

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_RenderDrawLine(SDL_Renderer renderer, int x1, int y1, int x2, int y2);

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_RenderDrawLines(SDL_Renderer renderer, [NativeTypeName("const SDL_Point *")] SDL_Point* points, int count);

        public static int SDL_RenderDrawLines(SDL_Renderer renderer, ReadOnlySpan<SDL_Point> points)
        {
            SDL_Point pointsEmpty = default;
            fixed (SDL_Point* pointsPointer = points)
            {
                return SDL_RenderDrawLines(renderer, pointsPointer != null ? pointsPointer : &pointsEmpty, points.Length);
            }
        }

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, EntryPoint = "SDL_RenderDrawRect")]
        public static extern int SDL_RenderDrawRectPtr(SDL_Renderer renderer, [NativeTypeName("const SDL_Rect *")] SDL_Rect* rect);

        public static int SDL_RenderDrawRect(SDL_Renderer renderer, SDL_Rect? rect = null)
        {
            var rectValue = rect.GetValueOrDefault();
            return SDL_RenderDrawRectPtr(renderer, rect.HasValue ? &rectValue : null);
        }

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_RenderDrawRects(SDL_Renderer renderer, [NativeTypeName("const SDL_Rect *")] SDL_Rect* rects, int count);

        public static int SDL_RenderDrawRects(SDL_Renderer renderer, ReadOnlySpan<SDL_Rect> rects)
        {
            SDL_Rect rectsEmpty = default;
            fixed (SDL_Rect* rectsPointer = rects)
            {
                return SDL_RenderDrawRects(renderer, rectsPointer != null ? rectsPointer : &rectsEmpty, rects.Length);
            }
        }

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, EntryPoint = "SDL_RenderFillRect")]
        public static extern int SDL_RenderFillRectPtr(SDL_Renderer renderer, [NativeTypeName("const SDL_Rect *")] SDL_Rect* rect);

        public static int SDL_RenderFillRect(SDL_Renderer renderer, SDL_Rect? rect = null)
        {
            var rectValue = rect.GetValueOrDefault();
            return SDL_RenderFillRectPtr(renderer, rect.HasValue ? &rectValue : null);
        }

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_RenderFillRects(SDL_Renderer renderer, [NativeTypeName("const SDL_Rect *")] SDL_Rect* rects, int count);

        public static int SDL_RenderFillRects(SDL_Renderer renderer, ReadOnlySpan<SDL_Rect> rects)
        {
            SDL_Rect rectsEmpty = default;
            fixed (SDL_Rect* rectsPointer = rects)
            {
                return SDL_RenderFillRects(renderer, rectsPointer != null ? rectsPointer : &rectsEmpty, rects.Length);
            }
        }

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, EntryPoint = "SDL_RenderCopy")]
        public static extern int SDL_RenderCopyPtr(SDL_Renderer renderer, SDL_Texture texture, [NativeTypeName("const SDL_Rect *")] SDL_Rect* srcrect, [NativeTypeName("const SDL_Rect *")] SDL_Rect* dstrect);

        public static int SDL_RenderCopy(SDL_Renderer renderer, SDL_Texture texture, SDL_Rect? srcrect = null, SDL_Rect? dstrect = null)
        {
            var srcrectValue = srcrect.GetValueOrDefault();
            var dstrectValue = dstrect.GetValueOrDefault();
            return SDL_RenderCopyPtr(renderer, texture, srcrect.HasValue ? &srcrectValue : null, dstrect.HasValue ? &dstrectValue : null);
        }

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, EntryPoint = "SDL_RenderCopyEx")]
        public static extern int SDL_RenderCopyExPtr(SDL_Renderer renderer, SDL_Texture texture, [NativeTypeName("const SDL_Rect *")] SDL_Rect* srcrect, [NativeTypeName("const SDL_Rect *")] SDL_Rect* dstrect, [NativeTypeName("const double")] double angle, [NativeTypeName("const SDL_Point *")] SDL_Point* center, [NativeTypeName("const SDL_RendererFlip")] SDL_RendererFlip flip);

        public static int SDL_RenderCopyEx(SDL_Renderer renderer, SDL_Texture texture, SDL_Rect? srcrect, SDL_Rect? dstrect, double angle, SDL_Point? center, SDL_RendererFlip flip)
        {
            var srcrectValue = srcrect.GetValueOrDefault();
            var dstrectValue = dstrect.GetValueOrDefault();
            var centerValue = center.GetValueOrDefault();
            return SDL_RenderCopyExPtr(renderer, texture, srcrect.HasValue ? &srcrectValue : null, dstrect.HasValue ? &dstrectValue : null, angle, center.HasValue ? &centerValue : null, flip);
        }

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_RenderDrawPointF(SDL_Renderer renderer, float x, float y);

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_RenderDrawPointsF(SDL_Renderer renderer, [NativeTypeName("const SDL_FPoint *")] SDL_FPoint* points, int count);

        public static int SDL_RenderDrawPointsF(SDL_Renderer renderer, ReadOnlySpan<SDL_FPoint> points)
        {
            SDL_FPoint pointsEmpty = default;
            fixed (SDL_FPoint* pointsPointer = points)
            {
                return SDL_RenderDrawPointsF(renderer, pointsPointer != null ? pointsPointer : &pointsEmpty, points.Length);
            }
        }

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_RenderDrawLineF(SDL_Renderer renderer, float x1, float y1, float x2, float y2);

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_RenderDrawLinesF(SDL_Renderer renderer, [NativeTypeName("const SDL_FPoint *")] SDL_FPoint* points, int count);

        public static int SDL_RenderDrawLinesF(SDL_Renderer renderer, ReadOnlySpan<SDL_FPoint> points)
        {
            SDL_FPoint pointsEmpty = default;
            fixed (SDL_FPoint* pointsPointer = points)
            {
                return SDL_RenderDrawLinesF(renderer, pointsPointer != null ? pointsPointer : &pointsEmpty, points.Length);
            }
        }

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, EntryPoint = "SDL_RenderDrawRectF")]
        public static extern int SDL_RenderDrawRectFPtr(SDL_Renderer renderer, [NativeTypeName("const SDL_FRect *")] SDL_FRect* rect);

        public static int SDL_RenderDrawRectF(SDL_Renderer renderer, SDL_FRect? rect = null)
        {
            var rectValue = rect.GetValueOrDefault();
            return SDL_RenderDrawRectFPtr(renderer, rect.HasValue ? &rectValue : null);
        }

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_RenderDrawRectsF(SDL_Renderer renderer, [NativeTypeName("const SDL_FRect *")] SDL_FRect* rects, int count);

        public static int SDL_RenderDrawRectsF(SDL_Renderer renderer, ReadOnlySpan<SDL_FRect> rects)
        {
            SDL_FRect rectsEmpty = default;
            fixed (SDL_FRect* rectsPointer = rects)
            {
                return SDL_RenderDrawRectsF(renderer, rectsPointer != null ? rectsPointer : &rectsEmpty, rects.Length);
            }
        }

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, EntryPoint = "SDL_RenderFillRectF")]
        public static extern int SDL_RenderFillRectFPtr(SDL_Renderer renderer, [NativeTypeName("const SDL_FRect *")] SDL_FRect* rect);

        public static int SDL_RenderFillRectF(SDL_Renderer renderer, SDL_FRect? rect = null)
        {
            var rectValue = rect.GetValueOrDefault();
            return SDL_RenderFillRectFPtr(renderer, rect.HasValue ? &rectValue : null);
        }

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_RenderFillRectsF(SDL_Renderer renderer, [NativeTypeName("const SDL_FRect *")] SDL_FRect* rects, int count);

        public static int SDL_RenderFillRectsF(SDL_Renderer renderer, ReadOnlySpan<SDL_FRect> rects)
        {
            SDL_FRect rectsEmpty = default;
            fixed (SDL_FRect* rectsPointer = rects)
            {
                return SDL_RenderFillRectsF(renderer, rectsPointer != null ? rectsPointer : &rectsEmpty, rects.Length);
            }
        }

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, EntryPoint = "SDL_RenderCopyF")]
        public static extern int SDL_RenderCopyFPtr(SDL_Renderer renderer, SDL_Texture texture, [NativeTypeName("const SDL_Rect *")] SDL_Rect* srcrect, [NativeTypeName("const SDL_FRect *")] SDL_FRect* dstrect);

        public static int SDL_RenderCopyF(SDL_Renderer renderer, SDL_Texture texture, SDL_Rect? srcrect = null, SDL_FRect? dstrect = null)
        {
            var srcrectValue = srcrect.GetValueOrDefault();
            var dstrectValue = dstrect.GetValueOrDefault();
            return SDL_RenderCopyFPtr(renderer, texture, srcrect.HasValue ? &srcrectValue : null, dstrect.HasValue ? &dstrectValue : null);
        }

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, EntryPoint = "SDL_RenderCopyExF")]
        public static extern int SDL_RenderCopyExFPtr(SDL_Renderer renderer, SDL_Texture texture, [NativeTypeName("const SDL_Rect *")] SDL_Rect* srcrect, [NativeTypeName("const SDL_FRect *")] SDL_FRect* dstrect, [NativeTypeName("const double")] double angle, [NativeTypeName("const SDL_FPoint *")] SDL_FPoint* center, [NativeTypeName("const SDL_RendererFlip")] SDL_RendererFlip flip);

        public static int SDL_RenderCopyExF(SDL_Renderer renderer, SDL_Texture texture, SDL_Rect? srcrect, SDL_FRect? dstrect, double angle, SDL_FPoint? center, SDL_RendererFlip flip)
        {
            var srcrectValue = srcrect.GetValueOrDefault();
            var dstrectValue = dstrect.GetValueOrDefault();
            var centerValue = center.GetValueOrDefault();
            return SDL_RenderCopyExFPtr(renderer, texture, srcrect.HasValue ? &srcrectValue : null, dstrect.HasValue ? &dstrectValue : null, angle, center.HasValue ? &centerValue : null, flip);
        }

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_RenderGeometry(SDL_Renderer renderer, SDL_Texture texture, [NativeTypeName("const SDL_Vertex *")] SDL_Vertex* vertices, int num_vertices, [NativeTypeName("const int *")] int* indices, int num_indices);

        public static int SDL_RenderGeometry(SDL_Renderer renderer, SDL_Texture texture, ReadOnlySpan<SDL_Vertex> vertices, ReadOnlySpan<int> indices)
        {
            SDL_Vertex verticesEmpty = default;
            fixed (SDL_Vertex* verticesPointer = vertices)
            fixed (int* indicesPointer = indices)
            {
                return SDL_RenderGeometry(renderer, texture, verticesPointer != null ? verticesPointer : &verticesEmpty, vertices.Length, indicesPointer, indices.Length);
            }
        }

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_RenderGeometryRaw(SDL_Renderer renderer, SDL_Texture texture, [NativeTypeName("const float *")] float* xy, int xy_stride, [NativeTypeName("const SDL_Color *")] SDL_Color* color, int color_stride, [NativeTypeName("const float *")] float* uv, int uv_stride, int num_vertices, [NativeTypeName("const void *")] nint indices, int num_indices, int size_indices);

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, EntryPoint = "SDL_RenderReadPixels")]
        public static extern int SDL_RenderReadPixelsPtr(SDL_Renderer renderer, [NativeTypeName("const SDL_Rect *")] SDL_Rect* rect, [NativeTypeName("Uint32")] SDL_PixelFormatEnum format, [NativeTypeName("void*")] nint pixels, int pitch);

        public static int SDL_RenderReadPixels(SDL_Renderer renderer, SDL_Rect? rect, SDL_PixelFormatEnum format, nint pixels, int pitch)
        {
            var rectValue = rect.GetValueOrDefault();
            return SDL_RenderReadPixelsPtr(renderer, rect.HasValue ? &rectValue : null, format, pixels, pitch);
        }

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

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SDL_RenderPresent(SDL_Renderer renderer);

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SDL_DestroyTexture(SDL_Texture texture);

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SDL_DestroyRenderer(SDL_Renderer renderer);

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_RenderFlush(SDL_Renderer renderer);

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_GL_BindTexture(SDL_Texture texture, float* texw, float* texh);

        public static int SDL_GL_BindTexture(SDL_Texture texture, out float texw, out float texh)
        {
            float texwValue = default;
            float texhValue = default;
            var result = SDL_GL_BindTexture(texture, &texwValue, &texhValue);
            texw = texwValue;
            texh = texhValue;
            return result;
        }

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_GL_UnbindTexture(SDL_Texture texture);

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        [return: NativeTypeName("void*")]
        public static extern nint SDL_RenderGetMetalLayer(SDL_Renderer renderer);

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        [return: NativeTypeName("void*")]
        public static extern nint SDL_RenderGetMetalCommandEncoder(SDL_Renderer renderer);

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_RenderSetVSync(SDL_Renderer renderer, int vsync);
    }
    #nullable restore
}
