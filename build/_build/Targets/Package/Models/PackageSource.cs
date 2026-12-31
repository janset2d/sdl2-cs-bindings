namespace Build.Targets.Package.Models;

public sealed record PackageSource(string Commit, bool Changed, string? ReleaseCommit)
{
    internal const string Notice = "This package includes local changes.";
    public string Commit { get; } = !string.IsNullOrWhiteSpace(Commit) ? Commit : throw new ArgumentException("Missing build commit.", nameof(Commit));
}
