using System.Runtime.InteropServices;
using System.Runtime.CompilerServices;

namespace Janset.SDL2
{
    #nullable enable
    public static unsafe partial class SDL
    {
        /// <include file='../Documentation/SDL_clipboard.xml' path='doc/member[@name="SDL_SetClipboardText"]/*'/>
        [LibraryImport("SDL2", EntryPoint = "SDL_SetClipboardText")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_SetClipboardTextPtr([NativeTypeName("const char *")] byte* text);

        /// <include file='../Documentation/SDL_clipboard.xml' path='doc/member[@name="SDL_SetClipboardText(string)"]/*'/>
        public static int SDL_SetClipboardText(string? text)
        {
            using var textText = new NativeText(text, stackalloc byte[NativeText.StackSize]);
            fixed (byte* textPointer = textText)
            {
                return SDL_SetClipboardTextPtr(textPointer);
            }
        }

        /// <include file='../Documentation/SDL_clipboard.xml' path='doc/member[@name="SDL_GetClipboardText"]/*'/>
        [LibraryImport("SDL2", EntryPoint = "SDL_GetClipboardText")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("char *")]
        public static partial byte* SDL_GetClipboardTextPtr();

        /// <include file='../Documentation/SDL_clipboard.xml' path='doc/member[@name="SDL_GetClipboardText()"]/*'/>
        public static string SDL_GetClipboardText()
        {
            var result = (nint)SDL_GetClipboardTextPtr();
            return result == 0 ? string.Empty : NativeText.ReadAndFree(result);
        }

        /// <include file='../Documentation/SDL_clipboard.xml' path='doc/member[@name="SDL_HasClipboardText"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_bool SDL_HasClipboardText();

        /// <include file='../Documentation/SDL_clipboard.xml' path='doc/member[@name="SDL_SetPrimarySelectionText"]/*'/>
        [LibraryImport("SDL2", EntryPoint = "SDL_SetPrimarySelectionText")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_SetPrimarySelectionTextPtr([NativeTypeName("const char *")] byte* text);

        /// <include file='../Documentation/SDL_clipboard.xml' path='doc/member[@name="SDL_SetPrimarySelectionText(string)"]/*'/>
        public static int SDL_SetPrimarySelectionText(string? text)
        {
            using var textText = new NativeText(text, stackalloc byte[NativeText.StackSize]);
            fixed (byte* textPointer = textText)
            {
                return SDL_SetPrimarySelectionTextPtr(textPointer);
            }
        }

        /// <include file='../Documentation/SDL_clipboard.xml' path='doc/member[@name="SDL_GetPrimarySelectionText"]/*'/>
        [LibraryImport("SDL2", EntryPoint = "SDL_GetPrimarySelectionText")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("char *")]
        public static partial byte* SDL_GetPrimarySelectionTextPtr();

        /// <include file='../Documentation/SDL_clipboard.xml' path='doc/member[@name="SDL_GetPrimarySelectionText()"]/*'/>
        public static string SDL_GetPrimarySelectionText()
        {
            var result = (nint)SDL_GetPrimarySelectionTextPtr();
            return result == 0 ? string.Empty : NativeText.ReadAndFree(result);
        }

        /// <include file='../Documentation/SDL_clipboard.xml' path='doc/member[@name="SDL_HasPrimarySelectionText"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_bool SDL_HasPrimarySelectionText();
    }
    #nullable restore
}
