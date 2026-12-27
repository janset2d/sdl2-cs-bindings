using System.Runtime.InteropServices;

namespace Janset.SDL2
{
    #nullable enable
    public static unsafe partial class SDL
    {
        /// <include file='../Documentation/SDL_clipboard.xml' path='doc/member[@name="SDL_SetClipboardText"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, EntryPoint = "SDL_SetClipboardText")]
        public static extern int SDL_SetClipboardTextPtr([NativeTypeName("const char *")] byte* text);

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
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, EntryPoint = "SDL_GetClipboardText")]
        [return: NativeTypeName("char *")]
        public static extern byte* SDL_GetClipboardTextPtr();

        /// <include file='../Documentation/SDL_clipboard.xml' path='doc/member[@name="SDL_GetClipboardText()"]/*'/>
        public static string SDL_GetClipboardText()
        {
            var result = (nint)SDL_GetClipboardTextPtr();
            return result == 0 ? string.Empty : NativeText.ReadAndFree(result);
        }

        /// <include file='../Documentation/SDL_clipboard.xml' path='doc/member[@name="SDL_HasClipboardText"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_bool SDL_HasClipboardText();

        /// <include file='../Documentation/SDL_clipboard.xml' path='doc/member[@name="SDL_SetPrimarySelectionText"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, EntryPoint = "SDL_SetPrimarySelectionText")]
        public static extern int SDL_SetPrimarySelectionTextPtr([NativeTypeName("const char *")] byte* text);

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
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, EntryPoint = "SDL_GetPrimarySelectionText")]
        [return: NativeTypeName("char *")]
        public static extern byte* SDL_GetPrimarySelectionTextPtr();

        /// <include file='../Documentation/SDL_clipboard.xml' path='doc/member[@name="SDL_GetPrimarySelectionText()"]/*'/>
        public static string SDL_GetPrimarySelectionText()
        {
            var result = (nint)SDL_GetPrimarySelectionTextPtr();
            return result == 0 ? string.Empty : NativeText.ReadAndFree(result);
        }

        /// <include file='../Documentation/SDL_clipboard.xml' path='doc/member[@name="SDL_HasPrimarySelectionText"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_bool SDL_HasPrimarySelectionText();
    }
    #nullable restore
}
