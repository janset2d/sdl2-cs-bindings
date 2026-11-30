using Build.Targets.ValidateBindingPackages;
using TUnit.Assertions.Enums;
using static Build.Tests.Fixtures.PackageValidationLogData;

namespace Build.Tests.Unit.Targets.ValidateBindingPackages;

public sealed class PackageValidationGateTests
{
    [Test]
    public async Task Classify_Should_Permit_The_Framework_Inherited_Enum_Interface()
    {
        var wrongId = ImageDiagnostic with { Id = "CP0002" };
        var result = PackageValidationGate.Classify([wrongId, ImageDiagnostic, TtfDiagnostic, ImageDiagnostic], Enums(ImageEnum, "SDL2.Ttf.TTF_Direction"));

        await Assert.That(result.Permitted).IsEquivalentTo([ImageDiagnostic, TtfDiagnostic], CollectionOrdering.Matching);
        await Assert.That(result.Unexpected).IsEquivalentTo([wrongId, ImageDiagnostic], CollectionOrdering.Matching);
        await Assert.That(result.Uncovered).IsEmpty();
    }

    [Test]
    public async Task Classify_Should_Report_The_Same_Message_On_Another_Pair()
    {
        var diagnostic = ImageDiagnostic with { LeftAsset = "lib/net10.0/Janset.SDL2.Image.dll", RightAsset = "lib/net11.0/Janset.SDL2.Image.dll" };

        var result = PackageValidationGate.Classify([diagnostic], Enums(ImageEnum));

        await Assert.That(result.Unexpected).IsEquivalentTo([diagnostic], CollectionOrdering.Matching);
        await Assert.That(result.Permitted).IsEmpty();
    }

    [Test]
    public async Task Classify_Should_Report_Another_Interface()
    {
        var diagnostic = ImageDiagnostic with
        {
            Message = ImageDiagnostic.Message.Replace("System.ISpanFormattable", "System.IUtf8SpanFormattable", StringComparison.Ordinal),
        };

        var result = PackageValidationGate.Classify([diagnostic], Enums(ImageEnum));

        await Assert.That(result.Unexpected).IsEquivalentTo([diagnostic], CollectionOrdering.Matching);
        await Assert.That(result.Permitted).IsEmpty();
    }

    [Test]
    public async Task Classify_Should_Report_A_Type_That_Is_Not_A_Public_Enum()
    {
        var diagnostic = ImageDiagnostic with { Message = ImageDiagnostic.Message.Replace(ImageEnum, "SDL2.Image.ImageSpec", StringComparison.Ordinal) };

        var result = PackageValidationGate.Classify([diagnostic], Enums(ImageEnum));

        await Assert.That(result.Unexpected).IsEquivalentTo([diagnostic], CollectionOrdering.Matching);
        await Assert.That(result.Permitted).IsEmpty();
    }

    [Test]
    public async Task Classify_Should_Report_An_Enum_Without_Its_Diagnostic()
    {
        var result = PackageValidationGate.Classify([ImageEnumDiagnostic("B")], Enums("B", "A"));
        var multiple = PackageValidationGate.Classify([ImageEnumDiagnostic("B")], Enums("B", "C", "A"));

        await Assert.That(result.Uncovered).IsEquivalentTo(["A"], CollectionOrdering.Matching);
        await Assert.That(multiple.Uncovered).IsEquivalentTo(["A", "C"], CollectionOrdering.Matching);
    }

    [Test]
    public async Task Classify_Should_Report_Every_Other_Diagnostic_In_Log_Order()
    {
        var diagnostics = PackageValidationLog.Parse(MixerLogWithMembers).Diagnostics;
        var result = PackageValidationGate.Classify(diagnostics,
            Enums("SDL2.Mixer.MIX_InitFlags", "SDL2.Mixer.Mix_Fading", "SDL2.Mixer.Mix_MusicType"));

        await Assert.That(result.Unexpected).IsEquivalentTo([.. MixerDiagnostics[3..], .. MixerMemberDiagnostics], CollectionOrdering.Matching);
        await Assert.That(result.Permitted).IsEquivalentTo(MixerDiagnostics[..3], CollectionOrdering.Matching);
        await Assert.That(result.Uncovered).IsEmpty();
    }

    private static HashSet<string> Enums(params string[] names) => new(names, StringComparer.Ordinal);
}
