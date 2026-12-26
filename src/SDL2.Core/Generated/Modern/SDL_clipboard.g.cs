using System.Runtime.InteropServices;
using System.Runtime.CompilerServices;

namespace Janset.SDL2
{
    #nullable enable
    public static unsafe partial class SDL
    {
        [LibraryImport("SDL2", EntryPoint = "SDL_SetClipboardText")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_SetClipboardTextPtr([NativeTypeName("const char *")] byte* text);

        public static int SDL_SetClipboardText(string? text)
        {
            using var textText = new NativeText(text, stackalloc byte[NativeText.StackSize]);
            fixed (byte* textPointer = textText)
            {
                return SDL_SetClipboardTextPtr(textPointer);
            }
        }

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("char *")]
        public static partial byte* SDL_GetClipboardText();

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_bool SDL_HasClipboardText();

        [LibraryImport("SDL2", EntryPoint = "SDL_SetPrimarySelectionText")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_SetPrimarySelectionTextPtr([NativeTypeName("const char *")] byte* text);

        public static int SDL_SetPrimarySelectionText(string? text)
        {
            using var textText = new NativeText(text, stackalloc byte[NativeText.StackSize]);
            fixed (byte* textPointer = textText)
            {
                return SDL_SetPrimarySelectionTextPtr(textPointer);
            }
        }

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("char *")]
        public static partial byte* SDL_GetPrimarySelectionText();

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_bool SDL_HasPrimarySelectionText();
    }
    #nullable restore
}
