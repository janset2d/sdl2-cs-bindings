namespace Janset.SDL2.ApiSnapshot;

/// <summary>The shapes of <see cref="CallbackShapes"/> with exactly one change per callback.</summary>
public static unsafe class CallbackShapesChanged
{
    public static void Parameter(delegate* unmanaged[Stdcall]<int, nint, void> callback) => callback(0, 0);

    public static delegate* unmanaged[Cdecl]<nint, uint> Return() => null;

    public static void PointerToCallback(delegate* unmanaged[Cdecl]<int, int, void>* slot) => *slot = null;
}
