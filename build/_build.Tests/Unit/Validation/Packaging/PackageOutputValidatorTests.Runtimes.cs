using Build.Tests.Fixtures;

namespace Build.Tests.Unit.Validation.Packaging;

public sealed partial class PackageOutputValidatorTests
{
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
