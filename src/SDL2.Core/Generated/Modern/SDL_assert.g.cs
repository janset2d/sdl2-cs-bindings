using System.Runtime.InteropServices;
using System.Runtime.CompilerServices;

namespace Janset.SDL2
{
    public enum SDL_AssertState : int
    {
        SDL_ASSERTION_RETRY,
        SDL_ASSERTION_BREAK,
        SDL_ASSERTION_ABORT,
        SDL_ASSERTION_IGNORE,
        SDL_ASSERTION_ALWAYS_IGNORE,
    }

    [StructLayout(LayoutKind.Sequential)]
    public partial struct SDL_AssertData
    {
        public int always_ignore;

        [NativeTypeName("unsigned int")]
        public uint trigger_count;

        [NativeTypeName("const char *")]
        public unsafe byte* condition;

        [NativeTypeName("const char *")]
        public unsafe byte* filename;

        public int linenum;

        [NativeTypeName("const char *")]
        public unsafe byte* function;

        [NativeTypeName("const struct SDL_AssertData *")]
        public unsafe SDL_AssertData* next;
    }

    #nullable enable
    [StructLayout(LayoutKind.Sequential)]
    public readonly partial struct SDL_AssertDataPtr : IEquatable<SDL_AssertDataPtr>
    {
        private readonly unsafe nint _value;

        public unsafe SDL_AssertDataPtr(SDL_AssertData* value) 
        {
            unsafe
            {
                _value = (nint)value;
            }
        }

        public static SDL_AssertDataPtr Null => default;

        public SDL_AssertData* Value => unsafe((SDL_AssertData*)_value);

        public bool IsNull => unsafe(_value == 0);

        public bool IsNotNull => unsafe(_value != 0);

        public int always_ignore => unsafe(Value->always_ignore);

        public uint trigger_count => unsafe(Value->trigger_count);

        public ReadOnlySpan<byte> condition => unsafe(new ReadOnlySpan<byte>(Value->condition, NativeText.Length((nint)Value->condition)));

        public string GetCondition() => unsafe(Value->condition == null ? string.Empty : NativeText.Read((nint)Value->condition));

        public ReadOnlySpan<byte> filename => unsafe(new ReadOnlySpan<byte>(Value->filename, NativeText.Length((nint)Value->filename)));

        public string GetFilename() => unsafe(Value->filename == null ? string.Empty : NativeText.Read((nint)Value->filename));

        public int linenum => unsafe(Value->linenum);

        public ReadOnlySpan<byte> function => unsafe(new ReadOnlySpan<byte>(Value->function, NativeText.Length((nint)Value->function)));

        public string GetFunction() => unsafe(Value->function == null ? string.Empty : NativeText.Read((nint)Value->function));

        public SDL_AssertDataPtr next => unsafe(Value->next);

        public bool Equals(SDL_AssertDataPtr other) => unsafe(_value == other._value);

        public override bool Equals(object? obj) => unsafe(obj is SDL_AssertDataPtr other && Equals(other));

        public override int GetHashCode() => unsafe(_value.GetHashCode());

        public static bool operator ==(SDL_AssertDataPtr left, SDL_AssertDataPtr right) => left.Equals(right);

        public static bool operator !=(SDL_AssertDataPtr left, SDL_AssertDataPtr right) => !left.Equals(right);

        public static unsafe implicit operator SDL_AssertDataPtr(SDL_AssertData* value) => unsafe(new SDL_AssertDataPtr(value));

        public static implicit operator SDL_AssertData*(SDL_AssertDataPtr value) => unsafe(value.Value);

        public static unsafe explicit operator SDL_AssertDataPtr(nint value) => unsafe(new SDL_AssertDataPtr((SDL_AssertData*)value));

        public static explicit operator nint(SDL_AssertDataPtr value) => unsafe(value._value);
    }
    #nullable restore

    public static partial class SDL
    {
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static unsafe partial SDL_AssertState SDL_ReportAssertion(SDL_AssertDataPtr param0, [NativeTypeName("const char *")] byte* param1, [NativeTypeName("const char *")] byte* param2, int param3);

        /// <remarks>An exception must not leave the callback: on Windows it ends the call of SDL halfway and leaves the lock of SDL held.</remarks>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static unsafe partial void SDL_SetAssertionHandler([NativeTypeName("SDL_AssertionHandler")] delegate* unmanaged[Cdecl]<SDL_AssertData*, nint, SDL_AssertState> handler, [NativeTypeName("void*")] nint userdata);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("SDL_AssertionHandler")]
        public static safe partial delegate* unmanaged[Cdecl]<SDL_AssertData*, nint, SDL_AssertState> SDL_GetDefaultAssertionHandler();

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("SDL_AssertionHandler")]
        public static unsafe partial delegate* unmanaged[Cdecl]<SDL_AssertData*, nint, SDL_AssertState> SDL_GetAssertionHandler([NativeTypeName("void **")] nint* puserdata);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("const SDL_AssertData *")]
        public static safe partial SDL_AssertDataPtr SDL_GetAssertionReport();

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial void SDL_ResetAssertionReport();
    }
}
