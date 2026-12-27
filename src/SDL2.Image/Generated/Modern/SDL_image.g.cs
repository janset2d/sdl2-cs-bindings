using System.Runtime.InteropServices;
using System.Runtime.CompilerServices;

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
        [LibraryImport("SDL2_image", EntryPoint = "IMG_Linked_Version")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("const SDL_version *")]
        public static partial SDL_version* IMG_Linked_VersionPtr();

        /// <include file='../Documentation/SDL_image.xml' path='doc/member[@name="IMG_Linked_Version()"]/*'/>
        public static SDL_version IMG_Linked_Version()
        {
            var result = (nint)IMG_Linked_VersionPtr();
            return result == 0 ? default : *(SDL_version*)result;
        }

        /// <include file='../Documentation/SDL_image.xml' path='doc/member[@name="IMG_Init"]/*'/>
        [LibraryImport("SDL2_image")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial IMG_InitFlags IMG_Init(IMG_InitFlags flags);

        /// <include file='../Documentation/SDL_image.xml' path='doc/member[@name="IMG_Quit"]/*'/>
        [LibraryImport("SDL2_image")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial void IMG_Quit();

        /// <include file='../Documentation/SDL_image.xml' path='doc/member[@name="IMG_LoadTyped_RW"]/*'/>
        [LibraryImport("SDL2_image", EntryPoint = "IMG_LoadTyped_RW")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_SurfacePtr IMG_LoadTyped_RWPtr(SDL_RWops src, int freesrc, [NativeTypeName("const char *")] byte* type);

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
        [LibraryImport("SDL2_image", EntryPoint = "IMG_Load")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_SurfacePtr IMG_LoadPtr([NativeTypeName("const char *")] byte* file);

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
        [LibraryImport("SDL2_image")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_SurfacePtr IMG_Load_RW(SDL_RWops src, int freesrc);

        /// <include file='../Documentation/SDL_image.xml' path='doc/member[@name="IMG_LoadTexture"]/*'/>
        [LibraryImport("SDL2_image", EntryPoint = "IMG_LoadTexture")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_Texture IMG_LoadTexturePtr(SDL_Renderer renderer, [NativeTypeName("const char *")] byte* file);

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
        [LibraryImport("SDL2_image")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_Texture IMG_LoadTexture_RW(SDL_Renderer renderer, SDL_RWops src, int freesrc);

        /// <include file='../Documentation/SDL_image.xml' path='doc/member[@name="IMG_LoadTextureTyped_RW"]/*'/>
        [LibraryImport("SDL2_image", EntryPoint = "IMG_LoadTextureTyped_RW")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_Texture IMG_LoadTextureTyped_RWPtr(SDL_Renderer renderer, SDL_RWops src, int freesrc, [NativeTypeName("const char *")] byte* type);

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
        [LibraryImport("SDL2_image")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int IMG_isAVIF(SDL_RWops src);

        /// <include file='../Documentation/SDL_image.xml' path='doc/member[@name="IMG_isICO"]/*'/>
        [LibraryImport("SDL2_image")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int IMG_isICO(SDL_RWops src);

        /// <include file='../Documentation/SDL_image.xml' path='doc/member[@name="IMG_isCUR"]/*'/>
        [LibraryImport("SDL2_image")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int IMG_isCUR(SDL_RWops src);

        /// <include file='../Documentation/SDL_image.xml' path='doc/member[@name="IMG_isBMP"]/*'/>
        [LibraryImport("SDL2_image")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int IMG_isBMP(SDL_RWops src);

        /// <include file='../Documentation/SDL_image.xml' path='doc/member[@name="IMG_isGIF"]/*'/>
        [LibraryImport("SDL2_image")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int IMG_isGIF(SDL_RWops src);

        /// <include file='../Documentation/SDL_image.xml' path='doc/member[@name="IMG_isJPG"]/*'/>
        [LibraryImport("SDL2_image")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int IMG_isJPG(SDL_RWops src);

        /// <include file='../Documentation/SDL_image.xml' path='doc/member[@name="IMG_isJXL"]/*'/>
        [LibraryImport("SDL2_image")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int IMG_isJXL(SDL_RWops src);

        /// <include file='../Documentation/SDL_image.xml' path='doc/member[@name="IMG_isLBM"]/*'/>
        [LibraryImport("SDL2_image")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int IMG_isLBM(SDL_RWops src);

        /// <include file='../Documentation/SDL_image.xml' path='doc/member[@name="IMG_isPCX"]/*'/>
        [LibraryImport("SDL2_image")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int IMG_isPCX(SDL_RWops src);

        /// <include file='../Documentation/SDL_image.xml' path='doc/member[@name="IMG_isPNG"]/*'/>
        [LibraryImport("SDL2_image")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int IMG_isPNG(SDL_RWops src);

        /// <include file='../Documentation/SDL_image.xml' path='doc/member[@name="IMG_isPNM"]/*'/>
        [LibraryImport("SDL2_image")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int IMG_isPNM(SDL_RWops src);

        /// <include file='../Documentation/SDL_image.xml' path='doc/member[@name="IMG_isSVG"]/*'/>
        [LibraryImport("SDL2_image")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int IMG_isSVG(SDL_RWops src);

        /// <include file='../Documentation/SDL_image.xml' path='doc/member[@name="IMG_isQOI"]/*'/>
        [LibraryImport("SDL2_image")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int IMG_isQOI(SDL_RWops src);

        /// <include file='../Documentation/SDL_image.xml' path='doc/member[@name="IMG_isTIF"]/*'/>
        [LibraryImport("SDL2_image")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int IMG_isTIF(SDL_RWops src);

        /// <include file='../Documentation/SDL_image.xml' path='doc/member[@name="IMG_isXCF"]/*'/>
        [LibraryImport("SDL2_image")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int IMG_isXCF(SDL_RWops src);

        /// <include file='../Documentation/SDL_image.xml' path='doc/member[@name="IMG_isXPM"]/*'/>
        [LibraryImport("SDL2_image")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int IMG_isXPM(SDL_RWops src);

        /// <include file='../Documentation/SDL_image.xml' path='doc/member[@name="IMG_isXV"]/*'/>
        [LibraryImport("SDL2_image")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int IMG_isXV(SDL_RWops src);

        /// <include file='../Documentation/SDL_image.xml' path='doc/member[@name="IMG_isWEBP"]/*'/>
        [LibraryImport("SDL2_image")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int IMG_isWEBP(SDL_RWops src);

        /// <include file='../Documentation/SDL_image.xml' path='doc/member[@name="IMG_LoadAVIF_RW"]/*'/>
        [LibraryImport("SDL2_image")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_SurfacePtr IMG_LoadAVIF_RW(SDL_RWops src);

        /// <include file='../Documentation/SDL_image.xml' path='doc/member[@name="IMG_LoadICO_RW"]/*'/>
        [LibraryImport("SDL2_image")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_SurfacePtr IMG_LoadICO_RW(SDL_RWops src);

        /// <include file='../Documentation/SDL_image.xml' path='doc/member[@name="IMG_LoadCUR_RW"]/*'/>
        [LibraryImport("SDL2_image")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_SurfacePtr IMG_LoadCUR_RW(SDL_RWops src);

        /// <include file='../Documentation/SDL_image.xml' path='doc/member[@name="IMG_LoadBMP_RW"]/*'/>
        [LibraryImport("SDL2_image")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_SurfacePtr IMG_LoadBMP_RW(SDL_RWops src);

        /// <include file='../Documentation/SDL_image.xml' path='doc/member[@name="IMG_LoadGIF_RW"]/*'/>
        [LibraryImport("SDL2_image")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_SurfacePtr IMG_LoadGIF_RW(SDL_RWops src);

        /// <include file='../Documentation/SDL_image.xml' path='doc/member[@name="IMG_LoadJPG_RW"]/*'/>
        [LibraryImport("SDL2_image")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_SurfacePtr IMG_LoadJPG_RW(SDL_RWops src);

        /// <include file='../Documentation/SDL_image.xml' path='doc/member[@name="IMG_LoadJXL_RW"]/*'/>
        [LibraryImport("SDL2_image")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_SurfacePtr IMG_LoadJXL_RW(SDL_RWops src);

        /// <include file='../Documentation/SDL_image.xml' path='doc/member[@name="IMG_LoadLBM_RW"]/*'/>
        [LibraryImport("SDL2_image")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_SurfacePtr IMG_LoadLBM_RW(SDL_RWops src);

        /// <include file='../Documentation/SDL_image.xml' path='doc/member[@name="IMG_LoadPCX_RW"]/*'/>
        [LibraryImport("SDL2_image")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_SurfacePtr IMG_LoadPCX_RW(SDL_RWops src);

        /// <include file='../Documentation/SDL_image.xml' path='doc/member[@name="IMG_LoadPNG_RW"]/*'/>
        [LibraryImport("SDL2_image")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_SurfacePtr IMG_LoadPNG_RW(SDL_RWops src);

        /// <include file='../Documentation/SDL_image.xml' path='doc/member[@name="IMG_LoadPNM_RW"]/*'/>
        [LibraryImport("SDL2_image")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_SurfacePtr IMG_LoadPNM_RW(SDL_RWops src);

        /// <include file='../Documentation/SDL_image.xml' path='doc/member[@name="IMG_LoadSVG_RW"]/*'/>
        [LibraryImport("SDL2_image")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_SurfacePtr IMG_LoadSVG_RW(SDL_RWops src);

        /// <include file='../Documentation/SDL_image.xml' path='doc/member[@name="IMG_LoadQOI_RW"]/*'/>
        [LibraryImport("SDL2_image")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_SurfacePtr IMG_LoadQOI_RW(SDL_RWops src);

        /// <include file='../Documentation/SDL_image.xml' path='doc/member[@name="IMG_LoadTGA_RW"]/*'/>
        [LibraryImport("SDL2_image")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_SurfacePtr IMG_LoadTGA_RW(SDL_RWops src);

        /// <include file='../Documentation/SDL_image.xml' path='doc/member[@name="IMG_LoadTIF_RW"]/*'/>
        [LibraryImport("SDL2_image")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_SurfacePtr IMG_LoadTIF_RW(SDL_RWops src);

        /// <include file='../Documentation/SDL_image.xml' path='doc/member[@name="IMG_LoadXCF_RW"]/*'/>
        [LibraryImport("SDL2_image")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_SurfacePtr IMG_LoadXCF_RW(SDL_RWops src);

        /// <include file='../Documentation/SDL_image.xml' path='doc/member[@name="IMG_LoadXPM_RW"]/*'/>
        [LibraryImport("SDL2_image")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_SurfacePtr IMG_LoadXPM_RW(SDL_RWops src);

        /// <include file='../Documentation/SDL_image.xml' path='doc/member[@name="IMG_LoadXV_RW"]/*'/>
        [LibraryImport("SDL2_image")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_SurfacePtr IMG_LoadXV_RW(SDL_RWops src);

        /// <include file='../Documentation/SDL_image.xml' path='doc/member[@name="IMG_LoadWEBP_RW"]/*'/>
        [LibraryImport("SDL2_image")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_SurfacePtr IMG_LoadWEBP_RW(SDL_RWops src);

        /// <include file='../Documentation/SDL_image.xml' path='doc/member[@name="IMG_LoadSizedSVG_RW"]/*'/>
        [LibraryImport("SDL2_image")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_SurfacePtr IMG_LoadSizedSVG_RW(SDL_RWops src, int width, int height);

        /// <include file='../Documentation/SDL_image.xml' path='doc/member[@name="IMG_ReadXPMFromArray"]/*'/>
        [LibraryImport("SDL2_image")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_SurfacePtr IMG_ReadXPMFromArray([NativeTypeName("char **")] byte** xpm);

        /// <include file='../Documentation/SDL_image.xml' path='doc/member[@name="IMG_ReadXPMFromArrayToRGB888"]/*'/>
        [LibraryImport("SDL2_image")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_SurfacePtr IMG_ReadXPMFromArrayToRGB888([NativeTypeName("char **")] byte** xpm);

        /// <include file='../Documentation/SDL_image.xml' path='doc/member[@name="IMG_SavePNG"]/*'/>
        [LibraryImport("SDL2_image", EntryPoint = "IMG_SavePNG")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int IMG_SavePNGPtr(SDL_SurfacePtr surface, [NativeTypeName("const char *")] byte* file);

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
        [LibraryImport("SDL2_image")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int IMG_SavePNG_RW(SDL_SurfacePtr surface, SDL_RWops dst, int freedst);

        /// <include file='../Documentation/SDL_image.xml' path='doc/member[@name="IMG_SaveJPG"]/*'/>
        [LibraryImport("SDL2_image", EntryPoint = "IMG_SaveJPG")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int IMG_SaveJPGPtr(SDL_SurfacePtr surface, [NativeTypeName("const char *")] byte* file, int quality);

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
        [LibraryImport("SDL2_image")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int IMG_SaveJPG_RW(SDL_SurfacePtr surface, SDL_RWops dst, int freedst, int quality);

        /// <include file='../Documentation/SDL_image.xml' path='doc/member[@name="IMG_LoadAnimation"]/*'/>
        [LibraryImport("SDL2_image", EntryPoint = "IMG_LoadAnimation")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial IMG_AnimationPtr IMG_LoadAnimationPtr([NativeTypeName("const char *")] byte* file);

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
        [LibraryImport("SDL2_image")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial IMG_AnimationPtr IMG_LoadAnimation_RW(SDL_RWops src, int freesrc);

        /// <include file='../Documentation/SDL_image.xml' path='doc/member[@name="IMG_LoadAnimationTyped_RW"]/*'/>
        [LibraryImport("SDL2_image", EntryPoint = "IMG_LoadAnimationTyped_RW")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial IMG_AnimationPtr IMG_LoadAnimationTyped_RWPtr(SDL_RWops src, int freesrc, [NativeTypeName("const char *")] byte* type);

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
        [LibraryImport("SDL2_image")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial void IMG_FreeAnimation(IMG_AnimationPtr anim);

        /// <include file='../Documentation/SDL_image.xml' path='doc/member[@name="IMG_LoadGIFAnimation_RW"]/*'/>
        [LibraryImport("SDL2_image")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial IMG_AnimationPtr IMG_LoadGIFAnimation_RW(SDL_RWops src);

        /// <include file='../Documentation/SDL_image.xml' path='doc/member[@name="IMG_LoadWEBPAnimation_RW"]/*'/>
        [LibraryImport("SDL2_image")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial IMG_AnimationPtr IMG_LoadWEBPAnimation_RW(SDL_RWops src);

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
