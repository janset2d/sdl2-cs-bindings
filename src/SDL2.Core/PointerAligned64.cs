using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Janset.SDL2;

/// <summary>Eight bytes with the alignment of a pointer, which is how the SDL headers pack a 64-bit member on Windows.</summary>
[StructLayout(LayoutKind.Explicit, Size = 8)]
internal struct PointerAligned64
{
    [FieldOffset(0)]
    private readonly unsafe nint _alignment;

    [FieldOffset(0)]
    private unsafe uint _low;

    [FieldOffset(4)]
    private unsafe uint _high;

    public ulong Value
    {
        readonly get
        {
            unsafe
            {
                return Unsafe.ReadUnaligned<ulong>(ref Unsafe.As<PointerAligned64, byte>(ref Unsafe.AsRef(in this)));
            }
        }
        set
        {
            unsafe
            {
                _low = (uint)value;
                _high = (uint)(value >> 32);
            }
        }
    }
}
