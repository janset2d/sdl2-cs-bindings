using Build.Tests.Fixtures;
using Build.Validation.Packaging;

namespace Build.Tests.Unit.Validation.Packaging;

public sealed class PackageConsumerSmokePreconditionsValidatorTests
{
    [Test]
    public async Task Validate_Should_Return_Valid_When_All_Inputs_Present()
    {
        var world = FakeCakeWorld.CreateWindows();
        world.WithTextFile("tests/Smoke.csproj", "<Project />");
        world.WithTextFile("tests/CompileSanity.csproj", "<Project />");
        world.WithTextFile("artifacts/packages/.placeholder", "");

        var validator = new PackageConsumerSmokePreconditionsValidator(world.CakeContext);

        var report = validator.Validate(
            world.RepoRoot.CombineWithFilePath("tests/Smoke.csproj"),
            world.RepoRoot.CombineWithFilePath("tests/CompileSanity.csproj"),
            world.RepoRoot.Combine("artifacts/packages"));

        await Assert.That(report.IsValid).IsTrue();
        await Assert.That(report.Errors.Count).IsEqualTo(0);
    }

    [Test]
    public async Task Validate_Should_Return_Error_When_Smoke_Csproj_Missing()
    {
        var world = FakeCakeWorld.CreateWindows();
        world.WithTextFile("tests/CompileSanity.csproj", "<Project />");
        world.WithTextFile("artifacts/packages/.placeholder", "");

        var validator = new PackageConsumerSmokePreconditionsValidator(world.CakeContext);

        var report = validator.Validate(
            world.RepoRoot.CombineWithFilePath("tests/Smoke.csproj"),
            world.RepoRoot.CombineWithFilePath("tests/CompileSanity.csproj"),
            world.RepoRoot.Combine("artifacts/packages"));

        await Assert.That(report.IsValid).IsFalse();
        await Assert.That(string.Join('\n', report.Errors.Select(e => e.Code))).Contains("PCSP-01");
        await Assert.That(string.Join('\n', report.Errors.Select(e => e.Message))).Contains("smoke project");
    }

    [Test]
    public async Task Validate_Should_Return_Error_When_Compile_Sanity_Csproj_Missing()
    {
        var world = FakeCakeWorld.CreateWindows();
        world.WithTextFile("tests/Smoke.csproj", "<Project />");
        world.WithTextFile("artifacts/packages/.placeholder", "");

        var validator = new PackageConsumerSmokePreconditionsValidator(world.CakeContext);

        var report = validator.Validate(
            world.RepoRoot.CombineWithFilePath("tests/Smoke.csproj"),
            world.RepoRoot.CombineWithFilePath("tests/CompileSanity.csproj"),
            world.RepoRoot.Combine("artifacts/packages"));

        await Assert.That(report.IsValid).IsFalse();
        await Assert.That(string.Join('\n', report.Errors.Select(e => e.Code))).Contains("PCSP-02");
        await Assert.That(string.Join('\n', report.Errors.Select(e => e.Message))).Contains("compile-sanity");
    }

    [Test]
    public async Task Validate_Should_Return_Error_When_Feed_Directory_Missing()
    {
        var world = FakeCakeWorld.CreateWindows();
        world.WithTextFile("tests/Smoke.csproj", "<Project />");
        world.WithTextFile("tests/CompileSanity.csproj", "<Project />");

        var validator = new PackageConsumerSmokePreconditionsValidator(world.CakeContext);

        var report = validator.Validate(
            world.RepoRoot.CombineWithFilePath("tests/Smoke.csproj"),
            world.RepoRoot.CombineWithFilePath("tests/CompileSanity.csproj"),
            world.RepoRoot.Combine("artifacts/packages"));

        await Assert.That(report.IsValid).IsFalse();
        await Assert.That(string.Join('\n', report.Errors.Select(e => e.Code))).Contains("PCSP-03");
        await Assert.That(string.Join('\n', report.Errors.Select(e => e.Message))).Contains("local feed");
    }

    [Test]
    public async Task Validate_Should_Aggregate_All_Errors_When_Multiple_Inputs_Missing()
    {
        var world = FakeCakeWorld.CreateWindows();

        var validator = new PackageConsumerSmokePreconditionsValidator(world.CakeContext);

        var report = validator.Validate(
            world.RepoRoot.CombineWithFilePath("tests/Smoke.csproj"),
            world.RepoRoot.CombineWithFilePath("tests/CompileSanity.csproj"),
            world.RepoRoot.Combine("artifacts/packages"));

        await Assert.That(report.IsValid).IsFalse();
        await Assert.That(report.Errors.Count).IsEqualTo(3);
    }

    [Test]
    public void Constructor_Should_Throw_When_CakeContext_Null()
    {
        Assert.Throws<ArgumentNullException>(() =>
            _ = new PackageConsumerSmokePreconditionsValidator(cakeContext: null!));
    }
}
