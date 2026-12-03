using Build.Targets.ValidateBindingPackages;
using Build.Tests.Fixtures;
using TUnit.Assertions.Enums;

namespace Build.Tests.Integration.ValidateBindingPackages;

[GitWorkTreeOnly]
public sealed class PackageValidationNegativeControlTests
{
    private const string Net472 = "lib/net472/PackageValidationFixture.dll";
    private const string Net10 = "lib/net10.0/PackageValidationFixture.dll";
    private const string Net11 = "lib/net11.0/PackageValidationFixture.dll";
    private const string NetStandard = "lib/netstandard2.0/PackageValidationFixture.dll";
    private const string Shapes = "Member 'int PackageValidationFixture.PackageValidationShapes";

    [Test]
    public async Task Pack_Should_Report_No_Diagnostics_When_Assets_Match()
    {
        var (exitCode, log) = await PackageValidationFixture.PackAsync("NONE");

        await Assert.That(exitCode).IsEqualTo(0);
        await Assert.That(log.Diagnostics).IsEmpty();
        await Assert.That(log.OtherErrors).IsEmpty();
    }

    [Test]
    public async Task Pack_Should_Reject_A_Member_Missing_On_Net472()
    {
        var (exitCode, log) = await PackageValidationFixture.PackAsync("MISSING_ON_NET472");

        await Assert.That(exitCode).IsEqualTo(1);
        await Assert.That(log.Diagnostics).IsEquivalentTo(
            [new PackageValidationLog.Diagnostic("CP0002", $"{Shapes}.AbsentOnNet472(int)' exists on {NetStandard} but not on {Net472}", NetStandard, Net472)],
            CollectionOrdering.Matching);
        await Assert.That(log.OtherErrors).IsEmpty();
    }

    [Test]
    public async Task Pack_Should_Reject_A_Member_Only_On_Net472_In_Strict_Mode()
    {
        var (exitCode, log) = await PackageValidationFixture.PackAsync("ONLY_ON_NET472");

        await Assert.That(exitCode).IsEqualTo(1);
        await Assert.That(log.Diagnostics).IsEquivalentTo(
            [new PackageValidationLog.Diagnostic("CP0002", $"{Shapes}.PresentOnNet472(int)' exists on {Net472} but not on {NetStandard}", NetStandard, Net472)],
            CollectionOrdering.Matching);
        await Assert.That(log.OtherErrors).IsEmpty();
    }

    [Test]
    public async Task Pack_Should_Compare_Net11_Only_With_Net10()
    {
        var (exitCode, log) = await PackageValidationFixture.PackAsync("MISSING_ON_NET11");

        await Assert.That(exitCode).IsEqualTo(1);
        await Assert.That(log.Diagnostics).IsEquivalentTo(
            [new PackageValidationLog.Diagnostic("CP0002", $"{Shapes}.AbsentOnNet11(int)' exists on {Net10} but not on {Net11}", Net10, Net11)],
            CollectionOrdering.Matching);
        await Assert.That(log.OtherErrors).IsEmpty();
    }

    [Test]
    public async Task Pack_Should_Compare_Net10_With_Netstandard2_And_Net11()
    {
        var (exitCode, log) = await PackageValidationFixture.PackAsync("MISSING_ON_NET10");

        await Assert.That(exitCode).IsEqualTo(1);
        await Assert.That(log.Diagnostics).IsEquivalentTo(
            [
                new PackageValidationLog.Diagnostic("CP0002", $"{Shapes}.AbsentOnNet10(int)' exists on {Net11} but not on {Net10}", Net10, Net11),
                new PackageValidationLog.Diagnostic("CP0002", $"{Shapes}.AbsentOnNet10(int)' exists on {NetStandard} but not on {Net10}", NetStandard, Net10),
            ],
            CollectionOrdering.Matching);
        await Assert.That(log.OtherErrors).IsEmpty();
    }

    [Test]
    public async Task Pack_Should_Report_Only_The_Permitted_Difference_For_A_Public_Enum()
    {
        var (exitCode, log) = await PackageValidationFixture.PackAsync("WITH_PUBLIC_ENUM");
        var result = PackageValidationGate.Classify(log.Diagnostics, new HashSet<string>(StringComparer.Ordinal) { PackageValidationLogData.FixtureEnum }, NetStandard);

        await Assert.That(exitCode).IsEqualTo(1);
        await Assert.That(log.OtherErrors).IsEmpty();
        await Assert.That(result.Permitted).IsEquivalentTo([PackageValidationLogData.FixtureEnumDiagnostic], CollectionOrdering.Matching);
        await Assert.That(result.Unexpected).IsEmpty();
        await Assert.That(result.Uncovered).IsEmpty();
    }

    [Test]
    public async Task Pack_Should_Report_A_Member_Difference_Beside_The_Permitted_One()
    {
        var (exitCode, log) = await PackageValidationFixture.PackAsync("WITH_PUBLIC_ENUM%3BONLY_ON_NET472");
        var result = PackageValidationGate.Classify(log.Diagnostics, new HashSet<string>(StringComparer.Ordinal) { PackageValidationLogData.FixtureEnum }, NetStandard);

        await Assert.That(exitCode).IsEqualTo(1);
        await Assert.That(log.OtherErrors).IsEmpty();
        await Assert.That(result.Permitted).IsEquivalentTo([PackageValidationLogData.FixtureEnumDiagnostic], CollectionOrdering.Matching);
        await Assert.That(result.Unexpected).IsEquivalentTo(
            [new PackageValidationLog.Diagnostic("CP0002", $"{Shapes}.PresentOnNet472(int)' exists on {Net472} but not on {NetStandard}", NetStandard, Net472)],
            CollectionOrdering.Matching);
        await Assert.That(result.Uncovered).IsEmpty();
    }
}
