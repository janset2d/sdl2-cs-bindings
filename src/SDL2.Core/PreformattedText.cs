using System.Buffers;
using System.Runtime.InteropServices;
using System.Text;

namespace Janset.SDL2;

/// <summary>
/// A message as the format of a C printf without arguments: UTF-8, every percent sign doubled, NUL at the end.
/// The bytes are borrowed from the shared pool, so a log call that SDL filters out leaves nothing behind.
/// </summary>
[StructLayout(LayoutKind.Auto)]
internal readonly ref struct PreformattedText
{
    public PreformattedText(string message)
    {
        var text = message ?? throw new ArgumentNullException(nameof(message));

        if (text.AsSpan().IndexOf('\0') >= 0)
        {
            throw new ArgumentException("The message contains an embedded NUL character.", nameof(message));
        }

        // A UTF-16 unit takes at most three bytes, a doubled percent sign two.
        Format = ArrayPool<byte>.Shared.Rent(checked((text.Length * 3) + 1));
        DoublePercentSigns(Format, Encoding.UTF8.GetBytes(text, 0, text.Length, Format, 0));
    }

    public byte[] Format { get; }

    public void Dispose() => ArrayPool<byte>.Shared.Return(Format);

    private static void DoublePercentSigns(byte[] text, int length)
    {
        var target = length;

        for (var i = 0; i < length; i++)
        {
            target += text[i] == '%' ? 1 : 0;
        }

        text[target] = 0;

        // From the end, so that no byte is overwritten before it moved.
        for (var source = length - 1; target > source + 1; source--)
        {
            text[--target] = text[source];

            if (text[source] == '%')
            {
                text[--target] = (byte)'%';
            }
        }
    }
}
