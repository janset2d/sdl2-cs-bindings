using System.Runtime.InteropServices;

namespace Janset.SDL2
{
    public static partial class SDL
    {
        /// <include file='../Documentation/SDL_cpuinfo.xml' path='doc/member[@name="SDL_GetCPUCount"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_GetCPUCount();

        /// <include file='../Documentation/SDL_cpuinfo.xml' path='doc/member[@name="SDL_GetCPUCacheLineSize"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_GetCPUCacheLineSize();

        /// <include file='../Documentation/SDL_cpuinfo.xml' path='doc/member[@name="SDL_HasRDTSC"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_bool SDL_HasRDTSC();

        /// <include file='../Documentation/SDL_cpuinfo.xml' path='doc/member[@name="SDL_HasAltiVec"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_bool SDL_HasAltiVec();

        /// <include file='../Documentation/SDL_cpuinfo.xml' path='doc/member[@name="SDL_HasMMX"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_bool SDL_HasMMX();

        /// <include file='../Documentation/SDL_cpuinfo.xml' path='doc/member[@name="SDL_Has3DNow"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_bool SDL_Has3DNow();

        /// <include file='../Documentation/SDL_cpuinfo.xml' path='doc/member[@name="SDL_HasSSE"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_bool SDL_HasSSE();

        /// <include file='../Documentation/SDL_cpuinfo.xml' path='doc/member[@name="SDL_HasSSE2"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_bool SDL_HasSSE2();

        /// <include file='../Documentation/SDL_cpuinfo.xml' path='doc/member[@name="SDL_HasSSE3"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_bool SDL_HasSSE3();

        /// <include file='../Documentation/SDL_cpuinfo.xml' path='doc/member[@name="SDL_HasSSE41"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_bool SDL_HasSSE41();

        /// <include file='../Documentation/SDL_cpuinfo.xml' path='doc/member[@name="SDL_HasSSE42"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_bool SDL_HasSSE42();

        /// <include file='../Documentation/SDL_cpuinfo.xml' path='doc/member[@name="SDL_HasAVX"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_bool SDL_HasAVX();

        /// <include file='../Documentation/SDL_cpuinfo.xml' path='doc/member[@name="SDL_HasAVX2"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_bool SDL_HasAVX2();

        /// <include file='../Documentation/SDL_cpuinfo.xml' path='doc/member[@name="SDL_HasAVX512F"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_bool SDL_HasAVX512F();

        /// <include file='../Documentation/SDL_cpuinfo.xml' path='doc/member[@name="SDL_HasARMSIMD"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_bool SDL_HasARMSIMD();

        /// <include file='../Documentation/SDL_cpuinfo.xml' path='doc/member[@name="SDL_HasNEON"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_bool SDL_HasNEON();

        /// <include file='../Documentation/SDL_cpuinfo.xml' path='doc/member[@name="SDL_HasLSX"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_bool SDL_HasLSX();

        /// <include file='../Documentation/SDL_cpuinfo.xml' path='doc/member[@name="SDL_HasLASX"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_bool SDL_HasLASX();

        /// <include file='../Documentation/SDL_cpuinfo.xml' path='doc/member[@name="SDL_GetSystemRAM"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_GetSystemRAM();

        /// <include file='../Documentation/SDL_cpuinfo.xml' path='doc/member[@name="SDL_SIMDGetAlignment"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        [return: NativeTypeName("size_t")]
        public static extern nuint SDL_SIMDGetAlignment();

        /// <include file='../Documentation/SDL_cpuinfo.xml' path='doc/member[@name="SDL_SIMDAlloc"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        [return: NativeTypeName("void*")]
        public static extern nint SDL_SIMDAlloc([NativeTypeName("const size_t")] nuint len);

        /// <include file='../Documentation/SDL_cpuinfo.xml' path='doc/member[@name="SDL_SIMDRealloc"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        [return: NativeTypeName("void*")]
        public static extern nint SDL_SIMDRealloc([NativeTypeName("void*")] nint mem, [NativeTypeName("const size_t")] nuint len);

        /// <include file='../Documentation/SDL_cpuinfo.xml' path='doc/member[@name="SDL_SIMDFree"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SDL_SIMDFree([NativeTypeName("void*")] nint ptr);

        [NativeTypeName("#define SDL_CACHELINE_SIZE 128")]
        public const int SDL_CACHELINE_SIZE = 128;
    }
}
