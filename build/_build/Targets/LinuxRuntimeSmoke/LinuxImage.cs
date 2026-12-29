namespace Build.Targets.LinuxRuntimeSmoke;

internal sealed record LinuxImage(string Name, string Reference)
{
    private static readonly LinuxImage Current = new("trixie", "debian:trixie@sha256:db311a288aef4e4e0a3c2c1de9a948150774c7a16ac449fc117c899faff8902c");
    private static readonly LinuxImage Floor = new("bionic", "ubuntu:18.04@sha256:152dc042452c496007f07ca9127571cb9c29697f42acbfad72324b2bb2e43c98");

    /// <summary>A pull request runs only the newest glibc.</summary>
    internal static IReadOnlyList<LinuxImage> For(bool pullRequest) => pullRequest ? [Current] : [Current, Floor];
}
