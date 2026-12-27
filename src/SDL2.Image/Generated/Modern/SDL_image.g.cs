using System.Runtime.InteropServices;
using System.Runtime.CompilerServices;

namespace Janset.SDL2.Image
{
    [System.Flags]
    public enum IMG_InitFlags : int
    {
        IMG_INIT_JPG = 0x00000001,
        IMG_INIT_PNG = 0x00000002,
        IMG_INIT_TIF = 0x00000004,
        IMG_INIT_WEBP = 0x00000008,
        IMG_INIT_JXL = 0x00000010,
        IMG_INIT_AVIF = 0x00000020,
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe partial struct IMG_Animation
    {
        public int w;

        public int h;

        public int count;

        public SDL_Surface** frames;

        public int* delays;
    }

    #nullable enable
    public static unsafe partial class SDL_image
    {
        [LibraryImport("SDL2_image")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("const SDL_version *")]
        public static partial SDL_version* IMG_Linked_Version();

        [LibraryImport("SDL2_image")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial IMG_InitFlags IMG_Init(IMG_InitFlags flags);

        [LibraryImport("SDL2_image")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial void IMG_Quit();

        [LibraryImport("SDL2_image", EntryPoint = "IMG_LoadTyped_RW")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_Surface* IMG_LoadTyped_RWPtr(SDL_RWops src, int freesrc, [NativeTypeName("const char *")] byte* type);

        public static SDL_Surface* IMG_LoadTyped_RW(SDL_RWops src, int freesrc, string? type)
        {
            using var typeText = new NativeText(type, stackalloc byte[NativeText.StackSize]);
            fixed (byte* typePointer = typeText)
            {
                return IMG_LoadTyped_RWPtr(src, freesrc, typePointer);
            }
        }

        [LibraryImport("SDL2_image", EntryPoint = "IMG_Load")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_Surface* IMG_LoadPtr([NativeTypeName("const char *")] byte* file);

        [System.Runtime.CompilerServices.OverloadResolutionPriority(1)]
        public static SDL_Surface* IMG_Load(string file)
        {
            using var fileText = new NativeText(file ?? throw new ArgumentNullException(nameof(file)), stackalloc byte[NativeText.StackSize]);
            fixed (byte* filePointer = fileText)
            {
                return IMG_LoadPtr(filePointer);
            }
        }

        public static SDL_Surface* IMG_Load(ReadOnlySpan<byte> file)
        {
            using var fileText = new NativeText(file, stackalloc byte[NativeText.StackSize]);
            fixed (byte* filePointer = fileText)
            {
                return IMG_LoadPtr(filePointer);
            }
        }

        [LibraryImport("SDL2_image")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_Surface* IMG_Load_RW(SDL_RWops src, int freesrc);

        [LibraryImport("SDL2_image", EntryPoint = "IMG_LoadTexture")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_Texture IMG_LoadTexturePtr(SDL_Renderer renderer, [NativeTypeName("const char *")] byte* file);

        [System.Runtime.CompilerServices.OverloadResolutionPriority(1)]
        public static SDL_Texture IMG_LoadTexture(SDL_Renderer renderer, string file)
        {
            using var fileText = new NativeText(file ?? throw new ArgumentNullException(nameof(file)), stackalloc byte[NativeText.StackSize]);
            fixed (byte* filePointer = fileText)
            {
                return IMG_LoadTexturePtr(renderer, filePointer);
            }
        }

        public static SDL_Texture IMG_LoadTexture(SDL_Renderer renderer, ReadOnlySpan<byte> file)
        {
            using var fileText = new NativeText(file, stackalloc byte[NativeText.StackSize]);
            fixed (byte* filePointer = fileText)
            {
                return IMG_LoadTexturePtr(renderer, filePointer);
            }
        }

        [LibraryImport("SDL2_image")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_Texture IMG_LoadTexture_RW(SDL_Renderer renderer, SDL_RWops src, int freesrc);

        [LibraryImport("SDL2_image", EntryPoint = "IMG_LoadTextureTyped_RW")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_Texture IMG_LoadTextureTyped_RWPtr(SDL_Renderer renderer, SDL_RWops src, int freesrc, [NativeTypeName("const char *")] byte* type);

        public static SDL_Texture IMG_LoadTextureTyped_RW(SDL_Renderer renderer, SDL_RWops src, int freesrc, string? type)
        {
            using var typeText = new NativeText(type, stackalloc byte[NativeText.StackSize]);
            fixed (byte* typePointer = typeText)
            {
                return IMG_LoadTextureTyped_RWPtr(renderer, src, freesrc, typePointer);
            }
        }

        [LibraryImport("SDL2_image")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int IMG_isAVIF(SDL_RWops src);

        [LibraryImport("SDL2_image")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int IMG_isICO(SDL_RWops src);

        [LibraryImport("SDL2_image")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int IMG_isCUR(SDL_RWops src);

        [LibraryImport("SDL2_image")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int IMG_isBMP(SDL_RWops src);

        [LibraryImport("SDL2_image")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int IMG_isGIF(SDL_RWops src);

        [LibraryImport("SDL2_image")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int IMG_isJPG(SDL_RWops src);

        [LibraryImport("SDL2_image")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int IMG_isJXL(SDL_RWops src);

        [LibraryImport("SDL2_image")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int IMG_isLBM(SDL_RWops src);

        [LibraryImport("SDL2_image")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int IMG_isPCX(SDL_RWops src);

        [LibraryImport("SDL2_image")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int IMG_isPNG(SDL_RWops src);

        [LibraryImport("SDL2_image")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int IMG_isPNM(SDL_RWops src);

        [LibraryImport("SDL2_image")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int IMG_isSVG(SDL_RWops src);

        [LibraryImport("SDL2_image")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int IMG_isQOI(SDL_RWops src);

        [LibraryImport("SDL2_image")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int IMG_isTIF(SDL_RWops src);

        [LibraryImport("SDL2_image")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int IMG_isXCF(SDL_RWops src);

        [LibraryImport("SDL2_image")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int IMG_isXPM(SDL_RWops src);

        [LibraryImport("SDL2_image")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int IMG_isXV(SDL_RWops src);

        [LibraryImport("SDL2_image")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int IMG_isWEBP(SDL_RWops src);

        [LibraryImport("SDL2_image")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_Surface* IMG_LoadAVIF_RW(SDL_RWops src);

        [LibraryImport("SDL2_image")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_Surface* IMG_LoadICO_RW(SDL_RWops src);

        [LibraryImport("SDL2_image")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_Surface* IMG_LoadCUR_RW(SDL_RWops src);

        [LibraryImport("SDL2_image")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_Surface* IMG_LoadBMP_RW(SDL_RWops src);

        [LibraryImport("SDL2_image")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_Surface* IMG_LoadGIF_RW(SDL_RWops src);

        [LibraryImport("SDL2_image")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_Surface* IMG_LoadJPG_RW(SDL_RWops src);

        [LibraryImport("SDL2_image")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_Surface* IMG_LoadJXL_RW(SDL_RWops src);

        [LibraryImport("SDL2_image")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_Surface* IMG_LoadLBM_RW(SDL_RWops src);

        [LibraryImport("SDL2_image")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_Surface* IMG_LoadPCX_RW(SDL_RWops src);

        [LibraryImport("SDL2_image")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_Surface* IMG_LoadPNG_RW(SDL_RWops src);

        [LibraryImport("SDL2_image")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_Surface* IMG_LoadPNM_RW(SDL_RWops src);

        [LibraryImport("SDL2_image")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_Surface* IMG_LoadSVG_RW(SDL_RWops src);

        [LibraryImport("SDL2_image")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_Surface* IMG_LoadQOI_RW(SDL_RWops src);

        [LibraryImport("SDL2_image")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_Surface* IMG_LoadTGA_RW(SDL_RWops src);

        [LibraryImport("SDL2_image")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_Surface* IMG_LoadTIF_RW(SDL_RWops src);

        [LibraryImport("SDL2_image")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_Surface* IMG_LoadXCF_RW(SDL_RWops src);

        [LibraryImport("SDL2_image")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_Surface* IMG_LoadXPM_RW(SDL_RWops src);

        [LibraryImport("SDL2_image")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_Surface* IMG_LoadXV_RW(SDL_RWops src);

        [LibraryImport("SDL2_image")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_Surface* IMG_LoadWEBP_RW(SDL_RWops src);

        [LibraryImport("SDL2_image")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_Surface* IMG_LoadSizedSVG_RW(SDL_RWops src, int width, int height);

        [LibraryImport("SDL2_image")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_Surface* IMG_ReadXPMFromArray([NativeTypeName("char **")] byte** xpm);

        [LibraryImport("SDL2_image")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_Surface* IMG_ReadXPMFromArrayToRGB888([NativeTypeName("char **")] byte** xpm);

        [LibraryImport("SDL2_image", EntryPoint = "IMG_SavePNG")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int IMG_SavePNGPtr(SDL_Surface* surface, [NativeTypeName("const char *")] byte* file);

        [System.Runtime.CompilerServices.OverloadResolutionPriority(1)]
        public static int IMG_SavePNG(SDL_Surface* surface, string file)
        {
            using var fileText = new NativeText(file ?? throw new ArgumentNullException(nameof(file)), stackalloc byte[NativeText.StackSize]);
            fixed (byte* filePointer = fileText)
            {
                return IMG_SavePNGPtr(surface, filePointer);
            }
        }

        public static int IMG_SavePNG(SDL_Surface* surface, ReadOnlySpan<byte> file)
        {
            using var fileText = new NativeText(file, stackalloc byte[NativeText.StackSize]);
            fixed (byte* filePointer = fileText)
            {
                return IMG_SavePNGPtr(surface, filePointer);
            }
        }

        [LibraryImport("SDL2_image")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int IMG_SavePNG_RW(SDL_Surface* surface, SDL_RWops dst, int freedst);

        [LibraryImport("SDL2_image", EntryPoint = "IMG_SaveJPG")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int IMG_SaveJPGPtr(SDL_Surface* surface, [NativeTypeName("const char *")] byte* file, int quality);

        [System.Runtime.CompilerServices.OverloadResolutionPriority(1)]
        public static int IMG_SaveJPG(SDL_Surface* surface, string file, int quality)
        {
            using var fileText = new NativeText(file ?? throw new ArgumentNullException(nameof(file)), stackalloc byte[NativeText.StackSize]);
            fixed (byte* filePointer = fileText)
            {
                return IMG_SaveJPGPtr(surface, filePointer, quality);
            }
        }

        public static int IMG_SaveJPG(SDL_Surface* surface, ReadOnlySpan<byte> file, int quality)
        {
            using var fileText = new NativeText(file, stackalloc byte[NativeText.StackSize]);
            fixed (byte* filePointer = fileText)
            {
                return IMG_SaveJPGPtr(surface, filePointer, quality);
            }
        }

        [LibraryImport("SDL2_image")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int IMG_SaveJPG_RW(SDL_Surface* surface, SDL_RWops dst, int freedst, int quality);

        [LibraryImport("SDL2_image", EntryPoint = "IMG_LoadAnimation")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial IMG_Animation* IMG_LoadAnimationPtr([NativeTypeName("const char *")] byte* file);

        [System.Runtime.CompilerServices.OverloadResolutionPriority(1)]
        public static IMG_Animation* IMG_LoadAnimation(string file)
        {
            using var fileText = new NativeText(file ?? throw new ArgumentNullException(nameof(file)), stackalloc byte[NativeText.StackSize]);
            fixed (byte* filePointer = fileText)
            {
                return IMG_LoadAnimationPtr(filePointer);
            }
        }

        public static IMG_Animation* IMG_LoadAnimation(ReadOnlySpan<byte> file)
        {
            using var fileText = new NativeText(file, stackalloc byte[NativeText.StackSize]);
            fixed (byte* filePointer = fileText)
            {
                return IMG_LoadAnimationPtr(filePointer);
            }
        }

        [LibraryImport("SDL2_image")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial IMG_Animation* IMG_LoadAnimation_RW(SDL_RWops src, int freesrc);

        [LibraryImport("SDL2_image", EntryPoint = "IMG_LoadAnimationTyped_RW")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial IMG_Animation* IMG_LoadAnimationTyped_RWPtr(SDL_RWops src, int freesrc, [NativeTypeName("const char *")] byte* type);

        public static IMG_Animation* IMG_LoadAnimationTyped_RW(SDL_RWops src, int freesrc, string? type)
        {
            using var typeText = new NativeText(type, stackalloc byte[NativeText.StackSize]);
            fixed (byte* typePointer = typeText)
            {
                return IMG_LoadAnimationTyped_RWPtr(src, freesrc, typePointer);
            }
        }

        [LibraryImport("SDL2_image")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial void IMG_FreeAnimation(IMG_Animation* anim);

        [LibraryImport("SDL2_image")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial IMG_Animation* IMG_LoadGIFAnimation_RW(SDL_RWops src);

        [LibraryImport("SDL2_image")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial IMG_Animation* IMG_LoadWEBPAnimation_RW(SDL_RWops src);

        [NativeTypeName("#define SDL_IMAGE_MAJOR_VERSION 2")]
        public const int SDL_IMAGE_MAJOR_VERSION = 2;

        [NativeTypeName("#define SDL_IMAGE_MINOR_VERSION 8")]
        public const int SDL_IMAGE_MINOR_VERSION = 8;

        [NativeTypeName("#define SDL_IMAGE_PATCHLEVEL 12")]
        public const int SDL_IMAGE_PATCHLEVEL = 12;

        [NativeTypeName("#define SDL_IMAGE_COMPILEDVERSION SDL_VERSIONNUM(SDL_IMAGE_MAJOR_VERSION, SDL_IMAGE_MINOR_VERSION, SDL_IMAGE_PATCHLEVEL)")]
        public const int SDL_IMAGE_COMPILEDVERSION = ((2) * 1000 + (8) * 100 + (12));
    }
    #nullable restore
}
