namespace PackageValidationFixture;

/// <summary>An enum, whose inherited interfaces differ by framework, and members that some frameworks lack.</summary>
public enum PackageValidationShapes
{
    None,
#if MISSING_ON_NET472 && !NET472
    AbsentOnNet472,
#endif
#if ONLY_ON_NET472 && NET472
    PresentOnNet472,
#endif
#if MISSING_ON_NET11 && !NET11_0
    AbsentOnNet11,
#endif
}
