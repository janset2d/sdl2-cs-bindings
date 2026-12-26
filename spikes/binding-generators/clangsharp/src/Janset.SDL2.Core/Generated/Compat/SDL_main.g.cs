using System.Runtime.InteropServices;

namespace SDL2
{

    public static unsafe partial class SDL
    {
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_main(int argc, [NativeTypeName("char *[]")] byte** argv);

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SDL_SetMainReady();
    }
}
