using Cake.Core.IO;

namespace Build.Targets.Harvest.Models;

/// <summary>
/// Represents a file with its package.
/// </summary>
/// <param name="FilePath">The file path.</param>
/// <param name="PackageName">The package that owns this file.</param>
/// <param name="InstalledName">Original file name in vcpkg before the copy.</param>
public sealed record FileDeploymentInfo(FilePath FilePath, string PackageName, string? InstalledName = null);
