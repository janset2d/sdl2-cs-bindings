using Build.Host.Processes;
using Build.Targets.ValidateBindingPackages;
using Build.Tests.Fixtures.RepositoryGates;

namespace Build.Tests.Fixtures;

/// <summary>Packs the package validation fixture with the real SDK and the target's validation properties.</summary>
internal static class PackageValidationFixture
{
    public static async Task<(int ExitCode, PackageValidationLog Log)> PackAsync(string variant)
    {
        using var directory = new TempDirectory("janset-package-validation-");
        var project = Path.Combine(RepositoryFiles.Root, "build", "_build.Tests", "Fixtures", "Data", "PackageValidation", "PackageValidationFixture.csproj");
        var log = Path.Combine(directory.Path, "errors.log");
        List<string> arguments =
        [
            "pack",
            project,
            "-c",
            "Release",
            "--artifacts-path",
            directory.Path,
            "-o",
            Path.Combine(directory.Path, "out"),
            $"-p:PackageValidationFixtureVariant={variant}",
            .. ValidateBindingPackagesTask.ValidationProperties.Select(property => $"-p:{property.Key}={property.Value}"),
            $"-flp:logfile={log};errorsonly",
        ];

        var result = await new HostProcessRunner().RunAsync(new HostProcessRequest("dotnet", arguments), CancellationToken.None);
        var text = File.Exists(log) ? await File.ReadAllTextAsync(log) : string.Empty;
        return (result.ExitCode, PackageValidationLog.Parse(text));
    }
}
