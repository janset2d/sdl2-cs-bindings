using Build.Tests.Fixtures;

namespace Build.Tests.Unit.Validation.Packaging;

public sealed partial class PackageOutputValidatorTests
{
    [Test]
    public async Task ValidateAsync_Should_Reject_Lost_Source_State_In_Both_Descriptions_And_Native_Metadata()
    {
        var world = FakeCakeWorld.CreateWindows();
        var family = GetFamily("sdl2-image");
        var artifacts = CreateArtifacts(world, family, "1.2.3") with { SourceChanged = true };
        var report = await ValidateAsync(CreateValidator(world), world, family, artifacts, "1.2.3", DefaultMetadata());

        var notices = report.Errors.Where(error => error.Code == "G26").Select(error => error.Message).ToArray();
        await Assert.That(notices[0]).Contains("Janset.SDL2.Image.1.2.3.nupkg").And.Contains("local changes notice");
        await Assert.That(notices[1]).Contains("Janset.SDL2.Image.Native.1.2.3.nupkg").And.Contains("local changes notice");
        await Assert.That(report.Errors.Single(error => error.Code == "G55").Message).Contains("source_changed expected 'True' actual 'False'");
    }

    [Test]
    [Arguments(new[] { "osx-x64", "linux-x64", "win-x64" }, null)]
    [Arguments(new[] { "win-x64", "linux-x64", "osx-x64", "linux-arm64" }, "G48: SDL2_image missing [linux-arm64], extra [].")]
    [Arguments(new[] { "win-x64", "linux-x64" }, "G48: SDL2_image missing [], extra [osx-x64].")]
    [Arguments(new[] { "win-x64", "linux-x64", "linux-arm64" }, "G48: SDL2_image missing [linux-arm64], extra [osx-x64].")]
    public async Task ValidateAsync_Should_Require_Exactly_The_Promised_Release_Runtimes(string[] promised, string? difference)
    {
        var world = FakeCakeWorld.CreateWindows();
        var family = GetFamily("sdl2-image");
        var artifacts = CreateArtifacts(world, family, "1.2.3") with { ReleaseCommit = ExpectedCommit };
        var report = await ValidateAsync(CreateValidator(world), world, family, artifacts, "1.2.3", DefaultMetadata(), promised: promised);

        await Assert.That(report.Errors.SingleOrDefault(error => error.Code == "G48")?.Message).IsEqualTo(difference);
        await Assert.That(report.IsValid).IsEqualTo(difference is null);
    }
}
