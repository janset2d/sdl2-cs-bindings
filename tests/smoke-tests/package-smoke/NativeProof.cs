using System.Diagnostics;
using System.IO.Compression;
using System.Runtime.InteropServices;
using System.Security.Cryptography;

namespace Janset.SDL2;

internal static partial class NativeProof
{
    internal static async Task<string[]> CompareAsync(string[] packages)
    {
        // Take the snapshot before opening any library by path. A probe could itself load a missing file.
        var paths = Images().Where(IsSdl).ToArray();
        var system = SystemName;
        var prefix = $"runtimes/{system}-{RuntimeInformation.ProcessArchitecture.ToString().ToLowerInvariant()}/native/";
        var twice = paths.GroupBy(path => Path.GetFileName(path), StringComparer.OrdinalIgnoreCase).FirstOrDefault(copies => copies.Count() > 1);

        if (twice is not null)
        {
            throw new InvalidOperationException($"Two copies of {twice.Key} are loaded: {string.Join(", ", twice)}.");
        }

        var loaded = paths.ToDictionary(path => Path.GetFileName(path), StringComparer.OrdinalIgnoreCase);

        foreach (var package in packages)
        {
            await CheckPackageAsync(package, prefix, loaded);
        }

        if (loaded.Count != 0)
        {
            throw new InvalidOperationException($"Extra SDL images: {string.Join(", ", loaded.Values)}.");
        }

        return paths;
    }

    private static async Task CheckPackageAsync(string package, string prefix, Dictionary<string, string> loaded)
    {
#if NETFRAMEWORK
        using var archive = await ZipFile.OpenReadAsync(package);
#else
        await using var archive = await ZipFile.OpenReadAsync(package);
#endif
        var files = archive.Entries.Where(entry => entry.FullName.StartsWith(prefix, StringComparison.Ordinal)).ToList();

        if (files.Count == 0)
        {
            throw new InvalidOperationException($"{package} holds no files under {prefix}.");
        }

        foreach (var entry in files)
        {
            if (!loaded.TryGetValue(entry.Name, out var path))
            {
                throw new InvalidOperationException($"Missing {entry.Name} among loaded images [{string.Join(", ", loaded.Values)}].");
            }

            if (!await MatchesAsync(entry, path))
            {
                throw new InvalidOperationException($"Wrong native bytes for {entry.Name} from {path}, expected {package}.");
            }

            loaded.Remove(entry.Name);
        }
    }

    private static async Task<bool> MatchesAsync(ZipArchiveEntry entry, string path)
    {
#if NETFRAMEWORK
        using var expected = await entry.OpenAsync();
        using var hash = SHA256.Create();
        var actual = await File.ReadAllBytesAsync(path);
        return hash.ComputeHash(expected).SequenceEqual(hash.ComputeHash(actual));
#else
        await using var expected = await entry.OpenAsync();
        await using var actual = File.OpenRead(path);
        var bytes = await SHA256.HashDataAsync(actual);
        return (await SHA256.HashDataAsync(expected)).SequenceEqual(bytes);
#endif
    }

    private static bool IsSdl(string path)
    {
        var name = Path.GetFileName(path);
        const string generation = nameof(Janset.SDL2);
        return name.StartsWith("lib" + generation, StringComparison.Ordinal) || name.StartsWith(generation, StringComparison.OrdinalIgnoreCase);
    }

#if NETFRAMEWORK
    private static string SystemName => RuntimeInformation.IsOSPlatform(OSPlatform.Windows) ? "win" : UnixName;
    private static string UnixName => RuntimeInformation.IsOSPlatform(OSPlatform.OSX) ? "osx" : "linux";
#else
    private static string SystemName => OperatingSystem.IsWindows() ? "win" : UnixName;
    private static string UnixName => OperatingSystem.IsMacOS() ? "osx" : "linux";
#endif

    private static IEnumerable<string> Images()
    {
        if (SystemName == "linux")
        {
            return File.ReadLines("/proc/self/maps")
                .Select(line => line.Split(['/'], 2))
                .Where(parts => parts.Length == 2)
                .Select(parts => "/" + parts[1])
                .Distinct(StringComparer.Ordinal);
        }

        if (SystemName == "osx")
        {
            return Enumerable.Range(0, (int)ImageCount()).Select(i => Marshal.PtrToStringAnsi(ImageName((uint)i))!);
        }

        using var process = Process.GetCurrentProcess();
        return [.. process.Modules.Cast<ProcessModule>().Select(module => module.FileName)];
    }

    [DllImport("/usr/lib/libSystem.B.dylib", EntryPoint = "_dyld_image_count", ExactSpelling = true, CallingConvention = CallingConvention.Cdecl)]
    [DefaultDllImportSearchPaths(DllImportSearchPath.SafeDirectories)]
    private static extern uint ImageCount();

    [DllImport("/usr/lib/libSystem.B.dylib", EntryPoint = "_dyld_get_image_name", ExactSpelling = true, CallingConvention = CallingConvention.Cdecl)]
    [DefaultDllImportSearchPaths(DllImportSearchPath.SafeDirectories)]
    private static extern nint ImageName(uint index);
}
