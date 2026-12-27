using System.Runtime.InteropServices;
using System.Runtime.CompilerServices;

namespace Janset.SDL2
{
    [StructLayout(LayoutKind.Sequential)]
    public partial struct SDL_Keysym
    {
        public SDL_Scancode scancode;

        [NativeTypeName("SDL_Keycode")]
        public SDL_KeyCode sym;

        [NativeTypeName("Uint16")]
        public ushort mod;

        [NativeTypeName("Uint32")]
        public uint unused;
    }

    #nullable enable
    public static partial class SDL
    {
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial SDL_Window SDL_GetKeyboardFocus();

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("const Uint8 *")]
        public static unsafe partial byte* SDL_GetKeyboardState(int* numkeys);

        public static ReadOnlySpan<byte> SDL_GetKeyboardState()
        {
            unsafe
            {
                int numkeys = default;
                var result = (nint)SDL_GetKeyboardState(&numkeys);
                return result == 0 ? default : new ReadOnlySpan<byte>((void*)result, numkeys);
            }
        }

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial void SDL_ResetKeyboard();

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial SDL_Keymod SDL_GetModState();

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial void SDL_SetModState(SDL_Keymod modstate);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("SDL_Keycode")]
        public static safe partial SDL_KeyCode SDL_GetKeyFromScancode(SDL_Scancode scancode);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial SDL_Scancode SDL_GetScancodeFromKey([NativeTypeName("SDL_Keycode")] SDL_KeyCode key);

        [LibraryImport("SDL2", EntryPoint = "SDL_GetScancodeName")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("const char *")]
        public static safe partial byte* SDL_GetScancodeNamePtr(SDL_Scancode scancode);

        public static string SDL_GetScancodeName(SDL_Scancode scancode)
        {
            unsafe
            {
                var result = (nint)SDL_GetScancodeNamePtr(scancode);
                return result == 0 ? string.Empty : NativeText.Read(result);
            }
        }

        [LibraryImport("SDL2", EntryPoint = "SDL_GetScancodeFromName")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static unsafe partial SDL_Scancode SDL_GetScancodeFromNamePtr([NativeTypeName("const char *")] byte* name);

        [System.Runtime.CompilerServices.OverloadResolutionPriority(1)]
        public static SDL_Scancode SDL_GetScancodeFromName(string name)
        {
            unsafe
            {
                using var nameText = new NativeText(name ?? throw new ArgumentNullException(nameof(name)), stackalloc byte[NativeText.StackSize]);
                fixed (byte* namePointer = nameText)
                {
                    return SDL_GetScancodeFromNamePtr(namePointer);
                }
            }
        }

        public static SDL_Scancode SDL_GetScancodeFromName(ReadOnlySpan<byte> name)
        {
            unsafe
            {
                using var nameText = new NativeText(name, stackalloc byte[NativeText.StackSize]);
                fixed (byte* namePointer = nameText)
                {
                    return SDL_GetScancodeFromNamePtr(namePointer);
                }
            }
        }

        [LibraryImport("SDL2", EntryPoint = "SDL_GetKeyName")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("const char *")]
        public static safe partial byte* SDL_GetKeyNamePtr([NativeTypeName("SDL_Keycode")] SDL_KeyCode key);

        public static string SDL_GetKeyName(SDL_KeyCode key)
        {
            unsafe
            {
                var result = (nint)SDL_GetKeyNamePtr(key);
                return result == 0 ? string.Empty : NativeText.Read(result);
            }
        }

        [LibraryImport("SDL2", EntryPoint = "SDL_GetKeyFromName")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("SDL_Keycode")]
        public static unsafe partial SDL_KeyCode SDL_GetKeyFromNamePtr([NativeTypeName("const char *")] byte* name);

        [System.Runtime.CompilerServices.OverloadResolutionPriority(1)]
        public static SDL_KeyCode SDL_GetKeyFromName(string name)
        {
            unsafe
            {
                using var nameText = new NativeText(name ?? throw new ArgumentNullException(nameof(name)), stackalloc byte[NativeText.StackSize]);
                fixed (byte* namePointer = nameText)
                {
                    return SDL_GetKeyFromNamePtr(namePointer);
                }
            }
        }

        public static SDL_KeyCode SDL_GetKeyFromName(ReadOnlySpan<byte> name)
        {
            unsafe
            {
                using var nameText = new NativeText(name, stackalloc byte[NativeText.StackSize]);
                fixed (byte* namePointer = nameText)
                {
                    return SDL_GetKeyFromNamePtr(namePointer);
                }
            }
        }

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial void SDL_StartTextInput();

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial SDL_bool SDL_IsTextInputActive();

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial void SDL_StopTextInput();

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial void SDL_ClearComposition();

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial SDL_bool SDL_IsTextInputShown();

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static unsafe partial void SDL_SetTextInputRect([NativeTypeName("const SDL_Rect *")] SDL_Rect* rect);

        public static void SDL_SetTextInputRect(in SDL_Rect rect)
        {
            unsafe
            {
                fixed (SDL_Rect* rectPointer = &rect)
                {
                    SDL_SetTextInputRect(rectPointer);
                }
            }
        }

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial SDL_bool SDL_HasScreenKeyboardSupport();

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial SDL_bool SDL_IsScreenKeyboardShown(SDL_Window window);
    }
    #nullable restore
}
