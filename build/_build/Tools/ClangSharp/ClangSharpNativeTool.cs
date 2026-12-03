using System.IO.Compression;
using System.Reflection.PortableExecutable;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text.Json;
using System.Xml.Linq;
using Build.Host.Cake;
using Build.Host.Processes;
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
        if (!OperatingSystem.IsWindows() || RuntimeInformation.ProcessArchitecture != Architecture.X64)
        {
            throw new PlatformNotSupportedException("Native declaration generation requires Windows x64.");
        }

        var manifest = CakeJsonExtensions.DeserializeJson<JsonElement>(await context.ReadAllTextAsync(new FilePath(Path.Combine(directory, "dotnet-tools.json"))));
        const string package = "clangsharppinvokegenerator";
        var pin = manifest.GetProperty("tools").GetProperty(package).GetProperty("version").GetString();
        var installed = Path.Combine(SettingsUtility.GetGlobalPackagesFolder(Settings.LoadDefaultSettings(directory)), package + ".win-x64", pin!);
        const string assets = "tools/any/win-x64";
        var root = Path.Combine(installed, assets);

        if (requiredToolRoot is not null && !string.Equals(Path.GetFullPath(requiredToolRoot), Path.GetFullPath(root), StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidDataException($"Incorrect binding tool root: expected {root}, received {requiredToolRoot}.");
        }

        var fs = context.FileSystem;
        await using var settings = fs.GetFile(Path.Combine(root, "DotnetToolSettings.xml")).OpenRead();
        var command = (await XDocument.LoadAsync(settings, LoadOptions.None, ct)).Descendants("Command").Single();
        var exe = Path.Combine(root, "ClangSharpPInvokeGenerator.exe");
        await using var packageStream = fs.GetFile(Path.Combine(installed, $"{package}.win-x64.{pin}.nupkg")).OpenRead();
        await using var archive = await ZipArchive.CreateAsync(packageStream, ZipArchiveMode.Read, leaveOpen: true, entryNameEncoding: null, ct);
        var libraries = new Dictionary<string, string>(StringComparer.Ordinal);

        foreach (var name in new[] { "libclang", "libClangSharp" })
        {
            var path = Path.GetFullPath(Path.Combine(root, name + ".dll"));
            var entry = archive.GetEntry($"{assets}/{name}.dll") ?? throw new InvalidDataException($"Missing archived {name}.");
            await using var original = await entry.OpenAsync(ct);
            await using var dll = fs.GetFile(path).OpenRead();
            var hash = await SHA256.HashDataAsync(dll, ct);
            var expected = await SHA256.HashDataAsync(original, ct);
            dll.Position = 0;
            using var image = new PEReader(dll);

            if (!hash.AsSpan().SequenceEqual(expected) || image.PEHeaders.CoffHeader.Machine != Machine.Amd64)
            {
                throw new InvalidDataException($"Native library hash or architecture mismatch: {path}.");
            }

            libraries.Add(name, path);
            receipt.Add($"Native library: {path}; win-x64; SHA-256 {Convert.ToHexString(hash)}");
        }

        var probe = await processes.RunAsync(new HostProcessRequest("dotnet", ["tool", "run", "ClangSharpPInvokeGenerator", "--version"], directory,
            new Dictionary<string, string?>(StringComparer.Ordinal) { ["DOTNET_CLI_CONTEXT_VERBOSE"] = "true" }), ct);
        var resolved = (probe.StandardOutput + "\n" + probe.StandardError)
            .Split('\n', StringSplitOptions.TrimEntries)
            .SingleOrDefault(line => line.StartsWith("Running ", StringComparison.Ordinal));

        if (probe.ExitCode != 0 || (string?)command.Attribute("Name") != "ClangSharpPInvokeGenerator"
            || (string?)command.Attribute("Runner") != "executable" || (string?)command.Attribute("EntryPoint") != Path.GetFileName(exe)
            || !string.Equals(resolved is null ? null : Path.GetFullPath(resolved[8..^10]), exe.Replace('/', '\\'), StringComparison.OrdinalIgnoreCase)
            || typeof(CXCursor).Assembly.GetName().Version?.ToString(3) != pin)
        {
            throw new InvalidDataException($"Could not verify manifest-selected ClangSharp {pin} at {exe}.");
        }

        Bind(root, pin!, libraries, receipt);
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
