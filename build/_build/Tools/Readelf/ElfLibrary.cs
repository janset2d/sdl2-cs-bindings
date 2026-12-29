using Cake.Core.IO;

namespace Build.Tools.Readelf;

public sealed record ElfLibrary(string? Soname, IReadOnlyList<string> Needed, string? RunPath, string? GnuStackFlags)
{
    internal static ElfLibrary Parse(FilePath file, IReadOnlyList<string> output)
    {
        string? soname = null;
        string? runPath = null;
        string? stack = null;
        List<string> needed = [];
        var headers = false;
        var dynamicSegment = false;
        var terminated = false;

        foreach (var line in output)
        {
            var fields = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            switch (fields)
            {
                case ["Type", "Offset", .., "Flg", "Align"]:
                    headers = true;
                    break;
                case ["DYNAMIC", ..]:
                    dynamicSegment = true;
                    break;
                case ["GNU_STACK", ..]:
                    stack = StackFlags(file, fields);
                    break;
                case [_, "(SONAME)", ..]:
                    soname = Value(file, line);
                    break;
                case [_, "(NEEDED)", ..]:
                    needed.Add(Value(file, line));
                    break;
                case [_, "(RUNPATH)", ..]:
                    runPath = Value(file, line);
                    break;
                case [_, "(NULL)", ..]:
                    terminated = true;
                    break;
            }
        }

        if (!headers || !dynamicSegment || !terminated)
        {
            throw new InvalidDataException($"Incomplete readelf program headers or dynamic section for {file}.");
        }

        return new ElfLibrary(soname, needed, runPath, stack);
    }

    private static string StackFlags(FilePath file, string[] fields)
    {
        // Wide output separates R and E with a space when W is absent.
        var flags = fields.Length >= 8 ? string.Concat(fields[6..^1]) : string.Empty;

        return flags is "R" or "W" or "E" or "RW" or "RE" or "WE" or "RWE"
            ? flags
            : throw new InvalidDataException($"Unreadable GNU_STACK flags for {file}.");
    }

    private static string Value(FilePath file, string line)
    {
        var start = line.IndexOf('[', StringComparison.Ordinal);
        var end = line.LastIndexOf(']', StringComparison.Ordinal);

        return start >= 0 && end > start + 1
            ? line[(start + 1)..end]
            : throw new InvalidDataException($"Unreadable readelf entry for {file}: {line}");
    }
}
