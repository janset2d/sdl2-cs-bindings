using Build.Host.Paths;
using Build.Host.Runtime;
using Build.Results;
using Build.Tools.Vcpkg;
using Cake.Core;

namespace Build.Targets.Harvest.Services;

/// <summary>
/// Asks vcpkg once for each installed package. The libraries share most of their dependencies, and each question starts a process.
/// </summary>
public sealed class InstalledPackages(ICakeContext context, IRuntimeProfile profile, IPathService paths)
{
    private readonly Dictionary<string, Result<VcpkgPackageInfo, VcpkgPackageInfoError>> _answers = [with(StringComparer.OrdinalIgnoreCase)];

    internal Result<VcpkgPackageInfo, VcpkgPackageInfoError> Read(string package, CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();

        if (!_answers.TryGetValue(package, out var answer))
        {
            answer = context.VcpkgPackageInfo(package, profile.Triplet, paths, ct);
            _answers.Add(package, answer);
        }

        return answer;
    }
}
