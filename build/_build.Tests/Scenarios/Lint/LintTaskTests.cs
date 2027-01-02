using Build.Data;
using Build.Targets.Lint;
using Build.Tests.Fixtures;
using Cake.Core;
using TUnit.Assertions.Enums;

namespace Build.Tests.Scenarios.Lint;

public sealed class LintTaskTests
{
    private const string Solution = "/repo/artifacts/lint/Lint.slnx";
    private const string Whitespace = $"format whitespace \"{Solution}\" --no-restore --verify-no-changes --exclude external";
    private const string Analyzers = $"build \"{Solution}\" --configuration Release --no-restore";

    [Test]
    public async Task RunAsync_Should_Run_Every_Check_And_Name_Each_Failure()
    {
        var world = FakeCakeWorld.CreateLinux()
            .WithManifestObject(ManifestFixture.CreateTestManifestConfig())
            .WithToolPath("dotnet", "/bin/dotnet")
            .WithProcessResult("dotnet", 0, "")
            .WithProcessResult("dotnet", Whitespace, exitCode: 2, stdOut: "")
            .WithProcessResult("dotnet", Analyzers, exitCode: 1, stdOut: "");

        var result = await new TargetTestHost<LintTask>(world).WithServices(services => services.AddData()).RunAsync();

        await Assert.That(result.Exception).IsTypeOf<CakeException>();
        await Assert.That(result.Exception!.Message).IsEqualTo(
            "whitespace: .NET CLI: Process returned an error (exit code 2).\nanalyzers: .NET CLI: Process returned an error (exit code 1).");
        await Assert.That(world.ProcessInvocations.Select(call => call.Arguments)).IsEquivalentTo(
            [$"restore \"{Solution}\"", Whitespace, $"format style \"{Solution}\" --severity warn --no-restore --verify-no-changes --exclude external", Analyzers],
            CollectionOrdering.Matching);
        await Assert.That(world.ReadAllText("artifacts/lint/Lint.slnx")).Contains("<Project Path=\"../../src/SDL2.Image/SDL2.Image.csproj\" />");
    }
}
