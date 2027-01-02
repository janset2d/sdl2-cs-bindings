using Build.Data;
using Build.Targets.NativePackagesAffected;
using Build.Tests.Fixtures;
using LibGit2Sharp;

namespace Build.Tests.Integration;

/// <summary>Cake.Git reads the disk itself, so the repository is a real one. Each path is one commit, in which the only file moves there.</summary>
public sealed class NativePackagesAffectedTests
{
    [Test]
    [Arguments(new[] { "samples/a.txt", "samples/b.txt" }, "affected=false")]
    [Arguments(new[] { "src/a.cs", "samples/a.cs" }, "affected=true")]
    [Arguments(new[] { "samples/a.cs", "vcpkg-overlay-ports/a.cs" }, "affected=true")]
    [Arguments(new[] { "build/jscpd/a.json", "build/jscpd/b.json" }, "affected=false")]
    [Arguments(new[] { "samples/a.txt" }, "The first parent of HEAD is not in this checkout. Fetch at least two commits.")]
    public async Task Run_Should_Count_Both_Names_Of_A_Moved_File(string[] paths, string expected)
    {
        ArgumentNullException.ThrowIfNull(paths);
        using var directory = new TempDirectory();
        Repository.Init(directory.Path);

        using (var repository = new Repository(directory.Path))
        {
            foreach (var path in paths)
            {
                repository.Index.Clear();
                repository.Index.Add(repository.ObjectDatabase.CreateBlob(new MemoryStream("content"u8.ToArray())), path, Mode.NonExecutableFile);
                var author = new Signature("test", "test@localhost", DateTimeOffset.UnixEpoch);
                repository.Commit(path, author, author);
            }
        }

        // Git writes its objects read-only, and Windows deletes no such file.
        Array.ForEach(new DirectoryInfo(directory.Path).GetFiles("*", SearchOption.AllDirectories), file => file.IsReadOnly = false);
        var world = FakeCakeWorld.Create(OperatingSystem.IsWindows() ? FakeRepoPlatform.Windows : FakeRepoPlatform.Unix, directory.Path).WithTextFile("outputs", "");
        world.Environment.SetEnvironmentVariable("GITHUB_ACTIONS", "true");
        world.Environment.SetEnvironmentVariable("GITHUB_OUTPUT", $"{directory.Path}/outputs");
        var result = await new TargetTestHost<NativePackagesAffectedTask>(world).WithServices(services => services.AddData()).RunAsync();

        await Assert.That(result.Exception?.Message ?? world.ReadAllText("outputs").Trim()).IsEqualTo(expected);
    }
}
