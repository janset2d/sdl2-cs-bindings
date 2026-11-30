using System.Text.Json;
using Build.Targets.GenerateBindings.Oracle;
using Build.Tests.Fixtures;
using TUnit.Assertions.Enums;

namespace Build.Tests.Unit.Targets.GenerateBindings.Oracle;

public sealed class RawAbiChecksTests
{
    [Test]
    public async Task Run_Should_Check_Required_Surface_Independently_Of_Family_Id()
    {
        var config = OracleFamilyFixture.Sdl2Core;
        config = config with { Profile = config.Profile with { FamilyId = "renamed-core" } };
        var required = new RequiredSurface(SourceStatus.Present,
            new HashSet<string>(["SDL_MissingFunction"], StringComparer.Ordinal), new HashSet<string>(["SDL_MISSING_CONSTANT"], StringComparer.Ordinal));
        var checks = RawAbiChecks.Run(config, required, new CSharpEvidence([], [], []));
        await Assert.That(checks).IsEquivalentTo(new RawAbiCheck[]
        {
            new("required-function-missing", "error", "Hard Bug", "SDL_MissingFunction",
                "Manifest-required SDL2 function is absent from ClangSharp generated evidence.", "manifest"),
            new("required-constant-missing", "error", "Hard Bug", "SDL_MISSING_CONSTANT",
                "Manifest-required SDL2 constant is absent from ClangSharp generated evidence.", "manifest"),
        }, CollectionOrdering.Matching);
    }

    [Test]
    public async Task Run_Should_Report_Public_Raw_Class_Imports_And_Deferred_RWops()
    {
        await AssertChecksAsync("mixed-generated.cs.txt", "mixed");
    }

    [Test]
    public async Task Run_Should_Not_Leak_Public_Imports_From_Internal_Containers()
    {
        await AssertChecksAsync("internal-raw.cs.txt", "internal");
    }

    [Test]
    public async Task Run_Should_Respect_Internal_Ancestors_Of_Public_Nested_Containers()
    {
        await AssertChecksAsync("nested-internal-raw.cs.txt", "nested");
    }

    [Test]
    public async Task Run_Should_Report_Missing_Required_Functions_And_Constants()
    {
        var required = new RequiredSurface(SourceStatus.Present,
            new HashSet<string>(["SDL_MissingFunction"], StringComparer.Ordinal), new HashSet<string>(["SDL_MISSING_CONSTANT"], StringComparer.Ordinal));

        await AssertChecksAsync("mixed-generated.cs.txt", "required", required: required);
    }

    [Test]
    public async Task Run_Should_Report_Unresolved_Imports_SysWM_Layouts_Long_And_Wchar()
    {
        await AssertChecksAsync("raw-abi-edge.cs.txt", "edge");
    }

    [Test]
    public async Task Run_Should_Report_One_Duplicate_Tag_With_Canonical_Name_And_Compatibility_Classification()
    {
        await AssertChecksAsync("duplicate-tag.cs.txt", "duplicate");
    }

    [Test]
    public async Task Run_Should_Not_Report_Canonical_Tag_Typedef_Pairs()
    {
        await AssertChecksAsync("canonical-tag.cs.txt", "canonical");
    }

    [Test]
    public async Task Run_Should_Report_Image_Namespace_Drift()
    {
        await AssertChecksAsync("image-namespace-drift.cs.txt", "image", OracleFamilyFixture.Sdl2Image);
    }

    [Test]
    public async Task Run_Should_Accept_Public_Imports_And_Demotions_In_The_Family_Class()
    {
        await AssertChecksAsync("binding-tier.cs.txt", "binding");
    }

    [Test]
    public async Task Run_Should_Warn_On_A_Demotion_Without_A_Width_Correct_Sibling_Import()
    {
        await AssertChecksAsync("binding-narrow-demotion.cs.txt", "bindingNarrow");
    }

    [Test]
    [Arguments("binding-narrow-demotion.cs.txt", "bindingNarrow")]
    [Arguments("binding-orphan-demotion.cs.txt", "bindingOrphan")]
    public async Task Run_Should_Keep_Compat_Demotion_Findings_Beside_Modern_Evidence(string compatFixture, string expectedCase)
    {
        await AssertChecksAsync(compatFixture, expectedCase, modernFixture: "binding-modern-demotions.cs.txt");
    }

    [Test]
    public async Task Run_Should_Warn_On_A_Narrow_Import_Beside_An_Unrelated_Public_Member()
    {
        await AssertChecksAsync("binding-unrelated-public-name.cs.txt", "bindingUnrelated");
    }

    [Test]
    public async Task Run_Should_Warn_When_The_Sibling_Import_Is_Narrow_At_A_C_Long_Position()
    {
        await AssertChecksAsync("binding-narrow-sibling.cs.txt", "bindingNarrowSibling");
    }

    [Test]
    public async Task Run_Should_Report_A_Family_Class_That_Is_Not_Public()
    {
        await AssertChecksAsync("binding-internal-class.cs.txt", "bindingInternal");
    }

    [Test]
    public async Task Run_Should_Report_An_Import_Outside_The_Family_Class()
    {
        await AssertChecksAsync("binding-outside-import.cs.txt", "bindingOutside");
    }

    [Test]
    public async Task Run_Should_Report_A_Private_Import_Without_A_Public_C_Name()
    {
        await AssertChecksAsync("binding-orphan-demotion.cs.txt", "bindingOrphan");
    }

    private static async Task AssertChecksAsync(string fixture, string expectedCase, FamilyConfig? config = null, RequiredSurface? required = null,
        string? modernFixture = null)
    {
        var compat = ExtractEvidence("fixture.cs", fixture);
        CSharpEvidence[] backends = modernFixture is null ? [compat] : [compat, ExtractEvidence("modern.cs", modernFixture)];
        var checks = RawAbiChecks.Run(config ?? OracleFamilyFixture.Sdl2Core, required ?? RequiredSurface.Empty, backends);
        using var expected = JsonDocument.Parse(FixtureLoader.Load("BindingGeneration/Oracle/raw-checks.json"));
        var expectedChecks = expected.RootElement.GetProperty(expectedCase).Deserialize<RawAbiCheck[]>()!;

        await Assert.That(checks).IsEquivalentTo(expectedChecks, CollectionOrdering.Matching);
    }

    private static CSharpEvidence ExtractEvidence(string sourcePath, string fixture)
        => CSharpEvidenceExtractor.Extract(sourcePath, FixtureLoader.Load("BindingGeneration/Oracle/" + fixture), ["NET5_0_OR_GREATER"]);
}
