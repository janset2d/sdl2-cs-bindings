using Build.Tools.Vcpkg.Settings;
using Cake.Common.IO;
using Cake.Core;
using Cake.Core.IO;
using Cake.Core.Tooling;

namespace Build.Tools.Vcpkg;

/// <summary>
/// Base class for running Vcpkg commands. Handles tool resolution and common argument building.
/// </summary>
/// <typeparam name="TSettings">The type of settings used by the derived tool.</typeparam>
public abstract class VcpkgTool<TSettings> : Tool<TSettings> where TSettings : VcpkgSettings
{
    private readonly ICakeContext _cakeContext;
    private readonly IFileSystem _fileSystem;
    private readonly ICakeEnvironment _environment;

    protected VcpkgTool(ICakeContext cakeContext)
        : base((cakeContext ?? throw new ArgumentNullException(nameof(cakeContext))).FileSystem,
            cakeContext.Environment, cakeContext.ProcessRunner, cakeContext.Tools)
    {
        _cakeContext = cakeContext;
        _fileSystem = _cakeContext.FileSystem;
        _environment = _cakeContext.Environment;
    }

    /// <summary>
    /// Gets the name of the tool.
    /// </summary>
    /// <returns>The name of the tool ("vcpkg").</returns>
    protected sealed override string GetToolName() => "vcpkg";

    private string ExecutableName => _environment.Platform.Family == PlatformFamily.Windows ? "vcpkg.exe" : "vcpkg";

    protected sealed override IEnumerable<string> GetToolExecutableNames() => [ExecutableName];

    /// <summary>Check the shared checkout before Cake can resolve a tool from PATH.</summary>
    protected sealed override IEnumerable<string> GetToolExecutableNames(TSettings settings)
    {
        ArgumentNullException.ThrowIfNull(settings);
        var windows = _environment.Platform.Family == PlatformFamily.Windows;
        var foreign = settings.VcpkgRoot.CombineWithFilePath(windows ? "vcpkg" : "vcpkg.exe");

        if (!_fileSystem.Exist(settings.VcpkgRoot.CombineWithFilePath(ExecutableName)) && _fileSystem.Exist(foreign))
        {
            var bootstrap = windows ? "bootstrap-vcpkg.bat" : "bootstrap-vcpkg.sh";
            throw new CakeException($"'{foreign.FullPath}' is for another system. Run {bootstrap} in '{settings.VcpkgRoot.FullPath}' to create {ExecutableName}.");
        }

        return GetToolExecutableNames();
    }

    /// <summary>
    /// Gets alternative paths to the tool executable based on the VcpkgRoot setting.
    /// </summary>
    /// <param name="settings">The settings.</param>
    /// <returns>Enumeration of alternative paths.</returns>
    protected sealed override IEnumerable<FilePath> GetAlternativeToolPaths(TSettings settings)
    {
        ArgumentNullException.ThrowIfNull(settings);
        var vcpkgRoot = settings.VcpkgRoot;

        if (!_cakeContext.DirectoryExists(vcpkgRoot))
        {
            throw new CakeException(
                $"Vcpkg root directory could not be determined or does not exist. Checked path: '{vcpkgRoot.FullPath}'. Use --vcpkg-dir argument or " +
                "ensure vcpkg submodule exists.");
        }

        var exePath = vcpkgRoot.CombineWithFilePath(ExecutableName);

        return _fileSystem.Exist(exePath) ? [exePath] : base.GetAlternativeToolPaths(settings);
    }

    /// <summary>
    /// Runs the vcpkg of the settings' root. Cake asks PATH first, and a runner or a developer can have another one there.
    /// </summary>
    protected void RunFromRoot(TSettings settings, ProcessArgumentBuilder builder, ProcessSettings? process = null, Action<IProcess>? then = null)
    {
        ArgumentNullException.ThrowIfNull(settings);
        settings.ToolPath ??= GetAlternativeToolPaths(settings).FirstOrDefault();
        Run(settings, builder, process, then);
    }

    /// <summary>
    /// Builds the common arguments based on the VcpkgSettings.
    /// </summary>
    /// <param name="settings">The Vcpkg settings.</param>
    /// <param name="builder">The argument builder to append arguments to.</param>
    protected void BuildCommonArguments(TSettings settings, ProcessArgumentBuilder builder)
    {
        ArgumentNullException.ThrowIfNull(settings);
        ArgumentNullException.ThrowIfNull(builder);

        if (!string.IsNullOrWhiteSpace(settings.Triplet))
        {
            builder.AppendSwitch("--triplet", settings.Triplet);
        }

        if (!string.IsNullOrWhiteSpace(settings.HostTriplet))
        {
            builder.AppendSwitch("--host-triplet", settings.HostTriplet);
        }

        if (settings.DownloadsRoot != null)
        {
            builder.AppendSwitchQuoted("--downloads-root", settings.DownloadsRoot.MakeAbsolute(_environment).FullPath);
        }

        if (settings.ClassicMode == true)
        {
            builder.Append("--classic");
        }

        foreach (var overlayPort in settings.OverlayPorts)
        {
            builder.AppendSwitchQuoted("--overlay-ports", overlayPort.MakeAbsolute(_environment).FullPath);
        }

        foreach (var overlayTriplet in settings.OverlayTriplets)
        {
            builder.AppendSwitchQuoted("--overlay-triplets", overlayTriplet.MakeAbsolute(_environment).FullPath);
        }

        foreach (var binarySource in settings.BinarySources)
        {
            // Might need escaping or quoting depending on the config format
            builder.AppendSwitch("--binarysource", binarySource);
        }

        if (settings.FeatureFlags.Count > 0)
        {
            builder.AppendSwitch("--feature-flags", string.Join(',', settings.FeatureFlags));
        }

        if (settings.BuildTreesRoot != null)
        {
            builder.AppendSwitchQuoted("--x-buildtrees-root", settings.BuildTreesRoot.MakeAbsolute(_environment).FullPath);
        }

        if (settings.InstallRoot != null)
        {
            builder.AppendSwitchQuoted("--x-install-root", settings.InstallRoot.MakeAbsolute(_environment).FullPath);
        }

        if (settings.ManifestRoot != null)
        {
            builder.AppendSwitchQuoted("--x-manifest-root", settings.ManifestRoot.MakeAbsolute(_environment).FullPath);
        }

        if (settings.PackagesRoot != null)
        {
            builder.AppendSwitchQuoted("--x-packages-root", settings.PackagesRoot.MakeAbsolute(_environment).FullPath);
        }

        if (!string.IsNullOrWhiteSpace(settings.AssetSources))
        {
            builder.AppendSwitch("--x-asset-sources", settings.AssetSources);
        }
    }
}
