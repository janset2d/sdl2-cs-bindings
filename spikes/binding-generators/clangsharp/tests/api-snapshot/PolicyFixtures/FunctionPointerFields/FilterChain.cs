namespace Janset.SDL2.ApiSnapshot.PolicyFixtures.FunctionPointerFields;

/// <summary>A struct with a private function-pointer field.</summary>
public readonly unsafe struct FilterChain
{
    private readonly delegate* unmanaged[Cdecl]<Spec*, ushort, void> _first;

    public FilterChain(delegate* unmanaged[Cdecl]<Spec*, ushort, void> first) => _first = first;

    public delegate* unmanaged[Cdecl]<Spec*, ushort, void> First => _first;
}
