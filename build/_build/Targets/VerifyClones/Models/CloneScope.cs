namespace Build.Targets.VerifyClones.Models;

/// <summary>A part of the code with a configuration of its own under <c>build/jscpd</c>. A scope without a baseline is reported only.</summary>
public sealed record CloneScope(string Name, bool IsGated)
{
    /// <summary>Generated code repeats on purpose, so nobody gates it.</summary>
    public static IReadOnlyList<CloneScope> All { get; } = [new("product", IsGated: true), new("tests", IsGated: true), new("generated", IsGated: false)];
}
