using System.Runtime.InteropServices;
using System.Runtime.CompilerServices;

namespace Janset.SDL2
{
    #nullable enable
    [StructLayout(LayoutKind.Sequential)]
    public unsafe partial struct SDL_Locale
    {
        /// <include file='../Documentation/SDL_locale.xml' path='doc/member[@name="SDL_Locale.language"]/*'/>
        [NativeTypeName("const char *")]
        public byte* language;

        /// <summary>Copies <c>language</c> into a string. NULL stays <see langword="null"/>.</summary>
        public readonly string? GetLanguage() => language == null ? null : NativeText.Read((nint)language);

        /// <summary>The UTF-8 bytes of <c>language</c> where they are, without a copy. That memory has to stay alive and in its place. NULL has none.</summary>
        public readonly ReadOnlySpan<byte> GetLanguageBytes() => new ReadOnlySpan<byte>(language, NativeText.Length((nint)language));

        /// <include file='../Documentation/SDL_locale.xml' path='doc/member[@name="SDL_Locale.country"]/*'/>
        [NativeTypeName("const char *")]
        public byte* country;

        /// <summary>Copies <c>country</c> into a string. NULL stays <see langword="null"/>.</summary>
        public readonly string? GetCountry() => country == null ? null : NativeText.Read((nint)country);

        /// <summary>The UTF-8 bytes of <c>country</c> where they are, without a copy. That memory has to stay alive and in its place. NULL has none.</summary>
        public readonly ReadOnlySpan<byte> GetCountryBytes() => new ReadOnlySpan<byte>(country, NativeText.Length((nint)country));
    }
    #nullable restore

    public static unsafe partial class SDL
    {
        /// <include file='../Documentation/SDL_locale.xml' path='doc/member[@name="SDL_GetPreferredLocales"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_Locale* SDL_GetPreferredLocales();
    }
}
