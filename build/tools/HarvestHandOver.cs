namespace Tools;

/// <summary>Puts a finished harvest of one RID in place of the older one. Other RIDs stay as they are.</summary>
internal static class HarvestHandOver
{
    public static void Replace(string incoming, string output, string rid)
    {
        var finished = Directory.GetDirectories(incoming);
        var old = Directory.GetDirectories(output);
        var receipt = Path.Combine("rid-status", $"{rid}.json");
        string[] payload = [Path.Combine("licenses", rid), Path.Combine("runtimes", rid)];

        if (finished.Length == 0 || !Array.TrueForAll(finished, library => File.Exists(Path.Combine(library, receipt))
            && Array.TrueForAll(payload, part => Path.Exists(Path.Combine(library, part)) && Directory.EnumerateFileSystemEntries(Path.Combine(library, part)).Any())))
        {
            throw new InvalidDataException($"{incoming} holds no finished harvest of {rid}. Nothing was replaced.");
        }

        string[] entered = [output, .. old, .. old.SelectMany(Directory.GetDirectories)];

        if (Array.Find(entered, folder => new DirectoryInfo(folder).LinkTarget is not null) is { } link)
        {
            throw new InvalidDataException($"{link} is a link, so its files may belong to somebody else. Nothing was replaced.");
        }

        // Receipts go first and come last: after an abort none of them vouches for files that are not there.
        foreach (var library in old)
        {
            File.Delete(Path.Combine(library, receipt));
            Array.ForEach(Directory.GetFiles(library, "harvest-*.json"), File.Delete);
        }

        foreach (var library in old)
        {
            var consolidated = Directory.GetDirectories(library).SelectMany(folder => Directory.GetDirectories(folder, "_consolidated*"));
            string[] stale = [.. consolidated, .. payload.Select(part => Path.Combine(library, part)).Where(Directory.Exists)];
            Array.ForEach(stale, folder => Directory.Delete(folder, recursive: true));
        }

        foreach (var library in finished)
        {
            var target = Path.Combine(output, Path.GetFileName(library));

            foreach (var part in (string[])[.. payload, receipt])
            {
                Directory.CreateDirectory(Path.GetDirectoryName(Path.Combine(target, part))!);
                Directory.Move(Path.Combine(library, part), Path.Combine(target, part));
            }
        }

        Directory.Delete(incoming, recursive: true);
    }
}
