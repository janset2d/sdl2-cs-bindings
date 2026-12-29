using Build.Data.Manifest.Models;
using Build.Host.Paths;
using Build.Host.Runtime;
using Build.Results;
using Build.Targets.Harvest.Models;
using Build.Tools.Vcpkg;
using Build.Tools.Vcpkg.Settings;
using Cake.Core;
using Cake.Core.Diagnostics;
using Cake.Core.IO;

namespace Build.Targets.Harvest.Services;

public sealed class ArtifactPlanner(IRuntimeProfile profile, IPathService pathService, ICakeContext context) : IArtifactPlanner
{
    private readonly IRuntimeProfile _profile = profile ?? throw new ArgumentNullException(nameof(profile));
    private readonly IPathService _pathService = pathService ?? throw new ArgumentNullException(nameof(pathService));
    private readonly ICakeContext _context = context ?? throw new ArgumentNullException(nameof(context));
    private readonly ICakeLog _log = (context ?? throw new ArgumentNullException(nameof(context))).Log;

    private UnixLibraryLayout? _layout;

    public Task<Result<DeploymentPlan, ArtifactPlannerError>> CreatePlanAsync(
        LibraryManifest current,
        BinaryClosure closure,
        DirectoryPath outRoot,
        ManifestConfig manifest,
        DeploymentStrategy strategy,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(current);
        ArgumentNullException.ThrowIfNull(closure);
        ArgumentNullException.ThrowIfNull(outRoot);
        ArgumentNullException.ThrowIfNull(manifest);
        var corePackageName = manifest.CoreLibrary.VcpkgName;

        try
        {
            var actions = new List<DeploymentAction>();
            var copiedPackages = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var itemsForUnixArchive = new List<ArchivedItemDetails>();

            var isCore = current.IsCoreLib;
            var currentLibraryName = current.Name;

            var nativeOutput = outRoot.Combine(currentLibraryName).Combine("runtimes").Combine(_profile.Rid).Combine("native");
            // Licenses are written RID-scoped under licenses/{rid}/{package}/...
            // so sequential multi-RID harvests preserve each RID's license attribution instead of
            // overwriting library-flat. ConsolidateHarvestTask unions all successful RIDs into
            // licenses/_consolidated/ which is what PackageTask consumes at pack time.
            var licenseOutput = outRoot.Combine(currentLibraryName).Combine("licenses").Combine(_profile.Rid);

            var unixFiles = strategy == DeploymentStrategy.DirectCopy && _profile.Family != RuntimeFamily.Windows;

            if (unixFiles)
            {
                _layout ??= ReadLayout(manifest, ct);
                actions.AddRange(_layout.Plan(current, nativeOutput, closure));
                copiedPackages.Add(current.VcpkgName);
            }

            foreach (var node in closure.Nodes)
            {
                ct.ThrowIfCancellationRequested();

                var ownerPackageName = node.OwnerPackage;
                var originPackage = node.OriginPackage;

                if (!isCore && (originPackage.Equals(corePackageName, StringComparison.OrdinalIgnoreCase)
                                || ownerPackageName.Equals(corePackageName, StringComparison.OrdinalIgnoreCase)))
                {
                    continue;
                }

                var filePath = new FilePath(node.Path);
                var origin = closure.IsPrimaryFile(node.Path) ? ArtifactOrigin.Primary : ArtifactOrigin.Runtime;

                if (unixFiles && origin == ArtifactOrigin.Primary)
                {
                    continue;
                }

                if (strategy == DeploymentStrategy.DirectCopy)
                {
                    var targetPath = nativeOutput.CombineWithFilePath(filePath.GetFilename().FullPath);
                    actions.Add(new FileCopyAction(filePath, targetPath, ownerPackageName, origin));
                }
                else
                {
                    itemsForUnixArchive.Add(new ArchivedItemDetails(filePath, ownerPackageName, origin));
                }

                copiedPackages.Add(ownerPackageName);
            }

            actions.AddRange(PlanLicenses(copiedPackages, isCore ? null : corePackageName, licenseOutput, ct));

            if (itemsForUnixArchive.Count != 0)
            {
                const string archiveName = "native.tar.gz";
                _log.Verbose("Archive target directory for {0}: {1}", currentLibraryName, nativeOutput.FullPath);

                var archiveFinalPath = nativeOutput.CombineWithFilePath(archiveName);
                var vcpkgInstalledLibDir = _pathService.GetVcpkgInstalledLibDir(_profile.Triplet);

                _log.Debug("Base directory for tar archive: {0}", nativeOutput.FullPath);
                actions.Add(new ArchiveCreationAction(archiveFinalPath, vcpkgInstalledLibDir, itemsForUnixArchive, archiveName));
            }

            // Create deployment statistics
            var primaryFiles = new List<FileDeploymentInfo>();
            var runtimeFiles = new List<FileDeploymentInfo>();
            var licenseFiles = new List<FileDeploymentInfo>();
            var deployedPackages = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var filteredPackages = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            // Analyze what's being deployed
            foreach (var action in actions)
            {
                switch (action)
                {
                    case FileCopyAction fileCopy:
                        var installed = fileCopy.SourcePath.GetFilename().FullPath;
                        var info = new FileDeploymentInfo(fileCopy.TargetPath, fileCopy.PackageName, DeploymentLocation.FileSystem, installed);

                        switch (fileCopy.Origin)
                        {
                            case ArtifactOrigin.Primary:
                                primaryFiles.Add(info);
                                deployedPackages.Add(fileCopy.PackageName);
                                break;
                            case ArtifactOrigin.Runtime:
                                runtimeFiles.Add(info);
                                deployedPackages.Add(fileCopy.PackageName);
                                break;
                            case ArtifactOrigin.License:
                                licenseFiles.Add(info);
                                break;
                        }

                        break;
                    case ArchiveCreationAction archiveAction:
                        foreach (var item in archiveAction.ItemsToArchive)
                        {
                            switch (item.Origin)
                            {
                                case ArtifactOrigin.Primary:
                                    primaryFiles.Add(new FileDeploymentInfo(item.SourcePath, item.PackageName, DeploymentLocation.Archive));
                                    break;
                                case ArtifactOrigin.Runtime:
                                    runtimeFiles.Add(new FileDeploymentInfo(item.SourcePath, item.PackageName, DeploymentLocation.Archive));
                                    break;
                            }

                            deployedPackages.Add(item.PackageName);
                        }

                        break;
                }
            }

            filteredPackages.UnionWith(closure.Packages);
            filteredPackages.ExceptWith(deployedPackages);

            var statistics = new DeploymentStatistics(
                currentLibraryName,
                primaryFiles,
                runtimeFiles,
                licenseFiles,
                deployedPackages,
                filteredPackages,
                strategy)
            {
                Forwarder = actions.OfType<ForwardingLibraryAction>().SingleOrDefault()?.Output.GetFilename().FullPath,
            };

            _log.Information("Created deployment plan for {0}: {1} primary, {2} runtime, {3} license files via {4}.",
                currentLibraryName, primaryFiles.Count, runtimeFiles.Count, licenseFiles.Count, strategy);

            return Task.FromResult(Result<DeploymentPlan, ArtifactPlannerError>.Success(new DeploymentPlan(actions, statistics)));
        }
        catch (OperationCanceledException)
        {
            _log.Warning("Artifact planning was canceled for {0}.", current.Name);
            throw;
        }
        catch (Exception ex)
        {
            var message = $"Error while planning artifacts for {current.Name}: {ex.Message}";
            _log.Error(message);

            return Task.FromResult(Result<DeploymentPlan, ArtifactPlannerError>.Failure(new ArtifactPlannerError(message)));
        }
    }

    private UnixLibraryLayout ReadLayout(ManifestConfig manifest, CancellationToken ct)
    {
        var layout = new UnixLibraryLayout(_context, _profile);

        foreach (var library in manifest.LibraryManifests)
        {
            var info = GetPackageInfo(library.VcpkgName, ct);

            if (info.TryGetError(out var error))
            {
                throw new InvalidDataException($"Cannot find {library.Name} in {library.VcpkgName}: {error.Message}");
            }

            layout.Add(library, info.Value.OwnedFiles, _pathService.GetVcpkgInstalledLibDir(_profile.Triplet));
        }

        layout.CheckDependencies();
        return layout;
    }

    /// <summary>
    /// A static library has no file of its own in the payload, so the walk follows the declared dependencies. It stops at
    /// <paramref name="corePackage"/>, which a satellite leaves to the core package.
    /// </summary>
    private IEnumerable<FileCopyAction> PlanLicenses(IEnumerable<string> packages, string? corePackage, DirectoryPath licenseOutput, CancellationToken ct)
    {
        var queue = new Queue<string>(packages);
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        while (queue.TryDequeue(out var package))
        {
            if (!seen.Add(package) || package.Equals(corePackage, StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            var info = GetPackageInfo(package, ct);

            if (info.TryGetError(out var error))
            {
                throw new CakeException($"The license of '{package}' is unknown: {error.Message}");
            }

            var licenses = info.Value.OwnedFiles.Select(path => new FilePath(path)).Where(IsLicense).ToList();

            if (licenses.Count == 0)
            {
                throw new CakeException($"vcpkg has no copyright file for '{package}', which is part of the native package.");
            }

            foreach (var license in licenses)
            {
                yield return new FileCopyAction(license, licenseOutput.Combine(package).CombineWithFilePath(license.GetFilename()), package, ArtifactOrigin.License);
            }

            foreach (var dependency in info.Value.DeclaredDependencies)
            {
                // A build tool has the triplet of the host.
                if (dependency.Split(':') is [var name, var triplet] && triplet.Equals(_profile.Triplet, StringComparison.OrdinalIgnoreCase))
                {
                    queue.Enqueue(name);
                }
            }
        }
    }

    private static bool IsLicense(FilePath f) =>
        f.Segments.Contains("share", StringComparer.OrdinalIgnoreCase) &&
        f.GetFilename().FullPath.Equals("copyright", StringComparison.OrdinalIgnoreCase);

    private Result<VcpkgPackageInfo, VcpkgPackageInfoError> GetPackageInfo(string packageName, CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();
        return _context.VcpkgPackageInfo(
            packageName,
            _profile.Triplet,
            _pathService.GetVcpkgInstalledDir,
            new VcpkgPackageInfoSettings(_pathService.VcpkgRoot)
            {
                InstallRoot = _pathService.GetVcpkgInstalledDir,
                Installed = true,
                JsonOutput = true,
            });
    }
}
