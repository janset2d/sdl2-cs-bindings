using System.Runtime.InteropServices;
using System.Runtime.CompilerServices;

namespace Janset.SDL2
{
    #nullable enable
    public static partial class SDL
    {
        [LibraryImport("SDL2", EntryPoint = "SDL_SetClipboardText")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static unsafe partial int SDL_SetClipboardTextPtr([NativeTypeName("const char *")] byte* text);

        public static int SDL_SetClipboardText(string? text)
        {
            unsafe
            {
                using var textText = new NativeText(text, stackalloc byte[NativeText.StackSize]);
                fixed (byte* textPointer = textText)
                {
                    return SDL_SetClipboardTextPtr(textPointer);
                }
            }
        }

        [LibraryImport("SDL2", EntryPoint = "SDL_GetClipboardText")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("char *")]
        public static safe partial byte* SDL_GetClipboardTextPtr();

        public static string SDL_GetClipboardText()
        {
            unsafe
            {
                var result = (nint)SDL_GetClipboardTextPtr();
                return result == 0 ? string.Empty : NativeText.ReadAndFree(result);
            }
        }

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial SDL_bool SDL_HasClipboardText();

        [LibraryImport("SDL2", EntryPoint = "SDL_SetPrimarySelectionText")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static unsafe partial int SDL_SetPrimarySelectionTextPtr([NativeTypeName("const char *")] byte* text);

        public static int SDL_SetPrimarySelectionText(string? text)
        {
            unsafe
            {
                using var textText = new NativeText(text, stackalloc byte[NativeText.StackSize]);
                fixed (byte* textPointer = textText)
                {
                    return SDL_SetPrimarySelectionTextPtr(textPointer);
                }
            }
        }

        [LibraryImport("SDL2", EntryPoint = "SDL_GetPrimarySelectionText")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("char *")]
        public static safe partial byte* SDL_GetPrimarySelectionTextPtr();

        public static string SDL_GetPrimarySelectionText()
        {
            unsafe
            {
                var result = (nint)SDL_GetPrimarySelectionTextPtr();
                return result == 0 ? string.Empty : NativeText.ReadAndFree(result);
            }
        }

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial SDL_bool SDL_HasPrimarySelectionText();
    }
    #nullable restore
}
