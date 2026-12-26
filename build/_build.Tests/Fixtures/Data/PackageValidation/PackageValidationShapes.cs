namespace PackageValidationFixture;

/// <summary>Members whose presence differs by target framework.</summary>
public static class PackageValidationShapes
{
    /// <summary>Present on every target framework.</summary>
    public static int Kept(int value) => value;

#if MISSING_ON_NET472 && !NET472
    /// <summary>Absent from the net472 asset only.</summary>
    public static int AbsentOnNet472(int value) => value;
#endif

#if ONLY_ON_NET472 && NET472
    /// <summary>Present on the net472 asset only.</summary>
    public static int PresentOnNet472(int value) => value;
#endif

#if MISSING_ON_NET11 && !NET11_0
    /// <summary>Absent from the net11.0 asset only.</summary>
    public static int AbsentOnNet11(int value) => value;
#endif

#if MISSING_ON_NET10 && !NET10_0
    /// <summary>Absent from the net10.0 asset only.</summary>
    public static int AbsentOnNet10(int value) => value;
#endif
}
