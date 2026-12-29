using System.Diagnostics;
using System.IO.Compression;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using Janset.SDL2.Image;
#if !IMAGE_ONLY
using Janset.SDL2.Gfx;
using Janset.SDL2.Mixer;
#if !WITHOUT_NET
using Janset.SDL2.Net;
#endif
using Janset.SDL2.Ttf;
#endif

namespace Janset.SDL2;

internal static class NativeProof
{
    internal static async Task<string[]> VerifyAsync()
    {
        using var packages = new StreamReader(typeof(NativeProof).Assembly.GetManifestResourceStream("NativePackages")!);
        return await VerifyAsync((await packages.ReadToEndAsync()).Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries));
    }

    internal static async Task<string[]> VerifyAsync(string[] packages, string? core = null, Action? work = null)
    {
        CheckErrors();
        work?.Invoke();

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

#if !NETFRAMEWORK
        if (core is not null)
        {
            static string RealPath(string file) => File.ResolveLinkTarget(file, true)?.FullName ?? Path.GetFullPath(file);

            var expected = RealPath(core);
            var comparison = OperatingSystem.IsWindows() ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;
            var actual = paths.SingleOrDefault(path => string.Equals(RealPath(path), expected, comparison))
                ?? throw new InvalidOperationException($"Expected Core {expected} among [{string.Join(", ", paths)}].");

            await using var source = File.OpenRead(core);
            await using var image = File.OpenRead(actual);
            var hash = await SHA256.HashDataAsync(source);
            var actualHash = await SHA256.HashDataAsync(image);

            if (!hash.SequenceEqual(actualHash))
            {
                throw new InvalidOperationException($"Wrong native bytes for {actual}, expected {core}.");
            }

            loaded.Remove(Path.GetFileName(actual));
        }
#endif

        foreach (var package in packages)
        {
            await CheckPackageAsync(package, prefix, loaded, core is not null);
        }

        if (loaded.Count != 0)
        {
            throw new InvalidOperationException($"Extra SDL images: {string.Join(", ", loaded.Values)}.");
        }

        return paths;
    }

    private static async Task CheckPackageAsync(string package, string prefix, Dictionary<string, string> loaded, bool externalCore)
    {
#if NET8_0
        using var archive = ZipFile.OpenRead(package);
#elif NETFRAMEWORK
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
            // A replacement supplies the real Core. A forwarding library still comes from the package.
            if (externalCore && Path.GetFileName(package).StartsWith("Janset.SDL2.Core.Native.", StringComparison.OrdinalIgnoreCase)
                && entry.Name is not ("libSDL2.so" or "libSDL2.dylib"))
            {
                continue;
            }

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
#if NET8_0
        await using var expected = entry.Open();
#else
        await using var expected = await entry.OpenAsync();
#endif
        await using var actual = File.OpenRead(path);
        var bytes = await SHA256.HashDataAsync(actual);
        return (await SHA256.HashDataAsync(expected)).SequenceEqual(bytes);
#endif
    }

    private static void CheckErrors()
    {
        const string missing = "janset-missing/input";

        // In a program that has called nothing before, this satellite brings Core in. Core's own import must then find the same copy.
        SDL_image.IMG_Load(missing);
        CheckError("Image", () => SDL_image.IMG_Load(missing));
#if !IMAGE_ONLY
        CheckError("Mixer", () => SDL_mixer.Mix_LoadWAV(missing));
        CheckError("Ttf", () => SDL_ttf.TTF_OpenFont(missing, 12));
        CheckError("Gfx", () => SDL2_gfx.rotateSurface90Degrees(default, 1));
#if !WITHOUT_NET
        SDL.SDL_ClearError();
        SDL_net.SDLNet_SetError("from Net");

        if (SDL.SDL_GetError() != "from Net")
        {
            throw new InvalidOperationException("Core did not see the error from Net.");
        }

        SDL.SDL_ClearError();
        SDL.SDL_SetError("from Core");

        if (SDL_net.SDLNet_GetError() != "from Core")
        {
            throw new InvalidOperationException("Net did not see the error from Core.");
        }
#endif
#endif

        SDL.SDL_ClearError();
    }

    private static void CheckError(string satellite, Action fail)
    {
        SDL.SDL_ClearError();
        fail();

        if (string.IsNullOrEmpty(SDL.SDL_GetError()))
        {
            throw new InvalidOperationException($"Core did not see the error from {satellite}.");
        }
    }

    private static bool IsSdl(string path)
    {
        var name = Path.GetFileName(path);
        return name.StartsWith("libSDL2", StringComparison.Ordinal) || name.StartsWith("SDL2", StringComparison.OrdinalIgnoreCase);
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
