using System.Runtime.InteropServices;

namespace Janset.SDL2.Image
{
    /// <include file='../Documentation/SDL_image.xml' path='doc/member[@name="IMG_InitFlags"]/*'/>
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

    /// <include file='../Documentation/SDL_image.xml' path='doc/member[@name="IMG_Animation"]/*'/>
    [StructLayout(LayoutKind.Sequential)]
    public unsafe partial struct IMG_Animation
    {
        /// <include file='../Documentation/SDL_image.xml' path='doc/member[@name="IMG_Animation.w"]/*'/>
        public int w;

        /// <include file='../Documentation/SDL_image.xml' path='doc/member[@name="IMG_Animation.h"]/*'/>
        public int h;

        /// <include file='../Documentation/SDL_image.xml' path='doc/member[@name="IMG_Animation.count"]/*'/>
        public int count;

        /// <include file='../Documentation/SDL_image.xml' path='doc/member[@name="IMG_Animation.frames"]/*'/>
        public SDL_Surface** frames;

        /// <include file='../Documentation/SDL_image.xml' path='doc/member[@name="IMG_Animation.delays"]/*'/>
        public int* delays;
    }

    #nullable enable
    /// <include file='../Documentation/SDL_image.xml' path='doc/member[@name="IMG_Animation"]/*'/>
    [StructLayout(LayoutKind.Sequential)]
    public readonly unsafe partial struct IMG_AnimationPtr : IEquatable<IMG_AnimationPtr>
    {
        private readonly nint _value;

        public IMG_AnimationPtr(IMG_Animation* value) => _value = (nint)value;

        public static IMG_AnimationPtr Null => default;

        public IMG_Animation* Value => (IMG_Animation*)_value;

        public bool IsNull => _value == 0;

        public bool IsNotNull => _value != 0;

        /// <include file='../Documentation/SDL_image.xml' path='doc/member[@name="IMG_Animation.w"]/*'/>
        public int w => Value->w;

        /// <include file='../Documentation/SDL_image.xml' path='doc/member[@name="IMG_Animation.h"]/*'/>
        public int h => Value->h;

        /// <include file='../Documentation/SDL_image.xml' path='doc/member[@name="IMG_Animation.count"]/*'/>
        public int count => Value->count;

        /// <include file='../Documentation/SDL_image.xml' path='doc/member[@name="IMG_Animation.frames"]/*'/>
        public ReadOnlySpan<SDL_SurfacePtr> frames => new ReadOnlySpan<SDL_SurfacePtr>(Value->frames, checked((int)Value->count));

        /// <include file='../Documentation/SDL_image.xml' path='doc/member[@name="IMG_Animation.delays"]/*'/>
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
        /// <include file='../Documentation/SDL_image.xml' path='doc/member[@name="IMG_Linked_Version"]/*'/>
        [DllImport("SDL2_image", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, EntryPoint = "IMG_Linked_Version")]
        [return: NativeTypeName("const SDL_version *")]
        public static extern SDL_version* IMG_Linked_VersionPtr();

        /// <include file='../Documentation/SDL_image.xml' path='doc/member[@name="IMG_Linked_Version()"]/*'/>
        public static SDL_version IMG_Linked_Version()
        {
            var result = (nint)IMG_Linked_VersionPtr();
            return result == 0 ? default : *(SDL_version*)result;
        }

        /// <include file='../Documentation/SDL_image.xml' path='doc/member[@name="IMG_Init"]/*'/>
        [DllImport("SDL2_image", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern IMG_InitFlags IMG_Init(IMG_InitFlags flags);

        /// <include file='../Documentation/SDL_image.xml' path='doc/member[@name="IMG_Quit"]/*'/>
        [DllImport("SDL2_image", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void IMG_Quit();

        /// <include file='../Documentation/SDL_image.xml' path='doc/member[@name="IMG_LoadTyped_RW"]/*'/>
        [DllImport("SDL2_image", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, EntryPoint = "IMG_LoadTyped_RW")]
        public static extern SDL_SurfacePtr IMG_LoadTyped_RWPtr(SDL_RWops src, int freesrc, [NativeTypeName("const char *")] byte* type);

        /// <include file='../Documentation/SDL_image.xml' path='doc/member[@name="IMG_LoadTyped_RW(SDL_RWops, int, string)"]/*'/>
        public static SDL_SurfacePtr IMG_LoadTyped_RW(SDL_RWops src, int freesrc, string? type)
        {
            using var typeText = new NativeText(type, stackalloc byte[NativeText.StackSize]);
            fixed (byte* typePointer = typeText)
            {
                return IMG_LoadTyped_RWPtr(src, freesrc, typePointer);
            }
        }

        /// <include file='../Documentation/SDL_image.xml' path='doc/member[@name="IMG_Load"]/*'/>
        [DllImport("SDL2_image", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, EntryPoint = "IMG_Load")]
        public static extern SDL_SurfacePtr IMG_LoadPtr([NativeTypeName("const char *")] byte* file);

        /// <include file='../Documentation/SDL_image.xml' path='doc/member[@name="IMG_Load(string)"]/*'/>
        [System.Runtime.CompilerServices.OverloadResolutionPriority(1)]
        public static SDL_SurfacePtr IMG_Load(string file)
        {
            using var fileText = new NativeText(file ?? throw new ArgumentNullException(nameof(file)), stackalloc byte[NativeText.StackSize]);
            fixed (byte* filePointer = fileText)
            {
                return IMG_LoadPtr(filePointer);
            }
        }

        /// <inheritdoc cref="IMG_Load(string)"/>
        public static SDL_SurfacePtr IMG_Load(ReadOnlySpan<byte> file)
        {
            using var fileText = new NativeText(file, stackalloc byte[NativeText.StackSize]);
            fixed (byte* filePointer = fileText)
            {
                return IMG_LoadPtr(filePointer);
            }
        }

        /// <include file='../Documentation/SDL_image.xml' path='doc/member[@name="IMG_Load_RW"]/*'/>
        [DllImport("SDL2_image", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_SurfacePtr IMG_Load_RW(SDL_RWops src, int freesrc);

        /// <include file='../Documentation/SDL_image.xml' path='doc/member[@name="IMG_LoadTexture"]/*'/>
        [DllImport("SDL2_image", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, EntryPoint = "IMG_LoadTexture")]
        public static extern SDL_Texture IMG_LoadTexturePtr(SDL_Renderer renderer, [NativeTypeName("const char *")] byte* file);

        /// <include file='../Documentation/SDL_image.xml' path='doc/member[@name="IMG_LoadTexture(SDL_Renderer, string)"]/*'/>
        [System.Runtime.CompilerServices.OverloadResolutionPriority(1)]
        public static SDL_Texture IMG_LoadTexture(SDL_Renderer renderer, string file)
        {
            using var fileText = new NativeText(file ?? throw new ArgumentNullException(nameof(file)), stackalloc byte[NativeText.StackSize]);
            fixed (byte* filePointer = fileText)
            {
                return IMG_LoadTexturePtr(renderer, filePointer);
            }
        }

        /// <inheritdoc cref="IMG_LoadTexture(SDL_Renderer, string)"/>
        public static SDL_Texture IMG_LoadTexture(SDL_Renderer renderer, ReadOnlySpan<byte> file)
        {
            using var fileText = new NativeText(file, stackalloc byte[NativeText.StackSize]);
            fixed (byte* filePointer = fileText)
            {
                return IMG_LoadTexturePtr(renderer, filePointer);
            }
        }

        /// <include file='../Documentation/SDL_image.xml' path='doc/member[@name="IMG_LoadTexture_RW"]/*'/>
        [DllImport("SDL2_image", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_Texture IMG_LoadTexture_RW(SDL_Renderer renderer, SDL_RWops src, int freesrc);

        /// <include file='../Documentation/SDL_image.xml' path='doc/member[@name="IMG_LoadTextureTyped_RW"]/*'/>
        [DllImport("SDL2_image", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, EntryPoint = "IMG_LoadTextureTyped_RW")]
        public static extern SDL_Texture IMG_LoadTextureTyped_RWPtr(SDL_Renderer renderer, SDL_RWops src, int freesrc, [NativeTypeName("const char *")] byte* type);

        /// <include file='../Documentation/SDL_image.xml' path='doc/member[@name="IMG_LoadTextureTyped_RW(SDL_Renderer, SDL_RWops, int, string)"]/*'/>
        public static SDL_Texture IMG_LoadTextureTyped_RW(SDL_Renderer renderer, SDL_RWops src, int freesrc, string? type)
        {
            using var typeText = new NativeText(type, stackalloc byte[NativeText.StackSize]);
            fixed (byte* typePointer = typeText)
            {
                return IMG_LoadTextureTyped_RWPtr(renderer, src, freesrc, typePointer);
            }
        }

        /// <include file='../Documentation/SDL_image.xml' path='doc/member[@name="IMG_isAVIF"]/*'/>
        [DllImport("SDL2_image", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int IMG_isAVIF(SDL_RWops src);

        /// <include file='../Documentation/SDL_image.xml' path='doc/member[@name="IMG_isICO"]/*'/>
        [DllImport("SDL2_image", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int IMG_isICO(SDL_RWops src);

        /// <include file='../Documentation/SDL_image.xml' path='doc/member[@name="IMG_isCUR"]/*'/>
        [DllImport("SDL2_image", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int IMG_isCUR(SDL_RWops src);

        /// <include file='../Documentation/SDL_image.xml' path='doc/member[@name="IMG_isBMP"]/*'/>
        [DllImport("SDL2_image", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int IMG_isBMP(SDL_RWops src);

        /// <include file='../Documentation/SDL_image.xml' path='doc/member[@name="IMG_isGIF"]/*'/>
        [DllImport("SDL2_image", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int IMG_isGIF(SDL_RWops src);

        /// <include file='../Documentation/SDL_image.xml' path='doc/member[@name="IMG_isJPG"]/*'/>
        [DllImport("SDL2_image", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int IMG_isJPG(SDL_RWops src);

        /// <include file='../Documentation/SDL_image.xml' path='doc/member[@name="IMG_isJXL"]/*'/>
        [DllImport("SDL2_image", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int IMG_isJXL(SDL_RWops src);

        /// <include file='../Documentation/SDL_image.xml' path='doc/member[@name="IMG_isLBM"]/*'/>
        [DllImport("SDL2_image", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int IMG_isLBM(SDL_RWops src);

        /// <include file='../Documentation/SDL_image.xml' path='doc/member[@name="IMG_isPCX"]/*'/>
        [DllImport("SDL2_image", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int IMG_isPCX(SDL_RWops src);

        /// <include file='../Documentation/SDL_image.xml' path='doc/member[@name="IMG_isPNG"]/*'/>
        [DllImport("SDL2_image", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int IMG_isPNG(SDL_RWops src);

        /// <include file='../Documentation/SDL_image.xml' path='doc/member[@name="IMG_isPNM"]/*'/>
        [DllImport("SDL2_image", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int IMG_isPNM(SDL_RWops src);

        /// <include file='../Documentation/SDL_image.xml' path='doc/member[@name="IMG_isSVG"]/*'/>
        [DllImport("SDL2_image", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int IMG_isSVG(SDL_RWops src);

        /// <include file='../Documentation/SDL_image.xml' path='doc/member[@name="IMG_isQOI"]/*'/>
        [DllImport("SDL2_image", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int IMG_isQOI(SDL_RWops src);

        /// <include file='../Documentation/SDL_image.xml' path='doc/member[@name="IMG_isTIF"]/*'/>
        [DllImport("SDL2_image", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int IMG_isTIF(SDL_RWops src);

        /// <include file='../Documentation/SDL_image.xml' path='doc/member[@name="IMG_isXCF"]/*'/>
        [DllImport("SDL2_image", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int IMG_isXCF(SDL_RWops src);

        /// <include file='../Documentation/SDL_image.xml' path='doc/member[@name="IMG_isXPM"]/*'/>
        [DllImport("SDL2_image", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int IMG_isXPM(SDL_RWops src);

        /// <include file='../Documentation/SDL_image.xml' path='doc/member[@name="IMG_isXV"]/*'/>
        [DllImport("SDL2_image", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int IMG_isXV(SDL_RWops src);

        /// <include file='../Documentation/SDL_image.xml' path='doc/member[@name="IMG_isWEBP"]/*'/>
        [DllImport("SDL2_image", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int IMG_isWEBP(SDL_RWops src);

        /// <include file='../Documentation/SDL_image.xml' path='doc/member[@name="IMG_LoadAVIF_RW"]/*'/>
        [DllImport("SDL2_image", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_SurfacePtr IMG_LoadAVIF_RW(SDL_RWops src);

        /// <include file='../Documentation/SDL_image.xml' path='doc/member[@name="IMG_LoadICO_RW"]/*'/>
        [DllImport("SDL2_image", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_SurfacePtr IMG_LoadICO_RW(SDL_RWops src);

        /// <include file='../Documentation/SDL_image.xml' path='doc/member[@name="IMG_LoadCUR_RW"]/*'/>
        [DllImport("SDL2_image", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_SurfacePtr IMG_LoadCUR_RW(SDL_RWops src);

        /// <include file='../Documentation/SDL_image.xml' path='doc/member[@name="IMG_LoadBMP_RW"]/*'/>
        [DllImport("SDL2_image", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_SurfacePtr IMG_LoadBMP_RW(SDL_RWops src);

        /// <include file='../Documentation/SDL_image.xml' path='doc/member[@name="IMG_LoadGIF_RW"]/*'/>
        [DllImport("SDL2_image", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_SurfacePtr IMG_LoadGIF_RW(SDL_RWops src);

        /// <include file='../Documentation/SDL_image.xml' path='doc/member[@name="IMG_LoadJPG_RW"]/*'/>
        [DllImport("SDL2_image", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_SurfacePtr IMG_LoadJPG_RW(SDL_RWops src);

        /// <include file='../Documentation/SDL_image.xml' path='doc/member[@name="IMG_LoadJXL_RW"]/*'/>
        [DllImport("SDL2_image", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_SurfacePtr IMG_LoadJXL_RW(SDL_RWops src);

        /// <include file='../Documentation/SDL_image.xml' path='doc/member[@name="IMG_LoadLBM_RW"]/*'/>
        [DllImport("SDL2_image", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_SurfacePtr IMG_LoadLBM_RW(SDL_RWops src);

        /// <include file='../Documentation/SDL_image.xml' path='doc/member[@name="IMG_LoadPCX_RW"]/*'/>
        [DllImport("SDL2_image", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_SurfacePtr IMG_LoadPCX_RW(SDL_RWops src);

        /// <include file='../Documentation/SDL_image.xml' path='doc/member[@name="IMG_LoadPNG_RW"]/*'/>
        [DllImport("SDL2_image", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_SurfacePtr IMG_LoadPNG_RW(SDL_RWops src);

        /// <include file='../Documentation/SDL_image.xml' path='doc/member[@name="IMG_LoadPNM_RW"]/*'/>
        [DllImport("SDL2_image", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_SurfacePtr IMG_LoadPNM_RW(SDL_RWops src);

        /// <include file='../Documentation/SDL_image.xml' path='doc/member[@name="IMG_LoadSVG_RW"]/*'/>
        [DllImport("SDL2_image", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_SurfacePtr IMG_LoadSVG_RW(SDL_RWops src);

        /// <include file='../Documentation/SDL_image.xml' path='doc/member[@name="IMG_LoadQOI_RW"]/*'/>
        [DllImport("SDL2_image", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_SurfacePtr IMG_LoadQOI_RW(SDL_RWops src);

        /// <include file='../Documentation/SDL_image.xml' path='doc/member[@name="IMG_LoadTGA_RW"]/*'/>
        [DllImport("SDL2_image", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_SurfacePtr IMG_LoadTGA_RW(SDL_RWops src);

        /// <include file='../Documentation/SDL_image.xml' path='doc/member[@name="IMG_LoadTIF_RW"]/*'/>
        [DllImport("SDL2_image", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_SurfacePtr IMG_LoadTIF_RW(SDL_RWops src);

        /// <include file='../Documentation/SDL_image.xml' path='doc/member[@name="IMG_LoadXCF_RW"]/*'/>
        [DllImport("SDL2_image", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_SurfacePtr IMG_LoadXCF_RW(SDL_RWops src);

        /// <include file='../Documentation/SDL_image.xml' path='doc/member[@name="IMG_LoadXPM_RW"]/*'/>
        [DllImport("SDL2_image", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_SurfacePtr IMG_LoadXPM_RW(SDL_RWops src);

        /// <include file='../Documentation/SDL_image.xml' path='doc/member[@name="IMG_LoadXV_RW"]/*'/>
        [DllImport("SDL2_image", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_SurfacePtr IMG_LoadXV_RW(SDL_RWops src);

        /// <include file='../Documentation/SDL_image.xml' path='doc/member[@name="IMG_LoadWEBP_RW"]/*'/>
        [DllImport("SDL2_image", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_SurfacePtr IMG_LoadWEBP_RW(SDL_RWops src);

        /// <include file='../Documentation/SDL_image.xml' path='doc/member[@name="IMG_LoadSizedSVG_RW"]/*'/>
        [DllImport("SDL2_image", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_SurfacePtr IMG_LoadSizedSVG_RW(SDL_RWops src, int width, int height);

        /// <include file='../Documentation/SDL_image.xml' path='doc/member[@name="IMG_ReadXPMFromArray"]/*'/>
        [DllImport("SDL2_image", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_SurfacePtr IMG_ReadXPMFromArray([NativeTypeName("char **")] byte** xpm);

        /// <include file='../Documentation/SDL_image.xml' path='doc/member[@name="IMG_ReadXPMFromArrayToRGB888"]/*'/>
        [DllImport("SDL2_image", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_SurfacePtr IMG_ReadXPMFromArrayToRGB888([NativeTypeName("char **")] byte** xpm);

        /// <include file='../Documentation/SDL_image.xml' path='doc/member[@name="IMG_SavePNG"]/*'/>
        [DllImport("SDL2_image", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, EntryPoint = "IMG_SavePNG")]
        public static extern int IMG_SavePNGPtr(SDL_SurfacePtr surface, [NativeTypeName("const char *")] byte* file);

        /// <include file='../Documentation/SDL_image.xml' path='doc/member[@name="IMG_SavePNG(SDL_SurfacePtr, string)"]/*'/>
        [System.Runtime.CompilerServices.OverloadResolutionPriority(1)]
        public static int IMG_SavePNG(SDL_SurfacePtr surface, string file)
        {
            using var fileText = new NativeText(file ?? throw new ArgumentNullException(nameof(file)), stackalloc byte[NativeText.StackSize]);
            fixed (byte* filePointer = fileText)
            {
                return IMG_SavePNGPtr(surface, filePointer);
            }
        }

        /// <inheritdoc cref="IMG_SavePNG(SDL_SurfacePtr, string)"/>
        public static int IMG_SavePNG(SDL_SurfacePtr surface, ReadOnlySpan<byte> file)
        {
            using var fileText = new NativeText(file, stackalloc byte[NativeText.StackSize]);
            fixed (byte* filePointer = fileText)
            {
                return IMG_SavePNGPtr(surface, filePointer);
            }
        }

        /// <include file='../Documentation/SDL_image.xml' path='doc/member[@name="IMG_SavePNG_RW"]/*'/>
        [DllImport("SDL2_image", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int IMG_SavePNG_RW(SDL_SurfacePtr surface, SDL_RWops dst, int freedst);

        /// <include file='../Documentation/SDL_image.xml' path='doc/member[@name="IMG_SaveJPG"]/*'/>
        [DllImport("SDL2_image", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, EntryPoint = "IMG_SaveJPG")]
        public static extern int IMG_SaveJPGPtr(SDL_SurfacePtr surface, [NativeTypeName("const char *")] byte* file, int quality);

        /// <include file='../Documentation/SDL_image.xml' path='doc/member[@name="IMG_SaveJPG(SDL_SurfacePtr, string, int)"]/*'/>
        [System.Runtime.CompilerServices.OverloadResolutionPriority(1)]
        public static int IMG_SaveJPG(SDL_SurfacePtr surface, string file, int quality)
        {
            using var fileText = new NativeText(file ?? throw new ArgumentNullException(nameof(file)), stackalloc byte[NativeText.StackSize]);
            fixed (byte* filePointer = fileText)
            {
                return IMG_SaveJPGPtr(surface, filePointer, quality);
            }
        }

        /// <inheritdoc cref="IMG_SaveJPG(SDL_SurfacePtr, string, int)"/>
        public static int IMG_SaveJPG(SDL_SurfacePtr surface, ReadOnlySpan<byte> file, int quality)
        {
            using var fileText = new NativeText(file, stackalloc byte[NativeText.StackSize]);
            fixed (byte* filePointer = fileText)
            {
                return IMG_SaveJPGPtr(surface, filePointer, quality);
            }
        }

        /// <include file='../Documentation/SDL_image.xml' path='doc/member[@name="IMG_SaveJPG_RW"]/*'/>
        [DllImport("SDL2_image", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int IMG_SaveJPG_RW(SDL_SurfacePtr surface, SDL_RWops dst, int freedst, int quality);

        /// <include file='../Documentation/SDL_image.xml' path='doc/member[@name="IMG_LoadAnimation"]/*'/>
        [DllImport("SDL2_image", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, EntryPoint = "IMG_LoadAnimation")]
        public static extern IMG_AnimationPtr IMG_LoadAnimationPtr([NativeTypeName("const char *")] byte* file);

        /// <include file='../Documentation/SDL_image.xml' path='doc/member[@name="IMG_LoadAnimation(string)"]/*'/>
        [System.Runtime.CompilerServices.OverloadResolutionPriority(1)]
        public static IMG_AnimationPtr IMG_LoadAnimation(string file)
        {
            using var fileText = new NativeText(file ?? throw new ArgumentNullException(nameof(file)), stackalloc byte[NativeText.StackSize]);
            fixed (byte* filePointer = fileText)
            {
                return IMG_LoadAnimationPtr(filePointer);
            }
        }

        /// <inheritdoc cref="IMG_LoadAnimation(string)"/>
        public static IMG_AnimationPtr IMG_LoadAnimation(ReadOnlySpan<byte> file)
        {
            using var fileText = new NativeText(file, stackalloc byte[NativeText.StackSize]);
            fixed (byte* filePointer = fileText)
            {
                return IMG_LoadAnimationPtr(filePointer);
            }
        }

        /// <include file='../Documentation/SDL_image.xml' path='doc/member[@name="IMG_LoadAnimation_RW"]/*'/>
        [DllImport("SDL2_image", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern IMG_AnimationPtr IMG_LoadAnimation_RW(SDL_RWops src, int freesrc);

        /// <include file='../Documentation/SDL_image.xml' path='doc/member[@name="IMG_LoadAnimationTyped_RW"]/*'/>
        [DllImport("SDL2_image", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, EntryPoint = "IMG_LoadAnimationTyped_RW")]
        public static extern IMG_AnimationPtr IMG_LoadAnimationTyped_RWPtr(SDL_RWops src, int freesrc, [NativeTypeName("const char *")] byte* type);

        /// <include file='../Documentation/SDL_image.xml' path='doc/member[@name="IMG_LoadAnimationTyped_RW(SDL_RWops, int, string)"]/*'/>
        public static IMG_AnimationPtr IMG_LoadAnimationTyped_RW(SDL_RWops src, int freesrc, string? type)
        {
            using var typeText = new NativeText(type, stackalloc byte[NativeText.StackSize]);
            fixed (byte* typePointer = typeText)
            {
                return IMG_LoadAnimationTyped_RWPtr(src, freesrc, typePointer);
            }
        }

        /// <include file='../Documentation/SDL_image.xml' path='doc/member[@name="IMG_FreeAnimation"]/*'/>
        [DllImport("SDL2_image", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void IMG_FreeAnimation(IMG_AnimationPtr anim);

        /// <include file='../Documentation/SDL_image.xml' path='doc/member[@name="IMG_LoadGIFAnimation_RW"]/*'/>
        [DllImport("SDL2_image", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern IMG_AnimationPtr IMG_LoadGIFAnimation_RW(SDL_RWops src);

        /// <include file='../Documentation/SDL_image.xml' path='doc/member[@name="IMG_LoadWEBPAnimation_RW"]/*'/>
        [DllImport("SDL2_image", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern IMG_AnimationPtr IMG_LoadWEBPAnimation_RW(SDL_RWops src);

        /// <include file='../Documentation/SDL_image.xml' path='doc/member[@name="SDL_IMAGE_MAJOR_VERSION"]/*'/>
        [NativeTypeName("#define SDL_IMAGE_MAJOR_VERSION 2")]
        public const int SDL_IMAGE_MAJOR_VERSION = 2;

        [NativeTypeName("#define SDL_IMAGE_MINOR_VERSION 8")]
        public const int SDL_IMAGE_MINOR_VERSION = 8;

        [NativeTypeName("#define SDL_IMAGE_PATCHLEVEL 12")]
        public const int SDL_IMAGE_PATCHLEVEL = 12;

        /// <include file='../Documentation/SDL_image.xml' path='doc/member[@name="SDL_IMAGE_COMPILEDVERSION"]/*'/>
        [NativeTypeName("#define SDL_IMAGE_COMPILEDVERSION SDL_VERSIONNUM(SDL_IMAGE_MAJOR_VERSION, SDL_IMAGE_MINOR_VERSION, SDL_IMAGE_PATCHLEVEL)")]
        public const int SDL_IMAGE_COMPILEDVERSION = ((2) * 1000 + (8) * 100 + (12));
    }
    #nullable restore
}
