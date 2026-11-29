namespace Janset.SDL2.ApiSnapshot;

/// <summary>A callback stored in a field.</summary>
public unsafe struct CallbackShapeFields
{
    public delegate* unmanaged[Cdecl]<nint, byte*, int, void> callback;
}
