using System.Runtime.InteropServices;

namespace Janset.SDL2.Ttf
{

    /// <include file='../Documentation/SDL_ttf.xml' path='doc/member[@name="TTF_Direction"]/*'/>
    public enum TTF_Direction : int
    {
        TTF_DIRECTION_LTR = 0,
        TTF_DIRECTION_RTL,
        TTF_DIRECTION_TTB,
        TTF_DIRECTION_BTT,
    }

    #nullable enable
    public static unsafe partial class SDL_ttf
    {
        /// <include file='../Documentation/SDL_ttf.xml' path='doc/member[@name="TTF_Linked_Version"]/*'/>
        [DllImport("SDL2_ttf", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, EntryPoint = "TTF_Linked_Version")]
        [return: NativeTypeName("const SDL_version *")]
        public static extern SDL_version* TTF_Linked_VersionPtr();

        /// <include file='../Documentation/SDL_ttf.xml' path='doc/member[@name="TTF_Linked_Version()"]/*'/>
        public static SDL_version TTF_Linked_Version()
        {
            var result = (nint)TTF_Linked_VersionPtr();
            return result == 0 ? default : *(SDL_version*)result;
        }

        /// <include file='../Documentation/SDL_ttf.xml' path='doc/member[@name="TTF_GetFreeTypeVersion"]/*'/>
        [DllImport("SDL2_ttf", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void TTF_GetFreeTypeVersion(int* major, int* minor, int* patch);

        /// <include file='../Documentation/SDL_ttf.xml' path='doc/member[@name="TTF_GetFreeTypeVersion(out int, out int, out int)"]/*'/>
        public static void TTF_GetFreeTypeVersion(out int major, out int minor, out int patch)
        {
            int majorValue = default;
            int minorValue = default;
            int patchValue = default;
            TTF_GetFreeTypeVersion(&majorValue, &minorValue, &patchValue);
            major = majorValue;
            minor = minorValue;
            patch = patchValue;
        }

        /// <include file='../Documentation/SDL_ttf.xml' path='doc/member[@name="TTF_GetHarfBuzzVersion"]/*'/>
        [DllImport("SDL2_ttf", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void TTF_GetHarfBuzzVersion(int* major, int* minor, int* patch);

        /// <include file='../Documentation/SDL_ttf.xml' path='doc/member[@name="TTF_GetHarfBuzzVersion(out int, out int, out int)"]/*'/>
        public static void TTF_GetHarfBuzzVersion(out int major, out int minor, out int patch)
        {
            int majorValue = default;
            int minorValue = default;
            int patchValue = default;
            TTF_GetHarfBuzzVersion(&majorValue, &minorValue, &patchValue);
            major = majorValue;
            minor = minorValue;
            patch = patchValue;
        }

        /// <include file='../Documentation/SDL_ttf.xml' path='doc/member[@name="TTF_ByteSwappedUNICODE"]/*'/>
        [DllImport("SDL2_ttf", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void TTF_ByteSwappedUNICODE(SDL_bool swapped);

        /// <include file='../Documentation/SDL_ttf.xml' path='doc/member[@name="TTF_Init"]/*'/>
        [DllImport("SDL2_ttf", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int TTF_Init();

        /// <include file='../Documentation/SDL_ttf.xml' path='doc/member[@name="TTF_OpenFont"]/*'/>
        [DllImport("SDL2_ttf", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, EntryPoint = "TTF_OpenFont")]
        public static extern TTF_Font TTF_OpenFontPtr([NativeTypeName("const char *")] byte* file, int ptsize);

        /// <include file='../Documentation/SDL_ttf.xml' path='doc/member[@name="TTF_OpenFont(string, int)"]/*'/>
        [System.Runtime.CompilerServices.OverloadResolutionPriority(1)]
        public static TTF_Font TTF_OpenFont(string file, int ptsize)
        {
            using var fileText = new NativeText(file ?? throw new ArgumentNullException(nameof(file)), stackalloc byte[NativeText.StackSize]);
            fixed (byte* filePointer = fileText)
            {
                return TTF_OpenFontPtr(filePointer, ptsize);
            }
        }

        /// <inheritdoc cref="TTF_OpenFont(string, int)"/>
        public static TTF_Font TTF_OpenFont(ReadOnlySpan<byte> file, int ptsize)
        {
            using var fileText = new NativeText(file, stackalloc byte[NativeText.StackSize]);
            fixed (byte* filePointer = fileText)
            {
                return TTF_OpenFontPtr(filePointer, ptsize);
            }
        }

        /// <include file='../Documentation/SDL_ttf.xml' path='doc/member[@name="TTF_OpenFontIndex"]/*'/>
        public static TTF_Font TTF_OpenFontIndexPtr([NativeTypeName("const char *")] byte* file, int ptsize, [NativeTypeName("long")] long index)
        {
            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows) && (index < int.MinValue || index > int.MaxValue))
                throw new System.ArgumentOutOfRangeException(nameof(index), index, "C long is 32 bits on Windows.");
            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
                return TTF_OpenFontIndex_Win32(file, ptsize, (int)index);
            return TTF_OpenFontIndex_Unix64(file, ptsize, (nint)index);
        }

        /// <include file='../Documentation/SDL_ttf.xml' path='doc/member[@name="TTF_OpenFontIndex(string, int, long)"]/*'/>
        [System.Runtime.CompilerServices.OverloadResolutionPriority(1)]
        public static TTF_Font TTF_OpenFontIndex(string file, int ptsize, long index)
        {
            using var fileText = new NativeText(file ?? throw new ArgumentNullException(nameof(file)), stackalloc byte[NativeText.StackSize]);
            fixed (byte* filePointer = fileText)
            {
                return TTF_OpenFontIndexPtr(filePointer, ptsize, index);
            }
        }

        /// <inheritdoc cref="TTF_OpenFontIndex(string, int, long)"/>
        public static TTF_Font TTF_OpenFontIndex(ReadOnlySpan<byte> file, int ptsize, long index)
        {
            using var fileText = new NativeText(file, stackalloc byte[NativeText.StackSize]);
            fixed (byte* filePointer = fileText)
            {
                return TTF_OpenFontIndexPtr(filePointer, ptsize, index);
            }
        }

        [DllImport("SDL2_ttf", EntryPoint = "TTF_OpenFontIndex", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        private static extern TTF_Font TTF_OpenFontIndex_Win32([NativeTypeName("const char *")] byte* file, int ptsize, [NativeTypeName("long")] int index);

        [DllImport("SDL2_ttf", EntryPoint = "TTF_OpenFontIndex", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        private static extern TTF_Font TTF_OpenFontIndex_Unix64([NativeTypeName("const char *")] byte* file, int ptsize, [NativeTypeName("long")] nint index);

        /// <include file='../Documentation/SDL_ttf.xml' path='doc/member[@name="TTF_OpenFontRW"]/*'/>
        [DllImport("SDL2_ttf", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern TTF_Font TTF_OpenFontRW(SDL_RWops src, int freesrc, int ptsize);

        /// <include file='../Documentation/SDL_ttf.xml' path='doc/member[@name="TTF_OpenFontIndexRW"]/*'/>
        public static TTF_Font TTF_OpenFontIndexRW(SDL_RWops src, int freesrc, int ptsize, [NativeTypeName("long")] long index)
        {
            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows) && (index < int.MinValue || index > int.MaxValue))
                throw new System.ArgumentOutOfRangeException(nameof(index), index, "C long is 32 bits on Windows.");
            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
                return TTF_OpenFontIndexRW_Win32(src, freesrc, ptsize, (int)index);
            return TTF_OpenFontIndexRW_Unix64(src, freesrc, ptsize, (nint)index);
        }

        [DllImport("SDL2_ttf", EntryPoint = "TTF_OpenFontIndexRW", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        private static extern TTF_Font TTF_OpenFontIndexRW_Win32(SDL_RWops src, int freesrc, int ptsize, [NativeTypeName("long")] int index);

        [DllImport("SDL2_ttf", EntryPoint = "TTF_OpenFontIndexRW", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        private static extern TTF_Font TTF_OpenFontIndexRW_Unix64(SDL_RWops src, int freesrc, int ptsize, [NativeTypeName("long")] nint index);

        /// <include file='../Documentation/SDL_ttf.xml' path='doc/member[@name="TTF_OpenFontDPI"]/*'/>
        [DllImport("SDL2_ttf", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, EntryPoint = "TTF_OpenFontDPI")]
        public static extern TTF_Font TTF_OpenFontDPIPtr([NativeTypeName("const char *")] byte* file, int ptsize, [NativeTypeName("unsigned int")] uint hdpi, [NativeTypeName("unsigned int")] uint vdpi);

        /// <include file='../Documentation/SDL_ttf.xml' path='doc/member[@name="TTF_OpenFontDPI(string, int, uint, uint)"]/*'/>
        [System.Runtime.CompilerServices.OverloadResolutionPriority(1)]
        public static TTF_Font TTF_OpenFontDPI(string file, int ptsize, uint hdpi, uint vdpi)
        {
            using var fileText = new NativeText(file ?? throw new ArgumentNullException(nameof(file)), stackalloc byte[NativeText.StackSize]);
            fixed (byte* filePointer = fileText)
            {
                return TTF_OpenFontDPIPtr(filePointer, ptsize, hdpi, vdpi);
            }
        }

        /// <inheritdoc cref="TTF_OpenFontDPI(string, int, uint, uint)"/>
        public static TTF_Font TTF_OpenFontDPI(ReadOnlySpan<byte> file, int ptsize, uint hdpi, uint vdpi)
        {
            using var fileText = new NativeText(file, stackalloc byte[NativeText.StackSize]);
            fixed (byte* filePointer = fileText)
            {
                return TTF_OpenFontDPIPtr(filePointer, ptsize, hdpi, vdpi);
            }
        }

        /// <include file='../Documentation/SDL_ttf.xml' path='doc/member[@name="TTF_OpenFontIndexDPI"]/*'/>
        public static TTF_Font TTF_OpenFontIndexDPIPtr([NativeTypeName("const char *")] byte* file, int ptsize, [NativeTypeName("long")] long index, [NativeTypeName("unsigned int")] uint hdpi, [NativeTypeName("unsigned int")] uint vdpi)
        {
            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows) && (index < int.MinValue || index > int.MaxValue))
                throw new System.ArgumentOutOfRangeException(nameof(index), index, "C long is 32 bits on Windows.");
            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
                return TTF_OpenFontIndexDPI_Win32(file, ptsize, (int)index, hdpi, vdpi);
            return TTF_OpenFontIndexDPI_Unix64(file, ptsize, (nint)index, hdpi, vdpi);
        }

        /// <include file='../Documentation/SDL_ttf.xml' path='doc/member[@name="TTF_OpenFontIndexDPI(string, int, long, uint, uint)"]/*'/>
        [System.Runtime.CompilerServices.OverloadResolutionPriority(1)]
        public static TTF_Font TTF_OpenFontIndexDPI(string file, int ptsize, long index, uint hdpi, uint vdpi)
        {
            using var fileText = new NativeText(file ?? throw new ArgumentNullException(nameof(file)), stackalloc byte[NativeText.StackSize]);
            fixed (byte* filePointer = fileText)
            {
                return TTF_OpenFontIndexDPIPtr(filePointer, ptsize, index, hdpi, vdpi);
            }
        }

        /// <inheritdoc cref="TTF_OpenFontIndexDPI(string, int, long, uint, uint)"/>
        public static TTF_Font TTF_OpenFontIndexDPI(ReadOnlySpan<byte> file, int ptsize, long index, uint hdpi, uint vdpi)
        {
            using var fileText = new NativeText(file, stackalloc byte[NativeText.StackSize]);
            fixed (byte* filePointer = fileText)
            {
                return TTF_OpenFontIndexDPIPtr(filePointer, ptsize, index, hdpi, vdpi);
            }
        }

        [DllImport("SDL2_ttf", EntryPoint = "TTF_OpenFontIndexDPI", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        private static extern TTF_Font TTF_OpenFontIndexDPI_Win32([NativeTypeName("const char *")] byte* file, int ptsize, [NativeTypeName("long")] int index, [NativeTypeName("unsigned int")] uint hdpi, [NativeTypeName("unsigned int")] uint vdpi);

        [DllImport("SDL2_ttf", EntryPoint = "TTF_OpenFontIndexDPI", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        private static extern TTF_Font TTF_OpenFontIndexDPI_Unix64([NativeTypeName("const char *")] byte* file, int ptsize, [NativeTypeName("long")] nint index, [NativeTypeName("unsigned int")] uint hdpi, [NativeTypeName("unsigned int")] uint vdpi);

        /// <include file='../Documentation/SDL_ttf.xml' path='doc/member[@name="TTF_OpenFontDPIRW"]/*'/>
        [DllImport("SDL2_ttf", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern TTF_Font TTF_OpenFontDPIRW(SDL_RWops src, int freesrc, int ptsize, [NativeTypeName("unsigned int")] uint hdpi, [NativeTypeName("unsigned int")] uint vdpi);

        /// <include file='../Documentation/SDL_ttf.xml' path='doc/member[@name="TTF_OpenFontIndexDPIRW"]/*'/>
        public static TTF_Font TTF_OpenFontIndexDPIRW(SDL_RWops src, int freesrc, int ptsize, [NativeTypeName("long")] long index, [NativeTypeName("unsigned int")] uint hdpi, [NativeTypeName("unsigned int")] uint vdpi)
        {
            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows) && (index < int.MinValue || index > int.MaxValue))
                throw new System.ArgumentOutOfRangeException(nameof(index), index, "C long is 32 bits on Windows.");
            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
                return TTF_OpenFontIndexDPIRW_Win32(src, freesrc, ptsize, (int)index, hdpi, vdpi);
            return TTF_OpenFontIndexDPIRW_Unix64(src, freesrc, ptsize, (nint)index, hdpi, vdpi);
        }

        [DllImport("SDL2_ttf", EntryPoint = "TTF_OpenFontIndexDPIRW", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        private static extern TTF_Font TTF_OpenFontIndexDPIRW_Win32(SDL_RWops src, int freesrc, int ptsize, [NativeTypeName("long")] int index, [NativeTypeName("unsigned int")] uint hdpi, [NativeTypeName("unsigned int")] uint vdpi);

        [DllImport("SDL2_ttf", EntryPoint = "TTF_OpenFontIndexDPIRW", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        private static extern TTF_Font TTF_OpenFontIndexDPIRW_Unix64(SDL_RWops src, int freesrc, int ptsize, [NativeTypeName("long")] nint index, [NativeTypeName("unsigned int")] uint hdpi, [NativeTypeName("unsigned int")] uint vdpi);

        /// <include file='../Documentation/SDL_ttf.xml' path='doc/member[@name="TTF_SetFontSize"]/*'/>
        [DllImport("SDL2_ttf", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int TTF_SetFontSize(TTF_Font font, int ptsize);

        /// <include file='../Documentation/SDL_ttf.xml' path='doc/member[@name="TTF_SetFontSizeDPI"]/*'/>
        [DllImport("SDL2_ttf", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int TTF_SetFontSizeDPI(TTF_Font font, int ptsize, [NativeTypeName("unsigned int")] uint hdpi, [NativeTypeName("unsigned int")] uint vdpi);

        /// <include file='../Documentation/SDL_ttf.xml' path='doc/member[@name="TTF_GetFontStyle"]/*'/>
        [DllImport("SDL2_ttf", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern TTF_FontStyleFlags TTF_GetFontStyle([NativeTypeName("const TTF_Font *")] TTF_Font font);

        /// <include file='../Documentation/SDL_ttf.xml' path='doc/member[@name="TTF_SetFontStyle"]/*'/>
        [DllImport("SDL2_ttf", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void TTF_SetFontStyle(TTF_Font font, TTF_FontStyleFlags style);

        /// <include file='../Documentation/SDL_ttf.xml' path='doc/member[@name="TTF_GetFontOutline"]/*'/>
        [DllImport("SDL2_ttf", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int TTF_GetFontOutline([NativeTypeName("const TTF_Font *")] TTF_Font font);

        /// <include file='../Documentation/SDL_ttf.xml' path='doc/member[@name="TTF_SetFontOutline"]/*'/>
        [DllImport("SDL2_ttf", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void TTF_SetFontOutline(TTF_Font font, int outline);

        /// <include file='../Documentation/SDL_ttf.xml' path='doc/member[@name="TTF_GetFontHinting"]/*'/>
        [DllImport("SDL2_ttf", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern TTF_HintingFlags TTF_GetFontHinting([NativeTypeName("const TTF_Font *")] TTF_Font font);

        /// <include file='../Documentation/SDL_ttf.xml' path='doc/member[@name="TTF_SetFontHinting"]/*'/>
        [DllImport("SDL2_ttf", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void TTF_SetFontHinting(TTF_Font font, TTF_HintingFlags hinting);

        /// <include file='../Documentation/SDL_ttf.xml' path='doc/member[@name="TTF_GetFontWrappedAlign"]/*'/>
        [DllImport("SDL2_ttf", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern TTF_HorizontalAlignment TTF_GetFontWrappedAlign([NativeTypeName("const TTF_Font *")] TTF_Font font);

        /// <include file='../Documentation/SDL_ttf.xml' path='doc/member[@name="TTF_SetFontWrappedAlign"]/*'/>
        [DllImport("SDL2_ttf", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void TTF_SetFontWrappedAlign(TTF_Font font, TTF_HorizontalAlignment align);

        /// <include file='../Documentation/SDL_ttf.xml' path='doc/member[@name="TTF_FontHeight"]/*'/>
        [DllImport("SDL2_ttf", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int TTF_FontHeight([NativeTypeName("const TTF_Font *")] TTF_Font font);

        /// <include file='../Documentation/SDL_ttf.xml' path='doc/member[@name="TTF_FontAscent"]/*'/>
        [DllImport("SDL2_ttf", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int TTF_FontAscent([NativeTypeName("const TTF_Font *")] TTF_Font font);

        /// <include file='../Documentation/SDL_ttf.xml' path='doc/member[@name="TTF_FontDescent"]/*'/>
        [DllImport("SDL2_ttf", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int TTF_FontDescent([NativeTypeName("const TTF_Font *")] TTF_Font font);

        /// <include file='../Documentation/SDL_ttf.xml' path='doc/member[@name="TTF_FontLineSkip"]/*'/>
        [DllImport("SDL2_ttf", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int TTF_FontLineSkip([NativeTypeName("const TTF_Font *")] TTF_Font font);

        /// <include file='../Documentation/SDL_ttf.xml' path='doc/member[@name="TTF_SetFontLineSkip"]/*'/>
        [DllImport("SDL2_ttf", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void TTF_SetFontLineSkip(TTF_Font font, int lineskip);

        /// <include file='../Documentation/SDL_ttf.xml' path='doc/member[@name="TTF_GetFontKerning"]/*'/>
        [DllImport("SDL2_ttf", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int TTF_GetFontKerning([NativeTypeName("const TTF_Font *")] TTF_Font font);

        /// <include file='../Documentation/SDL_ttf.xml' path='doc/member[@name="TTF_SetFontKerning"]/*'/>
        [DllImport("SDL2_ttf", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void TTF_SetFontKerning(TTF_Font font, int allowed);

        /// <include file='../Documentation/SDL_ttf.xml' path='doc/member[@name="TTF_FontFaces"]/*'/>
        [return: NativeTypeName("long")]
        public static long TTF_FontFaces([NativeTypeName("const TTF_Font *")] TTF_Font font)
        {
            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
                return TTF_FontFaces_Win32(font);
            return (long)TTF_FontFaces_Unix64(font);
        }

        [DllImport("SDL2_ttf", EntryPoint = "TTF_FontFaces", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        [return: NativeTypeName("long")]
        private static extern int TTF_FontFaces_Win32([NativeTypeName("const TTF_Font *")] TTF_Font font);

        [DllImport("SDL2_ttf", EntryPoint = "TTF_FontFaces", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        [return: NativeTypeName("long")]
        private static extern nint TTF_FontFaces_Unix64([NativeTypeName("const TTF_Font *")] TTF_Font font);

        /// <include file='../Documentation/SDL_ttf.xml' path='doc/member[@name="TTF_FontFaceIsFixedWidth"]/*'/>
        [DllImport("SDL2_ttf", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int TTF_FontFaceIsFixedWidth([NativeTypeName("const TTF_Font *")] TTF_Font font);

        /// <include file='../Documentation/SDL_ttf.xml' path='doc/member[@name="TTF_FontFaceFamilyName"]/*'/>
        [DllImport("SDL2_ttf", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, EntryPoint = "TTF_FontFaceFamilyName")]
        [return: NativeTypeName("const char *")]
        public static extern byte* TTF_FontFaceFamilyNamePtr([NativeTypeName("const TTF_Font *")] TTF_Font font);

        /// <include file='../Documentation/SDL_ttf.xml' path='doc/member[@name="TTF_FontFaceFamilyName(TTF_Font)"]/*'/>
        public static string? TTF_FontFaceFamilyName(TTF_Font font)
        {
            var result = (nint)TTF_FontFaceFamilyNamePtr(font);
            return result == 0 ? null : NativeText.Read(result);
        }

        /// <include file='../Documentation/SDL_ttf.xml' path='doc/member[@name="TTF_FontFaceStyleName"]/*'/>
        [DllImport("SDL2_ttf", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, EntryPoint = "TTF_FontFaceStyleName")]
        [return: NativeTypeName("const char *")]
        public static extern byte* TTF_FontFaceStyleNamePtr([NativeTypeName("const TTF_Font *")] TTF_Font font);

        /// <include file='../Documentation/SDL_ttf.xml' path='doc/member[@name="TTF_FontFaceStyleName(TTF_Font)"]/*'/>
        public static string? TTF_FontFaceStyleName(TTF_Font font)
        {
            var result = (nint)TTF_FontFaceStyleNamePtr(font);
            return result == 0 ? null : NativeText.Read(result);
        }

        /// <include file='../Documentation/SDL_ttf.xml' path='doc/member[@name="TTF_GlyphIsProvided"]/*'/>
        [DllImport("SDL2_ttf", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int TTF_GlyphIsProvided(TTF_Font font, [NativeTypeName("Uint16")] ushort ch);

        /// <include file='../Documentation/SDL_ttf.xml' path='doc/member[@name="TTF_GlyphIsProvided32"]/*'/>
        [DllImport("SDL2_ttf", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int TTF_GlyphIsProvided32(TTF_Font font, [NativeTypeName("Uint32")] uint ch);

        /// <include file='../Documentation/SDL_ttf.xml' path='doc/member[@name="TTF_GlyphMetrics"]/*'/>
        [DllImport("SDL2_ttf", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int TTF_GlyphMetrics(TTF_Font font, [NativeTypeName("Uint16")] ushort ch, int* minx, int* maxx, int* miny, int* maxy, int* advance);

        /// <include file='../Documentation/SDL_ttf.xml' path='doc/member[@name="TTF_GlyphMetrics(TTF_Font, ushort, out int, out int, out int, out int, out int)"]/*'/>
        public static int TTF_GlyphMetrics(TTF_Font font, ushort ch, out int minx, out int maxx, out int miny, out int maxy, out int advance)
        {
            int minxValue = default;
            int maxxValue = default;
            int minyValue = default;
            int maxyValue = default;
            int advanceValue = default;
            var result = TTF_GlyphMetrics(font, ch, &minxValue, &maxxValue, &minyValue, &maxyValue, &advanceValue);
            minx = minxValue;
            maxx = maxxValue;
            miny = minyValue;
            maxy = maxyValue;
            advance = advanceValue;
            return result;
        }

        /// <include file='../Documentation/SDL_ttf.xml' path='doc/member[@name="TTF_GlyphMetrics32"]/*'/>
        [DllImport("SDL2_ttf", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int TTF_GlyphMetrics32(TTF_Font font, [NativeTypeName("Uint32")] uint ch, int* minx, int* maxx, int* miny, int* maxy, int* advance);

        /// <include file='../Documentation/SDL_ttf.xml' path='doc/member[@name="TTF_GlyphMetrics32(TTF_Font, uint, out int, out int, out int, out int, out int)"]/*'/>
        public static int TTF_GlyphMetrics32(TTF_Font font, uint ch, out int minx, out int maxx, out int miny, out int maxy, out int advance)
        {
            int minxValue = default;
            int maxxValue = default;
            int minyValue = default;
            int maxyValue = default;
            int advanceValue = default;
            var result = TTF_GlyphMetrics32(font, ch, &minxValue, &maxxValue, &minyValue, &maxyValue, &advanceValue);
            minx = minxValue;
            maxx = maxxValue;
            miny = minyValue;
            maxy = maxyValue;
            advance = advanceValue;
            return result;
        }

        /// <include file='../Documentation/SDL_ttf.xml' path='doc/member[@name="TTF_SizeText"]/*'/>
        [DllImport("SDL2_ttf", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, EntryPoint = "TTF_SizeText")]
        public static extern int TTF_SizeTextPtr(TTF_Font font, [NativeTypeName("const char *")] byte* text, int* w, int* h);

        /// <include file='../Documentation/SDL_ttf.xml' path='doc/member[@name="TTF_SizeText(TTF_Font, string, out int, out int)"]/*'/>
        public static int TTF_SizeText(TTF_Font font, string text, out int w, out int h)
        {
            using var textText = new NativeText(text ?? throw new ArgumentNullException(nameof(text)), stackalloc byte[NativeText.StackSize], latin1: true);
            int wValue = default;
            int hValue = default;
            fixed (byte* textPointer = textText)
            {
                var result = TTF_SizeTextPtr(font, textPointer, &wValue, &hValue);
                w = wValue;
                h = hValue;
                return result;
            }
        }

        /// <include file='../Documentation/SDL_ttf.xml' path='doc/member[@name="TTF_SizeUTF8"]/*'/>
        [DllImport("SDL2_ttf", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, EntryPoint = "TTF_SizeUTF8")]
        public static extern int TTF_SizeUTF8Ptr(TTF_Font font, [NativeTypeName("const char *")] byte* text, int* w, int* h);

        /// <include file='../Documentation/SDL_ttf.xml' path='doc/member[@name="TTF_SizeUTF8(TTF_Font, string, out int, out int)"]/*'/>
        [System.Runtime.CompilerServices.OverloadResolutionPriority(1)]
        public static int TTF_SizeUTF8(TTF_Font font, string text, out int w, out int h)
        {
            using var textText = new NativeText(text ?? throw new ArgumentNullException(nameof(text)), stackalloc byte[NativeText.StackSize]);
            int wValue = default;
            int hValue = default;
            fixed (byte* textPointer = textText)
            {
                var result = TTF_SizeUTF8Ptr(font, textPointer, &wValue, &hValue);
                w = wValue;
                h = hValue;
                return result;
            }
        }

        /// <inheritdoc cref="TTF_SizeUTF8(TTF_Font, string, out int, out int)"/>
        public static int TTF_SizeUTF8(TTF_Font font, ReadOnlySpan<byte> text, out int w, out int h)
        {
            using var textText = new NativeText(text, stackalloc byte[NativeText.StackSize]);
            int wValue = default;
            int hValue = default;
            fixed (byte* textPointer = textText)
            {
                var result = TTF_SizeUTF8Ptr(font, textPointer, &wValue, &hValue);
                w = wValue;
                h = hValue;
                return result;
            }
        }

        /// <include file='../Documentation/SDL_ttf.xml' path='doc/member[@name="TTF_SizeUNICODE"]/*'/>
        [DllImport("SDL2_ttf", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, EntryPoint = "TTF_SizeUNICODE")]
        public static extern int TTF_SizeUNICODEPtr(TTF_Font font, [NativeTypeName("const Uint16 *")] ushort* text, int* w, int* h);

        /// <include file='../Documentation/SDL_ttf.xml' path='doc/member[@name="TTF_SizeUNICODE(TTF_Font, string, out int, out int)"]/*'/>
        public static int TTF_SizeUNICODE(TTF_Font font, string text, out int w, out int h)
        {
            int wValue = default;
            int hValue = default;
            fixed (char* textPointer = text ?? throw new ArgumentNullException(nameof(text)))
            {
                var result = TTF_SizeUNICODEPtr(font, (ushort*)textPointer, &wValue, &hValue);
                w = wValue;
                h = hValue;
                return result;
            }
        }

        /// <include file='../Documentation/SDL_ttf.xml' path='doc/member[@name="TTF_MeasureText"]/*'/>
        [DllImport("SDL2_ttf", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, EntryPoint = "TTF_MeasureText")]
        public static extern int TTF_MeasureTextPtr(TTF_Font font, [NativeTypeName("const char *")] byte* text, int measure_width, int* extent, int* count);

        /// <include file='../Documentation/SDL_ttf.xml' path='doc/member[@name="TTF_MeasureText(TTF_Font, string, int, out int, out int)"]/*'/>
        public static int TTF_MeasureText(TTF_Font font, string text, int measure_width, out int extent, out int count)
        {
            using var textText = new NativeText(text ?? throw new ArgumentNullException(nameof(text)), stackalloc byte[NativeText.StackSize], latin1: true);
            int extentValue = default;
            int countValue = default;
            fixed (byte* textPointer = textText)
            {
                var result = TTF_MeasureTextPtr(font, textPointer, measure_width, &extentValue, &countValue);
                extent = extentValue;
                count = countValue;
                return result;
            }
        }

        /// <include file='../Documentation/SDL_ttf.xml' path='doc/member[@name="TTF_MeasureUTF8"]/*'/>
        [DllImport("SDL2_ttf", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, EntryPoint = "TTF_MeasureUTF8")]
        public static extern int TTF_MeasureUTF8Ptr(TTF_Font font, [NativeTypeName("const char *")] byte* text, int measure_width, int* extent, int* count);

        /// <include file='../Documentation/SDL_ttf.xml' path='doc/member[@name="TTF_MeasureUTF8(TTF_Font, string, int, out int, out int)"]/*'/>
        [System.Runtime.CompilerServices.OverloadResolutionPriority(1)]
        public static int TTF_MeasureUTF8(TTF_Font font, string text, int measure_width, out int extent, out int count)
        {
            using var textText = new NativeText(text ?? throw new ArgumentNullException(nameof(text)), stackalloc byte[NativeText.StackSize]);
            int extentValue = default;
            int countValue = default;
            fixed (byte* textPointer = textText)
            {
                var result = TTF_MeasureUTF8Ptr(font, textPointer, measure_width, &extentValue, &countValue);
                extent = extentValue;
                count = countValue;
                return result;
            }
        }

        /// <inheritdoc cref="TTF_MeasureUTF8(TTF_Font, string, int, out int, out int)"/>
        public static int TTF_MeasureUTF8(TTF_Font font, ReadOnlySpan<byte> text, int measure_width, out int extent, out int count)
        {
            using var textText = new NativeText(text, stackalloc byte[NativeText.StackSize]);
            int extentValue = default;
            int countValue = default;
            fixed (byte* textPointer = textText)
            {
                var result = TTF_MeasureUTF8Ptr(font, textPointer, measure_width, &extentValue, &countValue);
                extent = extentValue;
                count = countValue;
                return result;
            }
        }

        /// <include file='../Documentation/SDL_ttf.xml' path='doc/member[@name="TTF_MeasureUNICODE"]/*'/>
        [DllImport("SDL2_ttf", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, EntryPoint = "TTF_MeasureUNICODE")]
        public static extern int TTF_MeasureUNICODEPtr(TTF_Font font, [NativeTypeName("const Uint16 *")] ushort* text, int measure_width, int* extent, int* count);

        /// <include file='../Documentation/SDL_ttf.xml' path='doc/member[@name="TTF_MeasureUNICODE(TTF_Font, string, int, out int, out int)"]/*'/>
        public static int TTF_MeasureUNICODE(TTF_Font font, string text, int measure_width, out int extent, out int count)
        {
            int extentValue = default;
            int countValue = default;
            fixed (char* textPointer = text ?? throw new ArgumentNullException(nameof(text)))
            {
                var result = TTF_MeasureUNICODEPtr(font, (ushort*)textPointer, measure_width, &extentValue, &countValue);
                extent = extentValue;
                count = countValue;
                return result;
            }
        }

        /// <include file='../Documentation/SDL_ttf.xml' path='doc/member[@name="TTF_RenderText_Solid"]/*'/>
        [DllImport("SDL2_ttf", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, EntryPoint = "TTF_RenderText_Solid")]
        public static extern SDL_SurfacePtr TTF_RenderText_SolidPtr(TTF_Font font, [NativeTypeName("const char *")] byte* text, SDL_Color fg);

        /// <include file='../Documentation/SDL_ttf.xml' path='doc/member[@name="TTF_RenderText_Solid(TTF_Font, string, SDL_Color)"]/*'/>
        public static SDL_SurfacePtr TTF_RenderText_Solid(TTF_Font font, string text, SDL_Color fg)
        {
            using var textText = new NativeText(text ?? throw new ArgumentNullException(nameof(text)), stackalloc byte[NativeText.StackSize], latin1: true);
            fixed (byte* textPointer = textText)
            {
                return TTF_RenderText_SolidPtr(font, textPointer, fg);
            }
        }

        /// <include file='../Documentation/SDL_ttf.xml' path='doc/member[@name="TTF_RenderUTF8_Solid"]/*'/>
        [DllImport("SDL2_ttf", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, EntryPoint = "TTF_RenderUTF8_Solid")]
        public static extern SDL_SurfacePtr TTF_RenderUTF8_SolidPtr(TTF_Font font, [NativeTypeName("const char *")] byte* text, SDL_Color fg);

        /// <include file='../Documentation/SDL_ttf.xml' path='doc/member[@name="TTF_RenderUTF8_Solid(TTF_Font, string, SDL_Color)"]/*'/>
        [System.Runtime.CompilerServices.OverloadResolutionPriority(1)]
        public static SDL_SurfacePtr TTF_RenderUTF8_Solid(TTF_Font font, string text, SDL_Color fg)
        {
            using var textText = new NativeText(text ?? throw new ArgumentNullException(nameof(text)), stackalloc byte[NativeText.StackSize]);
            fixed (byte* textPointer = textText)
            {
                return TTF_RenderUTF8_SolidPtr(font, textPointer, fg);
            }
        }

        /// <inheritdoc cref="TTF_RenderUTF8_Solid(TTF_Font, string, SDL_Color)"/>
        public static SDL_SurfacePtr TTF_RenderUTF8_Solid(TTF_Font font, ReadOnlySpan<byte> text, SDL_Color fg)
        {
            using var textText = new NativeText(text, stackalloc byte[NativeText.StackSize]);
            fixed (byte* textPointer = textText)
            {
                return TTF_RenderUTF8_SolidPtr(font, textPointer, fg);
            }
        }

        /// <include file='../Documentation/SDL_ttf.xml' path='doc/member[@name="TTF_RenderUNICODE_Solid"]/*'/>
        [DllImport("SDL2_ttf", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, EntryPoint = "TTF_RenderUNICODE_Solid")]
        public static extern SDL_SurfacePtr TTF_RenderUNICODE_SolidPtr(TTF_Font font, [NativeTypeName("const Uint16 *")] ushort* text, SDL_Color fg);

        /// <include file='../Documentation/SDL_ttf.xml' path='doc/member[@name="TTF_RenderUNICODE_Solid(TTF_Font, string, SDL_Color)"]/*'/>
        public static SDL_SurfacePtr TTF_RenderUNICODE_Solid(TTF_Font font, string text, SDL_Color fg)
        {
            fixed (char* textPointer = text ?? throw new ArgumentNullException(nameof(text)))
            {
                return TTF_RenderUNICODE_SolidPtr(font, (ushort*)textPointer, fg);
            }
        }

        /// <include file='../Documentation/SDL_ttf.xml' path='doc/member[@name="TTF_RenderText_Solid_Wrapped"]/*'/>
        [DllImport("SDL2_ttf", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, EntryPoint = "TTF_RenderText_Solid_Wrapped")]
        public static extern SDL_SurfacePtr TTF_RenderText_Solid_WrappedPtr(TTF_Font font, [NativeTypeName("const char *")] byte* text, SDL_Color fg, [NativeTypeName("Uint32")] uint wrapLength);

        /// <include file='../Documentation/SDL_ttf.xml' path='doc/member[@name="TTF_RenderText_Solid_Wrapped(TTF_Font, string, SDL_Color, uint)"]/*'/>
        public static SDL_SurfacePtr TTF_RenderText_Solid_Wrapped(TTF_Font font, string text, SDL_Color fg, uint wrapLength)
        {
            using var textText = new NativeText(text ?? throw new ArgumentNullException(nameof(text)), stackalloc byte[NativeText.StackSize], latin1: true);
            fixed (byte* textPointer = textText)
            {
                return TTF_RenderText_Solid_WrappedPtr(font, textPointer, fg, wrapLength);
            }
        }

        /// <include file='../Documentation/SDL_ttf.xml' path='doc/member[@name="TTF_RenderUTF8_Solid_Wrapped"]/*'/>
        [DllImport("SDL2_ttf", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, EntryPoint = "TTF_RenderUTF8_Solid_Wrapped")]
        public static extern SDL_SurfacePtr TTF_RenderUTF8_Solid_WrappedPtr(TTF_Font font, [NativeTypeName("const char *")] byte* text, SDL_Color fg, [NativeTypeName("Uint32")] uint wrapLength);

        /// <include file='../Documentation/SDL_ttf.xml' path='doc/member[@name="TTF_RenderUTF8_Solid_Wrapped(TTF_Font, string, SDL_Color, uint)"]/*'/>
        [System.Runtime.CompilerServices.OverloadResolutionPriority(1)]
        public static SDL_SurfacePtr TTF_RenderUTF8_Solid_Wrapped(TTF_Font font, string text, SDL_Color fg, uint wrapLength)
        {
            using var textText = new NativeText(text ?? throw new ArgumentNullException(nameof(text)), stackalloc byte[NativeText.StackSize]);
            fixed (byte* textPointer = textText)
            {
                return TTF_RenderUTF8_Solid_WrappedPtr(font, textPointer, fg, wrapLength);
            }
        }

        /// <inheritdoc cref="TTF_RenderUTF8_Solid_Wrapped(TTF_Font, string, SDL_Color, uint)"/>
        public static SDL_SurfacePtr TTF_RenderUTF8_Solid_Wrapped(TTF_Font font, ReadOnlySpan<byte> text, SDL_Color fg, uint wrapLength)
        {
            using var textText = new NativeText(text, stackalloc byte[NativeText.StackSize]);
            fixed (byte* textPointer = textText)
            {
                return TTF_RenderUTF8_Solid_WrappedPtr(font, textPointer, fg, wrapLength);
            }
        }

        /// <include file='../Documentation/SDL_ttf.xml' path='doc/member[@name="TTF_RenderUNICODE_Solid_Wrapped"]/*'/>
        [DllImport("SDL2_ttf", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, EntryPoint = "TTF_RenderUNICODE_Solid_Wrapped")]
        public static extern SDL_SurfacePtr TTF_RenderUNICODE_Solid_WrappedPtr(TTF_Font font, [NativeTypeName("const Uint16 *")] ushort* text, SDL_Color fg, [NativeTypeName("Uint32")] uint wrapLength);

        /// <include file='../Documentation/SDL_ttf.xml' path='doc/member[@name="TTF_RenderUNICODE_Solid_Wrapped(TTF_Font, string, SDL_Color, uint)"]/*'/>
        public static SDL_SurfacePtr TTF_RenderUNICODE_Solid_Wrapped(TTF_Font font, string text, SDL_Color fg, uint wrapLength)
        {
            fixed (char* textPointer = text ?? throw new ArgumentNullException(nameof(text)))
            {
                return TTF_RenderUNICODE_Solid_WrappedPtr(font, (ushort*)textPointer, fg, wrapLength);
            }
        }

        /// <include file='../Documentation/SDL_ttf.xml' path='doc/member[@name="TTF_RenderGlyph_Solid"]/*'/>
        [DllImport("SDL2_ttf", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_SurfacePtr TTF_RenderGlyph_Solid(TTF_Font font, [NativeTypeName("Uint16")] ushort ch, SDL_Color fg);

        /// <include file='../Documentation/SDL_ttf.xml' path='doc/member[@name="TTF_RenderGlyph32_Solid"]/*'/>
        [DllImport("SDL2_ttf", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_SurfacePtr TTF_RenderGlyph32_Solid(TTF_Font font, [NativeTypeName("Uint32")] uint ch, SDL_Color fg);

        /// <include file='../Documentation/SDL_ttf.xml' path='doc/member[@name="TTF_RenderText_Shaded"]/*'/>
        [DllImport("SDL2_ttf", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, EntryPoint = "TTF_RenderText_Shaded")]
        public static extern SDL_SurfacePtr TTF_RenderText_ShadedPtr(TTF_Font font, [NativeTypeName("const char *")] byte* text, SDL_Color fg, SDL_Color bg);

        /// <include file='../Documentation/SDL_ttf.xml' path='doc/member[@name="TTF_RenderText_Shaded(TTF_Font, string, SDL_Color, SDL_Color)"]/*'/>
        public static SDL_SurfacePtr TTF_RenderText_Shaded(TTF_Font font, string text, SDL_Color fg, SDL_Color bg)
        {
            using var textText = new NativeText(text ?? throw new ArgumentNullException(nameof(text)), stackalloc byte[NativeText.StackSize], latin1: true);
            fixed (byte* textPointer = textText)
            {
                return TTF_RenderText_ShadedPtr(font, textPointer, fg, bg);
            }
        }

        /// <include file='../Documentation/SDL_ttf.xml' path='doc/member[@name="TTF_RenderUTF8_Shaded"]/*'/>
        [DllImport("SDL2_ttf", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, EntryPoint = "TTF_RenderUTF8_Shaded")]
        public static extern SDL_SurfacePtr TTF_RenderUTF8_ShadedPtr(TTF_Font font, [NativeTypeName("const char *")] byte* text, SDL_Color fg, SDL_Color bg);

        /// <include file='../Documentation/SDL_ttf.xml' path='doc/member[@name="TTF_RenderUTF8_Shaded(TTF_Font, string, SDL_Color, SDL_Color)"]/*'/>
        [System.Runtime.CompilerServices.OverloadResolutionPriority(1)]
        public static SDL_SurfacePtr TTF_RenderUTF8_Shaded(TTF_Font font, string text, SDL_Color fg, SDL_Color bg)
        {
            using var textText = new NativeText(text ?? throw new ArgumentNullException(nameof(text)), stackalloc byte[NativeText.StackSize]);
            fixed (byte* textPointer = textText)
            {
                return TTF_RenderUTF8_ShadedPtr(font, textPointer, fg, bg);
            }
        }

        /// <inheritdoc cref="TTF_RenderUTF8_Shaded(TTF_Font, string, SDL_Color, SDL_Color)"/>
        public static SDL_SurfacePtr TTF_RenderUTF8_Shaded(TTF_Font font, ReadOnlySpan<byte> text, SDL_Color fg, SDL_Color bg)
        {
            using var textText = new NativeText(text, stackalloc byte[NativeText.StackSize]);
            fixed (byte* textPointer = textText)
            {
                return TTF_RenderUTF8_ShadedPtr(font, textPointer, fg, bg);
            }
        }

        /// <include file='../Documentation/SDL_ttf.xml' path='doc/member[@name="TTF_RenderUNICODE_Shaded"]/*'/>
        [DllImport("SDL2_ttf", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, EntryPoint = "TTF_RenderUNICODE_Shaded")]
        public static extern SDL_SurfacePtr TTF_RenderUNICODE_ShadedPtr(TTF_Font font, [NativeTypeName("const Uint16 *")] ushort* text, SDL_Color fg, SDL_Color bg);

        /// <include file='../Documentation/SDL_ttf.xml' path='doc/member[@name="TTF_RenderUNICODE_Shaded(TTF_Font, string, SDL_Color, SDL_Color)"]/*'/>
        public static SDL_SurfacePtr TTF_RenderUNICODE_Shaded(TTF_Font font, string text, SDL_Color fg, SDL_Color bg)
        {
            fixed (char* textPointer = text ?? throw new ArgumentNullException(nameof(text)))
            {
                return TTF_RenderUNICODE_ShadedPtr(font, (ushort*)textPointer, fg, bg);
            }
        }

        /// <include file='../Documentation/SDL_ttf.xml' path='doc/member[@name="TTF_RenderText_Shaded_Wrapped"]/*'/>
        [DllImport("SDL2_ttf", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, EntryPoint = "TTF_RenderText_Shaded_Wrapped")]
        public static extern SDL_SurfacePtr TTF_RenderText_Shaded_WrappedPtr(TTF_Font font, [NativeTypeName("const char *")] byte* text, SDL_Color fg, SDL_Color bg, [NativeTypeName("Uint32")] uint wrapLength);

        /// <include file='../Documentation/SDL_ttf.xml' path='doc/member[@name="TTF_RenderText_Shaded_Wrapped(TTF_Font, string, SDL_Color, SDL_Color, uint)"]/*'/>
        public static SDL_SurfacePtr TTF_RenderText_Shaded_Wrapped(TTF_Font font, string text, SDL_Color fg, SDL_Color bg, uint wrapLength)
        {
            using var textText = new NativeText(text ?? throw new ArgumentNullException(nameof(text)), stackalloc byte[NativeText.StackSize], latin1: true);
            fixed (byte* textPointer = textText)
            {
                return TTF_RenderText_Shaded_WrappedPtr(font, textPointer, fg, bg, wrapLength);
            }
        }

        /// <include file='../Documentation/SDL_ttf.xml' path='doc/member[@name="TTF_RenderUTF8_Shaded_Wrapped"]/*'/>
        [DllImport("SDL2_ttf", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, EntryPoint = "TTF_RenderUTF8_Shaded_Wrapped")]
        public static extern SDL_SurfacePtr TTF_RenderUTF8_Shaded_WrappedPtr(TTF_Font font, [NativeTypeName("const char *")] byte* text, SDL_Color fg, SDL_Color bg, [NativeTypeName("Uint32")] uint wrapLength);

        /// <include file='../Documentation/SDL_ttf.xml' path='doc/member[@name="TTF_RenderUTF8_Shaded_Wrapped(TTF_Font, string, SDL_Color, SDL_Color, uint)"]/*'/>
        [System.Runtime.CompilerServices.OverloadResolutionPriority(1)]
        public static SDL_SurfacePtr TTF_RenderUTF8_Shaded_Wrapped(TTF_Font font, string text, SDL_Color fg, SDL_Color bg, uint wrapLength)
        {
            using var textText = new NativeText(text ?? throw new ArgumentNullException(nameof(text)), stackalloc byte[NativeText.StackSize]);
            fixed (byte* textPointer = textText)
            {
                return TTF_RenderUTF8_Shaded_WrappedPtr(font, textPointer, fg, bg, wrapLength);
            }
        }

        /// <inheritdoc cref="TTF_RenderUTF8_Shaded_Wrapped(TTF_Font, string, SDL_Color, SDL_Color, uint)"/>
        public static SDL_SurfacePtr TTF_RenderUTF8_Shaded_Wrapped(TTF_Font font, ReadOnlySpan<byte> text, SDL_Color fg, SDL_Color bg, uint wrapLength)
        {
            using var textText = new NativeText(text, stackalloc byte[NativeText.StackSize]);
            fixed (byte* textPointer = textText)
            {
                return TTF_RenderUTF8_Shaded_WrappedPtr(font, textPointer, fg, bg, wrapLength);
            }
        }

        /// <include file='../Documentation/SDL_ttf.xml' path='doc/member[@name="TTF_RenderUNICODE_Shaded_Wrapped"]/*'/>
        [DllImport("SDL2_ttf", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, EntryPoint = "TTF_RenderUNICODE_Shaded_Wrapped")]
        public static extern SDL_SurfacePtr TTF_RenderUNICODE_Shaded_WrappedPtr(TTF_Font font, [NativeTypeName("const Uint16 *")] ushort* text, SDL_Color fg, SDL_Color bg, [NativeTypeName("Uint32")] uint wrapLength);

        /// <include file='../Documentation/SDL_ttf.xml' path='doc/member[@name="TTF_RenderUNICODE_Shaded_Wrapped(TTF_Font, string, SDL_Color, SDL_Color, uint)"]/*'/>
        public static SDL_SurfacePtr TTF_RenderUNICODE_Shaded_Wrapped(TTF_Font font, string text, SDL_Color fg, SDL_Color bg, uint wrapLength)
        {
            fixed (char* textPointer = text ?? throw new ArgumentNullException(nameof(text)))
            {
                return TTF_RenderUNICODE_Shaded_WrappedPtr(font, (ushort*)textPointer, fg, bg, wrapLength);
            }
        }

        /// <include file='../Documentation/SDL_ttf.xml' path='doc/member[@name="TTF_RenderGlyph_Shaded"]/*'/>
        [DllImport("SDL2_ttf", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_SurfacePtr TTF_RenderGlyph_Shaded(TTF_Font font, [NativeTypeName("Uint16")] ushort ch, SDL_Color fg, SDL_Color bg);

        /// <include file='../Documentation/SDL_ttf.xml' path='doc/member[@name="TTF_RenderGlyph32_Shaded"]/*'/>
        [DllImport("SDL2_ttf", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_SurfacePtr TTF_RenderGlyph32_Shaded(TTF_Font font, [NativeTypeName("Uint32")] uint ch, SDL_Color fg, SDL_Color bg);

        /// <include file='../Documentation/SDL_ttf.xml' path='doc/member[@name="TTF_RenderText_Blended"]/*'/>
        [DllImport("SDL2_ttf", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, EntryPoint = "TTF_RenderText_Blended")]
        public static extern SDL_SurfacePtr TTF_RenderText_BlendedPtr(TTF_Font font, [NativeTypeName("const char *")] byte* text, SDL_Color fg);

        /// <include file='../Documentation/SDL_ttf.xml' path='doc/member[@name="TTF_RenderText_Blended(TTF_Font, string, SDL_Color)"]/*'/>
        public static SDL_SurfacePtr TTF_RenderText_Blended(TTF_Font font, string text, SDL_Color fg)
        {
            using var textText = new NativeText(text ?? throw new ArgumentNullException(nameof(text)), stackalloc byte[NativeText.StackSize], latin1: true);
            fixed (byte* textPointer = textText)
            {
                return TTF_RenderText_BlendedPtr(font, textPointer, fg);
            }
        }

        /// <include file='../Documentation/SDL_ttf.xml' path='doc/member[@name="TTF_RenderUTF8_Blended"]/*'/>
        [DllImport("SDL2_ttf", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, EntryPoint = "TTF_RenderUTF8_Blended")]
        public static extern SDL_SurfacePtr TTF_RenderUTF8_BlendedPtr(TTF_Font font, [NativeTypeName("const char *")] byte* text, SDL_Color fg);

        /// <include file='../Documentation/SDL_ttf.xml' path='doc/member[@name="TTF_RenderUTF8_Blended(TTF_Font, string, SDL_Color)"]/*'/>
        [System.Runtime.CompilerServices.OverloadResolutionPriority(1)]
        public static SDL_SurfacePtr TTF_RenderUTF8_Blended(TTF_Font font, string text, SDL_Color fg)
        {
            using var textText = new NativeText(text ?? throw new ArgumentNullException(nameof(text)), stackalloc byte[NativeText.StackSize]);
            fixed (byte* textPointer = textText)
            {
                return TTF_RenderUTF8_BlendedPtr(font, textPointer, fg);
            }
        }

        /// <inheritdoc cref="TTF_RenderUTF8_Blended(TTF_Font, string, SDL_Color)"/>
        public static SDL_SurfacePtr TTF_RenderUTF8_Blended(TTF_Font font, ReadOnlySpan<byte> text, SDL_Color fg)
        {
            using var textText = new NativeText(text, stackalloc byte[NativeText.StackSize]);
            fixed (byte* textPointer = textText)
            {
                return TTF_RenderUTF8_BlendedPtr(font, textPointer, fg);
            }
        }

        /// <include file='../Documentation/SDL_ttf.xml' path='doc/member[@name="TTF_RenderUNICODE_Blended"]/*'/>
        [DllImport("SDL2_ttf", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, EntryPoint = "TTF_RenderUNICODE_Blended")]
        public static extern SDL_SurfacePtr TTF_RenderUNICODE_BlendedPtr(TTF_Font font, [NativeTypeName("const Uint16 *")] ushort* text, SDL_Color fg);

        /// <include file='../Documentation/SDL_ttf.xml' path='doc/member[@name="TTF_RenderUNICODE_Blended(TTF_Font, string, SDL_Color)"]/*'/>
        public static SDL_SurfacePtr TTF_RenderUNICODE_Blended(TTF_Font font, string text, SDL_Color fg)
        {
            fixed (char* textPointer = text ?? throw new ArgumentNullException(nameof(text)))
            {
                return TTF_RenderUNICODE_BlendedPtr(font, (ushort*)textPointer, fg);
            }
        }

        /// <include file='../Documentation/SDL_ttf.xml' path='doc/member[@name="TTF_RenderText_Blended_Wrapped"]/*'/>
        [DllImport("SDL2_ttf", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, EntryPoint = "TTF_RenderText_Blended_Wrapped")]
        public static extern SDL_SurfacePtr TTF_RenderText_Blended_WrappedPtr(TTF_Font font, [NativeTypeName("const char *")] byte* text, SDL_Color fg, [NativeTypeName("Uint32")] uint wrapLength);

        /// <include file='../Documentation/SDL_ttf.xml' path='doc/member[@name="TTF_RenderText_Blended_Wrapped(TTF_Font, string, SDL_Color, uint)"]/*'/>
        public static SDL_SurfacePtr TTF_RenderText_Blended_Wrapped(TTF_Font font, string text, SDL_Color fg, uint wrapLength)
        {
            using var textText = new NativeText(text ?? throw new ArgumentNullException(nameof(text)), stackalloc byte[NativeText.StackSize], latin1: true);
            fixed (byte* textPointer = textText)
            {
                return TTF_RenderText_Blended_WrappedPtr(font, textPointer, fg, wrapLength);
            }
        }

        /// <include file='../Documentation/SDL_ttf.xml' path='doc/member[@name="TTF_RenderUTF8_Blended_Wrapped"]/*'/>
        [DllImport("SDL2_ttf", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, EntryPoint = "TTF_RenderUTF8_Blended_Wrapped")]
        public static extern SDL_SurfacePtr TTF_RenderUTF8_Blended_WrappedPtr(TTF_Font font, [NativeTypeName("const char *")] byte* text, SDL_Color fg, [NativeTypeName("Uint32")] uint wrapLength);

        /// <include file='../Documentation/SDL_ttf.xml' path='doc/member[@name="TTF_RenderUTF8_Blended_Wrapped(TTF_Font, string, SDL_Color, uint)"]/*'/>
        [System.Runtime.CompilerServices.OverloadResolutionPriority(1)]
        public static SDL_SurfacePtr TTF_RenderUTF8_Blended_Wrapped(TTF_Font font, string text, SDL_Color fg, uint wrapLength)
        {
            using var textText = new NativeText(text ?? throw new ArgumentNullException(nameof(text)), stackalloc byte[NativeText.StackSize]);
            fixed (byte* textPointer = textText)
            {
                return TTF_RenderUTF8_Blended_WrappedPtr(font, textPointer, fg, wrapLength);
            }
        }

        /// <inheritdoc cref="TTF_RenderUTF8_Blended_Wrapped(TTF_Font, string, SDL_Color, uint)"/>
        public static SDL_SurfacePtr TTF_RenderUTF8_Blended_Wrapped(TTF_Font font, ReadOnlySpan<byte> text, SDL_Color fg, uint wrapLength)
        {
            using var textText = new NativeText(text, stackalloc byte[NativeText.StackSize]);
            fixed (byte* textPointer = textText)
            {
                return TTF_RenderUTF8_Blended_WrappedPtr(font, textPointer, fg, wrapLength);
            }
        }

        /// <include file='../Documentation/SDL_ttf.xml' path='doc/member[@name="TTF_RenderUNICODE_Blended_Wrapped"]/*'/>
        [DllImport("SDL2_ttf", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, EntryPoint = "TTF_RenderUNICODE_Blended_Wrapped")]
        public static extern SDL_SurfacePtr TTF_RenderUNICODE_Blended_WrappedPtr(TTF_Font font, [NativeTypeName("const Uint16 *")] ushort* text, SDL_Color fg, [NativeTypeName("Uint32")] uint wrapLength);

        /// <include file='../Documentation/SDL_ttf.xml' path='doc/member[@name="TTF_RenderUNICODE_Blended_Wrapped(TTF_Font, string, SDL_Color, uint)"]/*'/>
        public static SDL_SurfacePtr TTF_RenderUNICODE_Blended_Wrapped(TTF_Font font, string text, SDL_Color fg, uint wrapLength)
        {
            fixed (char* textPointer = text ?? throw new ArgumentNullException(nameof(text)))
            {
                return TTF_RenderUNICODE_Blended_WrappedPtr(font, (ushort*)textPointer, fg, wrapLength);
            }
        }

        /// <include file='../Documentation/SDL_ttf.xml' path='doc/member[@name="TTF_RenderGlyph_Blended"]/*'/>
        [DllImport("SDL2_ttf", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_SurfacePtr TTF_RenderGlyph_Blended(TTF_Font font, [NativeTypeName("Uint16")] ushort ch, SDL_Color fg);

        /// <include file='../Documentation/SDL_ttf.xml' path='doc/member[@name="TTF_RenderGlyph32_Blended"]/*'/>
        [DllImport("SDL2_ttf", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_SurfacePtr TTF_RenderGlyph32_Blended(TTF_Font font, [NativeTypeName("Uint32")] uint ch, SDL_Color fg);

        /// <include file='../Documentation/SDL_ttf.xml' path='doc/member[@name="TTF_RenderText_LCD"]/*'/>
        [DllImport("SDL2_ttf", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, EntryPoint = "TTF_RenderText_LCD")]
        public static extern SDL_SurfacePtr TTF_RenderText_LCDPtr(TTF_Font font, [NativeTypeName("const char *")] byte* text, SDL_Color fg, SDL_Color bg);

        /// <include file='../Documentation/SDL_ttf.xml' path='doc/member[@name="TTF_RenderText_LCD(TTF_Font, string, SDL_Color, SDL_Color)"]/*'/>
        public static SDL_SurfacePtr TTF_RenderText_LCD(TTF_Font font, string text, SDL_Color fg, SDL_Color bg)
        {
            using var textText = new NativeText(text ?? throw new ArgumentNullException(nameof(text)), stackalloc byte[NativeText.StackSize], latin1: true);
            fixed (byte* textPointer = textText)
            {
                return TTF_RenderText_LCDPtr(font, textPointer, fg, bg);
            }
        }

        /// <include file='../Documentation/SDL_ttf.xml' path='doc/member[@name="TTF_RenderUTF8_LCD"]/*'/>
        [DllImport("SDL2_ttf", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, EntryPoint = "TTF_RenderUTF8_LCD")]
        public static extern SDL_SurfacePtr TTF_RenderUTF8_LCDPtr(TTF_Font font, [NativeTypeName("const char *")] byte* text, SDL_Color fg, SDL_Color bg);

        /// <include file='../Documentation/SDL_ttf.xml' path='doc/member[@name="TTF_RenderUTF8_LCD(TTF_Font, string, SDL_Color, SDL_Color)"]/*'/>
        [System.Runtime.CompilerServices.OverloadResolutionPriority(1)]
        public static SDL_SurfacePtr TTF_RenderUTF8_LCD(TTF_Font font, string text, SDL_Color fg, SDL_Color bg)
        {
            using var textText = new NativeText(text ?? throw new ArgumentNullException(nameof(text)), stackalloc byte[NativeText.StackSize]);
            fixed (byte* textPointer = textText)
            {
                return TTF_RenderUTF8_LCDPtr(font, textPointer, fg, bg);
            }
        }

        /// <inheritdoc cref="TTF_RenderUTF8_LCD(TTF_Font, string, SDL_Color, SDL_Color)"/>
        public static SDL_SurfacePtr TTF_RenderUTF8_LCD(TTF_Font font, ReadOnlySpan<byte> text, SDL_Color fg, SDL_Color bg)
        {
            using var textText = new NativeText(text, stackalloc byte[NativeText.StackSize]);
            fixed (byte* textPointer = textText)
            {
                return TTF_RenderUTF8_LCDPtr(font, textPointer, fg, bg);
            }
        }

        /// <include file='../Documentation/SDL_ttf.xml' path='doc/member[@name="TTF_RenderUNICODE_LCD"]/*'/>
        [DllImport("SDL2_ttf", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, EntryPoint = "TTF_RenderUNICODE_LCD")]
        public static extern SDL_SurfacePtr TTF_RenderUNICODE_LCDPtr(TTF_Font font, [NativeTypeName("const Uint16 *")] ushort* text, SDL_Color fg, SDL_Color bg);

        /// <include file='../Documentation/SDL_ttf.xml' path='doc/member[@name="TTF_RenderUNICODE_LCD(TTF_Font, string, SDL_Color, SDL_Color)"]/*'/>
        public static SDL_SurfacePtr TTF_RenderUNICODE_LCD(TTF_Font font, string text, SDL_Color fg, SDL_Color bg)
        {
            fixed (char* textPointer = text ?? throw new ArgumentNullException(nameof(text)))
            {
                return TTF_RenderUNICODE_LCDPtr(font, (ushort*)textPointer, fg, bg);
            }
        }

        /// <include file='../Documentation/SDL_ttf.xml' path='doc/member[@name="TTF_RenderText_LCD_Wrapped"]/*'/>
        [DllImport("SDL2_ttf", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, EntryPoint = "TTF_RenderText_LCD_Wrapped")]
        public static extern SDL_SurfacePtr TTF_RenderText_LCD_WrappedPtr(TTF_Font font, [NativeTypeName("const char *")] byte* text, SDL_Color fg, SDL_Color bg, [NativeTypeName("Uint32")] uint wrapLength);

        /// <include file='../Documentation/SDL_ttf.xml' path='doc/member[@name="TTF_RenderText_LCD_Wrapped(TTF_Font, string, SDL_Color, SDL_Color, uint)"]/*'/>
        public static SDL_SurfacePtr TTF_RenderText_LCD_Wrapped(TTF_Font font, string text, SDL_Color fg, SDL_Color bg, uint wrapLength)
        {
            using var textText = new NativeText(text ?? throw new ArgumentNullException(nameof(text)), stackalloc byte[NativeText.StackSize], latin1: true);
            fixed (byte* textPointer = textText)
            {
                return TTF_RenderText_LCD_WrappedPtr(font, textPointer, fg, bg, wrapLength);
            }
        }

        /// <include file='../Documentation/SDL_ttf.xml' path='doc/member[@name="TTF_RenderUTF8_LCD_Wrapped"]/*'/>
        [DllImport("SDL2_ttf", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, EntryPoint = "TTF_RenderUTF8_LCD_Wrapped")]
        public static extern SDL_SurfacePtr TTF_RenderUTF8_LCD_WrappedPtr(TTF_Font font, [NativeTypeName("const char *")] byte* text, SDL_Color fg, SDL_Color bg, [NativeTypeName("Uint32")] uint wrapLength);

        /// <include file='../Documentation/SDL_ttf.xml' path='doc/member[@name="TTF_RenderUTF8_LCD_Wrapped(TTF_Font, string, SDL_Color, SDL_Color, uint)"]/*'/>
        [System.Runtime.CompilerServices.OverloadResolutionPriority(1)]
        public static SDL_SurfacePtr TTF_RenderUTF8_LCD_Wrapped(TTF_Font font, string text, SDL_Color fg, SDL_Color bg, uint wrapLength)
        {
            using var textText = new NativeText(text ?? throw new ArgumentNullException(nameof(text)), stackalloc byte[NativeText.StackSize]);
            fixed (byte* textPointer = textText)
            {
                return TTF_RenderUTF8_LCD_WrappedPtr(font, textPointer, fg, bg, wrapLength);
            }
        }

        /// <inheritdoc cref="TTF_RenderUTF8_LCD_Wrapped(TTF_Font, string, SDL_Color, SDL_Color, uint)"/>
        public static SDL_SurfacePtr TTF_RenderUTF8_LCD_Wrapped(TTF_Font font, ReadOnlySpan<byte> text, SDL_Color fg, SDL_Color bg, uint wrapLength)
        {
            using var textText = new NativeText(text, stackalloc byte[NativeText.StackSize]);
            fixed (byte* textPointer = textText)
            {
                return TTF_RenderUTF8_LCD_WrappedPtr(font, textPointer, fg, bg, wrapLength);
            }
        }

        /// <include file='../Documentation/SDL_ttf.xml' path='doc/member[@name="TTF_RenderUNICODE_LCD_Wrapped"]/*'/>
        [DllImport("SDL2_ttf", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, EntryPoint = "TTF_RenderUNICODE_LCD_Wrapped")]
        public static extern SDL_SurfacePtr TTF_RenderUNICODE_LCD_WrappedPtr(TTF_Font font, [NativeTypeName("const Uint16 *")] ushort* text, SDL_Color fg, SDL_Color bg, [NativeTypeName("Uint32")] uint wrapLength);

        /// <include file='../Documentation/SDL_ttf.xml' path='doc/member[@name="TTF_RenderUNICODE_LCD_Wrapped(TTF_Font, string, SDL_Color, SDL_Color, uint)"]/*'/>
        public static SDL_SurfacePtr TTF_RenderUNICODE_LCD_Wrapped(TTF_Font font, string text, SDL_Color fg, SDL_Color bg, uint wrapLength)
        {
            fixed (char* textPointer = text ?? throw new ArgumentNullException(nameof(text)))
            {
                return TTF_RenderUNICODE_LCD_WrappedPtr(font, (ushort*)textPointer, fg, bg, wrapLength);
            }
        }

        /// <include file='../Documentation/SDL_ttf.xml' path='doc/member[@name="TTF_RenderGlyph_LCD"]/*'/>
        [DllImport("SDL2_ttf", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_SurfacePtr TTF_RenderGlyph_LCD(TTF_Font font, [NativeTypeName("Uint16")] ushort ch, SDL_Color fg, SDL_Color bg);

        /// <include file='../Documentation/SDL_ttf.xml' path='doc/member[@name="TTF_RenderGlyph32_LCD"]/*'/>
        [DllImport("SDL2_ttf", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_SurfacePtr TTF_RenderGlyph32_LCD(TTF_Font font, [NativeTypeName("Uint32")] uint ch, SDL_Color fg, SDL_Color bg);

        /// <include file='../Documentation/SDL_ttf.xml' path='doc/member[@name="TTF_CloseFont"]/*'/>
        [DllImport("SDL2_ttf", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void TTF_CloseFont(TTF_Font font);

        /// <include file='../Documentation/SDL_ttf.xml' path='doc/member[@name="TTF_Quit"]/*'/>
        [DllImport("SDL2_ttf", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void TTF_Quit();

        /// <include file='../Documentation/SDL_ttf.xml' path='doc/member[@name="TTF_WasInit"]/*'/>
        [DllImport("SDL2_ttf", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int TTF_WasInit();

        /// <include file='../Documentation/SDL_ttf.xml' path='doc/member[@name="TTF_GetFontKerningSizeGlyphs"]/*'/>
        [DllImport("SDL2_ttf", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int TTF_GetFontKerningSizeGlyphs(TTF_Font font, [NativeTypeName("Uint16")] ushort previous_ch, [NativeTypeName("Uint16")] ushort ch);

        /// <include file='../Documentation/SDL_ttf.xml' path='doc/member[@name="TTF_GetFontKerningSizeGlyphs32"]/*'/>
        [DllImport("SDL2_ttf", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int TTF_GetFontKerningSizeGlyphs32(TTF_Font font, [NativeTypeName("Uint32")] uint previous_ch, [NativeTypeName("Uint32")] uint ch);

        /// <include file='../Documentation/SDL_ttf.xml' path='doc/member[@name="TTF_SetFontSDF"]/*'/>
        [DllImport("SDL2_ttf", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int TTF_SetFontSDF(TTF_Font font, SDL_bool on_off);

        /// <include file='../Documentation/SDL_ttf.xml' path='doc/member[@name="TTF_GetFontSDF"]/*'/>
        [DllImport("SDL2_ttf", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_bool TTF_GetFontSDF([NativeTypeName("const TTF_Font *")] TTF_Font font);

        /// <include file='../Documentation/SDL_ttf.xml' path='doc/member[@name="TTF_SetFontDirection"]/*'/>
        [DllImport("SDL2_ttf", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int TTF_SetFontDirection(TTF_Font font, TTF_Direction direction);

        /// <include file='../Documentation/SDL_ttf.xml' path='doc/member[@name="TTF_SetFontScriptName"]/*'/>
        [DllImport("SDL2_ttf", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, EntryPoint = "TTF_SetFontScriptName")]
        public static extern int TTF_SetFontScriptNamePtr(TTF_Font font, [NativeTypeName("const char *")] byte* script);

        /// <include file='../Documentation/SDL_ttf.xml' path='doc/member[@name="TTF_SetFontScriptName(TTF_Font, string)"]/*'/>
        [System.Runtime.CompilerServices.OverloadResolutionPriority(1)]
        public static int TTF_SetFontScriptName(TTF_Font font, string script)
        {
            using var scriptText = new NativeText(script ?? throw new ArgumentNullException(nameof(script)), stackalloc byte[NativeText.StackSize]);
            fixed (byte* scriptPointer = scriptText)
            {
                return TTF_SetFontScriptNamePtr(font, scriptPointer);
            }
        }

        /// <inheritdoc cref="TTF_SetFontScriptName(TTF_Font, string)"/>
        public static int TTF_SetFontScriptName(TTF_Font font, ReadOnlySpan<byte> script)
        {
            using var scriptText = new NativeText(script, stackalloc byte[NativeText.StackSize]);
            fixed (byte* scriptPointer = scriptText)
            {
                return TTF_SetFontScriptNamePtr(font, scriptPointer);
            }
        }

        /// <include file='../Documentation/SDL_ttf.xml' path='doc/member[@name="SDL_TTF_MAJOR_VERSION"]/*'/>
        [NativeTypeName("#define SDL_TTF_MAJOR_VERSION 2")]
        public const int SDL_TTF_MAJOR_VERSION = 2;

        [NativeTypeName("#define SDL_TTF_MINOR_VERSION 24")]
        public const int SDL_TTF_MINOR_VERSION = 24;

        [NativeTypeName("#define SDL_TTF_PATCHLEVEL 0")]
        public const int SDL_TTF_PATCHLEVEL = 0;

        /// <include file='../Documentation/SDL_ttf.xml' path='doc/member[@name="TTF_MAJOR_VERSION"]/*'/>
        [NativeTypeName("#define TTF_MAJOR_VERSION SDL_TTF_MAJOR_VERSION")]
        public const int TTF_MAJOR_VERSION = 2;

        [NativeTypeName("#define TTF_MINOR_VERSION SDL_TTF_MINOR_VERSION")]
        public const int TTF_MINOR_VERSION = 24;

        [NativeTypeName("#define TTF_PATCHLEVEL SDL_TTF_PATCHLEVEL")]
        public const int TTF_PATCHLEVEL = 0;

        /// <include file='../Documentation/SDL_ttf.xml' path='doc/member[@name="SDL_TTF_COMPILEDVERSION"]/*'/>
        [NativeTypeName("#define SDL_TTF_COMPILEDVERSION SDL_VERSIONNUM(SDL_TTF_MAJOR_VERSION, SDL_TTF_MINOR_VERSION, SDL_TTF_PATCHLEVEL)")]
        public const int SDL_TTF_COMPILEDVERSION = ((2) * 1000 + (24) * 100 + (0));

        /// <include file='../Documentation/SDL_ttf.xml' path='doc/member[@name="UNICODE_BOM_NATIVE"]/*'/>
        [NativeTypeName("#define UNICODE_BOM_NATIVE 0xFEFF")]
        public const int UNICODE_BOM_NATIVE = 0xFEFF;

        [NativeTypeName("#define UNICODE_BOM_SWAPPED 0xFFFE")]
        public const int UNICODE_BOM_SWAPPED = 0xFFFE;

        /// <include file='../Documentation/SDL_ttf.xml' path='doc/member[@name="TTF_STYLE_NORMAL"]/*'/>
        [NativeTypeName("#define TTF_STYLE_NORMAL 0x00")]
        public const TTF_FontStyleFlags TTF_STYLE_NORMAL = TTF_FontStyleFlags.TTF_STYLE_NORMAL;

        [NativeTypeName("#define TTF_STYLE_BOLD 0x01")]
        public const TTF_FontStyleFlags TTF_STYLE_BOLD = TTF_FontStyleFlags.TTF_STYLE_BOLD;

        [NativeTypeName("#define TTF_STYLE_ITALIC 0x02")]
        public const TTF_FontStyleFlags TTF_STYLE_ITALIC = TTF_FontStyleFlags.TTF_STYLE_ITALIC;

        [NativeTypeName("#define TTF_STYLE_UNDERLINE 0x04")]
        public const TTF_FontStyleFlags TTF_STYLE_UNDERLINE = TTF_FontStyleFlags.TTF_STYLE_UNDERLINE;

        [NativeTypeName("#define TTF_STYLE_STRIKETHROUGH 0x08")]
        public const TTF_FontStyleFlags TTF_STYLE_STRIKETHROUGH = TTF_FontStyleFlags.TTF_STYLE_STRIKETHROUGH;

        /// <include file='../Documentation/SDL_ttf.xml' path='doc/member[@name="TTF_HINTING_NORMAL"]/*'/>
        [NativeTypeName("#define TTF_HINTING_NORMAL 0")]
        public const TTF_HintingFlags TTF_HINTING_NORMAL = TTF_HintingFlags.TTF_HINTING_NORMAL;

        [NativeTypeName("#define TTF_HINTING_LIGHT 1")]
        public const TTF_HintingFlags TTF_HINTING_LIGHT = TTF_HintingFlags.TTF_HINTING_LIGHT;

        [NativeTypeName("#define TTF_HINTING_MONO 2")]
        public const TTF_HintingFlags TTF_HINTING_MONO = TTF_HintingFlags.TTF_HINTING_MONO;

        [NativeTypeName("#define TTF_HINTING_NONE 3")]
        public const TTF_HintingFlags TTF_HINTING_NONE = TTF_HintingFlags.TTF_HINTING_NONE;

        [NativeTypeName("#define TTF_HINTING_LIGHT_SUBPIXEL 4")]
        public const TTF_HintingFlags TTF_HINTING_LIGHT_SUBPIXEL = TTF_HintingFlags.TTF_HINTING_LIGHT_SUBPIXEL;

        /// <include file='../Documentation/SDL_ttf.xml' path='doc/member[@name="TTF_WRAPPED_ALIGN_LEFT"]/*'/>
        [NativeTypeName("#define TTF_WRAPPED_ALIGN_LEFT 0")]
        public const TTF_HorizontalAlignment TTF_WRAPPED_ALIGN_LEFT = TTF_HorizontalAlignment.TTF_WRAPPED_ALIGN_LEFT;

        [NativeTypeName("#define TTF_WRAPPED_ALIGN_CENTER 1")]
        public const TTF_HorizontalAlignment TTF_WRAPPED_ALIGN_CENTER = TTF_HorizontalAlignment.TTF_WRAPPED_ALIGN_CENTER;

        [NativeTypeName("#define TTF_WRAPPED_ALIGN_RIGHT 2")]
        public const TTF_HorizontalAlignment TTF_WRAPPED_ALIGN_RIGHT = TTF_HorizontalAlignment.TTF_WRAPPED_ALIGN_RIGHT;
    }
    #nullable restore

    [System.Flags]
    public enum TTF_FontStyleFlags : int
    {
        TTF_STYLE_NORMAL = 0x00,
        TTF_STYLE_BOLD = 0x01,
        TTF_STYLE_ITALIC = 0x02,
        TTF_STYLE_UNDERLINE = 0x04,
        TTF_STYLE_STRIKETHROUGH = 0x08,
    }

    public enum TTF_HintingFlags : int
    {
        TTF_HINTING_NORMAL = 0,
        TTF_HINTING_LIGHT = 1,
        TTF_HINTING_MONO = 2,
        TTF_HINTING_NONE = 3,
        TTF_HINTING_LIGHT_SUBPIXEL = 4,
    }

    public enum TTF_HorizontalAlignment : int
    {
        TTF_WRAPPED_ALIGN_LEFT = 0,
        TTF_WRAPPED_ALIGN_CENTER = 1,
        TTF_WRAPPED_ALIGN_RIGHT = 2,
    }
}
