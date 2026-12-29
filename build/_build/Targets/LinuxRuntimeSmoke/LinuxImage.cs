namespace Build.Targets.LinuxRuntimeSmoke;

internal sealed record LinuxImage(string Name, string Reference)
{
    private static readonly LinuxImage Current = new("trixie", "debian:trixie@sha256:db311a288aef4e4e0a3c2c1de9a948150774c7a16ac449fc117c899faff8902c");
    private static readonly LinuxImage Floor = new("bionic", "ubuntu:18.04@sha256:152dc042452c496007f07ca9127571cb9c29697f42acbfad72324b2bb2e43c98");
    private static readonly LinuxImage[] Steam =
    [
        new("sniper", "registry.gitlab.steamos.cloud/steamrt/sniper/platform@sha256:9eec7621a632eb7a6f518b15f338f2addae7275cb6cc23006d0aea5fa231b494"),
        new("steamrt4", "registry.gitlab.steamos.cloud/steamrt/steamrt4/platform@sha256:4233e09175db164b2e28e5437e8f7d393480dac144169c7253e4f4551e0e2a78"),
        new("scout", "ubuntu:22.04@sha256:f8094bc50f643efc04935a4bc01e4050c7e117cfaefc6653c8215aa876f7762f"),
    ];

    internal static IReadOnlyList<LinuxImage> For(bool includeSteam, bool pullRequest)
    {
        if (pullRequest)
        {
            return [Current];
        }

        return includeSteam ? [Current, Floor, .. Steam] : [Current, Floor];
    }
}
