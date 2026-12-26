namespace Build.Validation.Models;

/// <summary>
/// One cross-family dependency check: satellite family → declared dependency family.
/// Release-guardrails [G58].
/// </summary>
/// <param name="DependentFamily">The family with a <c>depends_on</c> entry that is being
/// validated (e.g., <c>sdl2-image</c>).</param>
/// <param name="DependencyFamily">The declared dependency family (e.g., <c>sdl2-core</c>).</param>
/// <param name="ExpectedMinVersion">The lower bound that the satellite declares for the dependency:
/// the dependency's own version in this run. Null when the run does not have one.</param>
/// <param name="Status">Outcome of the resolvability check.</param>
/// <param name="ErrorMessage">Human-readable explanation when
/// <see cref="IsError"/> is <see langword="true"/>.</param>
public sealed record CrossFamilyDependencyCheck(
    string DependentFamily,
    string DependencyFamily,
    string? ExpectedMinVersion,
    CrossFamilyDependencyCheckStatus Status,
    string? ErrorMessage)
{
    public bool IsError => Status is CrossFamilyDependencyCheckStatus.Missing or CrossFamilyDependencyCheckStatus.FeedProbeFailed;
}
