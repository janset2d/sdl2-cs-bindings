using Build.Host;
using Build.Targets.ConsolidateHarvest;
using Build.Targets.EnsureVcpkgDependencies;
using Build.Targets.Harvest;
using Build.Targets.Package;
using Build.Targets.PreFlightCheck;
using Build.Targets.ResolveVersionsFromManifest;
using Cake.Frosting;

namespace Build.Targets.PackForHost;

/// <summary>Gives packages with the native libraries of one system, for local work and for the check of a pull request.</summary>
[TaskName("PackForHost")]
[TaskDescription("Installs the native libraries of --rid and packs every family with them. Needs --suffix and --versions-file")]
[IsDependentOn(typeof(ResolveVersionsFromManifestTask))]
[IsDependentOn(typeof(PreFlightCheckTask))]
[IsDependentOn(typeof(EnsureVcpkgDependenciesTask))]
[IsDependentOn(typeof(HarvestTask))]
[IsDependentOn(typeof(ConsolidateHarvestTask))]
[IsDependentOn(typeof(PackageTask))]
public sealed class PackForHostTask : FrostingTask<BuildContext>;
