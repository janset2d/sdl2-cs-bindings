using System.Reflection;
using System.Runtime.InteropServices;

namespace Janset.SDL2.ApiSnapshot;

public sealed class FamilyApiSnapshotTests
{
    private static readonly string[] ExpectedAssetKeys =
    [
        "ApiSnapshotAsset|Core|net10.0",
        "ApiSnapshotAsset|Core|net11.0",
        "ApiSnapshotAsset|Core|net472",
        "ApiSnapshotAsset|Core|netstandard2.0",
        "ApiSnapshotAsset|Gfx|net10.0",
        "ApiSnapshotAsset|Gfx|net11.0",
        "ApiSnapshotAsset|Gfx|net472",
        "ApiSnapshotAsset|Gfx|netstandard2.0",
        "ApiSnapshotAsset|Image|net10.0",
        "ApiSnapshotAsset|Image|net11.0",
        "ApiSnapshotAsset|Image|net472",
        "ApiSnapshotAsset|Image|netstandard2.0",
        "ApiSnapshotAsset|Mixer|net10.0",
        "ApiSnapshotAsset|Mixer|net11.0",
        "ApiSnapshotAsset|Mixer|net472",
        "ApiSnapshotAsset|Mixer|netstandard2.0",
        "ApiSnapshotAsset|Ttf|net10.0",
        "ApiSnapshotAsset|Ttf|net11.0",
        "ApiSnapshotAsset|Ttf|net472",
        "ApiSnapshotAsset|Ttf|netstandard2.0",
    ];

    public static IEnumerable<(string Family, string TargetFramework)> Assets() =>
    [
        ("Core", "netstandard2.0"), ("Core", "net472"), ("Core", "net10.0"), ("Core", "net11.0"),
        ("Image", "netstandard2.0"), ("Image", "net472"), ("Image", "net10.0"), ("Image", "net11.0"),
        ("Mixer", "netstandard2.0"), ("Mixer", "net472"), ("Mixer", "net10.0"), ("Mixer", "net11.0"),
        ("Ttf", "netstandard2.0"), ("Ttf", "net472"), ("Ttf", "net10.0"), ("Ttf", "net11.0"),
        ("Gfx", "netstandard2.0"), ("Gfx", "net472"), ("Gfx", "net10.0"), ("Gfx", "net11.0"),
    ];

    [Test]
    [MethodDataSource(nameof(Assets))]
    public async Task PublicApi_Should_Match_Baseline(string family, string targetFramework)
    {
        var baseline = ApiSnapshotAssets.RenderBaseline(family, targetFramework);

        await Verify(baseline)
            .UseDirectory("baselines")
            .UseFileName($"Janset.SDL2.{family}.{targetFramework}");
    }

    [Test]
    [MethodDataSource(nameof(Assets))]
    public async Task EnumUnderlyingTypes_Should_Match_The_Compiled_Asset_Baseline(string family, string targetFramework)
    {
        var count = family switch { "Core" => 56, "Image" => 1, "Mixer" => 3, "Ttf" => 1, "Gfx" => 0, _ => throw new ArgumentOutOfRangeException(nameof(family)) };
        using var metadata = new MetadataLoadContext(new PathAssemblyResolver(Directory.GetFiles(RuntimeEnvironment.GetRuntimeDirectory(), "*.dll")));
        var enums = metadata.LoadFromAssemblyPath(ApiSnapshotAssets.PathOf(family, targetFramework)).GetTypes().Where(type => type.IsEnum).ToArray();
        await Assert.That(enums.Length).IsEqualTo(count);

        foreach (var type in enums)
        {
            var expected = type.FullName == "SDL2.SDL_PixelFormatEnum" ? "System.UInt32" : "System.Int32";
            await Assert.That(type.GetEnumUnderlyingType().FullName).IsEqualTo(expected).Because(type.Name);
        }
    }

    [Test]
    public async Task SnapshotAssets_Should_Cover_Every_Family_And_Framework()
    {
        await Assert.That(ApiSnapshotAssets.Keys()).IsEquivalentTo(ExpectedAssetKeys, TUnit.Assertions.Enums.CollectionOrdering.Matching);
    }
}
