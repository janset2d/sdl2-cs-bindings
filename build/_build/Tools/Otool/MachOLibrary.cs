using Cake.Core.IO;

namespace Build.Tools.Otool;

public sealed record MachOLibrary(
    string InstallName,
    IReadOnlyList<string> LinkedLibraries,
    IReadOnlyList<string> ReexportedLibraries,
    IReadOnlyList<string> RPaths,
    Version MinimumVersion)
{
    internal static MachOLibrary Parse(FilePath file, string output)
    {
        string? installName = null;
        Version? minimum = null;
        List<string> linked = [];
        List<string> reexports = [];
        List<string> paths = [];
        var commands = output.Split("\nLoad command ", StringSplitOptions.None);

        foreach (var block in commands.Skip(1))
        {
            var lines = block.Split('\n', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);

            if (lines.Length < 3 || !lines[1].StartsWith("cmd LC_", StringComparison.Ordinal))
            {
                throw new InvalidDataException($"Unreadable otool load command for {file}.");
            }

            switch (lines[1])
            {
                case "cmd LC_ID_DYLIB" when installName is not null:
                    throw new InvalidDataException($"{file} holds more than one architecture.");
                case "cmd LC_ID_DYLIB":
                    installName = PathValue(file, lines, "name ");
                    break;
                case "cmd LC_REEXPORT_DYLIB":
                    var name = PathValue(file, lines, "name ");
                    reexports.Add(name);
                    linked.Add(name);
                    break;
                case "cmd LC_LOAD_DYLIB":
                case "cmd LC_LOAD_WEAK_DYLIB":
                case "cmd LC_LOAD_UPWARD_DYLIB":
                case "cmd LC_LAZY_LOAD_DYLIB":
                    linked.Add(PathValue(file, lines, "name "));
                    break;
                case "cmd LC_RPATH":
                    paths.Add(PathValue(file, lines, "path "));
                    break;
                case "cmd LC_BUILD_VERSION":
                    minimum = ReadVersion(file, lines, "minos ");
                    break;
                case "cmd LC_VERSION_MIN_MACOSX":
                    minimum = ReadVersion(file, lines, "version ");
                    break;
            }
        }

        if (installName is null || minimum is null)
        {
            throw new InvalidDataException($"Incomplete otool install name or minimum version for {file}.");
        }

        return new MachOLibrary(installName, linked, reexports, paths, minimum);
    }

    private static string PathValue(FilePath file, string[] lines, string prefix)
    {
        var field = lines.FirstOrDefault(line => line.StartsWith(prefix, StringComparison.Ordinal));
        var end = field?.LastIndexOf(" (offset ", StringComparison.Ordinal) ?? -1;

        return field is not null && end > prefix.Length
            ? field[prefix.Length..end]
            : throw new InvalidDataException($"Unreadable otool {prefix}for {file}.");
    }

    private static Version ReadVersion(FilePath file, string[] lines, string prefix)
    {
        var field = lines.FirstOrDefault(line => line.StartsWith(prefix, StringComparison.Ordinal));

        return field is not null && Version.TryParse(field.AsSpan(prefix.Length), out var version)
            ? version
            : throw new InvalidDataException($"Unreadable macOS version for {file}.");
    }
}
