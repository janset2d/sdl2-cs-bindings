using System.Globalization;
using Build.Data.ProjectMetadata;
using Build.Data.Versions;
using Build.Host;
using Build.Host.Paths;
using Build.Validation.Conventions;
using Cake.Common;
using Cake.Common.IO;
using Cake.Common.Tools.DotNet;
using Cake.Common.Tools.DotNet.MSBuild;
using Cake.Common.Tools.DotNet.Publish;
using Cake.Core;
using Cake.Core.Diagnostics;
using Cake.Core.IO;

namespace Build.Targets.PackageConsumerSmoke.Services;

/// <summary>
/// Process spawn + stdout/stderr capture + build-server lifecycle for the
/// PackageConsumerSmoke target's <c>dotnet build</c> / <c>dotnet test</c> invocations.
/// Bundles three concerns:
/// <list type="bullet">
///   <item><description>Build-server flag injection on the <c>dotnet build</c> compile-sanity path (<c>--disable-build-servers</c>, <c>-p:UseSharedCompilation=false</c>, <c>-nodeReuse:false</c>). The smoke <c>dotnet test</c> path runs through Microsoft.Testing.Platform — MTP rejects unknown SDK flags, so the smoke args carry only <c>-p:UseSharedCompilation=false</c> baked in by the caller.</description></item>
///   <item><description>Best-effort <c>dotnet build-server shutdown</c> between TFMs. Keeps multi-target sequences stable on Windows where leftover servers intermittently break the next net4x run.</description></item>
///   <item><description>Combined output capture with caller-chosen verbosity. Failure throws <c>CakeException</c> with full stdout/stderr in the message so operators see the actual error.</description></item>
/// </list>
/// </summary>
public sealed class DotNetSmokeRunner(ICakeContext cakeContext, ICakeLog log, IPathService paths, IProjectMetadataReader metadata, IVersionFileRepository versionFiles)
{
    private readonly ICakeContext _cakeContext = cakeContext ?? throw new ArgumentNullException(nameof(cakeContext));
    private readonly ICakeLog _log = log ?? throw new ArgumentNullException(nameof(log));

    internal DirectoryPath PackagesCache { get; } = (paths ?? throw new ArgumentNullException(nameof(paths))).PackageConsumerSmokeOutput.Combine("packages-cache");

    private static DotNetMSBuildSettings RestoreSettings(DirectoryPath feed, DirectoryPath cache, IEnumerable<PackageFamilyVersion> versions)
    {
        var settings = new DotNetMSBuildSettings()
            .WithProperty("LocalPackageFeed", feed.FullPath)
            .WithProperty("RestorePackagesPath", cache.FullPath);

        foreach (var (family, version) in versions)
        {
            settings.WithProperty(FamilyIdentifierConventions.VersionPropertyName(family.Value), version.ToNormalizedString());
        }

        return settings;
    }

    internal ProcessArgumentBuilder RestoreArguments(DirectoryPath feed, IEnumerable<PackageFamilyVersion> versions)
    {
        var arguments = new ProcessArgumentBuilder();
        arguments.AppendMSBuildSettings(RestoreSettings(feed, PackagesCache, versions), _cakeContext.Environment);
        return arguments;
    }

    internal void PublishConsumer(BuildContext context, DirectoryPath root, IEnumerable<string?> runtimes, bool selfContained, bool hangDump = false)
    {
        var project = context.Paths.PackageConsumerSmokeProject;
        var wave = versionFiles.Load(context.VersionsFilePath ?? throw new CakeException("Publishing the consumer requires --versions-file <path>."));
        var info = metadata.Read(project);
        var frameworks = info.IsSuccess ? info.Value : throw new CakeException(info.Error.Message);
        context.CancellationToken.ThrowIfCancellationRequested();
        context.CleanDirectory(root);
        var settings = RestoreSettings(context.Paths.PackagesOutput, root.Combine("packages-cache"), wave)
            .WithProperty("ArtifactsPath", root.Combine("build").FullPath);

        if (hangDump)
        {
            settings.WithProperty("JansetConsumerHangDump", "true");
        }

        foreach (var rid in runtimes)
        {
            context.CancellationToken.ThrowIfCancellationRequested();
            context.DotNetPublish(project.FullPath, new DotNetPublishSettings
            {
                Configuration = context.BuildConfiguration,
                Framework = selfContained ? frameworks.DefaultTargetFramework : frameworks.LatestTargetFramework,
                Runtime = rid,
                SelfContained = selfContained,
                OutputDirectory = root.Combine("publish").Combine(rid ?? "portable"),
                MSBuildSettings = settings,
            });
            context.CancellationToken.ThrowIfCancellationRequested();
        }
    }

    internal static void RunOrders(BuildContext context, string program, string feed, Action<string, ProcessArgumentBuilder> run)
    {
        foreach (var order in new[] { "core", "satellite" })
        {
            context.CancellationToken.ThrowIfCancellationRequested();
            var arguments = new ProcessArgumentBuilder()
                .AppendQuoted(program)
                .Append("--zero-tests-policy strict")
                .AppendSwitchQuoted("--test-parameter", $"feed={feed}")
                .AppendSwitchQuoted("--test-parameter", $"first={order}")
                .AppendSwitchQuoted("--test-parameter", $"expected-architecture={context.RuntimeIdentifier.Split('-')[^1]}");
            run(order, arguments);
            context.CancellationToken.ThrowIfCancellationRequested();
        }
    }

    public void RunCompileSanity(
        string description,
        ProcessArgumentBuilder arguments,
        DirectoryPath workingDirectory)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(description);
        ArgumentNullException.ThrowIfNull(arguments);
        ArgumentNullException.ThrowIfNull(workingDirectory);

        AppendBuildServerSuppressionFlags(arguments);
        Execute("dotnet", description, arguments, workingDirectory, echoStdout: true, environmentVariables: null);
    }

    /// <summary>Publishes with <c>dotnet publish</c> and then starts each program with the argument, which must end with 0.</summary>
    public void PublishAndRun(
        string description,
        ProcessArgumentBuilder arguments,
        IReadOnlyList<FilePath> programs,
        string programArgument,
        DirectoryPath workingDirectory)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(description);
        ArgumentNullException.ThrowIfNull(arguments);
        ArgumentNullException.ThrowIfNull(programs);
        ArgumentNullException.ThrowIfNull(workingDirectory);

        AppendBuildServerSuppressionFlags(arguments);
        Execute("dotnet", description, arguments, workingDirectory, echoStdout: true, LinkerEnvironment());

        foreach (var program in programs)
        {
            Execute(program.FullPath, $"after {description}", new ProcessArgumentBuilder().Append(programArgument), workingDirectory, echoStdout: true, environmentVariables: null);
        }
    }

    public void RunSmokeForTfm(
        string description,
        ProcessArgumentBuilder arguments,
        DirectoryPath workingDirectory,
        IReadOnlyDictionary<string, string>? environmentVariables = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(description);
        ArgumentNullException.ThrowIfNull(arguments);
        ArgumentNullException.ThrowIfNull(workingDirectory);

        // Microsoft.Testing.Platform (TUnit) intercepts the dotnet test runner and rejects
        // unknown SDK options. --disable-build-servers / -nodeReuse:false belong on the
        // build path; the smoke args already carry -p:UseSharedCompilation=false baked in
        // by the task-side argument builder.
        Execute("dotnet", description, arguments, workingDirectory, echoStdout: true, environmentVariables);
    }

    /// <summary>
    /// Best-effort <c>dotnet build-server shutdown</c>. Failures are logged at verbose
    /// level and do not abort the run — the build-server flags on individual invocations
    /// remain the primary defence.
    /// </summary>
    public void ShutdownBuildServers(DirectoryPath workingDirectory)
    {
        ArgumentNullException.ThrowIfNull(workingDirectory);

        var arguments = new ProcessArgumentBuilder()
            .Append("build-server")
            .Append("shutdown");

        var process = _cakeContext.StartAndReturnProcess(
            "dotnet",
            new ProcessSettings
            {
                Arguments = arguments,
                WorkingDirectory = workingDirectory,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                Silent = true,
            });

        process.WaitForExit();
        var exitCode = process.GetExitCode();

        if (exitCode != 0)
        {
            _log.Verbose("dotnet build-server shutdown returned exit code {0} (best-effort; run continues).", exitCode);
        }
        else
        {
            _log.Verbose("dotnet build-server shutdown completed.");
        }
    }

    private static void AppendBuildServerSuppressionFlags(ProcessArgumentBuilder arguments)
    {
        arguments
            .Append("--disable-build-servers")
            .Append("-p:UseSharedCompilation=false")
            .Append("-nodeReuse:false");
    }

    /// <summary>
    /// The script that finds the Visual C++ linker calls <c>vswhere.exe</c> without a path. When that fails, the .NET 10 compiler
    /// takes the error text for a part of the linker's own path.
    /// </summary>
    private Dictionary<string, string>? LinkerEnvironment()
    {
        var environment = _cakeContext.Environment;

        return environment.Platform.IsUnix()
            ? null
            : new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["PATH"] = $@"{environment.GetEnvironmentVariable("ProgramFiles(x86)")}\Microsoft Visual Studio\Installer;{environment.GetEnvironmentVariable("PATH")}",
            };
    }

    internal void Execute(
        string command,
        string description,
        ProcessArgumentBuilder arguments,
        DirectoryPath workingDirectory,
        bool echoStdout,
        IReadOnlyDictionary<string, string>? environmentVariables,
        IReadOnlyList<string>? expectedError = null)
    {
        _log.Information("Running {0} {1}", command, description);
        _log.Verbose("  {0} {1}", command, arguments.Render());

        var process = _cakeContext.StartAndReturnProcess(
            command,
            new ProcessSettings
            {
                Arguments = arguments,
                EnvironmentVariables = environmentVariables is null || environmentVariables.Count == 0
                    ? null
                    : new Dictionary<string, string>(environmentVariables, StringComparer.OrdinalIgnoreCase),
                WorkingDirectory = workingDirectory,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                Silent = true,
            });

        process.WaitForExit();

        var standardOutput = process.GetStandardOutput()?.ToList() ?? [];
        var standardError = process.GetStandardError()?.ToList() ?? [];

        var stdoutLevel = echoStdout ? LogLevel.Information : LogLevel.Verbose;
        var stderrLevel = echoStdout ? LogLevel.Warning : LogLevel.Verbose;

        foreach (var line in standardOutput)
        {
            _log.Write(Verbosity.Normal, stdoutLevel, "  [stdout] {0}", line);
        }

        foreach (var line in standardError)
        {
            _log.Write(Verbosity.Normal, stderrLevel, "  [stderr] {0}", line);
        }

        var exitCode = process.GetExitCode();

        if (expectedError is not null)
        {
            if (exitCode != 0 && standardOutput.Concat(standardError).Any(line => expectedError.All(word => line.Contains(word, StringComparison.OrdinalIgnoreCase))))
            {
                return;
            }

            throw new CakeException(
                $"{command} {description} exited with {exitCode.ToString(CultureInfo.InvariantCulture)}, expected an error containing {string.Join(", ", expectedError)}.");
        }

        if (exitCode != 0)
        {
            var combinedOutput = string.Join(Environment.NewLine, standardOutput.Concat(standardError));
            throw new CakeException(
                string.Create(CultureInfo.CurrentCulture, $"{command} {description} failed with exit code {exitCode}.{Environment.NewLine}{combinedOutput}"));
        }
    }
}
