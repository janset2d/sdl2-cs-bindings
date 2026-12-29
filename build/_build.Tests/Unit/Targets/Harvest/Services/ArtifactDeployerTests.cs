using Build.Targets.Harvest.Models;
using Build.Targets.Harvest.Services;
using Build.Tests.Fixtures;
using Cake.Core;
using Cake.Core.IO;
using Cake.Testing;

namespace Build.Tests.Unit.Targets.Harvest.Services;

public sealed class ArtifactDeployerTests
{
    private readonly FakeCakeWorld _world;
    private readonly FakeFileSystem _fakeFs;
    private readonly ICakeContext _ctx;

    public ArtifactDeployerTests()
    {
        _world = FakeCakeWorld.CreateWindows();
        _fakeFs = _world.FileSystem;
        _ctx = _world.CakeContext;
    }

    [Test]
    public async Task DeployArtifactsAsync_Should_Write_The_Ordered_Tar_List_Through_Cake_And_Remove_It()
    {
        var contents = string.Empty;
        _world.WithToolPath("tar", "tar").WithProcessResult("tar", 0, "").WithProcessSideEffect("tar", world => contents = ArchiveDeploymentData.ReadFileList(world));
        var plan = new DeploymentPlan([ArchiveDeploymentData.Action], CreateStatistics("SDL2"));

        var result = await new ArtifactDeployer(_ctx).DeployArtifactsAsync(plan);

        await Assert.That(result.TryGetError(out var error) ? error.Message : string.Empty).IsEqualTo(string.Empty);
        await Assert.That(result.IsSuccess).IsTrue();
        await Assert.That(contents).IsEqualTo(ArchiveDeploymentData.ExpectedFileList);
        await Assert.That(_ctx.Globber.GetFiles(ArchiveDeploymentData.FileListGlob)).IsEmpty();
        await Assert.That(_world.ProcessInvocations.Single().Command.FullPath).IsEqualTo("tar");
    }

    [Test]
    public async Task DeployArtifactsAsync_Should_Return_Success_When_No_Actions()
    {
        var deployer = new ArtifactDeployer(_ctx);

        var emptyStats = CreateStatistics("SDL2_image");
        var plan = new DeploymentPlan([], emptyStats);

        var result = await deployer.DeployArtifactsAsync(plan);

        await Assert.That(result.IsSuccess).IsTrue();
    }

    [Test]
    public async Task DeployArtifactsAsync_Should_Copy_File_To_Target_Path()
    {
        // Create source file in fake filesystem
        var sourcePath = new FilePath("C:/vcpkg/bin/SDL2_image.dll");
        var targetPath = new FilePath("C:/output/runtimes/win-x64/native/SDL2_image.dll");
        _fakeFs.CreateFile(sourcePath);

        var actions = new List<DeploymentAction>
        {
            new FileCopyAction(sourcePath, targetPath, "sdl2-image", ArtifactOrigin.Primary),
        };

        var stats = CreateStatistics(
            "SDL2_image",
            primaryFiles: [new FileDeploymentInfo(sourcePath, "sdl2-image", DeploymentLocation.FileSystem)],
            deployedPackages: new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "sdl2-image" });
        var plan = new DeploymentPlan(actions, stats);

        var deployer = new ArtifactDeployer(_ctx);
        var result = await deployer.DeployArtifactsAsync(plan);

        await Assert.That(result.IsSuccess).IsTrue();
        await Assert.That(_fakeFs.Exist(targetPath)).IsTrue();
    }

    [Test]
    public async Task DeployArtifactsAsync_Should_Create_Target_Directory_If_Missing()
    {
        var sourcePath = new FilePath("C:/vcpkg/bin/SDL2.dll");
        var targetDir = new DirectoryPath("C:/output/runtimes/win-x64/native");
        var targetPath = targetDir.CombineWithFilePath("SDL2.dll");
        _fakeFs.CreateFile(sourcePath);

        var actions = new List<DeploymentAction>
        {
            new FileCopyAction(sourcePath, targetPath, "sdl2", ArtifactOrigin.Primary),
        };

        var stats = CreateStatistics(
            "SDL2",
            primaryFiles: [new FileDeploymentInfo(sourcePath, "sdl2", DeploymentLocation.FileSystem)],
            deployedPackages: new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "sdl2" });
        var plan = new DeploymentPlan(actions, stats);

        var deployer = new ArtifactDeployer(_ctx);
        var result = await deployer.DeployArtifactsAsync(plan);

        await Assert.That(result.IsSuccess).IsTrue();
        // Target directory should have been created
        await Assert.That(_fakeFs.Exist(targetDir)).IsTrue();
    }

    [Test]
    public async Task DeployArtifactsAsync_Should_Copy_Multiple_Files_In_Sequence()
    {
        var source1 = new FilePath("C:/vcpkg/bin/SDL2_image.dll");
        var source2 = new FilePath("C:/vcpkg/bin/zlib1.dll");
        var target1 = new FilePath("C:/output/native/SDL2_image.dll");
        var target2 = new FilePath("C:/output/native/zlib1.dll");

        _fakeFs.CreateFile(source1);
        _fakeFs.CreateFile(source2);

        var actions = new List<DeploymentAction>
        {
            new FileCopyAction(source1, target1, "sdl2-image", ArtifactOrigin.Primary),
            new FileCopyAction(source2, target2, "zlib", ArtifactOrigin.Runtime),
        };

        var stats = CreateStatistics(
            "SDL2_image",
            primaryFiles: [new FileDeploymentInfo(source1, "sdl2-image", DeploymentLocation.FileSystem)],
            runtimeFiles: [new FileDeploymentInfo(source2, "zlib", DeploymentLocation.FileSystem)],
            deployedPackages: new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "sdl2-image", "zlib" });
        var plan = new DeploymentPlan(actions, stats);

        var deployer = new ArtifactDeployer(_ctx);
        var result = await deployer.DeployArtifactsAsync(plan);

        await Assert.That(result.IsSuccess).IsTrue();
        await Assert.That(_fakeFs.Exist(target1)).IsTrue();
        await Assert.That(_fakeFs.Exist(target2)).IsTrue();
    }

    [Test]
    public async Task DeployArtifactsAsync_Should_Copy_License_Files()
    {
        var sourceBinary = new FilePath("C:/vcpkg/bin/SDL2_image.dll");
        var sourceLicense = new FilePath("C:/vcpkg/share/sdl2-image/copyright");
        var targetBinary = new FilePath("C:/output/native/SDL2_image.dll");
        var targetLicense = new FilePath("C:/output/licenses/sdl2-image/copyright");

        _fakeFs.CreateFile(sourceBinary);
        _fakeFs.CreateFile(sourceLicense);

        var actions = new List<DeploymentAction>
        {
            new FileCopyAction(sourceBinary, targetBinary, "sdl2-image", ArtifactOrigin.Primary),
            new FileCopyAction(sourceLicense, targetLicense, "sdl2-image", ArtifactOrigin.License),
        };

        var stats = CreateStatistics(
            "SDL2_image",
            primaryFiles: [new FileDeploymentInfo(sourceBinary, "sdl2-image", DeploymentLocation.FileSystem)],
            licenseFiles: [new FileDeploymentInfo(sourceLicense, "sdl2-image", DeploymentLocation.FileSystem)],
            deployedPackages: new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "sdl2-image" });
        var plan = new DeploymentPlan(actions, stats);

        var deployer = new ArtifactDeployer(_ctx);
        var result = await deployer.DeployArtifactsAsync(plan);

        await Assert.That(result.IsSuccess).IsTrue();
        await Assert.That(_fakeFs.Exist(targetBinary)).IsTrue();
        await Assert.That(_fakeFs.Exist(targetLicense)).IsTrue();
    }

    private static DeploymentStatistics CreateStatistics(
        string libraryName,
        IReadOnlyList<FileDeploymentInfo>? primaryFiles = null,
        IReadOnlyList<FileDeploymentInfo>? runtimeFiles = null,
        IReadOnlyList<FileDeploymentInfo>? licenseFiles = null,
        IReadOnlySet<string>? deployedPackages = null,
        IReadOnlySet<string>? filteredPackages = null,
        DeploymentStrategy deploymentStrategy = DeploymentStrategy.DirectCopy)
    {
        return new DeploymentStatistics(
            libraryName,
            primaryFiles ?? [],
            runtimeFiles ?? [],
            licenseFiles ?? [],
            deployedPackages ?? new HashSet<string>(StringComparer.OrdinalIgnoreCase),
            filteredPackages ?? new HashSet<string>(StringComparer.OrdinalIgnoreCase),
            deploymentStrategy);
    }
}
