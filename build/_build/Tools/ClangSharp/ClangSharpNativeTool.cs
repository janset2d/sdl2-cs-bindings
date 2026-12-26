using System.IO.Compression;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text.Json;
using System.Xml.Linq;
using Build.Host.Cake;
using Build.Host.Processes;
using Cake.Common.IO;
using Cake.Core;
using Cake.Core.IO;
using ClangSharp.Interop;
using NuGet.Configuration;
using Path = System.IO.Path;

namespace Build.Tools.ClangSharp;

internal sealed class ClangSharpNativeTool(ICakeContext context, IHostProcessRunner processes, string? requiredToolRoot)
{
    private static readonly Lock ToolLock = new();
    private static string? _loadedTool;

    public async Task VerifyAsync(string directory, ICollection<string> receipt, CancellationToken ct)
    {
        var manifest = CakeJsonExtensions.DeserializeJson<JsonElement>(await context.ReadAllTextAsync(new FilePath(Path.Combine(directory, "dotnet-tools.json"))));
        const string package = "clangsharppinvokegenerator";
        var pin = manifest.GetProperty("tools").GetProperty(package).GetProperty("version").GetString();
        var rid = RuntimeInformation.RuntimeIdentifier;
        var installed = Path.Combine(SettingsUtility.GetGlobalPackagesFolder(Settings.LoadDefaultSettings(directory)), $"{package}.{rid}", pin!);
        var assets = $"tools/any/{rid}";
        var root = Path.Combine(installed, assets);

        if (!context.DirectoryExists(root))
        {
            throw new PlatformNotSupportedException($"ClangSharp {pin} for {rid} is not at {root}. Run 'dotnet tool restore'; ClangSharp has no package for an Intel Mac.");
        }

        if (requiredToolRoot is not null && !string.Equals(Path.GetFullPath(requiredToolRoot), Path.GetFullPath(root), StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidDataException($"Incorrect binding tool root: expected {root}, received {requiredToolRoot}.");
        }

        await using var settings = context.FileSystem.GetFile(Path.Combine(root, "DotnetToolSettings.xml")).OpenRead();
        var command = (await XDocument.LoadAsync(settings, LoadOptions.None, ct)).Descendants("Command").Single();
        const string commandName = "ClangSharpPInvokeGenerator";
        var executableName = OperatingSystem.IsWindows() ? commandName + ".exe" : commandName;
        var unixExtension = OperatingSystem.IsMacOS() ? ".dylib" : ".so";
        var libraryExtension = OperatingSystem.IsWindows() ? ".dll" : unixExtension;
        var exe = Path.GetFullPath(Path.Combine(root, executableName));

        if ((string?)command.Attribute("Name") != commandName || (string?)command.Attribute("Runner") != "executable"
            || (string?)command.Attribute("EntryPoint") != executableName || typeof(CXCursor).Assembly.GetName().Version?.ToString(3) != pin)
        {
            throw new InvalidDataException($"Could not verify manifest-selected ClangSharp {pin} at {exe}.");
        }

        await using var packageStream = context.FileSystem.GetFile(Path.Combine(installed, $"{package}.{rid}.{pin}.nupkg")).OpenRead();
        await using var archive = await ZipArchive.CreateAsync(packageStream, ZipArchiveMode.Read, leaveOpen: true, entryNameEncoding: null, ct);
        var libraries = new Dictionary<string, string>(StringComparer.Ordinal);

        foreach (var file in new[] { executableName, "libclang" + libraryExtension, "libClangSharp" + libraryExtension })
        {
            var path = Path.GetFullPath(Path.Combine(root, file));
            var entry = archive.GetEntry($"{assets}/{file}") ?? throw new InvalidDataException($"Missing archived {file}.");
            var isGenerator = file == executableName;
            await using var original = await entry.OpenAsync(ct);
            await using var payload = context.FileSystem.GetFile(path).OpenRead();
            var hash = await SHA256.HashDataAsync(payload, ct);
            var expected = await SHA256.HashDataAsync(original, ct);

            if (!hash.AsSpan().SequenceEqual(expected))
            {
                var kind = isGenerator ? "Generator executable" : "Native library";
                throw new InvalidDataException($"{kind} differs from its package: {path}.");
            }

            if (!isGenerator)
            {
                libraries.Add(Path.GetFileNameWithoutExtension(file), path);
                receipt.Add($"Native library: {path}; {rid}; SHA-256 {Convert.ToHexString(hash)}");
            }
        }

        const string versionPrefix = "ClangSharp P/Invoke Binding Generator version ";
        var probe = await processes.RunAsync(new HostProcessRequest(exe, ["--version"], directory), ct);
        var versions = probe.StandardOutput
            .Split('\n', StringSplitOptions.TrimEntries)
            .Where(line => line.StartsWith(versionPrefix, StringComparison.Ordinal))
            .Select(line => line[versionPrefix.Length..])
            .ToArray();

        if (probe.ExitCode != 0 || versions.Length != 1 || versions[0] != pin)
        {
            throw new InvalidDataException($"Generator version mismatch: expected {pin}, got {string.Join(", ", versions.DefaultIfEmpty("no version"))}.");
        }

        var launcher = await processes.RunAsync(new HostProcessRequest("dotnet", ["tool", "run", commandName, "--version"], directory,
            new Dictionary<string, string?>(StringComparer.Ordinal) { ["DOTNET_CLI_CONTEXT_VERBOSE"] = "true" }), ct);
        ConfirmLauncherPath(launcher, exe);

        Bind(root, pin, libraries, receipt);
    }

    private static void ConfirmLauncherPath(HostProcessResult launcher, string exe)
    {
        var resolved = LauncherPath(launcher);

        if (launcher.ExitCode != 0 || !string.Equals(resolved, exe, StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidDataException($"ClangSharp launcher resolution mismatch: expected {exe}, got {resolved ?? "no recognized path"}.");
        }
    }

    private static string? LauncherPath(HostProcessResult launcher)
    {
        const string option = "--version";
        var commands = (launcher.StandardOutput + "\n" + launcher.StandardError)
            .Split('\n', StringSplitOptions.TrimEntries)
            .Select(line => line.Split((char[]?)null, 2, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
            .Where(parts => parts.Length > 0 && parts[0] == "Running")
            .ToArray();

        if (commands.Length != 1 || commands[0].Length != 2)
        {
            return null;
        }

        var command = commands[0][1];
        var optionStart = command.Length - option.Length;

        if (!command.EndsWith(option, StringComparison.Ordinal) || optionStart <= 0 || !char.IsWhiteSpace(command[optionStart - 1]))
        {
            return null;
        }

        var path = command[..optionStart].TrimEnd();
        path = path.Length >= 2 && path[0] == '"' && path[^1] == '"' ? path[1..^1] : path;
        return Path.IsPathFullyQualified(path) && path.IndexOfAny(Path.GetInvalidPathChars()) < 0 ? Path.GetFullPath(path) : null;
    }

    private static void Bind(string root, string pin, Dictionary<string, string> libraries, ICollection<string> receipt)
    {
        lock (ToolLock)
        {
            if (_loadedTool is null)
            {
                var handles = libraries.ToDictionary(pair => pair.Key, pair => NativeLibrary.Load(pair.Value), StringComparer.Ordinal);
                clang.ResolveLibrary += (name, _, _) => handles[name];
                _loadedTool = root;
            }

            using var version = clang.getClangVersion();
            using var sharpVersion = clangsharp.getVersion();

            if (!string.Equals(_loadedTool, root, StringComparison.OrdinalIgnoreCase) || !version.ToString().StartsWith($"clang version {pin} ", StringComparison.Ordinal)
                || !string.Equals(sharpVersion.ToString(), $"clangsharp version {pin}", StringComparison.Ordinal))
            {
                throw new InvalidDataException($"Native compiler version mismatch: expected {pin}, got {version} and {sharpVersion}.");
            }

            receipt.Add($"Native compiler: tool {pin}; {version}; ClangSharp {sharpVersion}");
        }
    }
}
