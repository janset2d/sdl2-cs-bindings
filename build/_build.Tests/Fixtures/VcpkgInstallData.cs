using Build.Tools.Vcpkg.Settings;
using Cake.Core.IO;

namespace Build.Tests.Fixtures;

internal static class VcpkgInstallData
{
    public const string ExpectedArguments =
        "install --triplet x64-windows-hybrid --host-triplet arm64-windows-hybrid " +
        "--downloads-root \"C:/repo dir/downloads\" --classic --overlay-ports \"C:/repo dir/ports\" " +
        "--overlay-triplets \"C:/repo dir/triplets\" --binarysource clear --feature-flags manifests,versions " +
        "--x-buildtrees-root \"C:/repo dir/buildtrees\" --x-install-root \"C:/repo dir/installed\" " +
        "--x-manifest-root \"C:/repo dir/manifest\" --x-packages-root \"C:/repo dir/packages\" --x-asset-sources clear " +
        "sdl2 sdl2-image --allow-unsupported --clean-after-build --clean-buildtrees-after-build " +
        "--clean-downloads-after-build --clean-packages-after-build --dry-run --editable --enforce-port-checks " +
        "--x-feature image --x-feature mixer --head --keep-going --x-no-default-features --no-downloads " +
        "--only-downloads --only-binarycaching --recurse --x-write-nuget-packages-config --no-print-usage";

    public static readonly DirectoryPath Root = new("C:/repo/vcpkg");

    public static IEnumerable<Func<IReadOnlyList<string>?>> MissingPackages() => [() => null, () => []];

    public static FakeCakeWorld CreateWorld()
    {
        var executable = Root.CombineWithFilePath("vcpkg.exe");
        return FakeCakeWorld.CreateWindows()
            .WithBinaryFile(executable, [])
            .WithToolPath(executable)
            .WithProcessResult("vcpkg.exe", exitCode: 0, stdOut: "");
    }

    public static VcpkgInstallSettings AllSwitches() => new(Root)
    {
        Triplet = "x64-windows-hybrid",
        HostTriplet = "arm64-windows-hybrid",
        DownloadsRoot = new DirectoryPath("C:/repo dir/downloads"),
        ClassicMode = true,
        OverlayPorts = [new DirectoryPath("C:/repo dir/ports")],
        OverlayTriplets = [new DirectoryPath("C:/repo dir/triplets")],
        BinarySources = ["clear"],
        FeatureFlags = ["manifests", "versions"],
        BuildTreesRoot = new DirectoryPath("C:/repo dir/buildtrees"),
        InstallRoot = new DirectoryPath("C:/repo dir/installed"),
        ManifestRoot = new DirectoryPath("C:/repo dir/manifest"),
        PackagesRoot = new DirectoryPath("C:/repo dir/packages"),
        AssetSources = "clear",
        AllowUnsupported = true,
        CleanAfterBuild = true,
        CleanBuildTreesAfterBuild = true,
        CleanDownloadsAfterBuild = true,
        CleanPackagesAfterBuild = true,
        DryRun = true,
        Editable = true,
        EnforcePortChecks = true,
        Features = ["image", "mixer"],
        Head = true,
        KeepGoing = true,
        NoDefaultFeatures = true,
        NoDownloads = true,
        OnlyDownloads = true,
        OnlyBinaryCaching = true,
        Recurse = true,
        WriteNuGetPackagesConfig = true,
        NoPrintUsage = true,
    };
}
