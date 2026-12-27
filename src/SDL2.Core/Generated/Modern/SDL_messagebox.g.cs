using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Janset.SDL2
{
    [System.Flags]
    public enum SDL_MessageBoxFlags : int
    {
        SDL_MESSAGEBOX_ERROR = 0x00000010,
        SDL_MESSAGEBOX_WARNING = 0x00000020,
        SDL_MESSAGEBOX_INFORMATION = 0x00000040,
        SDL_MESSAGEBOX_BUTTONS_LEFT_TO_RIGHT = 0x00000080,
        SDL_MESSAGEBOX_BUTTONS_RIGHT_TO_LEFT = 0x00000100,
    }

    [System.Flags]
    public enum SDL_MessageBoxButtonFlags : int
    {
        SDL_MESSAGEBOX_BUTTON_RETURNKEY_DEFAULT = 0x00000001,
        SDL_MESSAGEBOX_BUTTON_ESCAPEKEY_DEFAULT = 0x00000002,
    }

    [StructLayout(LayoutKind.Sequential)]
    public partial struct SDL_MessageBoxButtonData
    {
        [NativeTypeName("Uint32")]
        public SDL_MessageBoxButtonFlags flags;

        public int buttonid;

        [NativeTypeName("const char *")]
        public unsafe byte* text;
    }

    [StructLayout(LayoutKind.Sequential)]
    public partial struct SDL_MessageBoxColor
    {
        [NativeTypeName("Uint8")]
        public byte r;

        [NativeTypeName("Uint8")]
        public byte g;

        [NativeTypeName("Uint8")]
        public byte b;
    }

    public enum SDL_MessageBoxColorType : int
    {
        SDL_MESSAGEBOX_COLOR_BACKGROUND,
        SDL_MESSAGEBOX_COLOR_TEXT,
        SDL_MESSAGEBOX_COLOR_BUTTON_BORDER,
        SDL_MESSAGEBOX_COLOR_BUTTON_BACKGROUND,
        SDL_MESSAGEBOX_COLOR_BUTTON_SELECTED,
        SDL_MESSAGEBOX_COLOR_MAX,
    }

    [StructLayout(LayoutKind.Sequential)]
    public partial struct SDL_MessageBoxColorScheme
    {
        [NativeTypeName("SDL_MessageBoxColor[5]")]
        public _colors_e__FixedBuffer colors;

        [StructLayout(LayoutKind.Sequential)]
        public partial struct _colors_e__FixedBuffer
        {
            public SDL_MessageBoxColor e0;
            public SDL_MessageBoxColor e1;
            public SDL_MessageBoxColor e2;
            public SDL_MessageBoxColor e3;
            public SDL_MessageBoxColor e4;

            public unsafe SDL_MessageBoxColor this[int index]
            {
                readonly get
                {
                    unsafe
                    {
                        fixed (SDL_MessageBoxColor* first = &e0)
                        {
                            return first[(uint)index < 5 ? index : throw new System.ArgumentOutOfRangeException(nameof(index))];
                        }
                    }
                }

                set
                {
                    unsafe
                    {
                        fixed (SDL_MessageBoxColor* first = &e0)
                        {
                            first[(uint)index < 5 ? index : throw new System.ArgumentOutOfRangeException(nameof(index))] = value;
                        }
                    }
                }
            }
        }
    }

    [StructLayout(LayoutKind.Sequential)]
    public partial struct SDL_MessageBoxData
    {
        [NativeTypeName("Uint32")]
        public SDL_MessageBoxFlags flags;

        public SDL_Window window;

        [NativeTypeName("const char *")]
        public unsafe byte* title;

        [NativeTypeName("const char *")]
        public unsafe byte* message;

        public int numbuttons;

        [NativeTypeName("const SDL_MessageBoxButtonData *")]
        public unsafe SDL_MessageBoxButtonData* buttons;

        [NativeTypeName("const SDL_MessageBoxColorScheme *")]
        public unsafe SDL_MessageBoxColorScheme* colorScheme;
    }

    #nullable enable
    public static partial class SDL
    {
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static unsafe partial int SDL_ShowMessageBox([NativeTypeName("const SDL_MessageBoxData *")] SDL_MessageBoxData* messageboxdata, int* buttonid);

        public static int SDL_ShowMessageBox(in SDL_MessageBoxData messageboxdata, out int buttonid)
        {
            unsafe
            {
                int buttonidValue = default;
                fixed (SDL_MessageBoxData* messageboxdataPointer = &messageboxdata)
                {
                    var result = SDL_ShowMessageBox(messageboxdataPointer, &buttonidValue);
                    buttonid = buttonidValue;
                    return result;
                }
            }
        }

        [LibraryImport("SDL2", EntryPoint = "SDL_ShowSimpleMessageBox")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static unsafe partial int SDL_ShowSimpleMessageBoxPtr([NativeTypeName("Uint32")] SDL_MessageBoxFlags flags, [NativeTypeName("const char *")] byte* title, [NativeTypeName("const char *")] byte* message, SDL_Window window);

        public static int SDL_ShowSimpleMessageBox(SDL_MessageBoxFlags flags, string? title, string? message, SDL_Window window)
        {
            unsafe
            {
                using var titleText = new NativeText(title, stackalloc byte[NativeText.StackSize]);
                using var messageText = new NativeText(message, stackalloc byte[NativeText.StackSize]);
                fixed (byte* titlePointer = titleText)
                fixed (byte* messagePointer = messageText)
                {
                    return SDL_ShowSimpleMessageBoxPtr(flags, titlePointer, messagePointer, window);
                }
            }
        }
    }
    #nullable restore
}
