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
        public fixed uint texture_formats[16];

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
            info = default;
            fixed (SDL_RendererInfo* infoPointer = &info)
            {
                return SDL_GetRenderDriverInfo(index, infoPointer);
            }
        }

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_CreateWindowAndRenderer(int width, int height, [NativeTypeName("Uint32")] SDL_WindowFlags window_flags, SDL_Window* window, SDL_Renderer* renderer);

        public static int SDL_CreateWindowAndRenderer(int width, int height, SDL_WindowFlags window_flags, out SDL_Window window, out SDL_Renderer renderer)
        {
            window = default;
            renderer = default;
            fixed (SDL_Window* windowPointer = &window)
            fixed (SDL_Renderer* rendererPointer = &renderer)
            {
                return SDL_CreateWindowAndRenderer(width, height, window_flags, windowPointer, rendererPointer);
            }
        }

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_Renderer SDL_CreateRenderer(SDL_Window window, int index, [NativeTypeName("Uint32")] SDL_RendererFlags flags);

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_Renderer SDL_CreateSoftwareRenderer(SDL_Surface* surface);

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_Renderer SDL_GetRenderer(SDL_Window window);

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_Window SDL_RenderGetWindow(SDL_Renderer renderer);

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_GetRendererInfo(SDL_Renderer renderer, SDL_RendererInfo* info);

        public static int SDL_GetRendererInfo(SDL_Renderer renderer, out SDL_RendererInfo info)
        {
            info = default;
            fixed (SDL_RendererInfo* infoPointer = &info)
            {
                return SDL_GetRendererInfo(renderer, infoPointer);
            }
        }

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_GetRendererOutputSize(SDL_Renderer renderer, int* w, int* h);

        public static int SDL_GetRendererOutputSize(SDL_Renderer renderer, out int w, out int h)
        {
            w = default;
            h = default;
            fixed (int* wPointer = &w)
            fixed (int* hPointer = &h)
            {
                return SDL_GetRendererOutputSize(renderer, wPointer, hPointer);
            }
        }

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_Texture SDL_CreateTexture(SDL_Renderer renderer, [NativeTypeName("Uint32")] SDL_PixelFormatEnum format, SDL_TextureAccess access, int w, int h);

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_Texture SDL_CreateTextureFromSurface(SDL_Renderer renderer, SDL_Surface* surface);

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_QueryTexture(SDL_Texture texture, [NativeTypeName("Uint32 *")] uint* format, int* access, int* w, int* h);

        public static int SDL_QueryTexture(SDL_Texture texture, out uint format, out int access, out int w, out int h)
        {
            format = default;
            access = default;
            w = default;
            h = default;
            fixed (uint* formatPointer = &format)
            fixed (int* accessPointer = &access)
            fixed (int* wPointer = &w)
            fixed (int* hPointer = &h)
            {
                return SDL_QueryTexture(texture, formatPointer, accessPointer, wPointer, hPointer);
            }
        }

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_SetTextureColorMod(SDL_Texture texture, [NativeTypeName("Uint8")] byte r, [NativeTypeName("Uint8")] byte g, [NativeTypeName("Uint8")] byte b);

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_GetTextureColorMod(SDL_Texture texture, [NativeTypeName("Uint8 *")] byte* r, [NativeTypeName("Uint8 *")] byte* g, [NativeTypeName("Uint8 *")] byte* b);

        public static int SDL_GetTextureColorMod(SDL_Texture texture, out byte r, out byte g, out byte b)
        {
            r = default;
            g = default;
            b = default;
            fixed (byte* rPointer = &r)
            fixed (byte* gPointer = &g)
            fixed (byte* bPointer = &b)
            {
                return SDL_GetTextureColorMod(texture, rPointer, gPointer, bPointer);
            }
        }

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_SetTextureAlphaMod(SDL_Texture texture, [NativeTypeName("Uint8")] byte alpha);

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_GetTextureAlphaMod(SDL_Texture texture, [NativeTypeName("Uint8 *")] byte* alpha);

        public static int SDL_GetTextureAlphaMod(SDL_Texture texture, out byte alpha)
        {
            alpha = default;
            fixed (byte* alphaPointer = &alpha)
            {
                return SDL_GetTextureAlphaMod(texture, alphaPointer);
            }
        }

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_SetTextureBlendMode(SDL_Texture texture, SDL_BlendMode blendMode);

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_GetTextureBlendMode(SDL_Texture texture, SDL_BlendMode* blendMode);

        public static int SDL_GetTextureBlendMode(SDL_Texture texture, out SDL_BlendMode blendMode)
        {
            blendMode = default;
            fixed (SDL_BlendMode* blendModePointer = &blendMode)
            {
                return SDL_GetTextureBlendMode(texture, blendModePointer);
            }
        }

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_SetTextureScaleMode(SDL_Texture texture, SDL_ScaleMode scaleMode);

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_GetTextureScaleMode(SDL_Texture texture, SDL_ScaleMode* scaleMode);

        public static int SDL_GetTextureScaleMode(SDL_Texture texture, out SDL_ScaleMode scaleMode)
        {
            scaleMode = default;
            fixed (SDL_ScaleMode* scaleModePointer = &scaleMode)
            {
                return SDL_GetTextureScaleMode(texture, scaleModePointer);
            }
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

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_UpdateYUVTexture(SDL_Texture texture, [NativeTypeName("const SDL_Rect *")] SDL_Rect* rect, [NativeTypeName("const Uint8 *")] byte* Yplane, int Ypitch, [NativeTypeName("const Uint8 *")] byte* Uplane, int Upitch, [NativeTypeName("const Uint8 *")] byte* Vplane, int Vpitch);

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_UpdateNVTexture(SDL_Texture texture, [NativeTypeName("const SDL_Rect *")] SDL_Rect* rect, [NativeTypeName("const Uint8 *")] byte* Yplane, int Ypitch, [NativeTypeName("const Uint8 *")] byte* UVplane, int UVpitch);

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, EntryPoint = "SDL_LockTexture")]
        public static extern int SDL_LockTexturePtr(SDL_Texture texture, [NativeTypeName("const SDL_Rect *")] SDL_Rect* rect, [NativeTypeName("void **")] nint* pixels, int* pitch);

        public static int SDL_LockTexture(SDL_Texture texture, SDL_Rect? rect, out nint pixels, out int pitch)
        {
            var rectValue = rect.GetValueOrDefault();
            pixels = default;
            pitch = default;
            fixed (nint* pixelsPointer = &pixels)
            fixed (int* pitchPointer = &pitch)
            {
                return SDL_LockTexturePtr(texture, rect.HasValue ? &rectValue : null, pixelsPointer, pitchPointer);
            }
        }

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_LockTextureToSurface(SDL_Texture texture, [NativeTypeName("const SDL_Rect *")] SDL_Rect* rect, SDL_Surface** surface);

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
            w = default;
            h = default;
            fixed (int* wPointer = &w)
            fixed (int* hPointer = &h)
            {
                SDL_RenderGetLogicalSize(renderer, wPointer, hPointer);
            }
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
            rect = default;
            fixed (SDL_Rect* rectPointer = &rect)
            {
                SDL_RenderGetViewport(renderer, rectPointer);
            }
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
            rect = default;
            fixed (SDL_Rect* rectPointer = &rect)
            {
                SDL_RenderGetClipRect(renderer, rectPointer);
            }
        }

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_bool SDL_RenderIsClipEnabled(SDL_Renderer renderer);

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_RenderSetScale(SDL_Renderer renderer, float scaleX, float scaleY);

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SDL_RenderGetScale(SDL_Renderer renderer, float* scaleX, float* scaleY);

        public static void SDL_RenderGetScale(SDL_Renderer renderer, out float scaleX, out float scaleY)
        {
            scaleX = default;
            scaleY = default;
            fixed (float* scaleXPointer = &scaleX)
            fixed (float* scaleYPointer = &scaleY)
            {
                SDL_RenderGetScale(renderer, scaleXPointer, scaleYPointer);
            }
        }

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SDL_RenderWindowToLogical(SDL_Renderer renderer, int windowX, int windowY, float* logicalX, float* logicalY);

        public static void SDL_RenderWindowToLogical(SDL_Renderer renderer, int windowX, int windowY, out float logicalX, out float logicalY)
        {
            logicalX = default;
            logicalY = default;
            fixed (float* logicalXPointer = &logicalX)
            fixed (float* logicalYPointer = &logicalY)
            {
                SDL_RenderWindowToLogical(renderer, windowX, windowY, logicalXPointer, logicalYPointer);
            }
        }

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SDL_RenderLogicalToWindow(SDL_Renderer renderer, float logicalX, float logicalY, int* windowX, int* windowY);

        public static void SDL_RenderLogicalToWindow(SDL_Renderer renderer, float logicalX, float logicalY, out int windowX, out int windowY)
        {
            windowX = default;
            windowY = default;
            fixed (int* windowXPointer = &windowX)
            fixed (int* windowYPointer = &windowY)
            {
                SDL_RenderLogicalToWindow(renderer, logicalX, logicalY, windowXPointer, windowYPointer);
            }
        }

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_SetRenderDrawColor(SDL_Renderer renderer, [NativeTypeName("Uint8")] byte r, [NativeTypeName("Uint8")] byte g, [NativeTypeName("Uint8")] byte b, [NativeTypeName("Uint8")] byte a);

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_GetRenderDrawColor(SDL_Renderer renderer, [NativeTypeName("Uint8 *")] byte* r, [NativeTypeName("Uint8 *")] byte* g, [NativeTypeName("Uint8 *")] byte* b, [NativeTypeName("Uint8 *")] byte* a);

        public static int SDL_GetRenderDrawColor(SDL_Renderer renderer, out byte r, out byte g, out byte b, out byte a)
        {
            r = default;
            g = default;
            b = default;
            a = default;
            fixed (byte* rPointer = &r)
            fixed (byte* gPointer = &g)
            fixed (byte* bPointer = &b)
            fixed (byte* aPointer = &a)
            {
                return SDL_GetRenderDrawColor(renderer, rPointer, gPointer, bPointer, aPointer);
            }
        }

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_SetRenderDrawBlendMode(SDL_Renderer renderer, SDL_BlendMode blendMode);

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_GetRenderDrawBlendMode(SDL_Renderer renderer, SDL_BlendMode* blendMode);

        public static int SDL_GetRenderDrawBlendMode(SDL_Renderer renderer, out SDL_BlendMode blendMode)
        {
            blendMode = default;
            fixed (SDL_BlendMode* blendModePointer = &blendMode)
            {
                return SDL_GetRenderDrawBlendMode(renderer, blendModePointer);
            }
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
            texw = default;
            texh = default;
            fixed (float* texwPointer = &texw)
            fixed (float* texhPointer = &texh)
            {
                return SDL_GL_BindTexture(texture, texwPointer, texhPointer);
            }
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
