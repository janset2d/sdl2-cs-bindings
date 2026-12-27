using System.Runtime.InteropServices;

namespace Janset.SDL2
{
    /// <include file='../Documentation/SDL_keyboard.xml' path='doc/member[@name="SDL_Keysym"]/*'/>
    [StructLayout(LayoutKind.Sequential)]
    public partial struct SDL_Keysym
    {
        /// <include file='../Documentation/SDL_keyboard.xml' path='doc/member[@name="SDL_Keysym.scancode"]/*'/>
        public SDL_Scancode scancode;

        /// <include file='../Documentation/SDL_keyboard.xml' path='doc/member[@name="SDL_Keysym.sym"]/*'/>
        [NativeTypeName("SDL_Keycode")]
        public SDL_KeyCode sym;

        private ushort _mod;

        /// <include file='../Documentation/SDL_keyboard.xml' path='doc/member[@name="SDL_Keysym.mod"]/*'/>
        [NativeTypeName("Uint16")]
        public SDL_Keymod mod
        {
            readonly get => (SDL_Keymod)_mod;
            set => _mod = unchecked((ushort)value);
        }

        [NativeTypeName("Uint32")]
        public uint unused;
    }

    #nullable enable
    public static unsafe partial class SDL
    {
        /// <include file='../Documentation/SDL_keyboard.xml' path='doc/member[@name="SDL_GetKeyboardFocus"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_Window SDL_GetKeyboardFocus();

        /// <include file='../Documentation/SDL_keyboard.xml' path='doc/member[@name="SDL_GetKeyboardState"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        [return: NativeTypeName("const Uint8 *")]
        public static extern byte* SDL_GetKeyboardState(int* numkeys);

        /// <include file='../Documentation/SDL_keyboard.xml' path='doc/member[@name="SDL_GetKeyboardState()"]/*'/>
        public static ReadOnlySpan<byte> SDL_GetKeyboardState()
        {
            int numkeys = default;
            var result = (nint)SDL_GetKeyboardState(&numkeys);
            return result == 0 ? default : new ReadOnlySpan<byte>((void*)result, numkeys);
        }

        /// <include file='../Documentation/SDL_keyboard.xml' path='doc/member[@name="SDL_ResetKeyboard"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SDL_ResetKeyboard();

        /// <include file='../Documentation/SDL_keyboard.xml' path='doc/member[@name="SDL_GetModState"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_Keymod SDL_GetModState();

        /// <include file='../Documentation/SDL_keyboard.xml' path='doc/member[@name="SDL_SetModState"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SDL_SetModState(SDL_Keymod modstate);

        /// <include file='../Documentation/SDL_keyboard.xml' path='doc/member[@name="SDL_GetKeyFromScancode"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        [return: NativeTypeName("SDL_Keycode")]
        public static extern SDL_KeyCode SDL_GetKeyFromScancode(SDL_Scancode scancode);

        /// <include file='../Documentation/SDL_keyboard.xml' path='doc/member[@name="SDL_GetScancodeFromKey"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_Scancode SDL_GetScancodeFromKey([NativeTypeName("SDL_Keycode")] SDL_KeyCode key);

        /// <include file='../Documentation/SDL_keyboard.xml' path='doc/member[@name="SDL_GetScancodeName"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, EntryPoint = "SDL_GetScancodeName")]
        [return: NativeTypeName("const char *")]
        public static extern byte* SDL_GetScancodeNamePtr(SDL_Scancode scancode);

        /// <include file='../Documentation/SDL_keyboard.xml' path='doc/member[@name="SDL_GetScancodeName(SDL_Scancode)"]/*'/>
        public static string SDL_GetScancodeName(SDL_Scancode scancode)
        {
            var result = (nint)SDL_GetScancodeNamePtr(scancode);
            return result == 0 ? string.Empty : NativeText.Read(result);
        }

        /// <include file='../Documentation/SDL_keyboard.xml' path='doc/member[@name="SDL_GetScancodeFromName"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, EntryPoint = "SDL_GetScancodeFromName")]
        public static extern SDL_Scancode SDL_GetScancodeFromNamePtr([NativeTypeName("const char *")] byte* name);

        /// <include file='../Documentation/SDL_keyboard.xml' path='doc/member[@name="SDL_GetScancodeFromName(string)"]/*'/>
        [System.Runtime.CompilerServices.OverloadResolutionPriority(1)]
        public static SDL_Scancode SDL_GetScancodeFromName(string name)
        {
            using var nameText = new NativeText(name ?? throw new ArgumentNullException(nameof(name)), stackalloc byte[NativeText.StackSize]);
            fixed (byte* namePointer = nameText)
            {
                return SDL_GetScancodeFromNamePtr(namePointer);
            }
        }

        /// <inheritdoc cref="SDL_GetScancodeFromName(string)"/>
        public static SDL_Scancode SDL_GetScancodeFromName(ReadOnlySpan<byte> name)
        {
            using var nameText = new NativeText(name, stackalloc byte[NativeText.StackSize]);
            fixed (byte* namePointer = nameText)
            {
                return SDL_GetScancodeFromNamePtr(namePointer);
            }
        }

        /// <include file='../Documentation/SDL_keyboard.xml' path='doc/member[@name="SDL_GetKeyName"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, EntryPoint = "SDL_GetKeyName")]
        [return: NativeTypeName("const char *")]
        public static extern byte* SDL_GetKeyNamePtr([NativeTypeName("SDL_Keycode")] SDL_KeyCode key);

        /// <include file='../Documentation/SDL_keyboard.xml' path='doc/member[@name="SDL_GetKeyName(SDL_KeyCode)"]/*'/>
        public static string SDL_GetKeyName(SDL_KeyCode key)
        {
            var result = (nint)SDL_GetKeyNamePtr(key);
            return result == 0 ? string.Empty : NativeText.Read(result);
        }

        /// <include file='../Documentation/SDL_keyboard.xml' path='doc/member[@name="SDL_GetKeyFromName"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, EntryPoint = "SDL_GetKeyFromName")]
        [return: NativeTypeName("SDL_Keycode")]
        public static extern SDL_KeyCode SDL_GetKeyFromNamePtr([NativeTypeName("const char *")] byte* name);

        /// <include file='../Documentation/SDL_keyboard.xml' path='doc/member[@name="SDL_GetKeyFromName(string)"]/*'/>
        [System.Runtime.CompilerServices.OverloadResolutionPriority(1)]
        public static SDL_KeyCode SDL_GetKeyFromName(string name)
        {
            using var nameText = new NativeText(name ?? throw new ArgumentNullException(nameof(name)), stackalloc byte[NativeText.StackSize]);
            fixed (byte* namePointer = nameText)
            {
                return SDL_GetKeyFromNamePtr(namePointer);
            }
        }

        /// <inheritdoc cref="SDL_GetKeyFromName(string)"/>
        public static SDL_KeyCode SDL_GetKeyFromName(ReadOnlySpan<byte> name)
        {
            using var nameText = new NativeText(name, stackalloc byte[NativeText.StackSize]);
            fixed (byte* namePointer = nameText)
            {
                return SDL_GetKeyFromNamePtr(namePointer);
            }
        }

        /// <include file='../Documentation/SDL_keyboard.xml' path='doc/member[@name="SDL_StartTextInput"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SDL_StartTextInput();

        /// <include file='../Documentation/SDL_keyboard.xml' path='doc/member[@name="SDL_IsTextInputActive"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_bool SDL_IsTextInputActive();

        /// <include file='../Documentation/SDL_keyboard.xml' path='doc/member[@name="SDL_StopTextInput"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SDL_StopTextInput();

        /// <include file='../Documentation/SDL_keyboard.xml' path='doc/member[@name="SDL_ClearComposition"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SDL_ClearComposition();

        /// <include file='../Documentation/SDL_keyboard.xml' path='doc/member[@name="SDL_IsTextInputShown"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_bool SDL_IsTextInputShown();

        /// <include file='../Documentation/SDL_keyboard.xml' path='doc/member[@name="SDL_SetTextInputRect"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SDL_SetTextInputRect([NativeTypeName("const SDL_Rect *")] SDL_Rect* rect);

        /// <include file='../Documentation/SDL_keyboard.xml' path='doc/member[@name="SDL_SetTextInputRect(in SDL_Rect)"]/*'/>
        public static void SDL_SetTextInputRect(in SDL_Rect rect)
        {
            fixed (SDL_Rect* rectPointer = &rect)
            {
                SDL_SetTextInputRect(rectPointer);
            }
        }

        /// <include file='../Documentation/SDL_keyboard.xml' path='doc/member[@name="SDL_HasScreenKeyboardSupport"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_bool SDL_HasScreenKeyboardSupport();

        /// <include file='../Documentation/SDL_keyboard.xml' path='doc/member[@name="SDL_IsScreenKeyboardShown"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_bool SDL_IsScreenKeyboardShown(SDL_Window window);
    }
    #nullable restore
}
