using System.Buffers;
using System.Runtime.InteropServices;
using System.Text;

namespace Janset.SDL2;

/// <summary>
/// The text of one native call, with a zero at the end. It stands on the stack of the caller, in an array borrowed from the
/// shared pool, or where it was when the bytes already hold a zero; those must not change during the call.
/// </summary>
[StructLayout(LayoutKind.Auto)]
internal readonly ref struct NativeText
{
    public const int StackSize = 256;

    private readonly ReadOnlySpan<byte> _bytes;
    private readonly byte[]? _borrowed;

    public NativeText(string? text, Span<byte> stack, bool latin1 = false)
    {
        _borrowed = null;
        _bytes = default;

        if (text is null)
        {
            return;
        }

        if (latin1)
        {
            RefuseOutsideLatin1(text);
        }

        // A UTF-16 unit takes at most three bytes of UTF-8.
        var size = checked((text.Length * 3) + 1);
#if NET
        var target = stack;

        if (size > stack.Length)
        {
            _borrowed = ArrayPool<byte>.Shared.Rent(size);
            target = _borrowed;
        }

        var length = latin1 ? WriteLatin1(text, target) : Encoding.UTF8.GetBytes(text, target);
#else
        // The encoder of these frameworks writes to an array or to a pointer, not to a span.
        _borrowed = ArrayPool<byte>.Shared.Rent(size);
        var target = _borrowed;
        var length = latin1 ? WriteLatin1(text, target) : Encoding.UTF8.GetBytes(text, 0, text.Length, target, 0);
#endif
        target[length] = 0;
        _bytes = target;
    }

    public NativeText(ReadOnlySpan<byte> text, Span<byte> stack)
    {
        _borrowed = null;
        _bytes = text;

        // The byte behind the span is not ours to read, so the zero has to be inside it.
        if (text.IndexOf((byte)0) >= 0)
        {
            return;
        }

        var target = stack;

        if (text.Length >= stack.Length)
        {
            _borrowed = ArrayPool<byte>.Shared.Rent(checked(text.Length + 1));
            target = _borrowed;
        }

        text.CopyTo(target);
        target[text.Length] = 0;
        _bytes = target;
    }

    /// <summary>Copies text that native code owns. The caller has ruled out NULL.</summary>
    public static string Read(nint text)
    {
#if NET
        return Marshal.PtrToStringUTF8(text) ?? string.Empty;
#else
        var length = Length(text);
        var bytes = ArrayPool<byte>.Shared.Rent(length);
        Marshal.Copy(text, bytes, 0, length);
        var result = Encoding.UTF8.GetString(bytes, 0, length);
        ArrayPool<byte>.Shared.Return(bytes);
        return result;
#endif
    }

    /// <summary>The same for UTF-8 of the caller, which ends at its first zero as in C.</summary>
    public static string Read(ReadOnlySpan<byte> text)
    {
        var end = text.IndexOf((byte)0);
#if NET
        return Encoding.UTF8.GetString(end < 0 ? text : text[..end]);
#else
        return Encoding.UTF8.GetString(text.ToArray(), 0, end < 0 ? text.Length : end);
#endif
    }

    /// <summary>The same for text that SDL allocated for the caller.</summary>
    public static string ReadAndFree(nint text)
    {
        try
        {
            return Read(text);
        }
        finally
        {
            SDL.SDL_free(text);
        }
    }

    /// <summary>The bytes before the zero of a text that native code owns. No text has none.</summary>
    public static int Length(nint text)
    {
        var length = 0;

        while (text != 0 && Marshal.ReadByte(text, length) != 0)
        {
            length = checked(length + 1);
        }

        return length;
    }

    /// <summary>The bytes before the zero of a text in an array, which a full one does not have.</summary>
    public static int Length(ReadOnlySpan<byte> array) => array.IndexOf((byte)0) is >= 0 and var length ? length : array.Length;

    /// <summary>Lets <see langword="fixed"/> take the address. No text gives a null pointer.</summary>
    public ref readonly byte GetPinnableReference() => ref MemoryMarshal.GetReference(_bytes);

    public void Dispose()
    {
        if (_borrowed is not null)
        {
            ArrayPool<byte>.Shared.Return(_borrowed);
        }
    }

    /// <summary>Before anything is borrowed, because a constructor that throws cannot give it back.</summary>
    private static void RefuseOutsideLatin1(string text)
    {
        foreach (var character in text)
        {
            if (character > byte.MaxValue)
            {
                throw new ArgumentException("The function takes Latin-1, and the text holds a character outside it.", nameof(text));
            }
        }
    }

    private static int WriteLatin1(string text, Span<byte> target)
    {
        for (var i = 0; i < text.Length; i++)
        {
            target[i] = (byte)text[i];
        }

        return text.Length;
    }
}
