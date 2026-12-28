using TUnit.Assertions.Enums;

namespace Janset.SDL2.ApiSnapshot;

public sealed class BindingPolicyTests
{
    private const string CleanNamespace = "Janset.SDL2.ApiSnapshot.PolicyFixtures.Clean";
    private const string ViolationsNamespace = "Janset.SDL2.ApiSnapshot.PolicyFixtures.Violations";
    private static readonly string FixtureAssemblyPath = typeof(BindingPolicyTests).Assembly.Location;

    private static readonly Dictionary<string, (string Namespace, string Class)> FamilyClasses = new(StringComparer.Ordinal)
    {
        ["Core"] = ("Janset.SDL2", "SDL"),
        ["Image"] = ("Janset.SDL2.Image", "SDL_image"),
        ["Mixer"] = ("Janset.SDL2.Mixer", "SDL_mixer"),
        ["Ttf"] = ("Janset.SDL2.Ttf", "SDL_ttf"),
        ["Gfx"] = ("Janset.SDL2.Gfx", "SDL2_gfx"),
        ["Net"] = ("Janset.SDL2.Net", "SDL_net"),
    };

    [Test]
    [MethodDataSource(typeof(FamilyApiSnapshotTests), nameof(FamilyApiSnapshotTests.Assets))]
    public async Task FamilyAsset_Should_Satisfy_The_Binding_Policy(string family, string targetFramework)
    {
        var (familyNamespace, familyClass) = FamilyClasses[family];

        await Assert.That(BindingPolicy.Violations(ApiSnapshotAssets.PathOf(family, targetFramework), familyNamespace, familyClass)).IsEmpty();
    }

    [Test]
    public async Task BindingPolicy_Should_Report_Every_Violation_In_The_Negative_Fixture()
    {
        string[] expected =
        [
            $"explicit-layout-without-union {ViolationsNamespace}.Shape",
            "frozen-constant AUDIO_S16SYS",
            "frozen-constant AUDIO_U16SYS",
            "frozen-constant MIX_DEFAULT_FORMAT",
            "frozen-constant SDL_BYTEORDER",
            "frozen-constant SDL_FLOATWORDORDER",
            $"import-outside-family-class {ViolationsNamespace}.Raw.Import",
            $"public-c-long {ViolationsNamespace}.Binding.ReturnLong(): System.Runtime.InteropServices.CLong",
            $"public-c-long {ViolationsNamespace}.Binding.TakeUnsignedLongPointer(System.Runtime.InteropServices.CULong* value): void",
            $"public-c-long {ViolationsNamespace}.Shape.Width: System.Runtime.InteropServices.CULong",
        ];
        string[] expectedWithoutFamilyClass =
        [
            $"family-class-not-public-static {CleanNamespace}.Missing",
            $"import-outside-family-class {CleanNamespace}.Binding.CountNative",
            $"import-outside-family-class {CleanNamespace}.Binding.Open",
        ];

        await Assert.That(BindingPolicy.Violations(FixtureAssemblyPath, ViolationsNamespace, "Binding")).IsEquivalentTo(expected, CollectionOrdering.Matching);
        await Assert.That(BindingPolicy.Violations(FixtureAssemblyPath, CleanNamespace, "Missing")).IsEquivalentTo(expectedWithoutFamilyClass, CollectionOrdering.Matching);
    }

    [Test]
    public async Task BindingPolicy_Should_Report_None_For_The_Clean_Fixture()
    {
        await Assert.That(BindingPolicy.Violations(FixtureAssemblyPath, CleanNamespace, "Binding")).IsEmpty();
    }

    [Test]
    public async Task BindingPolicy_Should_Report_Function_Pointer_Fields_Of_Any_Visibility()
    {
        const string fixtureNamespace = "Janset.SDL2.ApiSnapshot.PolicyFixtures.FunctionPointerFields";
        string[] expected =
        [
            $"function-pointer-field {fixtureNamespace}.FilterChain._first: delegate* unmanaged[Cdecl]<{fixtureNamespace}.Spec*, ushort, void>",
            $"function-pointer-field {fixtureNamespace}.Spec.Callback: delegate* unmanaged[Cdecl]<nint, byte*, int, void>",
        ];

        await Assert.That(BindingPolicy.Violations(FixtureAssemblyPath, fixtureNamespace, "Binding")).IsEquivalentTo(expected, CollectionOrdering.Matching);
    }

    [Test]
    public async Task RenderBaseline_Should_Omit_Import_Attributes_That_Metadata_Records()
    {
        var baseline = ApiSnapshotAssets.RenderBaseline("Core", "net10.0");

        await Assert.That(baseline).DoesNotContain("LibraryImport");
        await Assert.That(baseline).DoesNotContain("UnmanagedCallConv");
        await Assert.That(BindingPolicy.PublicImportCount(ApiSnapshotAssets.PathOf("Core", "net10.0"), "Janset.SDL2", "SDL")).IsEqualTo(834);
    }

    [Test]
    public async Task RenderPublicApi_Should_Include_The_Modern_Import_Attributes()
    {
        var unfiltered = ApiSnapshotAssets.RenderPublicApi(ApiSnapshotAssets.PathOf("Core", "net10.0"));

        await Assert.That(unfiltered).Contains("LibraryImport");
        await Assert.That(unfiltered).Contains("UnmanagedCallConv");
    }
}
