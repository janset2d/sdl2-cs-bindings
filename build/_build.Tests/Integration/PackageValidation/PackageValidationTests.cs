using Build.Host.Processes;
using Build.Tests.Fixtures;
using Build.Tests.Fixtures.RepositoryGates;

namespace Build.Tests.Integration.PackageValidation;

/// <summary>Packs a small library with the settings of the generated families, because a wrong setting passes in silence.</summary>
[GitWorkTreeOnly]
public sealed class PackageValidationTests
{
    [Test]
    public async Task Pack_Should_Succeed_When_The_Assets_Match()
    {
        var (exitCode, output) = await PackAsync("NONE");

        await Assert.That(exitCode).IsEqualTo(0).Because(output);
    }

    [Test]
    [Arguments("MISSING_ON_NET472", "AbsentOnNet472")]
    [Arguments("ONLY_ON_NET472", "PresentOnNet472")]
    [Arguments("MISSING_ON_NET11", "AbsentOnNet11")]
    public async Task Pack_Should_Fail_When_One_Asset_Differs(string variant, string member)
    {
        var (exitCode, output) = await PackAsync(variant);

        await Assert.That(exitCode).IsEqualTo(1).Because(output);
        await Assert.That(output).Contains("error CP0002").And.Contains(member);
    }

    private static async Task<(int ExitCode, string Output)> PackAsync(string variant)
    {
        using var directory = new TempDirectory("janset-package-validation-");
        var project = Path.Combine(RepositoryFiles.Root, "build", "_build.Tests", "Fixtures", "Data", "PackageValidation", "PackageValidationFixture.csproj");
        string[] arguments = ["pack", project, "-c", "Release", "--artifacts-path", directory.Path, $"-p:PackageValidationFixtureVariant={variant}"];
        var result = await new HostProcessRunner().RunAsync(new HostProcessRequest("dotnet", arguments), CancellationToken.None);

        return (result.ExitCode, string.Concat(result.StandardOutput, result.StandardError));
    }
}
