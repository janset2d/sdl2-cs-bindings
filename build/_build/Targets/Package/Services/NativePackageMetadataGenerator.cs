using Build.Data.Harvest;
using Build.Data.Manifest.Models;
using Build.Data.NativePackageMetadata;
using Build.Host.Paths;
using Build.Targets.Package.Models;
using Build.Validation.Packaging;
using Cake.Core;

namespace Build.Targets.Package.Services;

/// <inheritdoc />
public sealed class NativePackageMetadataGenerator(
    IPathService pathService,
    INativePackageMetadataRepository nativePackageMetadataRepository,
    IHarvestManifestRepository harvest) : INativePackageMetadataGenerator
{
    private readonly IPathService _pathService = pathService ?? throw new ArgumentNullException(nameof(pathService));
    private readonly INativePackageMetadataRepository _nativePackageMetadataRepository = nativePackageMetadataRepository
        ?? throw new ArgumentNullException(nameof(nativePackageMetadataRepository));

    public async Task<bool> GenerateAsync(
        ManifestConfig manifestConfig,
        PackageFamilyConfig family,
        string familyVersion,
        PackageSource source,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(manifestConfig);
        ArgumentNullException.ThrowIfNull(family);
        ArgumentException.ThrowIfNullOrWhiteSpace(familyVersion);
        ArgumentNullException.ThrowIfNull(source);

        var library = manifestConfig.LibraryManifests.SingleOrDefault(candidate =>
            string.Equals(candidate.Name, family.LibraryRef, StringComparison.OrdinalIgnoreCase))
            ?? throw new InvalidOperationException(
                $"Cannot generate native metadata for family '{family.Name}' because library_ref '{family.LibraryRef}' was not found in manifest library_manifests[].");

        var receipt = await harvest.LoadManifestAsync(family.LibraryRef, ct);
        var runtimes = NativeFingerprintPolicy.ForPackage(receipt, library, manifestConfig);

        foreach (var (rid, fingerprint) in runtimes)
        {
            if (source.ReleaseCommit is { } release && (fingerprint.SourceChanged != false || fingerprint.SourceCommit != release))
            {
                throw new CakeException($"Release of {family.Name}/{rid} requires clean sources at {release}. " +
                    $"Found {fingerprint.SourceCommit}, changed={fingerprint.SourceChanged?.ToString() ?? "unknown"}.");
            }
        }

        var metadata = new NativePackageMetadataDocument
        {
            JansetFamilyVersion = familyVersion,
            FamilyIdentifier = family.Name,
            UpstreamLibrary = library.VcpkgName,
            UpstreamVersion = library.VcpkgVersion,
            VcpkgPortVersion = library.VcpkgPortVersion,
            Runtimes = runtimes,
            TripletSet = [.. runtimes.Values.Select(item => item.Triplet).Order(StringComparer.Ordinal)],
            BuildCommit = source.Commit,
            SourceChanged = source.Changed || runtimes.Values.Any(runtime => runtime.SourceChanged != false),
        };

        var targetPath = _pathService.GetHarvestLibraryNativeMetadataFile(family.LibraryRef);
        await _nativePackageMetadataRepository.WriteAsync(targetPath, metadata, ct);

        ct.ThrowIfCancellationRequested();
        return metadata.SourceChanged;
    }
}
