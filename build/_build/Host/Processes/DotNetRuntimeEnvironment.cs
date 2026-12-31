using System.Collections.Concurrent;
using System.Globalization;
using System.Text.RegularExpressions;
using Cake.Common.IO;
using Cake.Core;
using Cake.Core.Diagnostics;

namespace Build.Host.Processes;

/// <inheritdoc />
public sealed partial class DotNetRuntimeEnvironment(ICakeContext cakeContext, ICakeLog log, IHostProcessRunner processRunner) : IDotNetRuntimeEnvironment
{
    private const string WinX86Rid = "win-x86";
    private const string DotNetRootX86 = "DOTNET_ROOT_X86";
    private const string DotNetRootX86Legacy = "DOTNET_ROOT(x86)";
    private static readonly Uri InstallScriptUri = new("https://dot.net/v1/dotnet-install.ps1", UriKind.Absolute);

    private static readonly IReadOnlyDictionary<string, string> Empty = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

    private readonly ICakeLog _log = log ?? throw new ArgumentNullException(nameof(log));
    private readonly ICakeContext _cakeContext = cakeContext ?? throw new ArgumentNullException(nameof(cakeContext));
    private readonly IHostProcessRunner _processRunner = processRunner ?? throw new ArgumentNullException(nameof(processRunner));
    private readonly ConcurrentDictionary<string, IReadOnlyDictionary<string, string>> _cache = new(StringComparer.OrdinalIgnoreCase);

    /// <inheritdoc />
    public async Task<IReadOnlyDictionary<string, string>> ResolveAsync(string rid, IReadOnlyList<string> targetFrameworks, CancellationToken ct = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(rid);
        ArgumentNullException.ThrowIfNull(targetFrameworks);

        if (!string.Equals(rid, WinX86Rid, StringComparison.OrdinalIgnoreCase))
        {
            return Empty;
        }

        if (!OperatingSystem.IsWindows())
        {
            throw new PlatformNotSupportedException(
                "DotNetRuntimeEnvironment.ResolveAsync only supports win-x86 on a Windows host. " +
                "The caller requested RID 'win-x86' on a non-Windows machine.");
        }

        var runtimeChannels = ResolveRuntimeChannels(targetFrameworks);

        if (runtimeChannels.Count == 0)
        {
            _log.Verbose(
                "DotNetRuntimeEnvironment: RID '{0}' requested x86 runtime bootstrap, but TFM set [{1}] contains no modern .NET runtime targets.",
                rid,
                string.Join(", ", targetFrameworks));
            return Empty;
        }

        var cacheKey = string.Join('+', runtimeChannels);

        if (_cache.TryGetValue(cacheKey, out var cached))
        {
            return cached;
        }

        var resolved = await ResolveCoreAsync(runtimeChannels, ct);
        _cache[cacheKey] = resolved;
        return resolved;
    }

    internal static IReadOnlyList<string> ResolveRuntimeChannels(IReadOnlyList<string> targetFrameworks)
    {
        ArgumentNullException.ThrowIfNull(targetFrameworks);

        var channels = new SortedSet<int>();

        foreach (var tfm in targetFrameworks)
        {
            if (string.IsNullOrWhiteSpace(tfm))
            {
                continue;
            }

            if (tfm.StartsWith("netstandard", StringComparison.OrdinalIgnoreCase) ||
                tfm.StartsWith("net4", StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            var match = ModernNetTfmRegex().Match(tfm);

            if (!match.Success)
            {
                continue;
            }

            if (!int.TryParse(match.Groups["major"].Value, NumberStyles.None, CultureInfo.InvariantCulture, out var major) || major < 5)
            {
                continue;
            }

            channels.Add(major);
        }

        return [.. channels.Select(major => string.Create(CultureInfo.InvariantCulture, $"{major}.0"))];
    }

    private async Task<IReadOnlyDictionary<string, string>> ResolveCoreAsync(IReadOnlyList<string> runtimeChannels, CancellationToken ct)
    {
        var cacheRoot = Path.Combine(Path.GetTempPath(), "janset-sdl2", "dotnet-runtime-env");
        var x86Root = Path.Combine(cacheRoot, "x86");
        var installScriptPath = Path.Combine(cacheRoot, "dotnet-install.ps1");

        _cakeContext.EnsureDirectoryExists(cacheRoot);
        _cakeContext.EnsureDirectoryExists(x86Root);

        await EnsureInstallScriptAsync(installScriptPath, ct);

        foreach (var channel in runtimeChannels)
        {
            await InstallRuntimeAsync(installScriptPath, x86Root, channel, ct);
        }

        _log.Information(
            "DotNetRuntimeEnvironment: prepared x86 runtimes [{0}] under '{1}'. Child apphosts will receive {2} + {3}.",
            string.Join(", ", runtimeChannels),
            x86Root,
            DotNetRootX86,
            DotNetRootX86Legacy);

        return new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            [DotNetRootX86] = x86Root,
            [DotNetRootX86Legacy] = x86Root,
        };
    }

    private async Task EnsureInstallScriptAsync(string installScriptPath, CancellationToken ct)
    {
        if (_cakeContext.FileExists(installScriptPath))
        {
            return;
        }

        using var client = new HttpClient();
        await using var input = await client.GetStreamAsync(InstallScriptUri, ct);
        await using var output = _cakeContext.FileSystem.GetFile(installScriptPath).Open(FileMode.Create, FileAccess.Write, FileShare.None);
        await input.CopyToAsync(output, ct);
    }

    private async Task InstallRuntimeAsync(string installScriptPath, string installRoot, string channel, CancellationToken ct)
    {
        var powershellExecutable = ResolvePowerShellExecutable();

        var request = new HostProcessRequest(powershellExecutable,
            ["-NoLogo", "-NoProfile", "-NonInteractive", "-ExecutionPolicy", "Bypass", "-File", installScriptPath,
                "-Architecture", "x86", "-Channel", channel, "-Runtime", "dotnet", "-InstallDir", installRoot],
            // The script unpacks a .tar.gz with the first tar on the PATH, and Git's takes C: for the name of a computer. With this it loads the .zip.
            Environment: new Dictionary<string, string?>(StringComparer.Ordinal) { ["DOTNET_INSTALL_SKIP_TAR"] = "1" });
        var result = await _processRunner.RunAsync(request, ct);

        if (result.ExitCode != 0)
        {
            throw new InvalidOperationException(
                string.Create(
                    CultureInfo.CurrentCulture,
                    $"DotNetRuntimeEnvironment: x86 runtime install for channel '{channel}' failed with exit code {result.ExitCode}.{Environment.NewLine}" +
                    $"{result.StandardOutput}{Environment.NewLine}{result.StandardError}"));
        }

        _log.Verbose(
            "DotNetRuntimeEnvironment: installed/refreshed x86 dotnet runtime channel '{0}' into '{1}'.",
            channel,
            installRoot);
    }

    private string ResolvePowerShellExecutable()
    {
        var pwshPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles),
            "PowerShell",
            "7",
            "pwsh.exe");

        return _cakeContext.FileExists(pwshPath) ? pwshPath : "powershell.exe";
    }

    [GeneratedRegex(
        @"^net(?<major>\d+)\.\d+(?:[-].+)?$",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.NonBacktracking,
        matchTimeoutMilliseconds: 1000)]
    private static partial Regex ModernNetTfmRegex();
}
