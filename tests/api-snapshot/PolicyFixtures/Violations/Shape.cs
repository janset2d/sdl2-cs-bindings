using System.Runtime.InteropServices;

namespace Janset.SDL2.ApiSnapshot.PolicyFixtures.Violations;

/// <summary>A public structure with a C long field and an explicit layout that no union needs.</summary>
[StructLayout(LayoutKind.Explicit)]
public struct Shape
{
    [FieldOffset(0)]
    public CULong Width;
}
