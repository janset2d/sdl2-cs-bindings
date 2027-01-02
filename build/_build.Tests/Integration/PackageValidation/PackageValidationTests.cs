using Build.Data.Manifest.Models;
using Build.Host.Cake;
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

    [Test]
    public async Task Every_Generated_Family_Should_Turn_Strict_Validation_On()
    {
        var json = RepositoryFiles.ReadText("build/manifest.json") ?? throw new FileNotFoundException("Missing build/manifest.json.");
        var manifest = CakeJsonExtensions.DeserializeJson<ManifestConfig>(json) ?? throw new InvalidDataException("build/manifest.json contains null.");
        var projects = manifest.LibraryManifests
            .Where(library => library.BindingGeneration.Enabled)
            .Select(library => library.BindingGeneration.GenerationProject)
            .ToArray();

        await Assert.That(projects).IsNotEmpty();

        foreach (var project in projects)
        {
            var (exitCode, output) = await DotNetAsync(["msbuild", Path.Combine(RepositoryFiles.Root, project),
                "-getProperty:EnablePackageValidation", "-getProperty:EnableStrictModeForCompatibleFrameworksInPackage",
                "-getProperty:PackageValidationBaselineVersion"]);

            await Assert.That(exitCode).IsEqualTo(0).Because(output);
            await Assert.That(output).Contains("\"EnablePackageValidation\": \"true\"").Because(project);
            await Assert.That(output).Contains("\"EnableStrictModeForCompatibleFrameworksInPackage\": \"true\"").Because(project);
            await Assert.That(output).DoesNotContain("\"PackageValidationBaselineVersion\": \"\"").Because(project);
        }
    }

    /// <summary>Without this, a build after a change in the texts alone packs the old ones.</summary>
    [Test]
    public async Task Every_Generated_Family_Should_Compile_Again_When_A_Text_Changes()
    {
        var projects = RepositoryFiles.Tracked
            .Where(path => path.Contains("/Generated/Documentation/", StringComparison.Ordinal))
            .GroupBy(path => path.Split("/Generated/")[0], StringComparer.Ordinal)
            .ToArray();

        await Assert.That(projects).IsNotEmpty();

        foreach (var project in projects)
        {
            var (exitCode, output) = await DotNetAsync(["msbuild", Path.Combine(RepositoryFiles.Root, project.Key), "-getItem:CustomAdditionalCompileInputs"]);

            await Assert.That(exitCode).IsEqualTo(0).Because(output);
            await Assert.That(project.Where(text => !output.Contains(Path.GetFileName(text), StringComparison.Ordinal))).IsEmpty().Because(output);
        }
    }

    private static async Task<(int ExitCode, string Output)> PackAsync(string variant)
    {
        using var directory = new TempDirectory("janset-package-validation-");
        var project = Path.Combine(RepositoryFiles.Root, "build", "_build.Tests", "Fixtures", "Data", "PackageValidation", "PackageValidationFixture.csproj");
        return await DotNetAsync(["pack", project, "-c", "Release", "--artifacts-path", directory.Path, $"-p:PackageValidationFixtureVariant={variant}"]);
    }

    private static async Task<(int ExitCode, string Output)> DotNetAsync(IReadOnlyList<string> arguments)
    {
        var result = await new HostProcessRunner().RunAsync(new HostProcessRequest("dotnet", arguments), CancellationToken.None);

        // A call once failed without a word, so the command stands before whatever it wrote.
        return (result.ExitCode, $"dotnet {string.Join(' ', arguments)}\n{result.StandardOutput}{result.StandardError}");
    }
}
