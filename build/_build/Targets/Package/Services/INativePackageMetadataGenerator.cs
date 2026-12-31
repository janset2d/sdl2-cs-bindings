using Build.Data.Manifest.Models;
using Build.Targets.Package.Models;

namespace Build.Targets.Package.Services;

/// <summary>
/// Pack-time generator for the <c>janset-native-metadata.json</c> file embedded into every
/// <c>.Native</c> nupkg. Output is the machine-readable half of the cross-referenced metadata
/// pair (the README mapping table being the human-readable half — see <see cref="ReadmeMappingTableGenerator"/>).
/// </summary>
public interface INativePackageMetadataGenerator
{
    /// <returns>Whether the checkout or a packed harvest has changed sources or an unknown state.</returns>
    public Task<bool> GenerateAsync(
        ManifestConfig manifestConfig,
        PackageFamilyConfig family,
        string familyVersion,
        PackageSource source,
        CancellationToken ct = default);
}
