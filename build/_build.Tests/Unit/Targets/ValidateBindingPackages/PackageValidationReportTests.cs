using Build.Targets.ValidateBindingPackages;
using Build.Tests.Fixtures;

namespace Build.Tests.Unit.Targets.ValidateBindingPackages;

public sealed class PackageValidationReportTests
{
    [Test]
    public async Task Compose_Should_List_Assets_Pairs_And_Diagnostics_Per_Family()
    {
        string[] frameworks = ["net10.0", "net11.0", "net472", "netstandard2.0"];
        var report = new PackageValidationReport();
        report.Add("sdl2-gfx", 0, frameworks, new PackageValidationLog([], []), permitted: 0, uncovered: []);
        report.Add("package-validation-fixture", 1, frameworks, new PackageValidationLog(PackageValidationLogData.AbsentOnNet10Diagnostics, []),
            permitted: 0, uncovered: []);

        await Assert.That(report.Compose()).IsEqualTo(PackageValidationLogData.TwoFamilyReport);
    }
}
