using System.Runtime.InteropServices;

namespace Janset.SDL2
{
    [StructLayout(LayoutKind.Sequential)]
    public partial struct SDL_Keysym
    {
        public SDL_Scancode scancode;

        [NativeTypeName("SDL_Keycode")]
        public SDL_KeyCode sym;

        private ushort _mod;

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
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_Window SDL_GetKeyboardFocus();

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        [return: NativeTypeName("const Uint8 *")]
        public static extern byte* SDL_GetKeyboardState(int* numkeys);

        public static ReadOnlySpan<byte> SDL_GetKeyboardState()
        {
            int numkeys = default;
            var result = (nint)SDL_GetKeyboardState(&numkeys);
            return result == 0 ? default : new ReadOnlySpan<byte>((void*)result, numkeys);
        }

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SDL_ResetKeyboard();

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_Keymod SDL_GetModState();

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SDL_SetModState(SDL_Keymod modstate);

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        [return: NativeTypeName("SDL_Keycode")]
        public static extern SDL_KeyCode SDL_GetKeyFromScancode(SDL_Scancode scancode);

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_Scancode SDL_GetScancodeFromKey([NativeTypeName("SDL_Keycode")] SDL_KeyCode key);

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, EntryPoint = "SDL_GetScancodeName")]
        [return: NativeTypeName("const char *")]
        public static extern byte* SDL_GetScancodeNamePtr(SDL_Scancode scancode);

        public static string SDL_GetScancodeName(SDL_Scancode scancode)
        {
            var result = (nint)SDL_GetScancodeNamePtr(scancode);
            return result == 0 ? string.Empty : NativeText.Read(result);
        }

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, EntryPoint = "SDL_GetScancodeFromName")]
        public static extern SDL_Scancode SDL_GetScancodeFromNamePtr([NativeTypeName("const char *")] byte* name);

        [System.Runtime.CompilerServices.OverloadResolutionPriority(1)]
        public static SDL_Scancode SDL_GetScancodeFromName(string name)
        {
            using var nameText = new NativeText(name ?? throw new ArgumentNullException(nameof(name)), stackalloc byte[NativeText.StackSize]);
            fixed (byte* namePointer = nameText)
            {
                return SDL_GetScancodeFromNamePtr(namePointer);
            }
        }

        public static SDL_Scancode SDL_GetScancodeFromName(ReadOnlySpan<byte> name)
        {
            using var nameText = new NativeText(name, stackalloc byte[NativeText.StackSize]);
            fixed (byte* namePointer = nameText)
            {
                return SDL_GetScancodeFromNamePtr(namePointer);
            }
        }

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, EntryPoint = "SDL_GetKeyName")]
        [return: NativeTypeName("const char *")]
        public static extern byte* SDL_GetKeyNamePtr([NativeTypeName("SDL_Keycode")] SDL_KeyCode key);

        public static string SDL_GetKeyName(SDL_KeyCode key)
        {
            var result = (nint)SDL_GetKeyNamePtr(key);
            return result == 0 ? string.Empty : NativeText.Read(result);
        }

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, EntryPoint = "SDL_GetKeyFromName")]
        [return: NativeTypeName("SDL_Keycode")]
        public static extern SDL_KeyCode SDL_GetKeyFromNamePtr([NativeTypeName("const char *")] byte* name);

        [System.Runtime.CompilerServices.OverloadResolutionPriority(1)]
        public static SDL_KeyCode SDL_GetKeyFromName(string name)
        {
            using var nameText = new NativeText(name ?? throw new ArgumentNullException(nameof(name)), stackalloc byte[NativeText.StackSize]);
            fixed (byte* namePointer = nameText)
            {
                return SDL_GetKeyFromNamePtr(namePointer);
            }
        }

        public static SDL_KeyCode SDL_GetKeyFromName(ReadOnlySpan<byte> name)
        {
            using var nameText = new NativeText(name, stackalloc byte[NativeText.StackSize]);
            fixed (byte* namePointer = nameText)
            {
                return SDL_GetKeyFromNamePtr(namePointer);
            }
        }

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SDL_StartTextInput();

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_bool SDL_IsTextInputActive();

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SDL_StopTextInput();

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SDL_ClearComposition();

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_bool SDL_IsTextInputShown();

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SDL_SetTextInputRect([NativeTypeName("const SDL_Rect *")] SDL_Rect* rect);

        public static void SDL_SetTextInputRect(in SDL_Rect rect)
        {
            fixed (SDL_Rect* rectPointer = &rect)
            {
                SDL_SetTextInputRect(rectPointer);
            }
        }

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_bool SDL_HasScreenKeyboardSupport();

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_bool SDL_IsScreenKeyboardShown(SDL_Window window);
    }
    #nullable restore
}
