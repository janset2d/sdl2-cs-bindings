using System.Runtime.InteropServices;

namespace Janset.SDL2.ApiSnapshot.PolicyFixtures.Violations;

/// <summary>A native import outside the family class.</summary>
public static class Raw
{
    [DllImport("policy-fixture", ExactSpelling = true)]
    [DefaultDllImportSearchPaths(DllImportSearchPath.SafeDirectories)]
    public static extern void Import();
}
