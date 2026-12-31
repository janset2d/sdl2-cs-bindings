using Build.Data.Harvest;
using Build.Data.Manifest.Models;
using Build.Tools.Vcpkg;
using Cake.Core;

namespace Build.Validation.Packaging;

internal static class NativeFingerprintPolicy
{
    internal static void CheckReceipts(LibraryManifest library, IReadOnlyList<RidHarvestStatus> statuses, ManifestConfig manifest)
    {
        foreach (var status in statuses)
        {
            var triplet = manifest.Runtimes.FirstOrDefault(runtime => runtime.Rid == status.Rid)?.Triplet;

            if (triplet is null || triplet != status.Triplet)
            {
                throw new CakeException($"Triplet for {library.Name}/{status.Rid}.json: expected '{triplet ?? "no such RID"}', found '{status.Triplet}'.");
            }

            if (!status.Success)
            {
                continue;
            }

            var fingerprint = status.Fingerprint ?? throw new CakeException($"Missing fingerprint for {library.Name}/{status.Rid}.");

            if (EvidenceError(library, status, fingerprint) is { } error)
            {
                throw new CakeException($"{error} for {library.Name}/{status.Rid}.");
            }

            CheckFiles(status, fingerprint);
        }
    }

    private static string? EvidenceError(LibraryManifest library, RidHarvestStatus status, NativeFingerprint fingerprint) => fingerprint switch
    {
        _ when status.LibraryName != library.Name => $"Expected library '{library.Name}', found '{status.LibraryName}'",
        _ when fingerprint.Triplet != status.Triplet => $"Expected triplet '{status.Triplet}', found '{fingerprint.Triplet}'",
        _ when fingerprint.Version != library.VcpkgVersion => $"Expected version '{library.VcpkgVersion}', found '{fingerprint.Version ?? "<null>"}'",
        _ when fingerprint.PortVersion != library.VcpkgPortVersion => string.Create(System.Globalization.CultureInfo.InvariantCulture,
            $"Expected port_version '{library.VcpkgPortVersion}', found '{fingerprint.PortVersion}'"),
        { Compiler: var name } when !Token(name) || name == "unknown" => "Invalid compiler",
        { CompilerVersion: var version } when !ValidCompilerVersion(version) => "Invalid compiler version",
        { Dependencies: null } => "Missing dependencies",
        _ when !fingerprint.Dependencies.Keys.All(VcpkgPackageKey.IsValid) => "Invalid dependency key",
        _ when !fingerprint.Dependencies.Values.All(abi => Hex(abi, 64)) => "Invalid dependency ABI",
        _ when !Hex(fingerprint.PackageAbi, 64) => "Invalid native fingerprint: package ABI",
        _ when !Hex(fingerprint.SourceCommit, 40) => "Invalid native fingerprint: source commit",
        _ when fingerprint.Features is not { Count: > 0 } || !fingerprint.Features.All(Token) => "Invalid native fingerprint: features",
        _ => null,
    };

    private static bool ValidCompilerVersion(string version) => version?.Split('.') is { Length: <= 4 } parts &&
        parts.All(part => part.Length > 0 && part.All(char.IsAsciiDigit));

    internal static IReadOnlyDictionary<string, NativeFingerprint> ForPackage(HarvestManifest harvest, LibraryManifest library, ManifestConfig manifest)
    {
        CheckReceipts(library, harvest.Rids, manifest);
        var runtimes = new Dictionary<string, NativeFingerprint>(StringComparer.Ordinal);

        foreach (var status in harvest.Rids.Where(item => item.Success))
        {
            if (harvest.LibraryName != library.Name || !runtimes.TryAdd(status.Rid, status.Fingerprint!)) // CheckReceipts requires a fingerprint on each success.
            {
                throw new CakeException($"Invalid native fingerprint for {library.Name}/{status.Rid}. Check the harvest library name and duplicate RIDs.");
            }
        }

        return runtimes.Count != 0 ? runtimes : throw new CakeException($"Missing native fingerprints for {library.Name}.");
    }

    private static void CheckFiles(RidHarvestStatus status, NativeFingerprint fingerprint)
    {
        var statistics = status.Statistics;
        var names = new HashSet<string>(StringComparer.Ordinal);

        if (fingerprint.Files?.Any(file => file is null) == true)
        {
            throw new CakeException($"Null file for {status.LibraryName}/{status.Rid}.");
        }

        if (statistics is not { InstalledFiles.Count: > 0 } || fingerprint.Files is null || fingerprint.Links is null ||
            fingerprint.Files.Count(file => file.Role == "library") != statistics.PrimaryFilesCount ||
            fingerprint.Files.Count(file => file.Role == "dependency") != statistics.RuntimeFilesCount ||
            fingerprint.Files.Count != statistics.InstalledFiles.Count + (statistics.Forwarder is null ? 0 : 1))
        {
            throw new CakeException($"Incomplete file inventory for {status.LibraryName}/{status.Rid}.");
        }

        foreach (var file in fingerprint.Files)
        {
            if (!Token(file.PackageName) || !names.Add(file.PackageName) || !Hex(file.Sha512, 128) ||
                (file.Role == "forwarder" ? file.InstalledName is not null || file.PackageName != statistics.Forwarder :
                    file.Role is not ("library" or "dependency") || !Token(file.InstalledName) ||
                    !statistics.InstalledFiles.TryGetValue(file.PackageName, out var installed) || installed != file.InstalledName))
            {
                throw new CakeException($"Invalid file fingerprint for {status.Rid}/{file.PackageName}.");
            }
        }

        CheckLinks(status, fingerprint.Links, statistics.InstalledFiles.Values);
    }

    private static void CheckLinks(RidHarvestStatus status, IReadOnlyDictionary<string, string> links, IEnumerable<string> installedNames)
    {
        foreach (var (link, target) in links)
        {
            var destination = target;
            var remaining = links.Count;

            while (destination is not null && remaining-- > 0 && links.TryGetValue(destination, out var next))
            {
                destination = next;
            }

            if (remaining < 0)
            {
                throw new CakeException($"Link cycle for {status.LibraryName}/{status.Rid}.");
            }

            if (!Token(link) || !Token(target) || destination is null || !installedNames.Contains(destination, StringComparer.Ordinal))
            {
                throw new CakeException($"Invalid link for {status.Rid}/{link}.");
            }
        }
    }

    private static bool Hex(string value, int length) => value?.Length == length && value.All(char.IsAsciiHexDigit);

    private static bool Token(string? value) => !string.IsNullOrEmpty(value) && value is not ("." or "..") &&
        value.All(c => char.IsAsciiLetterOrDigit(c) || c is '-' or '_' or '.' or '+');
}
