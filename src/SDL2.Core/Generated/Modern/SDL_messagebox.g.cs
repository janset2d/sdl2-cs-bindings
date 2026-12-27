using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Janset.SDL2
{
    /// <include file='../Documentation/SDL_messagebox.xml' path='doc/member[@name="SDL_MessageBoxFlags"]/*'/>
    [System.Flags]
    public enum SDL_MessageBoxFlags : int
    {
        /// <include file='../Documentation/SDL_messagebox.xml' path='doc/member[@name="SDL_MessageBoxFlags.SDL_MESSAGEBOX_ERROR"]/*'/>
        SDL_MESSAGEBOX_ERROR = 0x00000010,
        /// <include file='../Documentation/SDL_messagebox.xml' path='doc/member[@name="SDL_MessageBoxFlags.SDL_MESSAGEBOX_WARNING"]/*'/>
        SDL_MESSAGEBOX_WARNING = 0x00000020,
        /// <include file='../Documentation/SDL_messagebox.xml' path='doc/member[@name="SDL_MessageBoxFlags.SDL_MESSAGEBOX_INFORMATION"]/*'/>
        SDL_MESSAGEBOX_INFORMATION = 0x00000040,
        /// <include file='../Documentation/SDL_messagebox.xml' path='doc/member[@name="SDL_MessageBoxFlags.SDL_MESSAGEBOX_BUTTONS_LEFT_TO_RIGHT"]/*'/>
        SDL_MESSAGEBOX_BUTTONS_LEFT_TO_RIGHT = 0x00000080,
        /// <include file='../Documentation/SDL_messagebox.xml' path='doc/member[@name="SDL_MessageBoxFlags.SDL_MESSAGEBOX_BUTTONS_RIGHT_TO_LEFT"]/*'/>
        SDL_MESSAGEBOX_BUTTONS_RIGHT_TO_LEFT = 0x00000100,
    }

    /// <include file='../Documentation/SDL_messagebox.xml' path='doc/member[@name="SDL_MessageBoxButtonFlags"]/*'/>
    [System.Flags]
    public enum SDL_MessageBoxButtonFlags : int
    {
        /// <include file='../Documentation/SDL_messagebox.xml' path='doc/member[@name="SDL_MessageBoxButtonFlags.SDL_MESSAGEBOX_BUTTON_RETURNKEY_DEFAULT"]/*'/>
        SDL_MESSAGEBOX_BUTTON_RETURNKEY_DEFAULT = 0x00000001,
        /// <include file='../Documentation/SDL_messagebox.xml' path='doc/member[@name="SDL_MessageBoxButtonFlags.SDL_MESSAGEBOX_BUTTON_ESCAPEKEY_DEFAULT"]/*'/>
        SDL_MESSAGEBOX_BUTTON_ESCAPEKEY_DEFAULT = 0x00000002,
    }

    #nullable enable
    /// <include file='../Documentation/SDL_messagebox.xml' path='doc/member[@name="SDL_MessageBoxButtonData"]/*'/>
    [StructLayout(LayoutKind.Sequential)]
    public unsafe partial struct SDL_MessageBoxButtonData
    {
        /// <include file='../Documentation/SDL_messagebox.xml' path='doc/member[@name="SDL_MessageBoxButtonData.flags"]/*'/>
        [NativeTypeName("Uint32")]
        public SDL_MessageBoxButtonFlags flags;

        /// <include file='../Documentation/SDL_messagebox.xml' path='doc/member[@name="SDL_MessageBoxButtonData.buttonid"]/*'/>
        public int buttonid;

        /// <include file='../Documentation/SDL_messagebox.xml' path='doc/member[@name="SDL_MessageBoxButtonData.text"]/*'/>
        [NativeTypeName("const char *")]
        public byte* text;

        /// <summary>Copies <c>text</c> into a string. NULL stays <see langword="null"/>.</summary>
        public readonly string? GetText() => text == null ? null : NativeText.Read((nint)text);

        /// <summary>The UTF-8 bytes of <c>text</c> where they are, without a copy. That memory has to stay alive and in its place. NULL has none.</summary>
        public readonly ReadOnlySpan<byte> GetTextBytes() => new ReadOnlySpan<byte>(text, NativeText.Length((nint)text));
    }
    #nullable restore

    /// <include file='../Documentation/SDL_messagebox.xml' path='doc/member[@name="SDL_MessageBoxColor"]/*'/>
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

    /// <include file='../Documentation/SDL_messagebox.xml' path='doc/member[@name="SDL_MessageBoxColorScheme"]/*'/>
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
                    fixed (SDL_MessageBoxColor* first = &e0)
                    {
                        return first[(uint)index < 5 ? index : throw new System.ArgumentOutOfRangeException(nameof(index))];
                    }
                }

                set
                {
                    fixed (SDL_MessageBoxColor* first = &e0)
                    {
                        first[(uint)index < 5 ? index : throw new System.ArgumentOutOfRangeException(nameof(index))] = value;
                    }
                }
            }
        }
    }

    #nullable enable
    /// <include file='../Documentation/SDL_messagebox.xml' path='doc/member[@name="SDL_MessageBoxData"]/*'/>
    [StructLayout(LayoutKind.Sequential)]
    public unsafe partial struct SDL_MessageBoxData
    {
        /// <include file='../Documentation/SDL_messagebox.xml' path='doc/member[@name="SDL_MessageBoxData.flags"]/*'/>
        [NativeTypeName("Uint32")]
        public SDL_MessageBoxFlags flags;

        /// <include file='../Documentation/SDL_messagebox.xml' path='doc/member[@name="SDL_MessageBoxData.window"]/*'/>
        public SDL_Window window;

        /// <include file='../Documentation/SDL_messagebox.xml' path='doc/member[@name="SDL_MessageBoxData.title"]/*'/>
        [NativeTypeName("const char *")]
        public byte* title;

        /// <summary>Copies <c>title</c> into a string. NULL stays <see langword="null"/>.</summary>
        public readonly string? GetTitle() => title == null ? null : NativeText.Read((nint)title);

        /// <summary>The UTF-8 bytes of <c>title</c> where they are, without a copy. That memory has to stay alive and in its place. NULL has none.</summary>
        public readonly ReadOnlySpan<byte> GetTitleBytes() => new ReadOnlySpan<byte>(title, NativeText.Length((nint)title));

        /// <include file='../Documentation/SDL_messagebox.xml' path='doc/member[@name="SDL_MessageBoxData.message"]/*'/>
        [NativeTypeName("const char *")]
        public byte* message;

        /// <summary>Copies <c>message</c> into a string. NULL stays <see langword="null"/>.</summary>
        public readonly string? GetMessage() => message == null ? null : NativeText.Read((nint)message);

        /// <summary>The UTF-8 bytes of <c>message</c> where they are, without a copy. That memory has to stay alive and in its place. NULL has none.</summary>
        public readonly ReadOnlySpan<byte> GetMessageBytes() => new ReadOnlySpan<byte>(message, NativeText.Length((nint)message));

        public int numbuttons;

        [NativeTypeName("const SDL_MessageBoxButtonData *")]
        public SDL_MessageBoxButtonData* buttons;

        /// <include file='../Documentation/SDL_messagebox.xml' path='doc/member[@name="SDL_MessageBoxData.colorScheme"]/*'/>
        [NativeTypeName("const SDL_MessageBoxColorScheme *")]
        public SDL_MessageBoxColorScheme* colorScheme;
    }
    #nullable restore

    #nullable enable
    public static unsafe partial class SDL
    {
        /// <include file='../Documentation/SDL_messagebox.xml' path='doc/member[@name="SDL_ShowMessageBox"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_ShowMessageBox([NativeTypeName("const SDL_MessageBoxData *")] SDL_MessageBoxData* messageboxdata, int* buttonid);

        /// <include file='../Documentation/SDL_messagebox.xml' path='doc/member[@name="SDL_ShowMessageBox(in SDL_MessageBoxData, out int)"]/*'/>
        public static int SDL_ShowMessageBox(in SDL_MessageBoxData messageboxdata, out int buttonid)
        {
            int buttonidValue = default;
            fixed (SDL_MessageBoxData* messageboxdataPointer = &messageboxdata)
            {
                var result = SDL_ShowMessageBox(messageboxdataPointer, &buttonidValue);
                buttonid = buttonidValue;
                return result;
            }
        }

        /// <include file='../Documentation/SDL_messagebox.xml' path='doc/member[@name="SDL_ShowSimpleMessageBox"]/*'/>
        [LibraryImport("SDL2", EntryPoint = "SDL_ShowSimpleMessageBox")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_ShowSimpleMessageBoxPtr([NativeTypeName("Uint32")] SDL_MessageBoxFlags flags, [NativeTypeName("const char *")] byte* title, [NativeTypeName("const char *")] byte* message, SDL_Window window);

        /// <include file='../Documentation/SDL_messagebox.xml' path='doc/member[@name="SDL_ShowSimpleMessageBox(SDL_MessageBoxFlags, string, string, SDL_Window)"]/*'/>
        public static int SDL_ShowSimpleMessageBox(SDL_MessageBoxFlags flags, string? title, string? message, SDL_Window window)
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
    #nullable restore
}
