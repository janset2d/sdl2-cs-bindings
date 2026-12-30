using Build.Targets.ConsolidateHarvest.Services;
using Build.Tests.Fixtures;
using Cake.Common.IO;
using Cake.Core.Diagnostics;
using Cake.Core.IO;
using Cake.Testing;
using NSubstitute;

namespace Build.Tests.Unit.Targets.ConsolidateHarvest.Services;

public sealed class StagedArtifactSwapperTests
{
    [Test]
    [Arguments(false)]
    [Arguments(true)]
    public async Task Replace_Should_Remove_The_Backup_After_Installing_The_New_Result(bool directory)
    {
        var suffix = directory ? "/zlib/copyright" : "";
        var world = FakeCakeWorld.CreateLinux()
            .WithTextFile("final" + suffix, "original")
            .WithTextFile("staged" + suffix, "new");

        Replace(world, directory);

        await Assert.That(world.ReadAllText("final" + suffix)).IsEqualTo("new");
        await Assert.That(world.CakeContext.GetFiles($"{world.RepoRoot}/*.bak")).IsEmpty();
        await Assert.That(world.CakeContext.GetDirectories($"{world.RepoRoot}/*.bak")).IsEmpty();
    }

    [Test]
    public async Task Replace_Should_Warn_And_Keep_The_New_Result_When_Backup_Deletion_Fails()
    {
        var world = FakeCakeWorld.CreateWindows().WithTextFile("final", "original").WithTextFile("staged", "new");
        var locked = Substitute.For<IFile>();
        locked.Attributes = FileAttributes.ReadOnly;
        locked.Exists.Returns(true);
        locked.When(file => file.Delete()).Do(_ => throw new IOException("locked"));
        var system = Substitute.For<IFileSystem>();
        system.GetFile(Arg.Any<FilePath>()).Returns(call =>
        {
            var path = call.Arg<FilePath>();
            return path.FullPath.EndsWith(".bak", StringComparison.Ordinal) ? locked : world.FileSystem.GetFile(path);
        });
        world.CakeContext.FileSystem.Returns(system);

        Replace(world, directory: false);

        var backup = world.CakeContext.GetFiles($"{world.RepoRoot}/*.bak").Single();
        await Assert.That(world.ReadAllText("final")).IsEqualTo("new");
        await Assert.That(locked.Attributes.HasFlag(FileAttributes.ReadOnly)).IsFalse();
        await Assert.That(world.Log.HasMessage(LogLevel.Warning, backup.FullPath)).IsTrue();
    }

    [Test]
    [Arguments(false, false)]
    [Arguments(false, true)]
    [Arguments(true, false)]
    [Arguments(true, true)]
    public async Task Replace_Should_Preserve_The_Old_Result_When_The_Staged_Move_Fails(bool directory, bool restoreFails)
    {
        var suffix = directory ? "/zlib/copyright" : "";
        var world = FakeCakeWorld.CreateLinux().WithTextFile("final" + suffix, "original");
        var staged = Substitute.For<IFile>();
        staged.Exists.Returns(true);
        staged.When(file => file.Move(Arg.Any<FilePath>())).Do(_ => throw new IOException("staged move failed"));
        var folder = Substitute.For<IDirectory>();
        folder.Exists.Returns(true);
        folder.When(dir => dir.Move(Arg.Any<DirectoryPath>())).Do(_ => throw new IOException("staged move failed"));
        var system = Substitute.For<IFileSystem>();
        system.GetFile(Arg.Any<FilePath>()).Returns(call =>
        {
            var path = call.Arg<FilePath>();
            return IsStaged(path) ? staged : world.FileSystem.GetFile(path);
        });
        system.GetDirectory(Arg.Any<DirectoryPath>()).Returns(call =>
        {
            var path = call.Arg<DirectoryPath>();
            return IsStaged(path) ? folder : world.FileSystem.GetDirectory(path);
        });
        world.CakeContext.FileSystem.Returns(system);

        var error = await Assert.That(() => Replace(world, directory)).Throws<Exception>();

        await Assert.That(error!.Message).Contains("staged move failed");

        if (restoreFails)
        {
            var backup = directory ? world.CakeContext.GetDirectories($"{world.RepoRoot}/*.bak").Single().FullPath
                : world.CakeContext.GetFiles($"{world.RepoRoot}/*.bak").Single().FullPath;
            await Assert.That(error.Message).Contains("restore failed");
            await Assert.That(error.Message).Contains($"'{world.RepoRoot}/final'");
            await Assert.That(error.Message).Contains(backup);
            await Assert.That(world.FileSystem.GetFile(backup + suffix).GetTextContent()).IsEqualTo("original");
        }
        else
        {
            await Assert.That(world.ReadAllText("final" + suffix)).IsEqualTo("original");
        }

        bool IsStaged(Cake.Core.IO.Path path)
        {
            if (restoreFails && path.FullPath.EndsWith(".bak", StringComparison.Ordinal))
            {
                throw new IOException("restore failed");
            }

            return path.FullPath == $"{world.RepoRoot}/staged";
        }
    }

    private static void Replace(FakeCakeWorld world, bool directory)
    {
        var swapper = new StagedArtifactSwapper(world.CakeContext);

        if (directory)
        {
            swapper.Replace(world.RepoRoot.Combine("final"), world.RepoRoot.Combine("staged"));
        }
        else
        {
            swapper.Replace(world.RepoRoot.CombineWithFilePath("final"), world.RepoRoot.CombineWithFilePath("staged"));
        }
    }
}
