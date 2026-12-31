namespace Build.Validation.Models;

/// <summary>
/// Outcome of a single cross-family dependency resolvability check (release-guardrails [G58]).
/// Each satellite family's <c>depends_on</c> entry must be in the resolved version set.
/// </summary>
public enum CrossFamilyDependencyCheckStatus
{
    /// <summary>Dependency family is present in the current invocation's version set.</summary>
    InScope,

    /// <summary>Dependency family is not in the current invocation's version set. Fail the invocation.</summary>
    Missing,
}
