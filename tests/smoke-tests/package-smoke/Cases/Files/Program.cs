using System.IO.Compression;
using System.Runtime.InteropServices;
using System.Text;

var output = new ConsumerOutput(args[1]);
switch (args[0])
{
    case "initial":
        output.PlantFiles();
        break;
    case "update":
    case "repeat":
        output.CheckFiles();
        break;
    case "removed":
        output.CheckFiles();
        output.CheckRemoved(args[3]);
        break;
    case "back":
        output.CheckFresh();
        break;
    case "external":
        output.SupplyCore(args[2]);
        break;
    default:
        throw new ArgumentException(args[0]);
}

internal sealed class ConsumerOutput(string directory)
{
    private const string Content = "owned by another package";
    private static bool Mac => OperatingSystem.IsMacOS();
    private static string Identity => Mac ? "libSDL2-2.0.0.dylib" : "libSDL2-2.0.so.0";
    private static string Prefix => $"runtimes/{RuntimeInformation.RuntimeIdentifier}/native/";
    private string OldLink => Path.Combine(directory, Mac ? "libSDL2-2.0.dylib" : "libSDL2-2.0.so");
    private string Foreign => Path.Combine(directory, OperatingSystem.IsWindows() ? "SDL2_foreign.dll" : Mac ? "libSDL2_foreign.dylib" : "libSDL2_foreign.so");
    private bool Portable => Path.GetFileName(directory) == "native";
    private string Root => Portable ? Path.GetFullPath(Path.Combine(directory, "../../..")) : directory;

    internal void PlantFiles()
    {
        File.WriteAllText(Foreign, Content);
        if (!OperatingSystem.IsWindows())
        {
            File.CreateSymbolicLink(OldLink, Identity);
        }
    }

    internal void CheckFiles()
    {
        if (!File.ReadAllBytes(Foreign).AsSpan().SequenceEqual(Encoding.UTF8.GetBytes(Content)))
        {
            throw new InvalidOperationException($"Changed bytes in {Foreign}.");
        }

        if (new FileInfo(OldLink).LinkTarget is { } target)
        {
            Console.WriteLine($"The preview.1 link {OldLink} -> {target} remains. Use a fresh output folder.");
        }
    }

    internal void CheckFresh()
    {
        if (File.Exists(Foreign) || new FileInfo(OldLink).LinkTarget is not null)
        {
            throw new InvalidOperationException($"Downgrade needs a clean folder at {directory}.");
        }
    }

    internal void CheckRemoved(string package)
    {
        using var removed = ZipFile.OpenRead(package);
        RequireAbsent(removed);
        var spec = removed.Entries.Single(entry => entry.Name.EndsWith(".nuspec", StringComparison.Ordinal));
        CheckMissing(spec.Name.Replace(".Native.nuspec", ".dll", StringComparison.Ordinal));
    }

    internal void SupplyCore(string package)
    {
        using var previous = ZipFile.OpenRead(package);
        RequireAbsent(previous);
        var core = previous.GetEntry(Prefix + Identity) ?? throw new InvalidOperationException($"Missing {Identity} in {package}.");
        core.ExtractToFile(Path.Combine(directory, Identity));
        File.CreateSymbolicLink(Path.Combine(directory, Mac ? "libSDL2.dylib" : "libSDL2.so"), Identity);
    }

    private void RequireAbsent(ZipArchive package)
    {
        var files = package.Entries.Where(entry => entry.FullName.StartsWith(Portable ? "runtimes/" : Prefix, StringComparison.Ordinal)).ToArray();
        if (files.Length == 0)
        {
            throw new InvalidOperationException($"No native files for {Prefix}.");
        }

        foreach (var file in files)
        {
            CheckMissing(Portable ? file.FullName : file.Name);
        }
    }

    private void CheckMissing(string name)
    {
        var path = Path.Combine(Root, name);
        if (File.Exists(path) || new FileInfo(path).LinkTarget is not null)
        {
            throw new InvalidOperationException($"Unexpected file {path}.");
        }

        Console.WriteLine($"Absent as expected: {path}.");
    }
}
