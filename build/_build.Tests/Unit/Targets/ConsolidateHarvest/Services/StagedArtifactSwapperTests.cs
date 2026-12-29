using Build.Targets.ConsolidateHarvest.Services;
using Build.Tests.Fixtures;
using Cake.Core.IO;
using NSubstitute;

namespace Build.Tests.Unit.Targets.ConsolidateHarvest.Services;

public sealed class StagedArtifactSwapperTests
{
    [Test]
    [Arguments(false)]
    [Arguments(true)]
    public async Task SwapAtomic_Should_Preserve_The_Old_Receipt_When_The_Staged_Move_Fails(bool restoreFails)
    {
        var world = FakeCakeWorld.CreateLinux().WithTextFile("receipt.json", "original");
        var final = world.RepoRoot.CombineWithFilePath("receipt.json");
        var temp = world.RepoRoot.CombineWithFilePath("receipt.tmp.json");
        var staged = Substitute.For<IFile>();
        staged.Exists.Returns(true);
        staged.When(file => file.Move(final)).Do(_ => throw new IOException("staged move failed"));
        var system = Substitute.For<IFileSystem>();
        FilePath? backup = null;
        system.GetFile(Arg.Any<FilePath>()).Returns(call =>
        {
            var path = call.Arg<FilePath>();

            if (path.Equals(temp))
            {
                return staged;
            }

            if (restoreFails && !path.Equals(final) && world.FileSystem.GetFile(path).Exists)
            {
                backup = path;
                throw new IOException("restore failed");
            }

            return world.FileSystem.GetFile(path);
        });
        world.CakeContext.FileSystem.Returns(system);
        var swapper = new StagedArtifactSwapper(world.CakeContext);

        var error = await Assert.That(() => swapper.SwapAtomic(final, temp)).Throws<Exception>();

        await Assert.That(error!.Message).Contains("staged move failed");

        if (restoreFails)
        {
            await Assert.That(backup).IsNotNull();
            await Assert.That(error.Message).Contains("restore failed");
            await Assert.That(error.Message).Contains(final.FullPath);
            await Assert.That(error.Message).Contains(backup!.FullPath);
            await Assert.That(world.ReadAllText(backup.GetFilename().FullPath)).IsEqualTo("original");
        }
        else
        {
            await Assert.That(world.ReadAllText("receipt.json")).IsEqualTo("original");
        }
    }
}
