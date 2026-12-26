namespace Janset.SDL2.ApiSnapshot;

/// <summary>One callback of each method shape: a parameter, a return and a pointer to a callback slot.</summary>
public static unsafe class CallbackShapes
{
    public static void Parameter(delegate* unmanaged[Cdecl]<int, nint, void> callback) => callback(0, 0);

    public static delegate* unmanaged[Cdecl]<nint, int> Return() => null;

    public static void PointerToCallback(delegate* unmanaged[Cdecl]<int, void>* slot) => *slot = null;
}
