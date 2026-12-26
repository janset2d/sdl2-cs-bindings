using System.Reflection;
using System.Runtime.InteropServices;

namespace Janset.SDL2.ApiSnapshot;

public sealed class FamilyApiSnapshotTests
{
    private const string BaselineFramework = "net11.0";

    public static IEnumerable<(string Family, string TargetFramework)> Assets() =>
    [
        ("Core", "netstandard2.0"), ("Core", "net472"), ("Core", "net10.0"), ("Core", "net11.0"),
        ("Image", "netstandard2.0"), ("Image", "net472"), ("Image", "net10.0"), ("Image", "net11.0"),
        ("Mixer", "netstandard2.0"), ("Mixer", "net472"), ("Mixer", "net10.0"), ("Mixer", "net11.0"),
        ("Ttf", "netstandard2.0"), ("Ttf", "net472"), ("Ttf", "net10.0"), ("Ttf", "net11.0"),
        ("Gfx", "netstandard2.0"), ("Gfx", "net472"), ("Gfx", "net10.0"), ("Gfx", "net11.0"),
    ];

    public static IEnumerable<string> Families() =>
        Assets().Where(asset => asset.TargetFramework == BaselineFramework).Select(asset => asset.Family);

    [Test]
    [MethodDataSource(nameof(Families))]
    public async Task PublicApi_Should_Match_The_Reviewed_Baseline(string family)
    {
        var baseline = ApiSnapshotAssets.RenderBaseline(family, BaselineFramework);

        await Verify(baseline)
            .UseDirectory("baselines")
            .UseFileName($"Janset.SDL2.{family}");
    }

    [Test]
    [MethodDataSource(nameof(Assets))]
    public async Task PublicApi_Should_Be_The_Same_On_Every_Framework(string family, string targetFramework)
    {
        var expected = ApiSnapshotAssets.RenderBaseline(family, BaselineFramework);

        await Assert.That(ApiSnapshotAssets.FrameworkOf(family, targetFramework)).IsEqualTo(targetFramework switch
        {
            "netstandard2.0" => ".NETStandard,Version=v2.0",
            "net472" => ".NETFramework,Version=v4.7.2",
            _ => $".NETCoreApp,Version=v{targetFramework[3..]}",
        });

        if (targetFramework is "netstandard2.0" or "net472")
        {
            expected = ApiSnapshotAssets.WithoutModernAttributes(expected);
        }

        await Assert.That(ApiSnapshotAssets.RenderBaseline(family, targetFramework)).IsEqualTo(expected);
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
        await Assert.That(ApiSnapshotAssets.Embedded()).IsEquivalentTo(Assets());
    }
}
