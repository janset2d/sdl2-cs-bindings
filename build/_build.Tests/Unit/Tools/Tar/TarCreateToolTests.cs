using Build.Tests.Fixtures;
using Build.Tools.Tar;
using Cake.Core;
using Cake.Core.IO;
using NSubstitute;

namespace Build.Tests.Unit.Tools.Tar;

public sealed class TarCreateToolTests
{
    [Test]
    public async Task Create_Should_Name_The_Failed_Archive_And_Run_From_The_File_List_Base()
    {
        var world = FakeCakeWorld.CreateLinux().WithToolPath("tar", "/usr/bin/tar").WithProcessResult("tar", 2, "");
        var settings = new TarCreateSettings("/out/a b.tar.gz", "/source dir", "/tmp/file list");

        var error = Assert.Throws<CakeException>(() => world.CakeContext.TarCreate(settings));

        await Assert.That(error.Message).IsEqualTo("tar command failed with exit code 2 while creating archive /out/a b.tar.gz.");
        await Assert.That(world.ProcessInvocations.Single().Arguments).IsEqualTo("-czf \"/out/a b.tar.gz\" -T \"/tmp/file list\"");
        world.CakeContext.ProcessRunner.Received().Start(Arg.Any<FilePath>(), Arg.Is<ProcessSettings>(s => s.WorkingDirectory.FullPath == "/source dir"));
    }
}
