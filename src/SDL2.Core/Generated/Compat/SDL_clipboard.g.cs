using System.Runtime.InteropServices;

namespace Janset.SDL2
{
    #nullable enable
    public static unsafe partial class SDL
    {
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, EntryPoint = "SDL_SetClipboardText")]
        public static extern int SDL_SetClipboardTextPtr([NativeTypeName("const char *")] byte* text);

        public static int SDL_SetClipboardText(string? text)
        {
            using var textText = new NativeText(text, stackalloc byte[NativeText.StackSize]);
            fixed (byte* textPointer = textText)
            {
                return SDL_SetClipboardTextPtr(textPointer);
            }
        }

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        [return: NativeTypeName("char *")]
        public static extern byte* SDL_GetClipboardText();

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_bool SDL_HasClipboardText();

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, EntryPoint = "SDL_SetPrimarySelectionText")]
        public static extern int SDL_SetPrimarySelectionTextPtr([NativeTypeName("const char *")] byte* text);

        public static int SDL_SetPrimarySelectionText(string? text)
        {
            using var textText = new NativeText(text, stackalloc byte[NativeText.StackSize]);
            fixed (byte* textPointer = textText)
            {
                return SDL_SetPrimarySelectionTextPtr(textPointer);
            }
        }

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        [return: NativeTypeName("char *")]
        public static extern byte* SDL_GetPrimarySelectionText();

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_bool SDL_HasPrimarySelectionText();
    }
    #nullable restore
}
