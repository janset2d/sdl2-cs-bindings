namespace Janset.SDL2.ApiSnapshot;

/// <summary>The field of <see cref="CallbackShapeFields"/> with one changed parameter type.</summary>
public unsafe struct CallbackShapeFieldsChanged
{
    public delegate* unmanaged[Cdecl]<nint, byte*, uint, void> callback;
}
