namespace Janset.SDL2.LayoutProof;

internal static class LayoutComparison
{
    internal static string[] Compare(
        IEnumerable<KeyValuePair<string, long>> native,
        IEnumerable<KeyValuePair<string, long>> managed)
    {
        var left = native.ToLookup(row => row.Key, row => row.Value, StringComparer.Ordinal);
        var right = managed.ToLookup(row => row.Key, row => row.Value, StringComparer.Ordinal);
        List<string> differences = [];

        foreach (var key in left.Select(group => group.Key).Union(right.Select(group => group.Key), StringComparer.Ordinal).OrderBy(key => key, StringComparer.Ordinal))
        {
            var expected = left[key].ToArray();
            var actual = right[key].ToArray();

            if (expected.Length > 1)
            {
                differences.Add($"{key}: duplicate native row");
            }

            if (actual.Length > 1)
            {
                differences.Add($"{key}: duplicate managed row");
            }

            if (expected.Length <= 1 && actual.Length <= 1 && !expected.SequenceEqual(actual))
            {
                differences.Add($"{key}: native {Format(expected)}, managed {Format(actual)}");
            }
        }

        return [.. differences];
    }

    private static string Format(long[] values) => values.Length == 0
        ? "missing"
        : values[0].ToString(System.Globalization.CultureInfo.InvariantCulture);
}
