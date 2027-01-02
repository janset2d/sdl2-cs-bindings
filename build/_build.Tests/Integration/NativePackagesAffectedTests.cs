using Build.Data;
using Build.Data.PackageFeed;
using Build.Targets.NativePackagesAffected;
using Build.Targets.PackagesChanged;
using Build.Targets.PublishStaging;
using Build.Tests.Fixtures;
using Cake.Frosting;
using LibGit2Sharp;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using NuGet.Versioning;

namespace Build.Tests.Integration;

/// <summary>Cake.Git reads the disk itself, so the repository is a real one. Each path is one commit, in which the only file moves there.</summary>
public sealed class NativePackagesAffectedTests
{
    [Test]
    [Arguments(new[] { "src/a.cs", "samples/a.cs" }, "affected=true")]
    [Arguments(new[] { "samples/a.cs", "vcpkg-overlay-ports/a.cs" }, "affected=true")]
    [Arguments(new[] { "build/jscpd/a.json", "build/jscpd/b.json" }, "affected=false")]
    [Arguments(new[] { "samples/a.txt" }, "The first parent of HEAD is not in this checkout. Fetch at least two commits.")]
    public async Task Run_Should_Count_Both_Names_Of_A_Moved_File(string[] paths, string expected)
    {
        ArgumentNullException.ThrowIfNull(paths);
        using var directory = new TempDirectory();
        Commit(directory, paths);

        await Assert.That(await AnswerAsync<NativePackagesAffectedTask>(directory, Substitute.For<INuGetFeedClient>())).IsEqualTo(expected);
    }

    /// <summary>
    /// Run 200000000000 lacks a package, 100000000000 is the newest complete one although text and Core version say otherwise, and a preview is no internal set.
    /// Below 0: a commit from elsewhere, and a feed that fails.
    /// </summary>
    [Test]
    [Arguments(new[] { "src/a.cs", "samples/a.txt", "samples/b.txt" }, 1, "changed=false")]
    [Arguments(new[] { "src/a.cs", "samples/a.txt", "samples/b.txt" }, 0, "changed=true")]
    [Arguments(new[] { "src/SDL2.Core/Generated/.generated-stamp", "vcpkg-overlay-ports/README.md" }, 0, "changed=false")]
    [Arguments(new[] { "samples/a.txt" }, null, "changed=true")]
    [Arguments(new[] { "samples/a.txt" }, -1, "changed=true")]
    [Arguments(new[] { "samples/a.txt" }, -2, "no answer")]
    public async Task PackagesChanged_Should_Compare_With_The_Newest_Complete_Set(string[] paths, int? published, string expected)
    {
        ArgumentNullException.ThrowIfNull(paths);
        using var directory = new TempDirectory();
        var commits = Commit(directory, paths);
        var feed = Substitute.For<INuGetFeedClient>();
        var newest = NuGetVersion.Parse("1.9.0-ci.100000000000.1");
        NuGetVersion[] complete = published is null ? [] : [newest, NuGetVersion.Parse("2.0.0-ci.53043424871.1")];
        NuGetVersion[] sets = [NuGetVersion.Parse("2.0.0-ci.200000000000.1"), NuGetVersion.Parse("2.0.0-preview.9"), .. complete];
        const string url = PublishStagingTask.GitHubPackagesFeedUrl;
        feed.GetVersionsAsync(url, Arg.Any<string>(), "token", Arg.Any<CancellationToken>()).Returns(sets);
        var incomplete = feed.GetVersionsAsync(url, "Janset.SDL2.Image.Native", "token", Arg.Any<CancellationToken>());
        incomplete.Returns(_ => published == -2 ? throw new HttpRequestException("no answer") : sets[1..]);
        feed.GetCommitAsync(url, "Janset.SDL2.Core", sets[0], "token", Arg.Any<CancellationToken>()).Returns(commits[^1]);
        feed.GetCommitAsync(url, "Janset.SDL2.Core", newest, "token", Arg.Any<CancellationToken>()).Returns(published is >= 0 ? commits[published.Value] : new string('1', 40));

        await Assert.That(await AnswerAsync<PackagesChangedTask>(directory, feed)).IsEqualTo(expected);
    }

    private static string[] Commit(TempDirectory directory, string[] paths)
    {
        Repository.Init(directory.Path);
        var commits = new List<string>();

        using (var repository = new Repository(directory.Path))
        {
            foreach (var path in paths)
            {
                repository.Index.Clear();
                repository.Index.Add(repository.ObjectDatabase.CreateBlob(new MemoryStream("content"u8.ToArray())), path, Mode.NonExecutableFile);
                var author = new Signature("test", "test@localhost", DateTimeOffset.UnixEpoch);
                commits.Add(repository.Commit(path, author, author).Sha);
            }
        }

        // Git writes its objects read-only, and Windows deletes no such file.
        Array.ForEach(new DirectoryInfo(directory.Path).GetFiles("*", SearchOption.AllDirectories), file => file.IsReadOnly = false);
        return [.. commits];
    }

    private static async Task<string> AnswerAsync<TTask>(TempDirectory directory, INuGetFeedClient feed) where TTask : class, IFrostingTask
    {
        var world = FakeCakeWorld.Create(OperatingSystem.IsWindows() ? FakeRepoPlatform.Windows : FakeRepoPlatform.Unix, directory.Path).WithTextFile("outputs", "");
        world.Environment.SetEnvironmentVariable("GITHUB_ACTIONS", "true");
        world.Environment.SetEnvironmentVariable("GITHUB_OUTPUT", $"{directory.Path}/outputs");
        world.Environment.SetEnvironmentVariable("GH_TOKEN", "token");
        var host = new TargetTestHost<TTask>(world).WithManifest(ManifestFixture.CreateTestManifestConfig());
        var result = await host.WithServices(services => services.AddData().AddSingleton(feed)).RunAsync();
        return result.Exception?.Message + world.ReadAllText("outputs").Trim();
    }
}
