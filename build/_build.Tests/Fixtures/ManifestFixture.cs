using System.Collections.Immutable;
using System.Text.Json;
using Build.Data.BindingGeneration.Models;
using Build.Data.Harvest;
using Build.Data.Manifest.Models;
using Build.Data.Versions;
using NuGet.Versioning;

namespace Build.Tests.Fixtures;

public static class ManifestFixture
{
    private static readonly NativeFile CoreFile = new("SDL2.dll", "SDL2.dll", "library",
        "08a5ae27988f91c1f84b86c12e38f66443c848a3d08d3fdeaceacfe15da1b131f3045bfb3ae1b8a194ecf3202cad0f9dbe30dd9c139c27021faad472f8830868");
    private static readonly NativeFingerprint CoreFingerprint = new("x64-windows-hybrid", "2.32.10", 0, new string('a', 64), ["core"],
        ImmutableDictionary<string, string>.Empty, "MSVC", "19.52", new string('b', 40), false, [CoreFile], ImmutableDictionary<string, string>.Empty);

    internal static HarvestManifest ReadyHarvest { get; } = Load<HarvestManifest>("Harvest/harvest-manifest-ready.json");
    internal static HarvestManifest CoreHarvest => ReadyHarvest with
    {
        LibraryName = "SDL2",
        Rids = [ReadyHarvest.Rids.Single(item => item.Rid == "win-x64") with { LibraryName = "SDL2", Fingerprint = CoreFingerprint }],
        Summary = ReadyHarvest.Summary with { TotalRids = 1, SuccessfulRids = 1 },
    };

    private static readonly Lazy<ManifestConfig> CachedManifest = new(() => Load<ManifestConfig>("Manifest/manifest-real.json"));

    /// <summary>
    /// Full manifest contract fixture captured from production data.
    /// </summary>
    public static ManifestConfig RealManifest => CachedManifest.Value;

    internal static string[] OrderWithGfxDependingOnImage => ["sdl2-core", "sdl2-image", "sdl2-gfx", "sdl2-mixer", "sdl2-ttf"];
    internal static ManifestConfig WithGfxDependingOnImage =>
        RealManifest with { PackageFamilies = [.. RealManifest.PackageFamilies.Select(f => f.Name == "sdl2-gfx" ? f with { DependsOn = ["sdl2-image"] } : f)] };

    /// <summary>
    /// Core library entry from real manifest.
    /// </summary>
    public static LibraryManifest RealCoreLibrary =>
        RealManifest.LibraryManifests.Single(m => m.IsCoreLib);

    /// <summary>
    /// First satellite library from real manifest.
    /// </summary>
    public static LibraryManifest RealSatelliteLibrary =>
        RealManifest.LibraryManifests.First(m => !m.IsCoreLib);

    /// <summary>
    /// Minimal core library for unit tests that need controlled data.
    /// Use when you need specific values that don't depend on production config.
    /// </summary>
    public static LibraryManifest CreateTestCoreLibrary(string name = "SDL2", string vcpkgName = "sdl2") => new()
    {
        Name = name,
        VcpkgName = vcpkgName,
        VcpkgVersion = "2.32.10",
        VcpkgPortVersion = 0,
        NativeLibName = "SDL2.Core.Native",
        IsCoreLib = true,
        PrimaryBinaries =
        [
            new PrimaryBinary { Os = "Windows", Patterns = ["SDL2.dll"] },
            new PrimaryBinary { Os = "Linux", Patterns = ["libSDL2*"] },
            new PrimaryBinary { Os = "OSX", Patterns = ["libSDL2*.dylib"] },
        ],
        BindingGeneration = CreateTestCoreBindingGeneration(),
    };

    /// <summary>
    /// Minimal satellite library for unit tests that need controlled data.
    /// </summary>
    public static LibraryManifest CreateTestSatelliteLibrary(
        string name = "SDL2_image",
        string vcpkgName = "sdl2-image") => new()
        {
            Name = name,
            VcpkgName = vcpkgName,
            VcpkgVersion = "2.8.8",
            VcpkgPortVersion = 2,
            NativeLibName = "SDL2.Image.Native",
            IsCoreLib = false,
            PrimaryBinaries =
        [
            new PrimaryBinary { Os = "Windows", Patterns = ["SDL2_image.dll"] },
            new PrimaryBinary { Os = "Linux", Patterns = ["libSDL2_image*"] },
            new PrimaryBinary { Os = "OSX", Patterns = ["libSDL2_image*.dylib"] },
        ],
            BindingGeneration = CreateTestSatellitePlaceholderBindingGeneration(
                managedNamespace: "SDL2.Image",
                primaryClassName: "SDL_image",
                ownedPrefix: "IMG_"),
        };

    /// <summary>
    /// Minimal core <see cref="BindingGenerationConfig"/> with enabled=true and the
    /// real SDL2.Core identity (matches build/manifest.json's binding_generation block
    /// shape). Used by <see cref="CreateTestCoreLibrary"/> to satisfy the required
    /// <see cref="LibraryManifest.BindingGeneration"/> field.
    /// </summary>
    public static BindingGenerationConfig CreateTestCoreBindingGeneration() => RealCoreLibrary.BindingGeneration with
    {
        RequiredSurfaceHeader = null,
        RequiredFunctions = [],
        RequiredConstants = [],
    };

    /// <summary>
    /// Deliberately disabled <see cref="BindingGenerationConfig"/> for isolated tests. Used to satisfy
    /// <see cref="LibraryManifest.BindingGeneration"/> for satellite fixtures.
    /// </summary>
    public static BindingGenerationConfig CreateTestSatellitePlaceholderBindingGeneration(
        string managedNamespace,
        string primaryClassName,
        string ownedPrefix) => new()
        {
            Enabled = false,
            PeerEvidence = RealSatelliteLibrary.BindingGeneration.PeerEvidence,
            ManagedNamespace = managedNamespace,
            PrimaryClassName = primaryClassName,
            OwnedPrefixes = [ownedPrefix],
        };

    /// <summary>One release run: Core and Image, whose versions differ as the upstream versions do.</summary>
    public static PackageFamilyVersionSet CreateTestVersions(string imageVersion = "2.8.0") => new(
    [
        new PackageFamilyVersion(new PackageFamilyId("sdl2-core"), NuGetVersion.Parse("2.32.0")),
        new PackageFamilyVersion(new PackageFamilyId("sdl2-image"), NuGetVersion.Parse(imageVersion)),
    ]);

    /// <summary>
    /// Minimal ManifestConfig for unit tests — core + one satellite.
    /// </summary>
    public static ManifestConfig CreateTestManifestConfig() => new()
    {
        SchemaVersion = "3.0",
        BindingGeneration = RealManifest.BindingGeneration with { FamilyOrder = ["sdl2-core"] },
        PackagingConfig = new PackagingConfig
        {
            ValidationMode = ValidationMode.Strict,
            CoreLibrary = "sdl2",
        },
        Runtimes =
        [
            new RuntimeInfo
            {
                Rid = "win-x64",
                Triplet = "x64-windows-hybrid",
                Runner = "windows-latest",
                ContainerImage = null,
            },
        ],
        PackageFamilies =
        [
            new PackageFamilyConfig
            {
                Name = "sdl2-core",
                TagPrefix = "sdl2-core",
                ManagedProject = "src/SDL2.Core/SDL2.Core.csproj",
                NativeProject = "src/native/SDL2.Core.Native/SDL2.Core.Native.csproj",
                LibraryRef = "SDL2",
                DependsOn = [],
                ChangePaths = ["src/SDL2.Core/**", "src/native/SDL2.Core.Native/**"],
            },
            new PackageFamilyConfig
            {
                Name = "sdl2-image",
                TagPrefix = "sdl2-image",
                ManagedProject = "src/SDL2.Image/SDL2.Image.csproj",
                NativeProject = "src/native/SDL2.Image.Native/SDL2.Image.Native.csproj",
                LibraryRef = "SDL2_image",
                DependsOn = ["sdl2-core"],
                ChangePaths = ["src/SDL2.Image/**", "src/native/SDL2.Image.Native/**"],
            },
        ],
        SystemExclusions = new SystemArtefactsConfig
        {
            Windows = new WindowsSystemArtefacts(),
            Linux = new LinuxSystemArtefacts(),
            Osx = new OsxSystemArtefacts(),
        },
        LibraryManifests = ImmutableList.Create(
            CreateTestCoreLibrary(),
            CreateTestSatelliteLibrary()),
    };

    private static T Load<T>(string path) => JsonSerializer.Deserialize<T>(FixtureLoader.Load(path))
        ?? throw new InvalidOperationException($"Failed to deserialize embedded fixture {path}.");
}
