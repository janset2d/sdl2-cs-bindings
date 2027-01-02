using Build.Host;
using Build.Targets.LinuxRuntimeSmoke;
using Build.Targets.PackForHost;
using Cake.Frosting;

namespace Build.Targets.CheckNativePackages;

[TaskName("CheckNativePackages")]
[TaskDescription("Packs for a Linux --rid and runs the package consumer in containers. Needs --suffix and --versions-file")]
[IsDependentOn(typeof(PackForHostTask))]
[IsDependentOn(typeof(LinuxRuntimeSmokeTask))]
public sealed class CheckNativePackagesTask : FrostingTask<BuildContext>;
