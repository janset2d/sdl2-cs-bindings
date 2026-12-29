using Build.Data.Manifest.Models;
using Build.Data.Versions;
using Build.Host.Paths;
using Build.Validation.Packaging;
using Cake.Common.IO;
using Cake.Core;
using Cake.Core.IO;
using NuGet.Versioning;

namespace Build.Data.PackageFeed;

/// <summary>Finds the files that the Package target wrote for the families of a version mapping.</summary>
public sealed class PackedPackageLocator(ICakeContext cakeContext, IPathService pathService)
{
    private readonly ICakeContext _cakeContext = cakeContext ?? throw new ArgumentNullException(nameof(cakeContext));
    private readonly IPathService _pathService = pathService ?? throw new ArgumentNullException(nameof(pathService));

    public static IReadOnlyList<PackageFamilyConfig> ResolveFamilies(ManifestConfig manifest, PackageFamilyVersionSet versions)
    {
        ArgumentNullException.ThrowIfNull(manifest);
        ArgumentNullException.ThrowIfNull(versions);

        var selected = new List<PackageFamilyConfig>(versions.Count);

        foreach (var entry in versions)
        {
            var familyName = entry.Family.Value;
            var family = manifest.PackageFamilies.SingleOrDefault(c =>
                string.Equals(c.Name, familyName, StringComparison.OrdinalIgnoreCase))
                ?? throw new CakeException(
                    $"Publishing received unknown family '{familyName}'. Add it to manifest.json package_families[] or fix the explicit-version mapping.");

            if (string.IsNullOrWhiteSpace(family.ManagedProject) || string.IsNullOrWhiteSpace(family.NativeProject))
            {
                throw new CakeException(
                    $"Family '{family.Name}' cannot be published: manifest.json does not declare both managed_project and native_project. " +
                    "Placeholder families cannot be pushed.");
            }

            selected.Add(family);
        }

        return FamilyTopologyHelpers.TryOrderByDependencies(selected, out var ordered, out var error)
            ? ordered
            : throw new CakeException(error);
    }

    public FilePath Require(string packageId, NuGetVersion version, string extension = "nupkg")
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(packageId);
        ArgumentNullException.ThrowIfNull(version);
        ArgumentException.ThrowIfNullOrWhiteSpace(extension);

        var packagesDir = _pathService.PackagesOutput;
        var file = packagesDir.CombineWithFilePath($"{packageId}.{version.ToNormalizedString()}.{extension}");

        if (!_cakeContext.FileExists(file))
        {
            throw new CakeException(
                $"Publishing expected '{file.GetFilename().FullPath}' in '{packagesDir.FullPath}' but it was not found. " +
                "Run --target Package first or fix the --explicit-version / --versions-file mapping.");
        }

        return file;
    }
}
