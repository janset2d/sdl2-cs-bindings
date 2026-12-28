using TUnit.Assertions.Enums;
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
        ("Net", "netstandard2.0"), ("Net", "net472"), ("Net", "net10.0"), ("Net", "net11.0"),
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
    public async Task SnapshotAssets_Should_Cover_Every_Family_And_Framework()
    {
        await Assert.That(ApiSnapshotAssets.Embedded()).IsEquivalentTo(Assets(), CollectionOrdering.Any);
    }
}
