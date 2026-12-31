using Build.Host.Paths;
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
