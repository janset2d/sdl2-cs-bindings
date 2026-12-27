using System.Runtime.InteropServices;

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
    [StructLayout(LayoutKind.Sequential)]
    public readonly unsafe partial struct IMG_AnimationPtr : IEquatable<IMG_AnimationPtr>
    {
        private readonly nint _value;

        public IMG_AnimationPtr(IMG_Animation* value) => _value = (nint)value;

        public static IMG_AnimationPtr Null => default;

        public IMG_Animation* Value => (IMG_Animation*)_value;

        public bool IsNull => _value == 0;

        public bool IsNotNull => _value != 0;

        public int w => Value->w;

        public int h => Value->h;

        public int count => Value->count;

        public ReadOnlySpan<SDL_SurfacePtr> frames => new ReadOnlySpan<SDL_SurfacePtr>(Value->frames, checked((int)Value->count));

        public ReadOnlySpan<int> delays => new ReadOnlySpan<int>(Value->delays, checked((int)Value->count));

        public bool Equals(IMG_AnimationPtr other) => _value == other._value;

        public override bool Equals(object? obj) => obj is IMG_AnimationPtr other && Equals(other);

        public override int GetHashCode() => _value.GetHashCode();

        public static bool operator ==(IMG_AnimationPtr left, IMG_AnimationPtr right) => left.Equals(right);

        public static bool operator !=(IMG_AnimationPtr left, IMG_AnimationPtr right) => !left.Equals(right);

        public static implicit operator IMG_AnimationPtr(IMG_Animation* value) => new IMG_AnimationPtr(value);

        public static implicit operator IMG_Animation*(IMG_AnimationPtr value) => value.Value;

        public static explicit operator IMG_AnimationPtr(nint value) => new IMG_AnimationPtr((IMG_Animation*)value);

        public static explicit operator nint(IMG_AnimationPtr value) => value._value;
    }
    #nullable restore

    #nullable enable
    public static unsafe partial class SDL_image
    {
        [DllImport("SDL2_image", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, EntryPoint = "IMG_Linked_Version")]
        [return: NativeTypeName("const SDL_version *")]
        public static extern SDL_version* IMG_Linked_VersionPtr();

        public static SDL_version IMG_Linked_Version()
        {
            var result = (nint)IMG_Linked_VersionPtr();
            return result == 0 ? default : *(SDL_version*)result;
        }

        [DllImport("SDL2_image", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern IMG_InitFlags IMG_Init(IMG_InitFlags flags);

        [DllImport("SDL2_image", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void IMG_Quit();

        [DllImport("SDL2_image", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, EntryPoint = "IMG_LoadTyped_RW")]
        public static extern SDL_SurfacePtr IMG_LoadTyped_RWPtr(SDL_RWops src, int freesrc, [NativeTypeName("const char *")] byte* type);

        public static SDL_SurfacePtr IMG_LoadTyped_RW(SDL_RWops src, int freesrc, string? type)
        {
            using var typeText = new NativeText(type, stackalloc byte[NativeText.StackSize]);
            fixed (byte* typePointer = typeText)
            {
                return IMG_LoadTyped_RWPtr(src, freesrc, typePointer);
            }
        }

        [DllImport("SDL2_image", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, EntryPoint = "IMG_Load")]
        public static extern SDL_SurfacePtr IMG_LoadPtr([NativeTypeName("const char *")] byte* file);

        [System.Runtime.CompilerServices.OverloadResolutionPriority(1)]
        public static SDL_SurfacePtr IMG_Load(string file)
        {
            using var fileText = new NativeText(file ?? throw new ArgumentNullException(nameof(file)), stackalloc byte[NativeText.StackSize]);
            fixed (byte* filePointer = fileText)
            {
                return IMG_LoadPtr(filePointer);
            }
        }

        public static SDL_SurfacePtr IMG_Load(ReadOnlySpan<byte> file)
        {
            using var fileText = new NativeText(file, stackalloc byte[NativeText.StackSize]);
            fixed (byte* filePointer = fileText)
            {
                return IMG_LoadPtr(filePointer);
            }
        }

        [DllImport("SDL2_image", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_SurfacePtr IMG_Load_RW(SDL_RWops src, int freesrc);

        [DllImport("SDL2_image", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, EntryPoint = "IMG_LoadTexture")]
        public static extern SDL_Texture IMG_LoadTexturePtr(SDL_Renderer renderer, [NativeTypeName("const char *")] byte* file);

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

        [DllImport("SDL2_image", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_Texture IMG_LoadTexture_RW(SDL_Renderer renderer, SDL_RWops src, int freesrc);

        [DllImport("SDL2_image", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, EntryPoint = "IMG_LoadTextureTyped_RW")]
        public static extern SDL_Texture IMG_LoadTextureTyped_RWPtr(SDL_Renderer renderer, SDL_RWops src, int freesrc, [NativeTypeName("const char *")] byte* type);

        public static SDL_Texture IMG_LoadTextureTyped_RW(SDL_Renderer renderer, SDL_RWops src, int freesrc, string? type)
        {
            using var typeText = new NativeText(type, stackalloc byte[NativeText.StackSize]);
            fixed (byte* typePointer = typeText)
            {
                return IMG_LoadTextureTyped_RWPtr(renderer, src, freesrc, typePointer);
            }
        }

        [DllImport("SDL2_image", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int IMG_isAVIF(SDL_RWops src);

        [DllImport("SDL2_image", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int IMG_isICO(SDL_RWops src);

        [DllImport("SDL2_image", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int IMG_isCUR(SDL_RWops src);

        [DllImport("SDL2_image", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int IMG_isBMP(SDL_RWops src);

        [DllImport("SDL2_image", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int IMG_isGIF(SDL_RWops src);

        [DllImport("SDL2_image", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int IMG_isJPG(SDL_RWops src);

        [DllImport("SDL2_image", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int IMG_isJXL(SDL_RWops src);

        [DllImport("SDL2_image", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int IMG_isLBM(SDL_RWops src);

        [DllImport("SDL2_image", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int IMG_isPCX(SDL_RWops src);

        [DllImport("SDL2_image", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int IMG_isPNG(SDL_RWops src);

        [DllImport("SDL2_image", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int IMG_isPNM(SDL_RWops src);

        [DllImport("SDL2_image", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int IMG_isSVG(SDL_RWops src);

        [DllImport("SDL2_image", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int IMG_isQOI(SDL_RWops src);

        [DllImport("SDL2_image", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int IMG_isTIF(SDL_RWops src);

        [DllImport("SDL2_image", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int IMG_isXCF(SDL_RWops src);

        [DllImport("SDL2_image", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int IMG_isXPM(SDL_RWops src);

        [DllImport("SDL2_image", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int IMG_isXV(SDL_RWops src);

        [DllImport("SDL2_image", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int IMG_isWEBP(SDL_RWops src);

        [DllImport("SDL2_image", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_SurfacePtr IMG_LoadAVIF_RW(SDL_RWops src);

        [DllImport("SDL2_image", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_SurfacePtr IMG_LoadICO_RW(SDL_RWops src);

        [DllImport("SDL2_image", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_SurfacePtr IMG_LoadCUR_RW(SDL_RWops src);

        [DllImport("SDL2_image", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_SurfacePtr IMG_LoadBMP_RW(SDL_RWops src);

        [DllImport("SDL2_image", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_SurfacePtr IMG_LoadGIF_RW(SDL_RWops src);

        [DllImport("SDL2_image", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_SurfacePtr IMG_LoadJPG_RW(SDL_RWops src);

        [DllImport("SDL2_image", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_SurfacePtr IMG_LoadJXL_RW(SDL_RWops src);

        [DllImport("SDL2_image", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_SurfacePtr IMG_LoadLBM_RW(SDL_RWops src);

        [DllImport("SDL2_image", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_SurfacePtr IMG_LoadPCX_RW(SDL_RWops src);

        [DllImport("SDL2_image", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_SurfacePtr IMG_LoadPNG_RW(SDL_RWops src);

        [DllImport("SDL2_image", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_SurfacePtr IMG_LoadPNM_RW(SDL_RWops src);

        [DllImport("SDL2_image", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_SurfacePtr IMG_LoadSVG_RW(SDL_RWops src);

        [DllImport("SDL2_image", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_SurfacePtr IMG_LoadQOI_RW(SDL_RWops src);

        [DllImport("SDL2_image", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_SurfacePtr IMG_LoadTGA_RW(SDL_RWops src);

        [DllImport("SDL2_image", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_SurfacePtr IMG_LoadTIF_RW(SDL_RWops src);

        [DllImport("SDL2_image", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_SurfacePtr IMG_LoadXCF_RW(SDL_RWops src);

        [DllImport("SDL2_image", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_SurfacePtr IMG_LoadXPM_RW(SDL_RWops src);

        [DllImport("SDL2_image", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_SurfacePtr IMG_LoadXV_RW(SDL_RWops src);

        [DllImport("SDL2_image", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_SurfacePtr IMG_LoadWEBP_RW(SDL_RWops src);

        [DllImport("SDL2_image", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_SurfacePtr IMG_LoadSizedSVG_RW(SDL_RWops src, int width, int height);

        [DllImport("SDL2_image", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_SurfacePtr IMG_ReadXPMFromArray([NativeTypeName("char **")] byte** xpm);

        [DllImport("SDL2_image", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_SurfacePtr IMG_ReadXPMFromArrayToRGB888([NativeTypeName("char **")] byte** xpm);

        [DllImport("SDL2_image", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, EntryPoint = "IMG_SavePNG")]
        public static extern int IMG_SavePNGPtr(SDL_SurfacePtr surface, [NativeTypeName("const char *")] byte* file);

        [System.Runtime.CompilerServices.OverloadResolutionPriority(1)]
        public static int IMG_SavePNG(SDL_SurfacePtr surface, string file)
        {
            using var fileText = new NativeText(file ?? throw new ArgumentNullException(nameof(file)), stackalloc byte[NativeText.StackSize]);
            fixed (byte* filePointer = fileText)
            {
                return IMG_SavePNGPtr(surface, filePointer);
            }
        }

        public static int IMG_SavePNG(SDL_SurfacePtr surface, ReadOnlySpan<byte> file)
        {
            using var fileText = new NativeText(file, stackalloc byte[NativeText.StackSize]);
            fixed (byte* filePointer = fileText)
            {
                return IMG_SavePNGPtr(surface, filePointer);
            }
        }

        [DllImport("SDL2_image", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int IMG_SavePNG_RW(SDL_SurfacePtr surface, SDL_RWops dst, int freedst);

        [DllImport("SDL2_image", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, EntryPoint = "IMG_SaveJPG")]
        public static extern int IMG_SaveJPGPtr(SDL_SurfacePtr surface, [NativeTypeName("const char *")] byte* file, int quality);

        [System.Runtime.CompilerServices.OverloadResolutionPriority(1)]
        public static int IMG_SaveJPG(SDL_SurfacePtr surface, string file, int quality)
        {
            using var fileText = new NativeText(file ?? throw new ArgumentNullException(nameof(file)), stackalloc byte[NativeText.StackSize]);
            fixed (byte* filePointer = fileText)
            {
                return IMG_SaveJPGPtr(surface, filePointer, quality);
            }
        }

        public static int IMG_SaveJPG(SDL_SurfacePtr surface, ReadOnlySpan<byte> file, int quality)
        {
            using var fileText = new NativeText(file, stackalloc byte[NativeText.StackSize]);
            fixed (byte* filePointer = fileText)
            {
                return IMG_SaveJPGPtr(surface, filePointer, quality);
            }
        }

        [DllImport("SDL2_image", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int IMG_SaveJPG_RW(SDL_SurfacePtr surface, SDL_RWops dst, int freedst, int quality);

        [DllImport("SDL2_image", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, EntryPoint = "IMG_LoadAnimation")]
        public static extern IMG_AnimationPtr IMG_LoadAnimationPtr([NativeTypeName("const char *")] byte* file);

        [System.Runtime.CompilerServices.OverloadResolutionPriority(1)]
        public static IMG_AnimationPtr IMG_LoadAnimation(string file)
        {
            using var fileText = new NativeText(file ?? throw new ArgumentNullException(nameof(file)), stackalloc byte[NativeText.StackSize]);
            fixed (byte* filePointer = fileText)
            {
                return IMG_LoadAnimationPtr(filePointer);
            }
        }

        public static IMG_AnimationPtr IMG_LoadAnimation(ReadOnlySpan<byte> file)
        {
            using var fileText = new NativeText(file, stackalloc byte[NativeText.StackSize]);
            fixed (byte* filePointer = fileText)
            {
                return IMG_LoadAnimationPtr(filePointer);
            }
        }

        [DllImport("SDL2_image", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern IMG_AnimationPtr IMG_LoadAnimation_RW(SDL_RWops src, int freesrc);

        [DllImport("SDL2_image", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, EntryPoint = "IMG_LoadAnimationTyped_RW")]
        public static extern IMG_AnimationPtr IMG_LoadAnimationTyped_RWPtr(SDL_RWops src, int freesrc, [NativeTypeName("const char *")] byte* type);

        public static IMG_AnimationPtr IMG_LoadAnimationTyped_RW(SDL_RWops src, int freesrc, string? type)
        {
            using var typeText = new NativeText(type, stackalloc byte[NativeText.StackSize]);
            fixed (byte* typePointer = typeText)
            {
                return IMG_LoadAnimationTyped_RWPtr(src, freesrc, typePointer);
            }
        }

        [DllImport("SDL2_image", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void IMG_FreeAnimation(IMG_AnimationPtr anim);

        [DllImport("SDL2_image", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern IMG_AnimationPtr IMG_LoadGIFAnimation_RW(SDL_RWops src);

        [DllImport("SDL2_image", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern IMG_AnimationPtr IMG_LoadWEBPAnimation_RW(SDL_RWops src);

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
