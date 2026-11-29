namespace Janset.SDL2.FrameworkCallbacks;

/// <summary>The leading five fields of <c>SDL_RWops</c>, typed as the header declares them.</summary>
public unsafe struct FrameworkRWops
{
    public delegate* unmanaged[Cdecl]<FrameworkRWops*, long> size;
    public delegate* unmanaged[Cdecl]<FrameworkRWops*, long, int, long> seek;
    public delegate* unmanaged[Cdecl]<FrameworkRWops*, void*, nuint, nuint, nuint> read;
    public delegate* unmanaged[Cdecl]<FrameworkRWops*, void*, nuint, nuint, nuint> write;
    public delegate* unmanaged[Cdecl]<FrameworkRWops*, int> close;
}
