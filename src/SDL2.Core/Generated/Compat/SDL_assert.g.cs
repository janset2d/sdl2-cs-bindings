using System;
using System.Runtime.InteropServices;

namespace Janset.SDL2
{
    public enum SDL_AssertState : int
    {
        /// <include file='../Documentation/SDL_assert.xml' path='doc/member[@name="SDL_AssertState.SDL_ASSERTION_RETRY"]/*'/>
        SDL_ASSERTION_RETRY,
        /// <include file='../Documentation/SDL_assert.xml' path='doc/member[@name="SDL_AssertState.SDL_ASSERTION_BREAK"]/*'/>
        SDL_ASSERTION_BREAK,
        /// <include file='../Documentation/SDL_assert.xml' path='doc/member[@name="SDL_AssertState.SDL_ASSERTION_ABORT"]/*'/>
        SDL_ASSERTION_ABORT,
        /// <include file='../Documentation/SDL_assert.xml' path='doc/member[@name="SDL_AssertState.SDL_ASSERTION_IGNORE"]/*'/>
        SDL_ASSERTION_IGNORE,
        /// <include file='../Documentation/SDL_assert.xml' path='doc/member[@name="SDL_AssertState.SDL_ASSERTION_ALWAYS_IGNORE"]/*'/>
        SDL_ASSERTION_ALWAYS_IGNORE,
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe partial struct SDL_AssertData
    {
        public int always_ignore;

        [NativeTypeName("unsigned int")]
        public uint trigger_count;

        [NativeTypeName("const char *")]
        public byte* condition;

        [NativeTypeName("const char *")]
        public byte* filename;

        public int linenum;

        [NativeTypeName("const char *")]
        public byte* function;

        [NativeTypeName("const struct SDL_AssertData *")]
        public SDL_AssertData* next;
    }

    #nullable enable
    [StructLayout(LayoutKind.Sequential)]
    public readonly unsafe partial struct SDL_AssertDataPtr : IEquatable<SDL_AssertDataPtr>
    {
        private readonly nint _value;

        public SDL_AssertDataPtr(SDL_AssertData* value) => _value = (nint)value;

        public static SDL_AssertDataPtr Null => default;

        public SDL_AssertData* Value => (SDL_AssertData*)_value;

        public bool IsNull => _value == 0;

        public bool IsNotNull => _value != 0;

        public int always_ignore => Value->always_ignore;

        public uint trigger_count => Value->trigger_count;

        public ReadOnlySpan<byte> condition => new ReadOnlySpan<byte>(Value->condition, NativeText.Length((nint)Value->condition));

        public string GetCondition() => Value->condition == null ? string.Empty : NativeText.Read((nint)Value->condition);

        public ReadOnlySpan<byte> filename => new ReadOnlySpan<byte>(Value->filename, NativeText.Length((nint)Value->filename));

        public string GetFilename() => Value->filename == null ? string.Empty : NativeText.Read((nint)Value->filename);

        public int linenum => Value->linenum;

        public ReadOnlySpan<byte> function => new ReadOnlySpan<byte>(Value->function, NativeText.Length((nint)Value->function));

        public string GetFunction() => Value->function == null ? string.Empty : NativeText.Read((nint)Value->function);

        public SDL_AssertDataPtr next => Value->next;

        public bool Equals(SDL_AssertDataPtr other) => _value == other._value;

        public override bool Equals(object? obj) => obj is SDL_AssertDataPtr other && Equals(other);

        public override int GetHashCode() => _value.GetHashCode();

        public static bool operator ==(SDL_AssertDataPtr left, SDL_AssertDataPtr right) => left.Equals(right);

        public static bool operator !=(SDL_AssertDataPtr left, SDL_AssertDataPtr right) => !left.Equals(right);

        public static implicit operator SDL_AssertDataPtr(SDL_AssertData* value) => new SDL_AssertDataPtr(value);

        public static implicit operator SDL_AssertData*(SDL_AssertDataPtr value) => value.Value;

        public static explicit operator SDL_AssertDataPtr(nint value) => new SDL_AssertDataPtr((SDL_AssertData*)value);

        public static explicit operator nint(SDL_AssertDataPtr value) => value._value;
    }
    #nullable restore

    #nullable enable
    /// <include file='../Documentation/SDL_assert.xml' path='doc/member[@name="SDL_AssertionHandler"]/*'/>
    public delegate SDL_AssertState SDL_AssertionHandler(SDL_AssertDataPtr data);

    public static unsafe partial class SDL
    {
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_AssertState SDL_ReportAssertion(SDL_AssertDataPtr param0, [NativeTypeName("const char *")] byte* param1, [NativeTypeName("const char *")] byte* param2, int param3);

        /// <include file='../Documentation/SDL_assert.xml' path='doc/member[@name="SDL_SetAssertionHandler"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SDL_SetAssertionHandler([NativeTypeName("SDL_AssertionHandler")] delegate* unmanaged[Cdecl]<SDL_AssertData*, nint, SDL_AssertState> handler, [NativeTypeName("void*")] nint userdata);

        /// <include file='../Documentation/SDL_assert.xml' path='doc/member[@name="SDL_SetAssertionHandler(SDL_AssertionHandler?)"]/*'/>
        public static void SDL_SetAssertionHandler(SDL_AssertionHandler? handler)
        {
            if (handler is null)
            {
                SDL_SetAssertionHandler(null, 0);
                SDL_SetAssertionHandlerCallbacks.Current = null;
                return;
            }

            SDL_SetAssertionHandlerCallbacks.Current = handler;
            SDL_SetAssertionHandler(SDL_SetAssertionHandlerCallbacks.Pointer, 0);
        }

        private static class SDL_SetAssertionHandlerCallbacks
        {
            internal static volatile SDL_AssertionHandler? Current;
            [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
            private delegate SDL_AssertState Native(SDL_AssertData* data, nint userdata);
            private static readonly Native Rooted = Run;
            internal static delegate* unmanaged[Cdecl]<SDL_AssertData*, nint, SDL_AssertState> Pointer => (delegate* unmanaged[Cdecl]<SDL_AssertData*, nint, SDL_AssertState> )Marshal.GetFunctionPointerForDelegate(Rooted);

            private static SDL_AssertState Run(SDL_AssertData* data, nint userdata)
            {
                try
                {
                    return Current?.Invoke(data) ?? default;
                }
                catch (Exception error)
                {
                    CallbackFailure.End("SDL_SetAssertionHandler", error);
                    throw;
                }
            }
        }

        /// <include file='../Documentation/SDL_assert.xml' path='doc/member[@name="SDL_GetDefaultAssertionHandler"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        [return: NativeTypeName("SDL_AssertionHandler")]
        public static extern delegate* unmanaged[Cdecl]<SDL_AssertData*, nint, SDL_AssertState> SDL_GetDefaultAssertionHandler();

        /// <include file='../Documentation/SDL_assert.xml' path='doc/member[@name="SDL_GetAssertionHandler"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        [return: NativeTypeName("SDL_AssertionHandler")]
        public static extern delegate* unmanaged[Cdecl]<SDL_AssertData*, nint, SDL_AssertState> SDL_GetAssertionHandler([NativeTypeName("void **")] nint* puserdata);

        /// <include file='../Documentation/SDL_assert.xml' path='doc/member[@name="SDL_GetAssertionReport"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        [return: NativeTypeName("const SDL_AssertData *")]
        public static extern SDL_AssertDataPtr SDL_GetAssertionReport();

        /// <include file='../Documentation/SDL_assert.xml' path='doc/member[@name="SDL_ResetAssertionReport"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SDL_ResetAssertionReport();
    }
    #nullable restore
}
