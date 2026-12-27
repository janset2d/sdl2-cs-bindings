using System.Runtime.InteropServices;
using System.Runtime.CompilerServices;

namespace Janset.SDL2
{
    public static partial class SDL
    {
        /// <include file='../Documentation/SDL_cpuinfo.xml' path='doc/member[@name="SDL_GetCPUCount"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_GetCPUCount();

        /// <include file='../Documentation/SDL_cpuinfo.xml' path='doc/member[@name="SDL_GetCPUCacheLineSize"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_GetCPUCacheLineSize();

        /// <include file='../Documentation/SDL_cpuinfo.xml' path='doc/member[@name="SDL_HasRDTSC"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_bool SDL_HasRDTSC();

        /// <include file='../Documentation/SDL_cpuinfo.xml' path='doc/member[@name="SDL_HasAltiVec"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_bool SDL_HasAltiVec();

        /// <include file='../Documentation/SDL_cpuinfo.xml' path='doc/member[@name="SDL_HasMMX"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_bool SDL_HasMMX();

        /// <include file='../Documentation/SDL_cpuinfo.xml' path='doc/member[@name="SDL_Has3DNow"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_bool SDL_Has3DNow();

        /// <include file='../Documentation/SDL_cpuinfo.xml' path='doc/member[@name="SDL_HasSSE"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_bool SDL_HasSSE();

        /// <include file='../Documentation/SDL_cpuinfo.xml' path='doc/member[@name="SDL_HasSSE2"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_bool SDL_HasSSE2();

        /// <include file='../Documentation/SDL_cpuinfo.xml' path='doc/member[@name="SDL_HasSSE3"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_bool SDL_HasSSE3();

        /// <include file='../Documentation/SDL_cpuinfo.xml' path='doc/member[@name="SDL_HasSSE41"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_bool SDL_HasSSE41();

        /// <include file='../Documentation/SDL_cpuinfo.xml' path='doc/member[@name="SDL_HasSSE42"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_bool SDL_HasSSE42();

        /// <include file='../Documentation/SDL_cpuinfo.xml' path='doc/member[@name="SDL_HasAVX"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_bool SDL_HasAVX();

        /// <include file='../Documentation/SDL_cpuinfo.xml' path='doc/member[@name="SDL_HasAVX2"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_bool SDL_HasAVX2();

        /// <include file='../Documentation/SDL_cpuinfo.xml' path='doc/member[@name="SDL_HasAVX512F"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_bool SDL_HasAVX512F();

        /// <include file='../Documentation/SDL_cpuinfo.xml' path='doc/member[@name="SDL_HasARMSIMD"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_bool SDL_HasARMSIMD();

        /// <include file='../Documentation/SDL_cpuinfo.xml' path='doc/member[@name="SDL_HasNEON"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_bool SDL_HasNEON();

        /// <include file='../Documentation/SDL_cpuinfo.xml' path='doc/member[@name="SDL_HasLSX"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_bool SDL_HasLSX();

        /// <include file='../Documentation/SDL_cpuinfo.xml' path='doc/member[@name="SDL_HasLASX"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_bool SDL_HasLASX();

        /// <include file='../Documentation/SDL_cpuinfo.xml' path='doc/member[@name="SDL_GetSystemRAM"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_GetSystemRAM();

        /// <include file='../Documentation/SDL_cpuinfo.xml' path='doc/member[@name="SDL_SIMDGetAlignment"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("size_t")]
        public static partial nuint SDL_SIMDGetAlignment();

        /// <include file='../Documentation/SDL_cpuinfo.xml' path='doc/member[@name="SDL_SIMDAlloc"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("void*")]
        public static partial nint SDL_SIMDAlloc([NativeTypeName("const size_t")] nuint len);

        /// <include file='../Documentation/SDL_cpuinfo.xml' path='doc/member[@name="SDL_SIMDRealloc"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("void*")]
        public static partial nint SDL_SIMDRealloc([NativeTypeName("void*")] nint mem, [NativeTypeName("const size_t")] nuint len);

        /// <include file='../Documentation/SDL_cpuinfo.xml' path='doc/member[@name="SDL_SIMDFree"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial void SDL_SIMDFree([NativeTypeName("void*")] nint ptr);

        [NativeTypeName("#define SDL_CACHELINE_SIZE 128")]
        public const int SDL_CACHELINE_SIZE = 128;
    }
}
