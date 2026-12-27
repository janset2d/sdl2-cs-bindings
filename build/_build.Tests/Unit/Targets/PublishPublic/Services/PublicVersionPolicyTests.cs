using Build.Targets.PublishPublic.Services;
using NuGet.Versioning;

namespace Build.Tests.Unit.Targets.PublishPublic.Services;

public sealed class PublicVersionPolicyTests
{
    [Test]
    [Arguments("2.8.0-preview.1", new string[0])]
    [Arguments("2.8.0-preview.10", new[] { "2.8.0-preview.9" })]
    [Arguments("2.8.0-rc.1", new[] { "2.8.0-preview.2" })]
    [Arguments("2.8.0", new[] { "2.8.0-rc.1" })]
    [Arguments("2.8.1", new[] { "2.8.0", "2.10.0" })]
    public async Task Validate_Should_Accept_A_New_Highest_Version_Of_Its_Line(string version, string[] published)
    {
        var report = PublicVersionPolicy.Validate("Janset.SDL2.Image", NuGetVersion.Parse(version), [.. published.Select(NuGetVersion.Parse)]);

        await Assert.That(report).IsEmpty();
    }

    [Test]
    public async Task Validate_Should_Refuse_A_Version_Between_Two_Published_Ones()
    {
        var report = PublicVersionPolicy.Validate(
            "Janset.SDL2.Image",
            NuGetVersion.Parse("2.8.0-preview.2"),
            [NuGetVersion.Parse("2.8.0-preview.1"), NuGetVersion.Parse("2.8.0-preview.3")]);

        await Assert.That(report.Errors.Single().Message)
            .IsEqualTo("nuget.org already holds Janset.SDL2.Image 2.8.0-preview.3; this run has 2.8.0-preview.2.");
    }

    [Test]
    [Arguments("ci.5.1")]
    [Arguments("local.1")]
    [Arguments("beta.1")]
    [Arguments("preview")]
    [Arguments("preview.x")]
    [Arguments("preview.1.2")]
    public async Task Validate_Should_Refuse_A_Label_That_Is_Not_Public(string label)
    {
        var report = PublicVersionPolicy.Validate("Janset.SDL2.Image", NuGetVersion.Parse($"2.8.0-{label}"), []);

        await Assert.That(report.Errors.Single().Message)
            .StartsWith($"Janset.SDL2.Image 2.8.0-{label} cannot go to nuget.org: label '{label}' is internal.");
    }
}
