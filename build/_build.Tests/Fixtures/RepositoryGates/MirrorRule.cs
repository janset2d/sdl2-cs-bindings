namespace Build.Tests.Fixtures.RepositoryGates;

/// <summary>An <c>XTests.cs</c> whose subject <c>X.cs</c> has exactly one folder belongs into the folder that mirrors it.</summary>
internal static class MirrorRule
{
    private static readonly (string Tests, string Source)[] Pairs =
    [
        ("build/_build.Tests/Unit/Fixtures/", "build/_build.Tests/Fixtures/"),
        ("build/_build.Tests/Unit/", "build/_build/"),
    ];

    /// <summary>One entry for each test file in another folder: <c>mirror path</c>.</summary>
    public static IEnumerable<string> Find(IReadOnlyCollection<string> paths)
    {
        foreach (var (tests, source) in Pairs)
        {
            var homes = paths
                .Where(path => path.StartsWith(source, StringComparison.Ordinal) && path.EndsWith(".cs", StringComparison.Ordinal))
                .Select(path => path[source.Length..])
                .ToLookup(path => NameOf(path).Split('.')[0], FolderOf, StringComparer.Ordinal);

            foreach (var path in paths.Where(path => path.StartsWith(tests, StringComparison.Ordinal) && path.EndsWith("Tests.cs", StringComparison.Ordinal)))
            {
                var relative = path[tests.Length..];
                var expected = homes[NameOf(relative)[..^"Tests.cs".Length]].Distinct(StringComparer.Ordinal).ToArray();

                if (expected.Length == 1 && expected[0] != FolderOf(relative))
                {
                    yield return $"mirror {path} belongs in {tests}{expected[0]}";
                }
            }
        }
    }

    private static string NameOf(string path) => path[(path.LastIndexOf('/', StringComparison.Ordinal) + 1)..];

    private static string FolderOf(string path) => path[..^NameOf(path).Length];
}
