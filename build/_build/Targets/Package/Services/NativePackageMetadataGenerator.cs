using Build.Data.Harvest;
using Build.Data.Manifest.Models;
using Build.Data.NativePackageMetadata;
using Build.Host.Paths;
using Build.Validation.Packaging;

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

    public async Task GenerateAsync(
        ManifestConfig manifestConfig,
        PackageFamilyConfig family,
        string familyVersion,
        string buildCommitSha,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(manifestConfig);
        ArgumentNullException.ThrowIfNull(family);
        ArgumentException.ThrowIfNullOrWhiteSpace(familyVersion);
        ArgumentException.ThrowIfNullOrWhiteSpace(buildCommitSha);

        var library = manifestConfig.LibraryManifests.SingleOrDefault(candidate =>
            string.Equals(candidate.Name, family.LibraryRef, StringComparison.OrdinalIgnoreCase))
            ?? throw new InvalidOperationException(
                $"Cannot generate native metadata for family '{family.Name}' because library_ref '{family.LibraryRef}' was not found in manifest library_manifests[].");

        var receipt = await harvest.LoadManifestAsync(family.LibraryRef, ct);
        var runtimes = NativeFingerprintPolicy.ForPackage(receipt, library, manifestConfig);
        var metadata = new NativePackageMetadataDocument
        {
            JansetFamilyVersion = familyVersion,
            FamilyIdentifier = family.Name,
            UpstreamLibrary = library.VcpkgName,
            UpstreamVersion = library.VcpkgVersion,
            VcpkgPortVersion = library.VcpkgPortVersion,
            Runtimes = runtimes,
            TripletSet = [.. runtimes.Values.Select(item => item.Triplet).Order(StringComparer.Ordinal)],
            BuildCommit = buildCommitSha,
        };

        var targetPath = _pathService.GetHarvestLibraryNativeMetadataFile(family.LibraryRef);
        await _nativePackageMetadataRepository.WriteAsync(targetPath, metadata, ct);

        ct.ThrowIfCancellationRequested();
    }
}
