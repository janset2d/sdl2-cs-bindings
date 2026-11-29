using Build.Targets.ValidateBindingPackages;
using Build.Tests.Fixtures;
using TUnit.Assertions.Enums;

namespace Build.Tests.Unit.Targets.ValidateBindingPackages;

public sealed class PackageValidationLogTests
{
    [Test]
    public async Task Parse_Should_Return_Diagnostics_In_Log_Order()
    {
        var log = PackageValidationLog.Parse(PackageValidationLogData.MixerLog);

        await Assert.That(log.Diagnostics).IsEquivalentTo(PackageValidationLogData.MixerDiagnostics, CollectionOrdering.Matching);
        await Assert.That(log.OtherErrors).IsEmpty();
    }

    [Test]
    public async Task Parse_Should_Assign_Each_Diagnostic_To_Its_Pair_Header()
    {
        var log = PackageValidationLog.Parse(PackageValidationLogData.AbsentOnNet10Log);

        await Assert.That(log.Diagnostics).IsEquivalentTo(PackageValidationLogData.AbsentOnNet10Diagnostics, CollectionOrdering.Matching);
        await Assert.That(log.OtherErrors).IsEmpty();
    }

    [Test]
    public async Task Parse_Should_Separate_Non_Validation_Errors()
    {
        var text = string.Join("\r\n",
            PackageValidationLogData.CompilerError,
            PackageValidationLogData.AbsentOnNet10Log,
            PackageValidationLogData.RestoreError,
            PackageValidationLogData.MSBuildError);

        var log = PackageValidationLog.Parse(text);

        await Assert.That(log.OtherErrors)
            .IsEquivalentTo([PackageValidationLogData.CompilerError, PackageValidationLogData.RestoreError, PackageValidationLogData.MSBuildError],
                CollectionOrdering.Matching);
        await Assert.That(log.Diagnostics).IsEquivalentTo(PackageValidationLogData.AbsentOnNet10Diagnostics, CollectionOrdering.Matching);
    }

    [Test]
    public async Task Parse_Should_Strip_Node_Prefix_And_Project_Suffix()
    {
        var text = $"  1:24>{PackageValidationLogData.CompilerError} [E:\\repo\\src\\Janset.SDL2.Image\\Janset.SDL2.Image.csproj]\r\n"
            + PackageValidationLogData.ImageLog;

        var log = PackageValidationLog.Parse(text);

        await Assert.That(log.OtherErrors).IsEquivalentTo([PackageValidationLogData.CompilerError], CollectionOrdering.Matching);
        await Assert.That(log.Diagnostics.Select(diagnostic => diagnostic.Message))
            .IsEquivalentTo(["Type 'SDL2.Image.IMG_InitFlags' does not implement interface 'System.ISpanFormattable' on lib/netstandard2.0/Janset.SDL2.Image.dll " +
                "but it does on lib/net10.0/Janset.SDL2.Image.dll"], CollectionOrdering.Matching);
    }
}
