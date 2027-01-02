using Build.Tests.Fixtures;
using Tools;
using TUnit.Assertions.Enums;

namespace Build.Tests.Integration;

public sealed class HarvestHandOverTests
{
    private static readonly string[] Finished = ["SDL2/licenses/linux-x64/new", "SDL2/rid-status/linux-x64.json", "SDL2/runtimes/linux-x64/new"];
    private static readonly string[] OtherRid = ["SDL2/licenses/win-x64/old", "SDL2/rid-status/win-x64.json", "SDL2/runtimes/win-x64/old"];
    private static readonly string[] Replaced = ["SDL2/harvest-manifest.json", "SDL2/licenses/_consolidated/old", "SDL2/licenses/linux-x64/old",
        "SDL2/rid-status/linux-x64.json", "SDL2/runtimes/linux-x64/old"];

    [Test]
    public async Task Replace_Should_Delete_Only_The_Same_Rid_And_The_Consolidated_Files()
    {
        using var artifacts = new TempDirectory();
        var (incoming, output) = (await WriteAsync(artifacts, "incoming", Finished), await WriteAsync(artifacts, "output", [.. OtherRid, .. Replaced]));

        HarvestHandOver.Replace(incoming, output, "linux-x64");

        await Assert.That(Files(output)).IsEquivalentTo([.. Finished.Concat(OtherRid).Order(StringComparer.Ordinal)], CollectionOrdering.Matching);
        await Assert.That(await File.ReadAllTextAsync(Path.Combine(output, "SDL2/rid-status/linux-x64.json"))).IsEqualTo("incoming");
    }

    [Test]
    [Arguments("SDL2")]
    [Arguments("SDL2/licenses/linux-x64/new")]
    [Arguments("SDL2/rid-status/linux-x64.json")]
    [Arguments("SDL2/runtimes/linux-x64/new")]
    public async Task Replace_Should_Delete_Nothing_When_The_Copy_Is_Unfinished(string missing)
    {
        using var artifacts = new TempDirectory();
        var (incoming, output) = (await WriteAsync(artifacts, "incoming", Finished), await WriteAsync(artifacts, "output", Replaced));
        Directory.Move(Path.Combine(incoming, missing), Path.Combine(artifacts.Path, "missing"));

        await Assert.That(() => HarvestHandOver.Replace(incoming, output, "linux-x64")).Throws<InvalidDataException>();
        await Assert.That(Files(output)).IsEquivalentTo(Replaced, CollectionOrdering.Matching);
    }

    [Test]
    [NonWindowsOnly]
    public async Task Replace_Should_Delete_Nothing_Through_A_Link()
    {
        using var artifacts = new TempDirectory();
        var (incoming, output) = (await WriteAsync(artifacts, "incoming", Finished), await WriteAsync(artifacts, "output", OtherRid));
        var elsewhere = await WriteAsync(artifacts, "elsewhere", Replaced);
        Directory.CreateSymbolicLink(Path.Combine(output, "SDL2_net"), Path.Combine(elsewhere, "SDL2"));

        await Assert.That(() => HarvestHandOver.Replace(incoming, output, "linux-x64")).Throws<InvalidDataException>();
        await Assert.That(Files(elsewhere)).IsEquivalentTo(Replaced, CollectionOrdering.Matching);
    }

    private static async Task<string> WriteAsync(TempDirectory artifacts, string root, string[] files)
    {
        foreach (var path in files.Select(file => Path.Combine(artifacts.Path, root, file)))
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            await File.WriteAllTextAsync(path, root);
        }

        return Path.Combine(artifacts.Path, root);
    }

    private static string[] Files(string root) =>
        [.. Directory.EnumerateFiles(root, "*", SearchOption.AllDirectories).Select(file => Path.GetRelativePath(root, file).Replace('\\', '/')).Order(StringComparer.Ordinal)];
}
