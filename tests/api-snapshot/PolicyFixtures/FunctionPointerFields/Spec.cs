namespace Janset.SDL2.ApiSnapshot.PolicyFixtures.FunctionPointerFields;

/// <summary>A struct with a public function-pointer field and a by-value filter chain.</summary>
public unsafe struct Spec
{
    public delegate* unmanaged[Cdecl]<nint, byte*, int, void> Callback;
    public FilterChain Chain;
}
