using System;
using System.Runtime.InteropServices;

namespace Janset.SDL2
{
    /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_EventType"]/*'/>
    public enum SDL_EventType : int
    {
        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_EventType.SDL_FIRSTEVENT"]/*'/>
        SDL_FIRSTEVENT = 0,
        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_EventType.SDL_QUIT"]/*'/>
        SDL_QUIT = 0x100,
        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_EventType.SDL_APP_TERMINATING"]/*'/>
        SDL_APP_TERMINATING,
        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_EventType.SDL_APP_LOWMEMORY"]/*'/>
        SDL_APP_LOWMEMORY,
        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_EventType.SDL_APP_WILLENTERBACKGROUND"]/*'/>
        SDL_APP_WILLENTERBACKGROUND,
        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_EventType.SDL_APP_DIDENTERBACKGROUND"]/*'/>
        SDL_APP_DIDENTERBACKGROUND,
        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_EventType.SDL_APP_WILLENTERFOREGROUND"]/*'/>
        SDL_APP_WILLENTERFOREGROUND,
        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_EventType.SDL_APP_DIDENTERFOREGROUND"]/*'/>
        SDL_APP_DIDENTERFOREGROUND,
        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_EventType.SDL_LOCALECHANGED"]/*'/>
        SDL_LOCALECHANGED,
        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_EventType.SDL_DISPLAYEVENT"]/*'/>
        SDL_DISPLAYEVENT = 0x150,
        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_EventType.SDL_WINDOWEVENT"]/*'/>
        SDL_WINDOWEVENT = 0x200,
        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_EventType.SDL_SYSWMEVENT"]/*'/>
        SDL_SYSWMEVENT,
        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_EventType.SDL_KEYDOWN"]/*'/>
        SDL_KEYDOWN = 0x300,
        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_EventType.SDL_KEYUP"]/*'/>
        SDL_KEYUP,
        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_EventType.SDL_TEXTEDITING"]/*'/>
        SDL_TEXTEDITING,
        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_EventType.SDL_TEXTINPUT"]/*'/>
        SDL_TEXTINPUT,
        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_EventType.SDL_KEYMAPCHANGED"]/*'/>
        SDL_KEYMAPCHANGED,
        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_EventType.SDL_TEXTEDITING_EXT"]/*'/>
        SDL_TEXTEDITING_EXT,
        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_EventType.SDL_MOUSEMOTION"]/*'/>
        SDL_MOUSEMOTION = 0x400,
        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_EventType.SDL_MOUSEBUTTONDOWN"]/*'/>
        SDL_MOUSEBUTTONDOWN,
        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_EventType.SDL_MOUSEBUTTONUP"]/*'/>
        SDL_MOUSEBUTTONUP,
        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_EventType.SDL_MOUSEWHEEL"]/*'/>
        SDL_MOUSEWHEEL,
        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_EventType.SDL_JOYAXISMOTION"]/*'/>
        SDL_JOYAXISMOTION = 0x600,
        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_EventType.SDL_JOYBALLMOTION"]/*'/>
        SDL_JOYBALLMOTION,
        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_EventType.SDL_JOYHATMOTION"]/*'/>
        SDL_JOYHATMOTION,
        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_EventType.SDL_JOYBUTTONDOWN"]/*'/>
        SDL_JOYBUTTONDOWN,
        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_EventType.SDL_JOYBUTTONUP"]/*'/>
        SDL_JOYBUTTONUP,
        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_EventType.SDL_JOYDEVICEADDED"]/*'/>
        SDL_JOYDEVICEADDED,
        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_EventType.SDL_JOYDEVICEREMOVED"]/*'/>
        SDL_JOYDEVICEREMOVED,
        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_EventType.SDL_JOYBATTERYUPDATED"]/*'/>
        SDL_JOYBATTERYUPDATED,
        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_EventType.SDL_CONTROLLERAXISMOTION"]/*'/>
        SDL_CONTROLLERAXISMOTION = 0x650,
        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_EventType.SDL_CONTROLLERBUTTONDOWN"]/*'/>
        SDL_CONTROLLERBUTTONDOWN,
        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_EventType.SDL_CONTROLLERBUTTONUP"]/*'/>
        SDL_CONTROLLERBUTTONUP,
        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_EventType.SDL_CONTROLLERDEVICEADDED"]/*'/>
        SDL_CONTROLLERDEVICEADDED,
        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_EventType.SDL_CONTROLLERDEVICEREMOVED"]/*'/>
        SDL_CONTROLLERDEVICEREMOVED,
        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_EventType.SDL_CONTROLLERDEVICEREMAPPED"]/*'/>
        SDL_CONTROLLERDEVICEREMAPPED,
        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_EventType.SDL_CONTROLLERTOUCHPADDOWN"]/*'/>
        SDL_CONTROLLERTOUCHPADDOWN,
        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_EventType.SDL_CONTROLLERTOUCHPADMOTION"]/*'/>
        SDL_CONTROLLERTOUCHPADMOTION,
        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_EventType.SDL_CONTROLLERTOUCHPADUP"]/*'/>
        SDL_CONTROLLERTOUCHPADUP,
        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_EventType.SDL_CONTROLLERSENSORUPDATE"]/*'/>
        SDL_CONTROLLERSENSORUPDATE,
        SDL_CONTROLLERUPDATECOMPLETE_RESERVED_FOR_SDL3,
        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_EventType.SDL_CONTROLLERSTEAMHANDLEUPDATED"]/*'/>
        SDL_CONTROLLERSTEAMHANDLEUPDATED,
        SDL_FINGERDOWN = 0x700,
        SDL_FINGERUP,
        SDL_FINGERMOTION,
        SDL_DOLLARGESTURE = 0x800,
        SDL_DOLLARRECORD,
        SDL_MULTIGESTURE,
        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_EventType.SDL_CLIPBOARDUPDATE"]/*'/>
        SDL_CLIPBOARDUPDATE = 0x900,
        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_EventType.SDL_DROPFILE"]/*'/>
        SDL_DROPFILE = 0x1000,
        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_EventType.SDL_DROPTEXT"]/*'/>
        SDL_DROPTEXT,
        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_EventType.SDL_DROPBEGIN"]/*'/>
        SDL_DROPBEGIN,
        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_EventType.SDL_DROPCOMPLETE"]/*'/>
        SDL_DROPCOMPLETE,
        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_EventType.SDL_AUDIODEVICEADDED"]/*'/>
        SDL_AUDIODEVICEADDED = 0x1100,
        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_EventType.SDL_AUDIODEVICEREMOVED"]/*'/>
        SDL_AUDIODEVICEREMOVED,
        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_EventType.SDL_SENSORUPDATE"]/*'/>
        SDL_SENSORUPDATE = 0x1200,
        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_EventType.SDL_RENDER_TARGETS_RESET"]/*'/>
        SDL_RENDER_TARGETS_RESET = 0x2000,
        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_EventType.SDL_RENDER_DEVICE_RESET"]/*'/>
        SDL_RENDER_DEVICE_RESET,
        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_EventType.SDL_POLLSENTINEL"]/*'/>
        SDL_POLLSENTINEL = 0x7F00,
        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_EventType.SDL_USEREVENT"]/*'/>
        SDL_USEREVENT = 0x8000,
        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_EventType.SDL_LASTEVENT"]/*'/>
        SDL_LASTEVENT = 0xFFFF,
    }

    /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_CommonEvent"]/*'/>
    [StructLayout(LayoutKind.Sequential)]
    public partial struct SDL_CommonEvent
    {
        [NativeTypeName("Uint32")]
        public SDL_EventType type;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_CommonEvent.timestamp"]/*'/>
        [NativeTypeName("Uint32")]
        public uint timestamp;
    }

    /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_DisplayEvent"]/*'/>
    [StructLayout(LayoutKind.Sequential)]
    public partial struct SDL_DisplayEvent
    {
        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_DisplayEvent.type"]/*'/>
        [NativeTypeName("Uint32")]
        public SDL_EventType type;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_DisplayEvent.timestamp"]/*'/>
        [NativeTypeName("Uint32")]
        public uint timestamp;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_DisplayEvent.display"]/*'/>
        [NativeTypeName("Uint32")]
        public uint display;

        private byte _event;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_DisplayEvent.event"]/*'/>
        [NativeTypeName("Uint8")]
        public SDL_DisplayEventID @event
        {
            readonly get => (SDL_DisplayEventID)_event;
            set => _event = unchecked((byte)value);
        }

        [NativeTypeName("Uint8")]
        public byte padding1;

        [NativeTypeName("Uint8")]
        public byte padding2;

        [NativeTypeName("Uint8")]
        public byte padding3;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_DisplayEvent.data1"]/*'/>
        [NativeTypeName("Sint32")]
        public int data1;
    }

    /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_WindowEvent"]/*'/>
    [StructLayout(LayoutKind.Sequential)]
    public partial struct SDL_WindowEvent
    {
        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_WindowEvent.type"]/*'/>
        [NativeTypeName("Uint32")]
        public SDL_EventType type;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_WindowEvent.timestamp"]/*'/>
        [NativeTypeName("Uint32")]
        public uint timestamp;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_WindowEvent.windowID"]/*'/>
        [NativeTypeName("Uint32")]
        public uint windowID;

        private byte _event;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_WindowEvent.event"]/*'/>
        [NativeTypeName("Uint8")]
        public SDL_WindowEventID @event
        {
            readonly get => (SDL_WindowEventID)_event;
            set => _event = unchecked((byte)value);
        }

        [NativeTypeName("Uint8")]
        public byte padding1;

        [NativeTypeName("Uint8")]
        public byte padding2;

        [NativeTypeName("Uint8")]
        public byte padding3;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_WindowEvent.data1"]/*'/>
        [NativeTypeName("Sint32")]
        public int data1;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_WindowEvent.data2"]/*'/>
        [NativeTypeName("Sint32")]
        public int data2;
    }

    /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_KeyboardEvent"]/*'/>
    [StructLayout(LayoutKind.Sequential)]
    public partial struct SDL_KeyboardEvent
    {
        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_KeyboardEvent.type"]/*'/>
        [NativeTypeName("Uint32")]
        public SDL_EventType type;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_KeyboardEvent.timestamp"]/*'/>
        [NativeTypeName("Uint32")]
        public uint timestamp;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_KeyboardEvent.windowID"]/*'/>
        [NativeTypeName("Uint32")]
        public uint windowID;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_KeyboardEvent.state"]/*'/>
        [NativeTypeName("Uint8")]
        public byte state;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_KeyboardEvent.repeat"]/*'/>
        [NativeTypeName("Uint8")]
        public byte repeat;

        [NativeTypeName("Uint8")]
        public byte padding2;

        [NativeTypeName("Uint8")]
        public byte padding3;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_KeyboardEvent.keysym"]/*'/>
        public SDL_Keysym keysym;
    }

    #nullable enable
    /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_TextEditingEvent"]/*'/>
    [StructLayout(LayoutKind.Sequential)]
    public unsafe partial struct SDL_TextEditingEvent
    {
        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_TextEditingEvent.type"]/*'/>
        [NativeTypeName("Uint32")]
        public SDL_EventType type;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_TextEditingEvent.timestamp"]/*'/>
        [NativeTypeName("Uint32")]
        public uint timestamp;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_TextEditingEvent.windowID"]/*'/>
        [NativeTypeName("Uint32")]
        public uint windowID;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_TextEditingEvent.text"]/*'/>
        [NativeTypeName("char[32]")]
        public fixed byte text[32];

        /// <summary>Copies <c>text</c> into a string.</summary>
        public readonly string GetText()
        {
            fixed (byte* first = text)
            {
                var length = NativeText.Length(new ReadOnlySpan<byte>(first, 32));
                return System.Text.Encoding.UTF8.GetString(first, length);
            }
        }

        /// <summary>Copies the UTF-8 bytes of <c>text</c> and returns how many, at most 32. A target without room for them is refused.</summary>
        public readonly int GetTextBytes(Span<byte> target)
        {
            fixed (byte* first = text)
            {
                var length = NativeText.Length(new ReadOnlySpan<byte>(first, 32));
                new ReadOnlySpan<byte>(first, length).CopyTo(target);
                return length;
            }
        }

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_TextEditingEvent.start"]/*'/>
        [NativeTypeName("Sint32")]
        public int start;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_TextEditingEvent.length"]/*'/>
        [NativeTypeName("Sint32")]
        public int length;
    }
    #nullable restore

    #nullable enable
    /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_TextEditingExtEvent"]/*'/>
    [StructLayout(LayoutKind.Sequential)]
    public unsafe partial struct SDL_TextEditingExtEvent
    {
        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_TextEditingExtEvent.type"]/*'/>
        [NativeTypeName("Uint32")]
        public SDL_EventType type;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_TextEditingExtEvent.timestamp"]/*'/>
        [NativeTypeName("Uint32")]
        public uint timestamp;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_TextEditingExtEvent.windowID"]/*'/>
        [NativeTypeName("Uint32")]
        public uint windowID;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_TextEditingExtEvent.text"]/*'/>
        [NativeTypeName("char *")]
        public byte* text;

        /// <summary>Copies <c>text</c> into a string. NULL stays <see langword="null"/>.</summary>
        public readonly string? GetText() => text == null ? null : NativeText.Read((nint)text);

        /// <summary>The UTF-8 bytes of <c>text</c> where they are, without a copy. That memory has to stay alive and in its place. NULL has none.</summary>
        public readonly ReadOnlySpan<byte> GetTextBytes() => new ReadOnlySpan<byte>(text, NativeText.Length((nint)text));

        /// <summary>Frees <c>text</c> with <c>SDL_free</c> and sets it to NULL. Only the program that took the record from SDL may do this, once. A copy and a readonly variable keep the old address.</summary>
        public void FreeText()
        {
            SDL.SDL_free((nint)text);
            text = null;
        }

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_TextEditingExtEvent.start"]/*'/>
        [NativeTypeName("Sint32")]
        public int start;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_TextEditingExtEvent.length"]/*'/>
        [NativeTypeName("Sint32")]
        public int length;
    }
    #nullable restore

    #nullable enable
    /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_TextInputEvent"]/*'/>
    [StructLayout(LayoutKind.Sequential)]
    public unsafe partial struct SDL_TextInputEvent
    {
        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_TextInputEvent.type"]/*'/>
        [NativeTypeName("Uint32")]
        public SDL_EventType type;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_TextInputEvent.timestamp"]/*'/>
        [NativeTypeName("Uint32")]
        public uint timestamp;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_TextInputEvent.windowID"]/*'/>
        [NativeTypeName("Uint32")]
        public uint windowID;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_TextInputEvent.text"]/*'/>
        [NativeTypeName("char[32]")]
        public fixed byte text[32];

        /// <summary>Copies <c>text</c> into a string.</summary>
        public readonly string GetText()
        {
            fixed (byte* first = text)
            {
                var length = NativeText.Length(new ReadOnlySpan<byte>(first, 32));
                return System.Text.Encoding.UTF8.GetString(first, length);
            }
        }

        /// <summary>Copies the UTF-8 bytes of <c>text</c> and returns how many, at most 32. A target without room for them is refused.</summary>
        public readonly int GetTextBytes(Span<byte> target)
        {
            fixed (byte* first = text)
            {
                var length = NativeText.Length(new ReadOnlySpan<byte>(first, 32));
                new ReadOnlySpan<byte>(first, length).CopyTo(target);
                return length;
            }
        }
    }
    #nullable restore

    /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_MouseMotionEvent"]/*'/>
    [StructLayout(LayoutKind.Sequential)]
    public partial struct SDL_MouseMotionEvent
    {
        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_MouseMotionEvent.type"]/*'/>
        [NativeTypeName("Uint32")]
        public SDL_EventType type;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_MouseMotionEvent.timestamp"]/*'/>
        [NativeTypeName("Uint32")]
        public uint timestamp;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_MouseMotionEvent.windowID"]/*'/>
        [NativeTypeName("Uint32")]
        public uint windowID;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_MouseMotionEvent.which"]/*'/>
        [NativeTypeName("Uint32")]
        public uint which;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_MouseMotionEvent.state"]/*'/>
        [NativeTypeName("Uint32")]
        public SDL_MouseButtonFlags state;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_MouseMotionEvent.x"]/*'/>
        [NativeTypeName("Sint32")]
        public int x;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_MouseMotionEvent.y"]/*'/>
        [NativeTypeName("Sint32")]
        public int y;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_MouseMotionEvent.xrel"]/*'/>
        [NativeTypeName("Sint32")]
        public int xrel;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_MouseMotionEvent.yrel"]/*'/>
        [NativeTypeName("Sint32")]
        public int yrel;
    }

    /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_MouseButtonEvent"]/*'/>
    [StructLayout(LayoutKind.Sequential)]
    public partial struct SDL_MouseButtonEvent
    {
        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_MouseButtonEvent.type"]/*'/>
        [NativeTypeName("Uint32")]
        public SDL_EventType type;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_MouseButtonEvent.timestamp"]/*'/>
        [NativeTypeName("Uint32")]
        public uint timestamp;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_MouseButtonEvent.windowID"]/*'/>
        [NativeTypeName("Uint32")]
        public uint windowID;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_MouseButtonEvent.which"]/*'/>
        [NativeTypeName("Uint32")]
        public uint which;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_MouseButtonEvent.button"]/*'/>
        [NativeTypeName("Uint8")]
        public byte button;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_MouseButtonEvent.state"]/*'/>
        [NativeTypeName("Uint8")]
        public byte state;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_MouseButtonEvent.clicks"]/*'/>
        [NativeTypeName("Uint8")]
        public byte clicks;

        [NativeTypeName("Uint8")]
        public byte padding1;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_MouseButtonEvent.x"]/*'/>
        [NativeTypeName("Sint32")]
        public int x;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_MouseButtonEvent.y"]/*'/>
        [NativeTypeName("Sint32")]
        public int y;
    }

    /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_MouseWheelEvent"]/*'/>
    [StructLayout(LayoutKind.Sequential)]
    public partial struct SDL_MouseWheelEvent
    {
        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_MouseWheelEvent.type"]/*'/>
        [NativeTypeName("Uint32")]
        public SDL_EventType type;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_MouseWheelEvent.timestamp"]/*'/>
        [NativeTypeName("Uint32")]
        public uint timestamp;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_MouseWheelEvent.windowID"]/*'/>
        [NativeTypeName("Uint32")]
        public uint windowID;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_MouseWheelEvent.which"]/*'/>
        [NativeTypeName("Uint32")]
        public uint which;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_MouseWheelEvent.x"]/*'/>
        [NativeTypeName("Sint32")]
        public int x;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_MouseWheelEvent.y"]/*'/>
        [NativeTypeName("Sint32")]
        public int y;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_MouseWheelEvent.direction"]/*'/>
        [NativeTypeName("Uint32")]
        public SDL_MouseWheelDirection direction;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_MouseWheelEvent.preciseX"]/*'/>
        public float preciseX;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_MouseWheelEvent.preciseY"]/*'/>
        public float preciseY;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_MouseWheelEvent.mouseX"]/*'/>
        [NativeTypeName("Sint32")]
        public int mouseX;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_MouseWheelEvent.mouseY"]/*'/>
        [NativeTypeName("Sint32")]
        public int mouseY;
    }

    /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_JoyAxisEvent"]/*'/>
    [StructLayout(LayoutKind.Sequential)]
    public partial struct SDL_JoyAxisEvent
    {
        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_JoyAxisEvent.type"]/*'/>
        [NativeTypeName("Uint32")]
        public SDL_EventType type;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_JoyAxisEvent.timestamp"]/*'/>
        [NativeTypeName("Uint32")]
        public uint timestamp;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_JoyAxisEvent.which"]/*'/>
        [NativeTypeName("SDL_JoystickID")]
        public int which;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_JoyAxisEvent.axis"]/*'/>
        [NativeTypeName("Uint8")]
        public byte axis;

        [NativeTypeName("Uint8")]
        public byte padding1;

        [NativeTypeName("Uint8")]
        public byte padding2;

        [NativeTypeName("Uint8")]
        public byte padding3;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_JoyAxisEvent.value"]/*'/>
        [NativeTypeName("Sint16")]
        public short value;

        [NativeTypeName("Uint16")]
        public ushort padding4;
    }

    /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_JoyBallEvent"]/*'/>
    [StructLayout(LayoutKind.Sequential)]
    public partial struct SDL_JoyBallEvent
    {
        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_JoyBallEvent.type"]/*'/>
        [NativeTypeName("Uint32")]
        public SDL_EventType type;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_JoyBallEvent.timestamp"]/*'/>
        [NativeTypeName("Uint32")]
        public uint timestamp;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_JoyBallEvent.which"]/*'/>
        [NativeTypeName("SDL_JoystickID")]
        public int which;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_JoyBallEvent.ball"]/*'/>
        [NativeTypeName("Uint8")]
        public byte ball;

        [NativeTypeName("Uint8")]
        public byte padding1;

        [NativeTypeName("Uint8")]
        public byte padding2;

        [NativeTypeName("Uint8")]
        public byte padding3;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_JoyBallEvent.xrel"]/*'/>
        [NativeTypeName("Sint16")]
        public short xrel;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_JoyBallEvent.yrel"]/*'/>
        [NativeTypeName("Sint16")]
        public short yrel;
    }

    /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_JoyHatEvent"]/*'/>
    [StructLayout(LayoutKind.Sequential)]
    public partial struct SDL_JoyHatEvent
    {
        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_JoyHatEvent.type"]/*'/>
        [NativeTypeName("Uint32")]
        public SDL_EventType type;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_JoyHatEvent.timestamp"]/*'/>
        [NativeTypeName("Uint32")]
        public uint timestamp;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_JoyHatEvent.which"]/*'/>
        [NativeTypeName("SDL_JoystickID")]
        public int which;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_JoyHatEvent.hat"]/*'/>
        [NativeTypeName("Uint8")]
        public byte hat;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_JoyHatEvent.value"]/*'/>
        [NativeTypeName("Uint8")]
        public byte value;

        [NativeTypeName("Uint8")]
        public byte padding1;

        [NativeTypeName("Uint8")]
        public byte padding2;
    }

    /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_JoyButtonEvent"]/*'/>
    [StructLayout(LayoutKind.Sequential)]
    public partial struct SDL_JoyButtonEvent
    {
        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_JoyButtonEvent.type"]/*'/>
        [NativeTypeName("Uint32")]
        public SDL_EventType type;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_JoyButtonEvent.timestamp"]/*'/>
        [NativeTypeName("Uint32")]
        public uint timestamp;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_JoyButtonEvent.which"]/*'/>
        [NativeTypeName("SDL_JoystickID")]
        public int which;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_JoyButtonEvent.button"]/*'/>
        [NativeTypeName("Uint8")]
        public byte button;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_JoyButtonEvent.state"]/*'/>
        [NativeTypeName("Uint8")]
        public byte state;

        [NativeTypeName("Uint8")]
        public byte padding1;

        [NativeTypeName("Uint8")]
        public byte padding2;
    }

    /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_JoyDeviceEvent"]/*'/>
    [StructLayout(LayoutKind.Sequential)]
    public partial struct SDL_JoyDeviceEvent
    {
        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_JoyDeviceEvent.type"]/*'/>
        [NativeTypeName("Uint32")]
        public SDL_EventType type;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_JoyDeviceEvent.timestamp"]/*'/>
        [NativeTypeName("Uint32")]
        public uint timestamp;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_JoyDeviceEvent.which"]/*'/>
        [NativeTypeName("Sint32")]
        public int which;
    }

    /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_JoyBatteryEvent"]/*'/>
    [StructLayout(LayoutKind.Sequential)]
    public partial struct SDL_JoyBatteryEvent
    {
        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_JoyBatteryEvent.type"]/*'/>
        [NativeTypeName("Uint32")]
        public SDL_EventType type;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_JoyBatteryEvent.timestamp"]/*'/>
        [NativeTypeName("Uint32")]
        public uint timestamp;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_JoyBatteryEvent.which"]/*'/>
        [NativeTypeName("SDL_JoystickID")]
        public int which;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_JoyBatteryEvent.level"]/*'/>
        public SDL_JoystickPowerLevel level;
    }

    /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_ControllerAxisEvent"]/*'/>
    [StructLayout(LayoutKind.Sequential)]
    public partial struct SDL_ControllerAxisEvent
    {
        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_ControllerAxisEvent.type"]/*'/>
        [NativeTypeName("Uint32")]
        public SDL_EventType type;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_ControllerAxisEvent.timestamp"]/*'/>
        [NativeTypeName("Uint32")]
        public uint timestamp;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_ControllerAxisEvent.which"]/*'/>
        [NativeTypeName("SDL_JoystickID")]
        public int which;

        private byte _axis;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_ControllerAxisEvent.axis"]/*'/>
        [NativeTypeName("Uint8")]
        public SDL_GameControllerAxis axis
        {
            readonly get => (SDL_GameControllerAxis)_axis;
            set => _axis = unchecked((byte)value);
        }

        [NativeTypeName("Uint8")]
        public byte padding1;

        [NativeTypeName("Uint8")]
        public byte padding2;

        [NativeTypeName("Uint8")]
        public byte padding3;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_ControllerAxisEvent.value"]/*'/>
        [NativeTypeName("Sint16")]
        public short value;

        [NativeTypeName("Uint16")]
        public ushort padding4;
    }

    /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_ControllerButtonEvent"]/*'/>
    [StructLayout(LayoutKind.Sequential)]
    public partial struct SDL_ControllerButtonEvent
    {
        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_ControllerButtonEvent.type"]/*'/>
        [NativeTypeName("Uint32")]
        public SDL_EventType type;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_ControllerButtonEvent.timestamp"]/*'/>
        [NativeTypeName("Uint32")]
        public uint timestamp;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_ControllerButtonEvent.which"]/*'/>
        [NativeTypeName("SDL_JoystickID")]
        public int which;

        private byte _button;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_ControllerButtonEvent.button"]/*'/>
        [NativeTypeName("Uint8")]
        public SDL_GameControllerButton button
        {
            readonly get => (SDL_GameControllerButton)_button;
            set => _button = unchecked((byte)value);
        }

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_ControllerButtonEvent.state"]/*'/>
        [NativeTypeName("Uint8")]
        public byte state;

        [NativeTypeName("Uint8")]
        public byte padding1;

        [NativeTypeName("Uint8")]
        public byte padding2;
    }

    /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_ControllerDeviceEvent"]/*'/>
    [StructLayout(LayoutKind.Sequential)]
    public partial struct SDL_ControllerDeviceEvent
    {
        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_ControllerDeviceEvent.type"]/*'/>
        [NativeTypeName("Uint32")]
        public SDL_EventType type;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_ControllerDeviceEvent.timestamp"]/*'/>
        [NativeTypeName("Uint32")]
        public uint timestamp;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_ControllerDeviceEvent.which"]/*'/>
        [NativeTypeName("Sint32")]
        public int which;
    }

    /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_ControllerTouchpadEvent"]/*'/>
    [StructLayout(LayoutKind.Sequential)]
    public partial struct SDL_ControllerTouchpadEvent
    {
        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_ControllerTouchpadEvent.type"]/*'/>
        [NativeTypeName("Uint32")]
        public SDL_EventType type;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_ControllerTouchpadEvent.timestamp"]/*'/>
        [NativeTypeName("Uint32")]
        public uint timestamp;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_ControllerTouchpadEvent.which"]/*'/>
        [NativeTypeName("SDL_JoystickID")]
        public int which;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_ControllerTouchpadEvent.touchpad"]/*'/>
        [NativeTypeName("Sint32")]
        public int touchpad;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_ControllerTouchpadEvent.finger"]/*'/>
        [NativeTypeName("Sint32")]
        public int finger;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_ControllerTouchpadEvent.x"]/*'/>
        public float x;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_ControllerTouchpadEvent.y"]/*'/>
        public float y;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_ControllerTouchpadEvent.pressure"]/*'/>
        public float pressure;
    }

    #nullable enable
    /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_ControllerSensorEvent"]/*'/>
    [StructLayout(LayoutKind.Sequential)]
    public unsafe partial struct SDL_ControllerSensorEvent
    {
        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_ControllerSensorEvent.type"]/*'/>
        [NativeTypeName("Uint32")]
        public SDL_EventType type;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_ControllerSensorEvent.timestamp"]/*'/>
        [NativeTypeName("Uint32")]
        public uint timestamp;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_ControllerSensorEvent.which"]/*'/>
        [NativeTypeName("SDL_JoystickID")]
        public int which;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_ControllerSensorEvent.sensor"]/*'/>
        [NativeTypeName("Sint32")]
        public SDL_SensorType sensor;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_ControllerSensorEvent.data"]/*'/>
        [NativeTypeName("float[3]")]
        public _data_e__FixedBuffer data;

        [StructLayout(LayoutKind.Sequential)]
        public partial struct _data_e__FixedBuffer
        {
            public float e0;
            public float e1;
            public float e2;

            public unsafe float this[int index]
            {
                readonly get
                {
                    fixed (float* first = &e0)
                    {
                        return first[(uint)index < 3 ? index : throw new System.ArgumentOutOfRangeException(nameof(index))];
                    }
                }

                set
                {
                    fixed (float* first = &e0)
                    {
                        first[(uint)index < 3 ? index : throw new System.ArgumentOutOfRangeException(nameof(index))] = value;
                    }
                }
            }
        }

        private PointerAligned64 _timestamp_us;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_ControllerSensorEvent.timestamp_us"]/*'/>
        [NativeTypeName("Uint64")]
        public ulong timestamp_us
        {
            readonly get => _timestamp_us.Value;
            set => _timestamp_us.Value = value;
        }
    }
    #nullable restore

    /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_AudioDeviceEvent"]/*'/>
    [StructLayout(LayoutKind.Sequential)]
    public partial struct SDL_AudioDeviceEvent
    {
        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_AudioDeviceEvent.type"]/*'/>
        [NativeTypeName("Uint32")]
        public SDL_EventType type;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_AudioDeviceEvent.timestamp"]/*'/>
        [NativeTypeName("Uint32")]
        public uint timestamp;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_AudioDeviceEvent.which"]/*'/>
        [NativeTypeName("Uint32")]
        public uint which;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_AudioDeviceEvent.iscapture"]/*'/>
        [NativeTypeName("Uint8")]
        public byte iscapture;

        [NativeTypeName("Uint8")]
        public byte padding1;

        [NativeTypeName("Uint8")]
        public byte padding2;

        [NativeTypeName("Uint8")]
        public byte padding3;
    }

    /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_TouchFingerEvent"]/*'/>
    [StructLayout(LayoutKind.Sequential)]
    public partial struct SDL_TouchFingerEvent
    {
        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_TouchFingerEvent.type"]/*'/>
        [NativeTypeName("Uint32")]
        public SDL_EventType type;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_TouchFingerEvent.timestamp"]/*'/>
        [NativeTypeName("Uint32")]
        public uint timestamp;

        private PointerAligned64 _touchId;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_TouchFingerEvent.touchId"]/*'/>
        [NativeTypeName("SDL_TouchID")]
        public long touchId
        {
            readonly get => (long)_touchId.Value;
            set => _touchId.Value = (ulong)value;
        }

        private PointerAligned64 _fingerId;

        [NativeTypeName("SDL_FingerID")]
        public long fingerId
        {
            readonly get => (long)_fingerId.Value;
            set => _fingerId.Value = (ulong)value;
        }

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_TouchFingerEvent.x"]/*'/>
        public float x;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_TouchFingerEvent.y"]/*'/>
        public float y;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_TouchFingerEvent.dx"]/*'/>
        public float dx;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_TouchFingerEvent.dy"]/*'/>
        public float dy;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_TouchFingerEvent.pressure"]/*'/>
        public float pressure;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_TouchFingerEvent.windowID"]/*'/>
        [NativeTypeName("Uint32")]
        public uint windowID;
    }

    /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_MultiGestureEvent"]/*'/>
    [StructLayout(LayoutKind.Sequential)]
    public partial struct SDL_MultiGestureEvent
    {
        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_MultiGestureEvent.type"]/*'/>
        [NativeTypeName("Uint32")]
        public SDL_EventType type;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_MultiGestureEvent.timestamp"]/*'/>
        [NativeTypeName("Uint32")]
        public uint timestamp;

        private PointerAligned64 _touchId;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_MultiGestureEvent.touchId"]/*'/>
        [NativeTypeName("SDL_TouchID")]
        public long touchId
        {
            readonly get => (long)_touchId.Value;
            set => _touchId.Value = (ulong)value;
        }

        public float dTheta;

        public float dDist;

        public float x;

        public float y;

        [NativeTypeName("Uint16")]
        public ushort numFingers;

        [NativeTypeName("Uint16")]
        public ushort padding;
    }

    /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_DollarGestureEvent"]/*'/>
    [StructLayout(LayoutKind.Sequential)]
    public partial struct SDL_DollarGestureEvent
    {
        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_DollarGestureEvent.type"]/*'/>
        [NativeTypeName("Uint32")]
        public SDL_EventType type;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_DollarGestureEvent.timestamp"]/*'/>
        [NativeTypeName("Uint32")]
        public uint timestamp;

        private PointerAligned64 _touchId;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_DollarGestureEvent.touchId"]/*'/>
        [NativeTypeName("SDL_TouchID")]
        public long touchId
        {
            readonly get => (long)_touchId.Value;
            set => _touchId.Value = (ulong)value;
        }

        private PointerAligned64 _gestureId;

        [NativeTypeName("SDL_GestureID")]
        public long gestureId
        {
            readonly get => (long)_gestureId.Value;
            set => _gestureId.Value = (ulong)value;
        }

        [NativeTypeName("Uint32")]
        public uint numFingers;

        public float error;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_DollarGestureEvent.x"]/*'/>
        public float x;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_DollarGestureEvent.y"]/*'/>
        public float y;
    }

    #nullable enable
    /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_DropEvent"]/*'/>
    [StructLayout(LayoutKind.Sequential)]
    public unsafe partial struct SDL_DropEvent
    {
        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_DropEvent.type"]/*'/>
        [NativeTypeName("Uint32")]
        public SDL_EventType type;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_DropEvent.timestamp"]/*'/>
        [NativeTypeName("Uint32")]
        public uint timestamp;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_DropEvent.file"]/*'/>
        [NativeTypeName("char *")]
        public byte* file;

        /// <summary>Copies <c>file</c> into a string. NULL stays <see langword="null"/>.</summary>
        public readonly string? GetFile() => file == null ? null : NativeText.Read((nint)file);

        /// <summary>The UTF-8 bytes of <c>file</c> where they are, without a copy. That memory has to stay alive and in its place. NULL has none.</summary>
        public readonly ReadOnlySpan<byte> GetFileBytes() => new ReadOnlySpan<byte>(file, NativeText.Length((nint)file));

        /// <summary>Frees <c>file</c> with <c>SDL_free</c> and sets it to NULL. Only the program that took the record from SDL may do this, once. A copy and a readonly variable keep the old address.</summary>
        public void FreeFile()
        {
            SDL.SDL_free((nint)file);
            file = null;
        }

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_DropEvent.windowID"]/*'/>
        [NativeTypeName("Uint32")]
        public uint windowID;
    }
    #nullable restore

    #nullable enable
    /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_SensorEvent"]/*'/>
    [StructLayout(LayoutKind.Sequential)]
    public unsafe partial struct SDL_SensorEvent
    {
        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_SensorEvent.type"]/*'/>
        [NativeTypeName("Uint32")]
        public SDL_EventType type;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_SensorEvent.timestamp"]/*'/>
        [NativeTypeName("Uint32")]
        public uint timestamp;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_SensorEvent.which"]/*'/>
        [NativeTypeName("Sint32")]
        public int which;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_SensorEvent.data"]/*'/>
        [NativeTypeName("float[6]")]
        public _data_e__FixedBuffer data;

        [StructLayout(LayoutKind.Sequential)]
        public partial struct _data_e__FixedBuffer
        {
            public float e0;
            public float e1;
            public float e2;
            public float e3;
            public float e4;
            public float e5;

            public unsafe float this[int index]
            {
                readonly get
                {
                    fixed (float* first = &e0)
                    {
                        return first[(uint)index < 6 ? index : throw new System.ArgumentOutOfRangeException(nameof(index))];
                    }
                }

                set
                {
                    fixed (float* first = &e0)
                    {
                        first[(uint)index < 6 ? index : throw new System.ArgumentOutOfRangeException(nameof(index))] = value;
                    }
                }
            }
        }

        private PointerAligned64 _timestamp_us;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_SensorEvent.timestamp_us"]/*'/>
        [NativeTypeName("Uint64")]
        public ulong timestamp_us
        {
            readonly get => _timestamp_us.Value;
            set => _timestamp_us.Value = value;
        }
    }
    #nullable restore

    /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_QuitEvent"]/*'/>
    [StructLayout(LayoutKind.Sequential)]
    public partial struct SDL_QuitEvent
    {
        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_QuitEvent.type"]/*'/>
        [NativeTypeName("Uint32")]
        public SDL_EventType type;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_QuitEvent.timestamp"]/*'/>
        [NativeTypeName("Uint32")]
        public uint timestamp;
    }

    /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_UserEvent"]/*'/>
    [StructLayout(LayoutKind.Sequential)]
    public partial struct SDL_UserEvent
    {
        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_UserEvent.type"]/*'/>
        [NativeTypeName("Uint32")]
        public SDL_EventType type;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_UserEvent.timestamp"]/*'/>
        [NativeTypeName("Uint32")]
        public uint timestamp;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_UserEvent.windowID"]/*'/>
        [NativeTypeName("Uint32")]
        public uint windowID;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_UserEvent.code"]/*'/>
        [NativeTypeName("Sint32")]
        public int code;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_UserEvent.data1"]/*'/>
        [NativeTypeName("void*")]
        public nint data1;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_UserEvent.data2"]/*'/>
        [NativeTypeName("void*")]
        public nint data2;
    }

    /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_SysWMEvent"]/*'/>
    [StructLayout(LayoutKind.Sequential)]
    public unsafe partial struct SDL_SysWMEvent
    {
        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_SysWMEvent.type"]/*'/>
        [NativeTypeName("Uint32")]
        public SDL_EventType type;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_SysWMEvent.timestamp"]/*'/>
        [NativeTypeName("Uint32")]
        public uint timestamp;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_SysWMEvent.msg"]/*'/>
        public SDL_SysWMmsg msg;
    }

    /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_Event"]/*'/>
    [StructLayout(LayoutKind.Explicit)]
    public unsafe partial struct SDL_Event
    {
        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_Event.type"]/*'/>
        [FieldOffset(0)]
        [NativeTypeName("Uint32")]
        public SDL_EventType type;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_Event.common"]/*'/>
        [FieldOffset(0)]
        public SDL_CommonEvent common;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_Event.display"]/*'/>
        [FieldOffset(0)]
        public SDL_DisplayEvent display;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_Event.window"]/*'/>
        [FieldOffset(0)]
        public SDL_WindowEvent window;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_Event.key"]/*'/>
        [FieldOffset(0)]
        public SDL_KeyboardEvent key;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_Event.edit"]/*'/>
        [FieldOffset(0)]
        public SDL_TextEditingEvent edit;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_Event.editExt"]/*'/>
        [FieldOffset(0)]
        public SDL_TextEditingExtEvent editExt;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_Event.text"]/*'/>
        [FieldOffset(0)]
        public SDL_TextInputEvent text;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_Event.motion"]/*'/>
        [FieldOffset(0)]
        public SDL_MouseMotionEvent motion;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_Event.button"]/*'/>
        [FieldOffset(0)]
        public SDL_MouseButtonEvent button;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_Event.wheel"]/*'/>
        [FieldOffset(0)]
        public SDL_MouseWheelEvent wheel;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_Event.jaxis"]/*'/>
        [FieldOffset(0)]
        public SDL_JoyAxisEvent jaxis;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_Event.jball"]/*'/>
        [FieldOffset(0)]
        public SDL_JoyBallEvent jball;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_Event.jhat"]/*'/>
        [FieldOffset(0)]
        public SDL_JoyHatEvent jhat;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_Event.jbutton"]/*'/>
        [FieldOffset(0)]
        public SDL_JoyButtonEvent jbutton;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_Event.jdevice"]/*'/>
        [FieldOffset(0)]
        public SDL_JoyDeviceEvent jdevice;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_Event.jbattery"]/*'/>
        [FieldOffset(0)]
        public SDL_JoyBatteryEvent jbattery;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_Event.caxis"]/*'/>
        [FieldOffset(0)]
        public SDL_ControllerAxisEvent caxis;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_Event.cbutton"]/*'/>
        [FieldOffset(0)]
        public SDL_ControllerButtonEvent cbutton;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_Event.cdevice"]/*'/>
        [FieldOffset(0)]
        public SDL_ControllerDeviceEvent cdevice;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_Event.ctouchpad"]/*'/>
        [FieldOffset(0)]
        public SDL_ControllerTouchpadEvent ctouchpad;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_Event.csensor"]/*'/>
        [FieldOffset(0)]
        public SDL_ControllerSensorEvent csensor;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_Event.adevice"]/*'/>
        [FieldOffset(0)]
        public SDL_AudioDeviceEvent adevice;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_Event.sensor"]/*'/>
        [FieldOffset(0)]
        public SDL_SensorEvent sensor;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_Event.quit"]/*'/>
        [FieldOffset(0)]
        public SDL_QuitEvent quit;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_Event.user"]/*'/>
        [FieldOffset(0)]
        public SDL_UserEvent user;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_Event.syswm"]/*'/>
        [FieldOffset(0)]
        public SDL_SysWMEvent syswm;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_Event.tfinger"]/*'/>
        [FieldOffset(0)]
        public SDL_TouchFingerEvent tfinger;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_Event.mgesture"]/*'/>
        [FieldOffset(0)]
        public SDL_MultiGestureEvent mgesture;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_Event.dgesture"]/*'/>
        [FieldOffset(0)]
        public SDL_DollarGestureEvent dgesture;

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_Event.drop"]/*'/>
        [FieldOffset(0)]
        public SDL_DropEvent drop;

        [FieldOffset(0)]
        [NativeTypeName("Uint8[56]")]
        public fixed byte padding[56];
    }

    public enum SDL_eventaction : int
    {
        SDL_ADDEVENT,
        SDL_PEEKEVENT,
        SDL_GETEVENT,
    }

    #nullable enable
    /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_EventFilter"]/*'/>
    public delegate bool SDL_EventFilter(ref SDL_Event @event);

    public static unsafe partial class SDL
    {
        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_PumpEvents"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SDL_PumpEvents();

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_PeepEvents"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_PeepEvents(SDL_Event* events, int numevents, SDL_eventaction action, [NativeTypeName("Uint32")] SDL_EventType minType, [NativeTypeName("Uint32")] SDL_EventType maxType);

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_PeepEvents(Span{SDL_Event}, SDL_eventaction, SDL_EventType, SDL_EventType)"]/*'/>
        public static int SDL_PeepEvents(Span<SDL_Event> events, SDL_eventaction action, SDL_EventType minType, SDL_EventType maxType)
        {
            fixed (SDL_Event* eventsPointer = events)
            {
                return SDL_PeepEvents(eventsPointer, events.Length, action, minType, maxType);
            }
        }

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_HasEvent"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_bool SDL_HasEvent([NativeTypeName("Uint32")] SDL_EventType type);

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_HasEvents"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_bool SDL_HasEvents([NativeTypeName("Uint32")] SDL_EventType minType, [NativeTypeName("Uint32")] SDL_EventType maxType);

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_FlushEvent"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SDL_FlushEvent([NativeTypeName("Uint32")] SDL_EventType type);

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_FlushEvents"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SDL_FlushEvents([NativeTypeName("Uint32")] SDL_EventType minType, [NativeTypeName("Uint32")] SDL_EventType maxType);

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_PollEvent"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_PollEvent(SDL_Event* @event);

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_PollEvent(out SDL_Event)"]/*'/>
        public static int SDL_PollEvent(out SDL_Event @event)
        {
            SDL_Event eventValue = default;
            var result = SDL_PollEvent(&eventValue);
            @event = eventValue;
            return result;
        }

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_WaitEvent"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_WaitEvent(SDL_Event* @event);

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_WaitEvent(out SDL_Event)"]/*'/>
        public static int SDL_WaitEvent(out SDL_Event @event)
        {
            SDL_Event eventValue = default;
            var result = SDL_WaitEvent(&eventValue);
            @event = eventValue;
            return result;
        }

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_WaitEventTimeout"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_WaitEventTimeout(SDL_Event* @event, int timeout);

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_WaitEventTimeout(out SDL_Event, int)"]/*'/>
        public static int SDL_WaitEventTimeout(out SDL_Event @event, int timeout)
        {
            SDL_Event eventValue = default;
            var result = SDL_WaitEventTimeout(&eventValue, timeout);
            @event = eventValue;
            return result;
        }

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_PushEvent"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_PushEvent(SDL_Event* @event);

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_PushEvent(ref SDL_Event)"]/*'/>
        public static int SDL_PushEvent(ref SDL_Event @event)
        {
            fixed (SDL_Event* eventPointer = &@event)
            {
                return SDL_PushEvent(eventPointer);
            }
        }

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_SetEventFilter"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SDL_SetEventFilter([NativeTypeName("SDL_EventFilter")] delegate* unmanaged[Cdecl]<nint, SDL_Event*, int> filter, [NativeTypeName("void*")] nint userdata);

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_SetEventFilter(SDL_EventFilter?)"]/*'/>
        public static void SDL_SetEventFilter(SDL_EventFilter? filter)
        {
            if (filter is null)
            {
                SDL_SetEventFilter(null, 0);
                SDL_SetEventFilterCallbacks.Current = null;
                return;
            }

            SDL_SetEventFilterCallbacks.Current = filter;
            SDL_SetEventFilter(SDL_SetEventFilterCallbacks.Pointer, 0);
        }

        private static class SDL_SetEventFilterCallbacks
        {
            internal static volatile SDL_EventFilter? Current;
            [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
            private delegate int Native(nint userdata, SDL_Event* @event);
            private static readonly Native Rooted = Run;
            internal static delegate* unmanaged[Cdecl]<nint, SDL_Event*, int> Pointer => (delegate* unmanaged[Cdecl]<nint, SDL_Event*, int> )Marshal.GetFunctionPointerForDelegate(Rooted);

            private static int Run(nint userdata, SDL_Event* @event)
            {
                try
                {
                    return Current?.Invoke(ref *@event) == false ? 0 : 1;
                }
                catch (Exception error)
                {
                    CallbackFailure.End("SDL_SetEventFilter", error);
                    throw;
                }
            }
        }

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_GetEventFilter"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_bool SDL_GetEventFilter([NativeTypeName("SDL_EventFilter *")] delegate* unmanaged[Cdecl]<nint, SDL_Event*, int>* filter, [NativeTypeName("void **")] nint* userdata);

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_AddEventWatch"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SDL_AddEventWatch([NativeTypeName("SDL_EventFilter")] delegate* unmanaged[Cdecl]<nint, SDL_Event*, int> filter, [NativeTypeName("void*")] nint userdata);

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_AddEventWatch(SDL_EventFilter)"]/*'/>
        public static void SDL_AddEventWatch(SDL_EventFilter filter)
        {
            var number = SDL_AddEventWatchCallbacks.Table.Add(filter ?? throw new ArgumentNullException(nameof(filter)));
            SDL_AddEventWatch(SDL_AddEventWatchCallbacks.Pointer, number);
        }

        private static class SDL_AddEventWatchCallbacks
        {
            internal static readonly CallbackTable<SDL_EventFilter> Table = new CallbackTable<SDL_EventFilter>();
            [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
            private delegate int Native(nint userdata, SDL_Event* @event);
            private static readonly Native Rooted = Run;
            internal static delegate* unmanaged[Cdecl]<nint, SDL_Event*, int> Pointer => (delegate* unmanaged[Cdecl]<nint, SDL_Event*, int> )Marshal.GetFunctionPointerForDelegate(Rooted);

            private static int Run(nint userdata, SDL_Event* @event)
            {
                try
                {
                    return Table.Find(userdata)?.Invoke(ref *@event) == false ? 0 : 1;
                }
                catch (Exception error)
                {
                    CallbackFailure.End("SDL_AddEventWatch", error);
                    throw;
                }
            }
        }

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_DelEventWatch"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SDL_DelEventWatch([NativeTypeName("SDL_EventFilter")] delegate* unmanaged[Cdecl]<nint, SDL_Event*, int> filter, [NativeTypeName("void*")] nint userdata);

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_DelEventWatch(SDL_EventFilter)"]/*'/>
        public static void SDL_DelEventWatch(SDL_EventFilter filter)
        {
            var number = SDL_AddEventWatchCallbacks.Table.Take(filter);
            if (number != 0)
            {
                SDL_DelEventWatch(SDL_AddEventWatchCallbacks.Pointer, number);
            }
        }

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_FilterEvents"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SDL_FilterEvents([NativeTypeName("SDL_EventFilter")] delegate* unmanaged[Cdecl]<nint, SDL_Event*, int> filter, [NativeTypeName("void*")] nint userdata);

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_FilterEvents(SDL_EventFilter)"]/*'/>
        public static void SDL_FilterEvents(SDL_EventFilter filter)
        {
            var number = SDL_FilterEventsCallbacks.Table.Add(filter ?? throw new ArgumentNullException(nameof(filter)));
            SDL_FilterEvents(SDL_FilterEventsCallbacks.Pointer, number);
            SDL_FilterEventsCallbacks.Table.Remove(number);
        }

        private static class SDL_FilterEventsCallbacks
        {
            internal static readonly CallbackTable<SDL_EventFilter> Table = new CallbackTable<SDL_EventFilter>();
            [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
            private delegate int Native(nint userdata, SDL_Event* @event);
            private static readonly Native Rooted = Run;
            internal static delegate* unmanaged[Cdecl]<nint, SDL_Event*, int> Pointer => (delegate* unmanaged[Cdecl]<nint, SDL_Event*, int> )Marshal.GetFunctionPointerForDelegate(Rooted);

            private static int Run(nint userdata, SDL_Event* @event)
            {
                try
                {
                    return Table.Find(userdata)?.Invoke(ref *@event) == false ? 0 : 1;
                }
                catch (Exception error)
                {
                    CallbackFailure.End("SDL_FilterEvents", error);
                    throw;
                }
            }
        }

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_EventState"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        [return: NativeTypeName("Uint8")]
        public static extern byte SDL_EventState([NativeTypeName("Uint32")] SDL_EventType type, int state);

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_RegisterEvents"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        [return: NativeTypeName("Uint32")]
        public static extern SDL_EventType SDL_RegisterEvents(int numevents);

        [NativeTypeName("#define SDL_RELEASED 0")]
        public const int SDL_RELEASED = 0;

        [NativeTypeName("#define SDL_PRESSED 1")]
        public const int SDL_PRESSED = 1;

        [NativeTypeName("#define SDL_TEXTEDITINGEVENT_TEXT_SIZE (32)")]
        public const int SDL_TEXTEDITINGEVENT_TEXT_SIZE = (32);

        /// <include file='../Documentation/SDL_events.xml' path='doc/member[@name="SDL_TEXTINPUTEVENT_TEXT_SIZE"]/*'/>
        [NativeTypeName("#define SDL_TEXTINPUTEVENT_TEXT_SIZE (32)")]
        public const int SDL_TEXTINPUTEVENT_TEXT_SIZE = (32);

        [NativeTypeName("#define SDL_QUERY -1")]
        public const int SDL_QUERY = -1;

        [NativeTypeName("#define SDL_IGNORE 0")]
        public const int SDL_IGNORE = 0;

        [NativeTypeName("#define SDL_DISABLE 0")]
        public const int SDL_DISABLE = 0;

        [NativeTypeName("#define SDL_ENABLE 1")]
        public const int SDL_ENABLE = 1;
    }
    #nullable restore
}
