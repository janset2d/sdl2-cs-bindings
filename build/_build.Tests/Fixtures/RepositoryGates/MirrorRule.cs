namespace Build.Tests.Fixtures.RepositoryGates;

/// <summary>An <c>XTests.cs</c> whose subject <c>X.cs</c> has exactly one folder belongs into the folder that mirrors it.</summary>
internal static class MirrorRule
{
    private const string Host = "build/_build/";
    private const string Fixtures = "build/_build.Tests/Fixtures/";
    private const string Tests = "build/_build.Tests/Unit/";

    /// <summary>One entry for each test file in another folder: <c>mirror path</c>.</summary>
    public static IEnumerable<string> Find(IReadOnlyCollection<string> paths)
    {
        var mirrors = paths
            .Where(path => path.EndsWith(".cs", StringComparison.Ordinal) && Mirror(path) is not null)
            .ToLookup(path => NameOf(path).Split('.')[0], Mirror, StringComparer.Ordinal);

        foreach (var path in paths.Where(path => path.StartsWith(Tests, StringComparison.Ordinal) && path.EndsWith("Tests.cs", StringComparison.Ordinal)))
        {
            var expected = mirrors[NameOf(path)[..^"Tests.cs".Length]].Distinct(StringComparer.Ordinal).ToArray();

            if (expected.Length == 1 && expected[0] != FolderOf(path))
            {
                yield return $"mirror {path} belongs in {expected[0]}";
            }
        }
    }

    private static string? Mirror(string path)
    {
        if (path.StartsWith(Host, StringComparison.Ordinal))
        {
            return Tests + FolderOf(path[Host.Length..]);
        }

        return path.StartsWith(Fixtures, StringComparison.Ordinal) ? Tests + "Fixtures/" + FolderOf(path[Fixtures.Length..]) : null;
    }

    private static string NameOf(string path) => path[(path.LastIndexOf('/', StringComparison.Ordinal) + 1)..];

    private static string FolderOf(string path) => path[..^NameOf(path).Length];
}
