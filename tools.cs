#!/usr/bin/env dotnet
#:property TargetFramework=$(ToolingTargetFramework)
#:property TargetFrameworks=
#:property PublishAot=false
#:property IsAotCompatible=false
#:property IsTrimmable=false
#:property EnableAOTAnalyzer=false
#:package Spectre.Console
#:package Spectre.Console.Cli
#:package CliWrap
#:package NuGet.Protocol

using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Xml.Linq;
using CliWrap;
using NuGet.Common;
using NuGet.Configuration;
using NuGet.Packaging;
using NuGet.Protocol;
using NuGet.Protocol.Core.Types;
using NuGet.Versioning;
using Spectre.Console;
using Spectre.Console.Cli;
using Tools;

var app = new CommandApp();
app.Configure(config =>
{
    config.Settings.StrictParsing = false; // passthrough commands forward unknown flags to Cake
    config.SetExceptionHandler((ex, _) =>
    {
        AnsiConsole.WriteException(ex, ExceptionFormats.ShortenPaths);
        return ex switch
        {
            InvalidOperationException => 64,
            FileNotFoundException => 66,
            _ => 1,
        };
    });
    config.AddCommand<BuildCommand>("build");
    config
        .AddCommand<GenerateBindingsCommand>("generate-bindings")
        .WithDescription("Plans binding generation by default; forwards options unchanged to build --target GenerateBindings " +
            "(a -- delimiter is dropped, as for build). " +
            "--execute generates; --check validates committed stamps; --require-headers requires header evidence for --check; " +
            "--evidence writes oracle evidence; repeat --scope <family> to select families; --rid <rid> selects the generation runtime; " +
            "--vcpkg-installed-dir <path> overrides the installed-tree root.");
    config.AddCommand<SetupCommand>("setup");
    config.AddCommand<CheckNativePackagesCommand>("check-native-packages");
    config.AddCommand<CiSimCommand>("ci-sim");
    config
        .AddCommand<HarvestLinuxCommand>("harvest-linux")
        .WithDescription("Runs ci-sim in the builder image and puts its Linux libraries into artifacts/harvest_output.");
    config
        .AddCommand<BuildBindingGeneratorImageCommand>("build-binding-generator-image")
        .WithDescription("Builds the Linux x64 ABI-test image with manifest-pinned vcpkg state.");
});
return await app.RunAsync(args);

// ──────────────────────────────────────────────────────────────────
// Settings
// ──────────────────────────────────────────────────────────────────

namespace Tools
{
    public sealed class SetupSettings : CommandSettings
    {
        [CommandOption("-s|--source")]
        [Description("Artifact source for local setup: local, remote-github, or remote-nuget.")]
        public string Source { get; init; } = "local";

        [CommandOption("--wave <VERSION>")]
        [Description("Exact Core version for either remote feed. Defaults to the newest Core.")]
        public string? Wave { get; init; }

        [CommandOption("--no-clean")]
        [Description("Skip CleanArtifacts before local setup.")]
        public bool NoClean { get; init; }

        public override ValidationResult Validate()
        {
            if (Wave is not null && (string.Equals(Source?.Trim(), "local", StringComparison.OrdinalIgnoreCase) ||
                !NuGetVersion.TryParse(Wave, out var version) || version.ToNormalizedString() != Wave))
            {
                return ValidationResult.Error("--wave needs an exact Core version and a remote source.");
            }

            return string.IsNullOrWhiteSpace(Source)
                ? ValidationResult.Error("--source cannot be empty. Expected: local, remote-github, remote-nuget.")
                : ValidationResult.Success();
        }
    }

    public sealed class CiSimSettings : CommandSettings
    {
        [CommandOption("-v|--verbose")]
        [Description("Tee each Cake step's output to the console while still writing per-step logs.")]
        [DefaultValue(false)]
        public bool Verbose { get; init; }
    }

    public sealed class BuildSettings : CommandSettings { }

    public sealed class GenerateBindingsCommand : AsyncCommand<BuildSettings>
    {
        public override async Task<int> ExecuteAsync(CommandContext context, BuildSettings settings, CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(context);
            cancellationToken.ThrowIfCancellationRequested();

            return await Shared.RunCakePassthroughAsync(["--target", "GenerateBindings", .. Shared.PassthroughArguments(context)]);
        }
    }

    public sealed class BuildCommand : AsyncCommand<BuildSettings>
    {
        public override async Task<int> ExecuteAsync(CommandContext context, BuildSettings settings, CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(context);
            cancellationToken.ThrowIfCancellationRequested();

            return await Shared.RunCakePassthroughAsync(Shared.PassthroughArguments(context));
        }
    }

    // ──────────────────────────────────────────────────────────────────
    // Commands
    // ──────────────────────────────────────────────────────────────────

    public sealed class CheckNativePackagesCommand : AsyncCommand<BuildSettings>
    {
        public override async Task<int> ExecuteAsync(CommandContext context, BuildSettings settings, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var root = await Shared.ResolveRepoRootAsync();
            cancellationToken.ThrowIfCancellationRequested();
            var (code, _, error) = await Shared.CaptureRunAsync("git",
                ["diff", "--quiet", "--no-renames", "HEAD^1", "HEAD", "--", "src", "build", ":(exclude)build/jscpd", "tests/smoke-tests", "tests/fixtures",
                    "tests/abi-tests", "vcpkg*", "external/vcpkg", "docker", "Directory.*", "global.json", "nuget.config", "tools.cs", ".github"],
                cancellationToken, root);
            cancellationToken.ThrowIfCancellationRequested();
            return code switch
            {
                0 => 0,
                1 => await SetupCommand.RunLocalAsync(root, noClean: true, installedByGeneration: true, cancellationToken),
                _ => throw new InvalidOperationException(string.Create(CultureInfo.CurrentCulture, $"git diff exited with {code}: {error}")),
            };
        }
    }

    public sealed class SetupCommand : AsyncCommand<SetupSettings>
    {
        public override async Task<int> ExecuteAsync(CommandContext context, SetupSettings settings, CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(settings);
            cancellationToken.ThrowIfCancellationRequested();

            var source = settings.Source.Trim().ToLowerInvariant();
            return source switch
            {
                "local" => await RunLocalAsync(await Shared.ResolveRepoRootAsync(), settings.NoClean, installedByGeneration: false, cancellationToken),
                "remote-github" or "remote-nuget" => await RunRemoteAsync(source, settings.Wave, cancellationToken),
                _ => FailUnknownSource(source),
            };
        }

        private static int FailUnknownSource(string source)
        {
            AnsiConsole.MarkupLine($"[red]Unknown --source value '{Markup.Escape(source)}'. Expected: local, remote-github, remote-nuget.[/]");
            return 64;
        }

        internal static async Task<int> RunLocalAsync(string repoRoot, bool noClean, bool installedByGeneration, CancellationToken cancellationToken)
        {
            var hostRid = Shared.ResolveHostRid();
            var families = await Shared.GetConcreteFamiliesAsync(repoRoot);
            cancellationToken.ThrowIfCancellationRequested();
            var suffix = Shared.LocalSuffix();
            var logDir = Shared.CreateLogDir(repoRoot, "setup-local");

            PrintHeader("setup --source=local", repoRoot, hostRid, logDir);

            var totalStopwatch = Stopwatch.StartNew();
            var results = new List<Shared.StepResult>();

            if (!noClean)
            {
                AnsiConsole.MarkupLine("[grey]Cleaning artifacts/ ...[/]");
                Shared.CleanArtifacts(repoRoot);
            }
            else
            {
                AnsiConsole.MarkupLine("[grey]Skipping CleanArtifacts (--no-clean).[/]");
            }

            var versionsPath = Path.Combine(repoRoot, "artifacts", "resolve-versions", "versions.json");

            async Task<bool> RunStepAsync(string target, IReadOnlyList<string> arguments)
            {
                cancellationToken.ThrowIfCancellationRequested();
                var passed = await Shared.RunCakeStepWithLogAsync(results, repoRoot, logDir, target, ["--target", target, .. arguments], verbose: installedByGeneration);
                cancellationToken.ThrowIfCancellationRequested();
                return passed;
            }

            var scopeArgs = families.SelectMany(f => new[] { "--scope", f.Name }).ToArray();

            if (!await RunStepAsync("ResolveVersionsFromManifest", [$"--suffix={suffix}", "--versions-file", versionsPath, .. scopeArgs]))
            {
                return FinishSetup(results, totalStopwatch, 1);
            }

            if (!await RunStepAsync("PreFlightCheck", ["--versions-file", versionsPath]))
            {
                return FinishSetup(results, totalStopwatch, 1);
            }

            if (!installedByGeneration && !await RunStepAsync("EnsureVcpkgDependencies", ["--rid", hostRid]))
            {
                return FinishSetup(results, totalStopwatch, 1);
            }

            if (!await RunStepAsync("Harvest", ["--rid", hostRid]))
            {
                return FinishSetup(results, totalStopwatch, 1);
            }

            if (!await RunStepAsync("ConsolidateHarvest", []))
            {
                return FinishSetup(results, totalStopwatch, 1);
            }

            if (!await RunStepAsync("Package", ["--versions-file", versionsPath]))
            {
                return FinishSetup(results, totalStopwatch, 1);
            }

            var verified = installedByGeneration
                ? await RunStepAsync("LinuxRuntimeSmoke", ["--rid", hostRid, "--versions-file", versionsPath])
                : await VerifyLocalPackagesAsync(repoRoot, families, versionsPath);
            return FinishSetup(results, totalStopwatch, verified ? 0 : 1);
        }

        private static async Task<bool> VerifyLocalPackagesAsync(string repoRoot, IReadOnlyList<Shared.PackageFamilyConfig> families, string versionsPath)
        {
            AnsiConsole.MarkupLine("[grey]Verifying nupkg outputs...[/]");
            var packagesDir = Path.Combine(repoRoot, "artifacts", "packages");
            var versions = await Shared.ReadVersionsFromJsonAsync(versionsPath);
            var missingPackages = new List<string>();

            foreach (var familyName in families.Select(family => family.Name))
            {
                if (!versions.TryGetValue(familyName, out var version))
                {
                    missingPackages.Add($"{familyName}: missing version mapping in versions.json");
                    AnsiConsole.MarkupLine($"  [red]✗[/] [cyan]{Markup.Escape(familyName)}[/] — missing version mapping");
                    continue;
                }

                var expectedPackages = Shared.ExpectedNupkgPaths(packagesDir, familyName, version);
                var found = expectedPackages.All(File.Exists);
                AnsiConsole.MarkupLine(found
                    ? $"  [green]✓[/] [cyan]{Markup.Escape(familyName)}[/] [grey]{Markup.Escape(version)}[/]"
                    : $"  [red]✗[/] [cyan]{Markup.Escape(familyName)}[/] [grey]{Markup.Escape(version)}[/] — exact nupkg missing");

                missingPackages.AddRange(expectedPackages
                    .Where(path => !File.Exists(path))
                    .Select(path => Path.GetFileName(path) ?? path));
            }

            if (missingPackages.Count > 0)
            {
                AnsiConsole.MarkupLine("[red]Some exact nupkgs are missing — stale packages will not be accepted.[/]");

                foreach (var missing in missingPackages)
                {
                    AnsiConsole.MarkupLine($"  [red]missing[/] [grey]{Markup.Escape(missing)}[/]");
                }

                return false;
            }

            await Shared.WriteLocalPropsAsync(repoRoot, packagesDir, versions);

            AnsiConsole.MarkupLine("[green]Janset.Local.props written to[/] [cyan]build/msbuild/Janset.Local.props[/]");
            AnsiConsole.MarkupLine("[green]versions.json produced by ResolveVersions at[/] [cyan]artifacts/resolve-versions/versions.json[/]");

            return true;
        }

        private static async Task<int> RunRemoteAsync(string source, string? wave, CancellationToken cancellationToken)
        {
            var github = source == "remote-github";
            var token = github ? Shared.ResolveGitHubToken() : null;

            if (github && token is null)
            {
                AnsiConsole.MarkupLine("[red]GH_TOKEN or GITHUB_TOKEN env var required for --source=remote-github.[/]");
                AnsiConsole.MarkupLine("[grey]Create a Classic PAT with read:packages scope. Fine-grained PATs are unsupported by GH Packages NuGet.[/]");
                return 1;
            }

            var repoRoot = await Shared.ResolveRepoRootAsync();
            var families = await Shared.GetConcreteFamiliesAsync(repoRoot);
            var logDir = Shared.CreateLogDir(repoRoot, $"setup-{source}");
            PrintHeader($"setup --source={source}", repoRoot, Shared.ResolveHostRid(), logDir);
            var label = github ? "RemoteGitHubFeed" : "RemoteNuGetFeed";
            var logPath = Shared.BuildStepLogPath(logDir, 1, label);
            var feed = github ? Shared.GitHubPackagesFeedUrl : NuGetConstants.V3FeedUrl;
            var directory = Path.Combine(repoRoot, "artifacts", "published", Guid.NewGuid().ToString("N"));
            var timer = Stopwatch.StartNew();
            var exitCode = 0;

            try
            {
                await StageWaveAsync(feed, token, wave, families, directory, logPath, cancellationToken);
                cancellationToken.ThrowIfCancellationRequested();
                // The active settings are the only pointer to the set. Replace them in one rename.
                File.Move(Path.Combine(directory, "Janset.Local.props"), Shared.LocalPropsPath(repoRoot), overwrite: true);
            }
            catch (Exception ex)
            {
                if (Directory.Exists(directory))
                {
                    Directory.Delete(directory, recursive: true);
                }

                var message = ex is InvalidDataException ? ex.Message : Shared.DescribeNuGetFailure(ex, feed);
                AnsiConsole.MarkupLine($"[red]{Markup.Escape(message)}[/]");
                await File.AppendAllTextAsync(logPath, message + Environment.NewLine, CancellationToken.None);
                exitCode = 1;
            }

            if (exitCode == 0)
            {
                AnsiConsole.MarkupLine($"[green]Installed {families.Count} families in[/] [cyan]{Markup.Escape(directory)}[/]");
            }

            return FinishSetup([new Shared.StepResult(label, exitCode, timer.Elapsed, logPath)], timer, exitCode);
        }

        private static async Task StageWaveAsync(string feed, string? token, string? wave, List<Shared.PackageFamilyConfig> families,
            string directory, string logPath, CancellationToken cancellationToken)
        {
            var packages = Directory.CreateDirectory(Path.Combine(directory, "packages")).FullName;
            var repository = Shared.GetPackageSource(feed, token);
            var resource = await repository.GetResourceAsync<FindPackageByIdResource>(cancellationToken);
            var listed = await repository.GetResourceAsync<PackageMetadataResource>(cancellationToken);

            if (resource is null || listed is null)
            {
                throw new InvalidOperationException($"The source '{feed}' does not provide package lookup.");
            }

            await using var log = new StreamWriter(logPath);
            await log.WriteLineAsync($"# feed={feed} wave={wave ?? "latest"}".AsMemory(), cancellationToken);
            using var cache = new SourceCacheContext { NoCache = true };
            var resolver = new PublishedWave(resource, listed, cache, packages, log, cancellationToken);
            var versions = await resolver.ResolveAsync(families, wave);

            var packageVersions = new SortedDictionary<string, string>(StringComparer.OrdinalIgnoreCase);

            foreach (var (family, version) in versions)
            {
                packageVersions.Add(Shared.ManagedPackageId(family), version);
                packageVersions.Add(Shared.NativePackageId(family), version);
                AnsiConsole.MarkupLine($"  [cyan]{Markup.Escape(family)}[/] = [yellow]{Markup.Escape(version)}[/]");
                await log.WriteLineAsync($"{family}={version}".AsMemory(), cancellationToken);
            }

            await Shared.WriteVersionsJsonAsync(directory, packageVersions);
            await Shared.WritePropsFileAsync(Path.Combine(directory, "Janset.Local.props"), packages, versions);
        }

        private static int FinishSetup(List<Shared.StepResult> results, Stopwatch totalStopwatch, int exitCode)
        {
            totalStopwatch.Stop();
            Shared.PrintSummaryTable(results, totalStopwatch.Elapsed);

            if (exitCode != 0 && results.LastOrDefault()?.LogPath is { } logPath)
            {
                AnsiConsole.MarkupLine($"[yellow]Inspect failing log:[/] [cyan]{Markup.Escape(logPath)}[/]");
            }

            return exitCode;
        }

        private static void PrintHeader(string label, string repoRoot, string hostRid, string? logDir = null)
        {
            AnsiConsole.Write(new FigletText("tools").Color(Color.Yellow));
            AnsiConsole.MarkupLine($"[grey]Command:[/] [cyan]{Markup.Escape(label)}[/]");
            AnsiConsole.MarkupLine($"[grey]Host RID:[/] [cyan]{Markup.Escape(hostRid)}[/]");
            AnsiConsole.MarkupLine($"[grey]Repo:[/] [cyan]{Markup.Escape(repoRoot)}[/]");

            if (logDir is not null)
            {
                AnsiConsole.MarkupLine($"[grey]Logs:[/] [cyan]{Markup.Escape(logDir)}[/]");
            }

            AnsiConsole.WriteLine();
        }

    }

    internal sealed class PublishedWave(FindPackageByIdResource resource, PackageMetadataResource listed, SourceCacheContext cache,
        string packages, TextWriter log, CancellationToken cancellationToken)
    {
        private sealed record CorePackage(string Id, NuGetVersion Version, string Commit);

        public async Task<Dictionary<string, string>> ResolveAsync(List<Shared.PackageFamilyConfig> families, string? wave)
        {
            var coreFamily = families.Single(family => family.IsCore);
            var core = await ResolveCoreAsync(coreFamily.Name, wave);
            var versions = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                [coreFamily.Name] = core.Version.ToNormalizedString()
            };

            foreach (var family in families.Where(family => family != coreFamily).Select(family => family.Name))
            {
                var match = await ResolveSatelliteAsync(family, core);
                versions.Add(family, match.ToNormalizedString());
            }

            return versions;
        }

        private async Task<CorePackage> ResolveCoreAsync(string family, string? wave)
        {
            var id = Shared.ManagedPackageId(family);
            var nativeId = Shared.NativePackageId(family);
            var versions = await VersionsAsync(id);
            var requested = wave is null ? null : NuGetVersion.Parse(wave);
            var version = (requested is null ? await NewestListedAsync(id) : versions.SingleOrDefault(v => v == requested))
                ?? throw new InvalidDataException($"Missing {id} {wave ?? "latest"}. Candidates: {Candidates(versions)}.");

            var natives = await VersionsAsync(nativeId);

            if (!natives.Contains(version))
            {
                throw new InvalidDataException($"Missing {nativeId} {version}. Candidates: {Candidates(natives)}.");
            }

            var managed = await DownloadAsync(id, version);
            var commit = managed.GetRepositoryMetadata()?.Commit;

            if (string.IsNullOrWhiteSpace(commit))
            {
                throw new InvalidDataException($"{id} {version} has no repository commit.");
            }

            var native = await DownloadAsync(nativeId, version);

            if (native.GetRepositoryMetadata()?.Commit != commit)
            {
                throw new InvalidDataException($"Missing {nativeId} {version} at commit {commit}. Candidates: {Candidates(natives)}.");
            }

            return new CorePackage(id, version, commit);
        }

        private async Task<NuGetVersion> ResolveSatelliteAsync(string family, CorePackage core)
        {
            var id = Shared.ManagedPackageId(family);
            var nativeId = Shared.NativePackageId(family);
            var managed = await VersionsAsync(id);
            var native = await VersionsAsync(nativeId);
            var matches = new List<NuGetVersion>();
            var refusals = new List<string>();

            foreach (var version in managed.Where(version => version.Release.Equals(core.Version.Release, StringComparison.OrdinalIgnoreCase)))
            {
                if (!native.Contains(version))
                {
                    refusals.Add($"Missing {nativeId} {version}.");
                    continue;
                }

                var spec = await DownloadAsync(id, version);

                if (spec.GetRepositoryMetadata()?.Commit != core.Commit || !DependsOnCore(spec, core))
                {
                    refusals.Add($"{id} {version} does not match the commit or Core dependency.");
                    File.Delete(PackagePath(id, version));
                    continue;
                }

                var partner = await DownloadAsync(nativeId, version);

                if (partner.GetRepositoryMetadata()?.Commit != core.Commit)
                {
                    refusals.Add($"{nativeId} {version} does not match the commit.");
                    File.Delete(PackagePath(id, version));
                    File.Delete(PackagePath(nativeId, version));
                    continue;
                }

                matches.Add(version);
            }

            if (matches.Count != 1)
            {
                var problem = matches.Count == 0 ? "Missing pair" : $"Ambiguous pairs ({Candidates(matches)})";
                throw new InvalidDataException($"{problem} for {core.Id} {core.Version} at {core.Commit}. " +
                    $"Candidates for {id}: {Candidates(managed)}. Candidates for {nativeId}: {Candidates(native)}. " +
                    string.Join(' ', refusals));
            }

            return matches[0];
        }

        private static bool DependsOnCore(NuspecReader spec, CorePackage core)
        {
            var groups = spec.GetDependencyGroups().ToArray();
            return groups.Length != 0 && groups.All(group =>
            {
                var dependencies = group.Packages.Where(package => package.Id.Equals(core.Id, StringComparison.OrdinalIgnoreCase)).ToArray();
                return dependencies is [{ VersionRange: { IsMinInclusive: true, MinVersion: { } floor } }] && floor == core.Version;
            });
        }

        private static string Candidates(IEnumerable<NuGetVersion> versions) =>
            string.Join(", ", versions.Select(version => version.ToNormalizedString()).DefaultIfEmpty("none"));

        private async Task<NuGetVersion[]> VersionsAsync(string id)
        {
            await log.WriteLineAsync($"discover {id}");
            var versions = await resource.GetAllVersionsAsync(id, cache, NullLogger.Instance, cancellationToken);
            return [.. versions.OrderDescending<NuGetVersion>(VersionComparer.Default)];
        }

        /// <summary>A bad wave is unlisted, never deleted. Only its exact version still selects it.</summary>
        private async Task<NuGetVersion?> NewestListedAsync(string id)
        {
            var found = await listed.GetMetadataAsync(id, includePrerelease: true, includeUnlisted: false, cache, NullLogger.Instance, cancellationToken);
            return found.Select(package => package.Identity.Version).OrderDescending<NuGetVersion>(VersionComparer.Default).FirstOrDefault();
        }

        private string PackagePath(string id, NuGetVersion version) => Path.Combine(packages, $"{id}.{version.ToNormalizedString()}.nupkg");

        private async Task<NuspecReader> DownloadAsync(string id, NuGetVersion version)
        {
            await log.WriteLineAsync($"download {id} {version}");
            var path = PackagePath(id, version);

            await using (var output = new FileStream(path, FileMode.CreateNew, FileAccess.Write, FileShare.None))
            {
                if (!await resource.CopyNupkgToStreamAsync(id, version, output, cache, NullLogger.Instance, cancellationToken))
                {
                    throw new InvalidDataException($"Missing {id} {version} during download.");
                }
            }

            using var archive = new PackageArchiveReader(path);
            var spec = await archive.GetNuspecReaderAsync(cancellationToken);

            if (!string.Equals(spec.GetId(), id, StringComparison.OrdinalIgnoreCase) || spec.GetVersion() != version)
            {
                throw new InvalidDataException($"Expected {id} {version}, downloaded {spec.GetId()} {spec.GetVersion()}.");
            }

            return spec;
        }
    }

    public sealed class CiSimCommand : AsyncCommand<CiSimSettings>
    {
        public override async Task<int> ExecuteAsync(CommandContext context, CiSimSettings settings, CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(settings);
            cancellationToken.ThrowIfCancellationRequested();

            var repoRoot = await Shared.ResolveRepoRootAsync();
            var hostRid = Shared.ResolveHostRid();
            var families = await Shared.GetConcreteFamiliesAsync(repoRoot);
            var suffix = Shared.LocalSuffix();
            var logDir = PrepareLogDirectory(repoRoot, hostRid, settings.Verbose);

            var totalStopwatch = Stopwatch.StartNew();
            var results = new List<Shared.StepResult>();

            var scopeArgs = families.SelectMany(f => new[] { "--scope", f.Name }).ToArray();

            AnsiConsole.MarkupLine("[grey]Cleaning artifacts/ ...[/]");
            Shared.CleanArtifacts(repoRoot);

            var versionsPath = Path.Combine(repoRoot, "artifacts", "resolve-versions", "versions.json");

            var resolveArgs = new List<string> { "--target", "ResolveVersionsFromManifest", $"--suffix={suffix}", "--versions-file", versionsPath };
            resolveArgs.AddRange(scopeArgs);

            if (!await Shared.RunCakeStepWithLogAsync(results, repoRoot, logDir, "ResolveVersionsFromManifest",
                    resolveArgs, settings.Verbose))
            {
                return FinishCiSim(results, totalStopwatch.Elapsed, logDir, 1);
            }

            if (!await Shared.RunCakeStepWithLogAsync(results, repoRoot, logDir, "PreFlightCheck",
                    ["--target", "PreFlightCheck", "--versions-file", versionsPath], settings.Verbose))
            {
                return FinishCiSim(results, totalStopwatch.Elapsed, logDir, 1);
            }

            if (!await RunNativeStepsAsync(results, repoRoot, logDir, hostRid, settings.Verbose))
            {
                return FinishCiSim(results, totalStopwatch.Elapsed, logDir, 1);
            }

            if (!await Shared.RunCakeStepWithLogAsync(results, repoRoot, logDir, "Package",
                    ["--target", "Package", "--versions-file", versionsPath], settings.Verbose))
            {
                return FinishCiSim(results, totalStopwatch.Elapsed, logDir, 1);
            }

            if (!await Shared.RunCakeStepWithLogAsync(results, repoRoot, logDir, "NativeArchives",
                    ["--target", "NativeArchives", "--versions-file", versionsPath], settings.Verbose))
            {
                return FinishCiSim(results, totalStopwatch.Elapsed, logDir, 1);
            }

            if (!await Shared.RunCakeStepWithLogAsync(results, repoRoot, logDir, "PackageConsumerSmoke",
                    ["--target", "PackageConsumerSmoke", "--rid", hostRid, "--versions-file", versionsPath], settings.Verbose))
            {
                return FinishCiSim(results, totalStopwatch.Elapsed, logDir, 1);
            }

            // Refresh Janset.Local.props so IDE-driven smoke restore stays in sync with the
            // freshly-packed nupkgs. ci-sim's CleanArtifacts step wipes the previous setup
            // run's packages, so without this rewrite the props would dangle at stale versions.
            var packagesDir = Path.Combine(repoRoot, "artifacts", "packages");
            var versions = await Shared.ReadVersionsFromJsonAsync(versionsPath);
            await Shared.WriteLocalPropsAsync(repoRoot, packagesDir, versions);
            AnsiConsole.MarkupLine("[green]Janset.Local.props refreshed at[/] [cyan]build/msbuild/Janset.Local.props[/]");

            return FinishCiSim(results, totalStopwatch.Elapsed, logDir, 0);
        }

        private static async Task<bool> RunNativeStepsAsync(List<Shared.StepResult> results, string repoRoot, string logDir, string hostRid, bool verbose)
        {
            if (!await Shared.RunCakeStepWithLogAsync(results, repoRoot, logDir, "EnsureVcpkgDependencies",
                    ["--target", "EnsureVcpkgDependencies", "--rid", hostRid], verbose))
            {
                return false;
            }

            if (!await Shared.RunCakeStepWithLogAsync(results, repoRoot, logDir, "GenerateBindings --check",
                    ["--target", "GenerateBindings", "--check", "--require-headers", "--rid", hostRid], verbose))
            {
                return false;
            }

            if (!await Shared.RunCakeStepWithLogAsync(results, repoRoot, logDir, "Harvest",
                    ["--target", "Harvest", "--rid", hostRid], verbose))
            {
                return false;
            }

            if (!await Shared.RunCakeStepWithLogAsync(results, repoRoot, logDir, "NativeSmoke",
                    ["--target", "NativeSmoke", "--rid", hostRid], verbose))
            {
                return false;
            }

            if (!await Shared.RunCakeStepWithLogAsync(results, repoRoot, logDir, "ValidateBindingLayouts",
                    ["--target", "ValidateBindingLayouts", "--rid", hostRid], verbose))
            {
                return false;
            }

            return await Shared.RunCakeStepWithLogAsync(results, repoRoot, logDir, "ConsolidateHarvest",
                ["--target", "ConsolidateHarvest"], verbose);
        }

        private static string PrepareLogDirectory(string repoRoot, string hostRid, bool verbose)
        {
            var platform = Shared.ResolvePlatformTag();
            var runId = DateTimeOffset.UtcNow.ToString("yyyyMMddTHHmmssZ", CultureInfo.InvariantCulture);
            var logDir = Path.Combine(repoRoot, ".logs", "tools", $"{platform}-ci-sim-{runId}");

            if (Directory.Exists(logDir))
            {
                Directory.Delete(logDir, recursive: true);
            }

            Directory.CreateDirectory(logDir);
            AnsiConsole.Write(new FigletText("tools").Color(Color.Yellow));
            AnsiConsole.MarkupLine("[grey]Command:[/] [cyan]ci-sim[/]");
            AnsiConsole.MarkupLine($"[grey]Host RID:[/] [cyan]{Markup.Escape(hostRid)}[/]");
            AnsiConsole.MarkupLine($"[grey]Repo:[/] [cyan]{Markup.Escape(repoRoot)}[/]");
            AnsiConsole.MarkupLine($"[grey]Logs:[/] [cyan]{Markup.Escape(logDir)}[/]");
            AnsiConsole.MarkupLine($"[grey]Verbose:[/] {(verbose ? "[yellow]on[/]" : "[grey]off[/]")}");
            AnsiConsole.WriteLine();
            return logDir;
        }

        private static int FinishCiSim(List<Shared.StepResult> results, TimeSpan totalDuration, string logDir, int exitCode)
        {
            Shared.PrintSummaryTable(results, totalDuration);

            if (exitCode != 0)
            {
                AnsiConsole.MarkupLine($"[yellow]Inspect failing logs under[/] [cyan]{Markup.Escape(logDir)}[/].");
            }

            return exitCode;
        }
    }

    // ──────────────────────────────────────────────────────────────────
    // Linux libraries from any machine
    // ──────────────────────────────────────────────────────────────────

    public sealed class HarvestLinuxSettings : CommandSettings
    {
        [CommandOption("--rid")]
        [Description("linux-x64 or linux-arm64. Default: the one that Docker runs here without emulation.")]
        public string? Rid { get; init; }
    }

    public sealed class HarvestLinuxCommand : AsyncCommand<HarvestLinuxSettings>
    {
        /// <summary>The container starts without a checkout, so Git reads the script from the commit.</summary>
        private const string StartScript = "git --git-dir=/source.git show \"$1:docker/harvest-linux.sh\" > /tmp/harvest-linux.sh && exec bash /tmp/harvest-linux.sh \"$@\"";

        public override async Task<int> ExecuteAsync(CommandContext context, HarvestLinuxSettings settings, CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(settings);
            var repoRoot = await Shared.ResolveRepoRootAsync();

            if (!await Shared.CheckDockerDaemonAsync(cancellationToken))
            {
                return 66;
            }

            var rid = settings.Rid ?? await ReadAsync("docker", ["version", "--format", "{{if eq .Server.Arch \"arm64\"}}linux-arm64{{else}}linux-x64{{end}}"]);
            var image = await Shared.ReadContainerImageAsync(repoRoot, rid);

            if (string.IsNullOrWhiteSpace(image))
            {
                AnsiConsole.MarkupLine($"[red]build/manifest.json names no container_image for '{Markup.Escape(rid)}'. Expected: linux-x64 or linux-arm64.[/]");
                return 64;
            }

            if (!Path.Exists(Path.Combine(repoRoot, "external", "vcpkg", ".git")))
            {
                AnsiConsole.MarkupLine("[red]The vcpkg submodule is missing.[/] Run: git submodule update --init external/vcpkg");
                return 66;
            }

            var platform = rid == "linux-arm64" ? "linux/arm64" : "linux/amd64";
            var pullExit = await Shared.StreamRunAsync("docker", ["pull", "--platform", platform, image], cancellationToken);

            if (pullExit != 0)
            {
                return pullExit;
            }

            var imageId = await ReadAsync("docker", ["image", "inspect", "--format", "{{.Id}}", image]);
            var gitDirectory = await ReadAsync("git", ["rev-parse", "--path-format=absolute", "--git-common-dir"]);
            var vcpkgGitDirectory = await ReadAsync("git", ["-C", "external/vcpkg", "rev-parse", "--absolute-git-dir"]);
            var status = await ReadAsync("git", ["status", "--porcelain=v1", "--untracked-files=normal", "--ignore-submodules=none"]);
            var commit = await ReadAsync("git", ["stash", "create"]);
            commit = commit.Length > 0 ? commit : await ReadAsync("git", ["rev-parse", "HEAD"]);
            var untracked = await ReadAsync("git", ["ls-files", "--others", "--exclude-standard"]);

            if (untracked.Length > 0)
            {
                AnsiConsole.MarkupLine($"[yellow]Not in the build, because Git does not track them:[/]\n{Markup.Escape(untracked)}");
            }

            var artifacts = Path.Combine(repoRoot, "artifacts");
            Directory.CreateDirectory(Path.Combine(artifacts, "harvest_output"));
            return await Shared.StreamRunAsync("docker",
                [
                    "run", "--rm", "--init", "--platform", platform,
                    "--env", $"JANSET_ORIGINAL_SOURCE_CHANGED={(status.Length > 0 ? "1" : "0")}",
                    "--volume", $"{gitDirectory}:/source.git:ro",
                    "--volume", $"{vcpkgGitDirectory}:/vcpkg.git:ro",
                    "--volume", $"{artifacts}:/out",
                    "--volume", $"janset-harvest-{rid}:/cache",
                    image, "bash", "-c", StartScript, "harvest-linux", commit, rid, imageId.Replace(':', '-'),
                ],
                cancellationToken);

            async Task<string> ReadAsync(string executable, string[] command)
            {
                var (exitCode, text, error) = await Shared.CaptureRunAsync(executable, command, cancellationToken, repoRoot);
                return exitCode == 0 ? text.Trim() : throw new InvalidOperationException($"{executable} {string.Join(' ', command)}: {error.Trim()}");
            }
        }
    }

    // ──────────────────────────────────────────────────────────────────
    // Linux x64 ABI-test image build
    // ──────────────────────────────────────────────────────────────────

    public sealed class BuildBindingGeneratorImageSettings : CommandSettings
    {
        [CommandOption("--rebuild-image")]
        [Description("Rebuilds all image layers without Docker layer cache.")]
        [DefaultValue(false)]
        public bool RebuildImage { get; init; }

    }

    public sealed class BuildBindingGeneratorImageCommand : AsyncCommand<BuildBindingGeneratorImageSettings>
    {
        private const string ImageTag = "janset-binding-generator:latest";

        public override async Task<int> ExecuteAsync(CommandContext context, BuildBindingGeneratorImageSettings settings, CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(settings);
            cancellationToken.ThrowIfCancellationRequested();

            var repoRoot = await Shared.ResolveRepoRootAsync();

            if (!await Shared.CheckDockerDaemonAsync(cancellationToken))
            {
                return 66;
            }

            var baseImage = await Shared.ReadContainerImageAsync(repoRoot, "linux-x64");

            if (string.IsNullOrWhiteSpace(baseImage))
            {
                AnsiConsole.MarkupLine("[red]Could not resolve BASE_IMAGE from build/manifest.json runtimes[linux-x64].container_image.[/]");
                return 1;
            }

            AnsiConsole.MarkupLine($"[blue]BASE_IMAGE:[/] [cyan]{Markup.Escape(baseImage)}[/]");

            var pullExit = await PullBaseImageAsync(baseImage, cancellationToken);

            if (pullExit != 0)
            {
                return pullExit;
            }

            // Pin the submodule commit to preserve the image cache across unrelated edits.
            var vcpkgCommitProbe = await Shared.CaptureRunAsync("git", ["rev-parse", "HEAD:external/vcpkg"], cancellationToken, workingDirectory: repoRoot);

            if (vcpkgCommitProbe.ExitCode != 0 || string.IsNullOrWhiteSpace(vcpkgCommitProbe.StdOut))
            {
                AnsiConsole.MarkupLine("[red]Failed to resolve vcpkg submodule commit via 'git rev-parse HEAD:external/vcpkg'.[/]");
                AnsiConsole.MarkupLine($"[red]{Markup.Escape(vcpkgCommitProbe.StdErr.Trim())}[/]");
                return 1;
            }

            var vcpkgCommit = vcpkgCommitProbe.StdOut.Trim();
            AnsiConsole.MarkupLine($"[blue]vcpkg submodule commit:[/] [cyan]{Markup.Escape(vcpkgCommit)}[/]");

            // Match fallback source headers to the manifest's native SDL2 version.
            var sdl2Version = await ReadSdl2VcpkgVersionAsync(repoRoot);

            if (string.IsNullOrWhiteSpace(sdl2Version))
            {
                AnsiConsole.MarkupLine("[red]Could not resolve SDL2 vcpkg_version from build/manifest.json library_manifests[name=SDL2].[/]");
                return 1;
            }

            AnsiConsole.MarkupLine($"[blue]SDL2 vcpkg version:[/] [cyan]{Markup.Escape(sdl2Version)}[/]");

            var vcpkgCacheKey = await ComputeVcpkgCacheKeyAsync(repoRoot, vcpkgCommit);
            AnsiConsole.MarkupLine($"[blue]vcpkg cache key:[/] [cyan]{Markup.Escape(vcpkgCacheKey)}[/]");

            return await BuildImageAsync(repoRoot, baseImage, vcpkgCommit, vcpkgCacheKey, sdl2Version, settings.RebuildImage, cancellationToken);
        }

        private static async Task<int> PullBaseImageAsync(string baseImage, CancellationToken cancellationToken)
        {
            AnsiConsole.MarkupLine("[blue]Pulling base image...[/]");
            var pullExit = await Shared.StreamRunAsync("docker", ["pull", baseImage], cancellationToken);

            if (pullExit != 0)
            {
                AnsiConsole.MarkupLine(string.Create(CultureInfo.CurrentCulture, $"[red]docker pull failed with exit code {pullExit}.[/]"));
                return pullExit;
            }

            var inspect = await Shared.CaptureRunAsync("docker", ["inspect", "--format={{index .RepoDigests 0}}", baseImage], cancellationToken);
            var containerDigest = inspect.StdOut.Trim();

            if (string.IsNullOrWhiteSpace(containerDigest))
            {
                AnsiConsole.MarkupLine("[yellow]Could not capture base image digest; continuing without audit-trail digest.[/]");
            }
            else
            {
                AnsiConsole.MarkupLine($"[blue]Base image digest:[/] [cyan]{Markup.Escape(containerDigest)}[/]");
            }

            return 0;
        }

        private static async Task<int> BuildImageAsync(
            string repoRoot, string baseImage, string vcpkgCommit, string vcpkgCacheKey, string sdl2Version,
            bool rebuildImage, CancellationToken cancellationToken)
        {
            AnsiConsole.MarkupLine("[blue]Building binding-generator image (vcpkg install runs at image build time)...[/]");
            var buildArgs = new List<string>
            {
                "build",
                "-t", ImageTag,
                "--build-arg", $"BASE_IMAGE={baseImage}",
                "--build-arg", $"VCPKG_COMMIT={vcpkgCommit}",
                "--build-arg", $"VCPKG_CACHE_KEY={vcpkgCacheKey}",
                "--build-arg", $"SDL2_VERSION={sdl2Version}",
                "-f", "docker/binding-generator.Dockerfile",
            };

            if (rebuildImage)
            {
                buildArgs.Add("--no-cache");
            }

            buildArgs.Add(".");
            var buildExit = await Shared.StreamRunAsync("docker", buildArgs, cancellationToken, workingDirectory: repoRoot);

            if (buildExit != 0)
            {
                AnsiConsole.MarkupLine(string.Create(CultureInfo.CurrentCulture, $"[red]docker build failed with exit code {buildExit}.[/]"));
                return buildExit;
            }

            AnsiConsole.MarkupLine($"[green]Image build complete:[/] [cyan]{ImageTag}[/]");
            return 0;
        }

        private static async Task<string?> ReadSdl2VcpkgVersionAsync(string repoRoot)
        {
            var manifestPath = Path.Combine(repoRoot, "build", "manifest.json");

            if (!File.Exists(manifestPath))
            {
                return null;
            }

            try
            {
                await using var stream = File.OpenRead(manifestPath);
                using var doc = await JsonDocument.ParseAsync(stream);

                if (!doc.RootElement.TryGetProperty("library_manifests", out var libs))
                {
                    return null;
                }

                foreach (var lib in libs.EnumerateArray())
                {
                    if (lib.TryGetProperty("name", out var name) &&
                        name.GetString() == "SDL2" &&
                        lib.TryGetProperty("vcpkg_version", out var version))
                    {
                        return version.GetString();
                    }
                }
            }
            catch (Exception ex)
            {
                AnsiConsole.MarkupLine($"[red]Manifest parse error reading SDL2 vcpkg_version:[/] {Markup.Escape(ex.Message)}");
            }

            return null;
        }

        /// <summary>Mirrors the vcpkg cache key in .github/actions/vcpkg-setup/action.yml.</summary>
        private static async Task<string> ComputeVcpkgCacheKeyAsync(string repoRoot, string vcpkgCommit)
        {
            using var ms = new MemoryStream();

            await AppendFileToStreamAsync(ms, Path.Combine(repoRoot, "vcpkg.json"), "vcpkg.json");
            await AppendDirectoryToStreamAsync(ms, repoRoot, "vcpkg-overlay-ports");
            await AppendDirectoryToStreamAsync(ms, repoRoot, "vcpkg-overlay-triplets");
            await ms.WriteAsync(Encoding.UTF8.GetBytes($"VCPKG_COMMIT={vcpkgCommit}\n"));

            ms.Position = 0;
            var digest = SHA256.HashData(ms.ToArray());
            return Convert.ToHexString(digest)[..8].ToLowerInvariant();
        }

        private static async Task AppendFileToStreamAsync(Stream output, string filePath, string normalisedRelativePath)
        {
            if (!File.Exists(filePath))
            {
                return;
            }

            var header = Encoding.UTF8.GetBytes($"FILE:{normalisedRelativePath}\n");
            await output.WriteAsync(header);
            await using var fs = File.OpenRead(filePath);
            await fs.CopyToAsync(output);
            output.WriteByte((byte)'\n');
        }

        private static async Task AppendDirectoryToStreamAsync(Stream output, string repoRoot, string relativeDir)
        {
            var absoluteDir = Path.Combine(repoRoot, relativeDir);

            if (!Directory.Exists(absoluteDir))
            {
                return;
            }

            var files = Directory.EnumerateFiles(absoluteDir, "*", SearchOption.AllDirectories)
                .Select(absolute => Path.GetRelativePath(repoRoot, absolute).Replace('\\', '/'))
                .OrderBy(rel => rel, StringComparer.Ordinal)
                .ToList();

            foreach (var rel in files)
            {
                await AppendFileToStreamAsync(output, Path.Combine(repoRoot, rel), rel);
            }
        }
    }

    // ──────────────────────────────────────────────────────────────────
    // Shared helpers
    // ──────────────────────────────────────────────────────────────────

    internal static class Shared
    {
        private static readonly JsonSerializerOptions ManifestJsonOptions = new() { PropertyNameCaseInsensitive = true };
        private static readonly JsonSerializerOptions VersionsJsonOptions = new() { WriteIndented = true };
        // ── path / identity helpers ──

        public static void CleanArtifacts(string repoRoot)
        {
            var artifactsDir = Path.Combine(repoRoot, "artifacts");

            if (Directory.Exists(artifactsDir))
            {
                Directory.Delete(artifactsDir, recursive: true);
            }

            Directory.CreateDirectory(artifactsDir);

            var nativeSmokeBuildDir = Path.Combine(repoRoot, "tests", "smoke-tests", "native-smoke", "build");

            if (Directory.Exists(nativeSmokeBuildDir))
            {
                Directory.Delete(nativeSmokeBuildDir, recursive: true);
            }
        }

        /// <summary>The arguments after the command name, in order, without the first <c>--</c> delimiter.</summary>
        public static string[] PassthroughArguments(CommandContext context)
        {
            var arguments = context.Arguments.Skip(1).ToList();
            var delimiter = arguments.IndexOf("--");

            if (delimiter >= 0)
            {
                arguments.RemoveAt(delimiter);
            }

            return [.. arguments];
        }

        // ── processes and Docker ──

        public static async Task<bool> CheckDockerDaemonAsync(CancellationToken cancellationToken)
        {
            var dockerProbe = await CaptureRunAsync("docker", ["version", "--format", "{{.Server.Version}}"], cancellationToken);

            if (dockerProbe.ExitCode != 0)
            {
                AnsiConsole.MarkupLine("[red]Docker daemon not reachable.[/] Start Docker Desktop / dockerd, then retry.");
                return false;
            }

            AnsiConsole.MarkupLine($"[green]Docker daemon ready[/] (server {Markup.Escape(dockerProbe.StdOut.Trim())}).");
            return true;
        }

        public static async Task<string?> ReadContainerImageAsync(string repoRoot, string linuxRid)
        {
            var manifestPath = Path.Combine(repoRoot, "build", "manifest.json");

            if (!File.Exists(manifestPath))
            {
                return null;
            }

            try
            {
                await using var stream = File.OpenRead(manifestPath);
                using var doc = await JsonDocument.ParseAsync(stream);

                if (!doc.RootElement.TryGetProperty("runtimes", out var runtimes))
                {
                    return null;
                }

                foreach (var runtime in runtimes.EnumerateArray())
                {
                    if (runtime.TryGetProperty("rid", out var rid) &&
                        rid.GetString() == linuxRid &&
                        runtime.TryGetProperty("container_image", out var image))
                    {
                        return image.GetString();
                    }
                }
            }
            catch (Exception ex)
            {
                AnsiConsole.MarkupLine($"[red]Manifest parse error:[/] {Markup.Escape(ex.Message)}");
            }

            return null;
        }

        public static async Task<(int ExitCode, string StdOut, string StdErr)> CaptureRunAsync(
            string executable, IEnumerable<string> args, CancellationToken cancellationToken, string? workingDirectory = null)
        {
            var stdOut = new StringBuilder();
            var stdErr = new StringBuilder();
            var cmd = Cli.Wrap(executable)
                .WithArguments(args)
                .WithValidation(CommandResultValidation.None)
                .WithStandardOutputPipe(PipeTarget.ToStringBuilder(stdOut))
                .WithStandardErrorPipe(PipeTarget.ToStringBuilder(stdErr));

            if (workingDirectory is not null)
            {
                cmd = cmd.WithWorkingDirectory(workingDirectory);
            }

            var result = await cmd.ExecuteAsync(cancellationToken);
            return (result.ExitCode, stdOut.ToString(), stdErr.ToString());
        }

        public static async Task<int> StreamRunAsync(
            string executable, IEnumerable<string> args, CancellationToken cancellationToken, string? workingDirectory = null)
        {
            var cmd = Cli.Wrap(executable)
                .WithArguments(args)
                .WithValidation(CommandResultValidation.None)
                .WithStandardOutputPipe(PipeTarget.ToDelegate(AnsiConsole.WriteLine))
                .WithStandardErrorPipe(PipeTarget.ToDelegate(AnsiConsole.WriteLine));

            if (workingDirectory is not null)
            {
                cmd = cmd.WithWorkingDirectory(workingDirectory);
            }

            var result = await cmd.ExecuteAsync(cancellationToken);
            return result.ExitCode;
        }

        /// <summary>Pure Cake passthrough — forwards output directly to the console, no log capture.</summary>
        public static async Task<int> RunCakePassthroughAsync(string[] cakeArgs)
        {
            var repoRoot = await ResolveRepoRootAsync();
            var fullArgs = BuildCakeArgList(repoRoot, cakeArgs);
            var displayCommand = "dotnet " + string.Join(' ', fullArgs.Select(QuoteArg));
            AnsiConsole.MarkupLine($"[grey]cmd:[/] [cyan]{Markup.Escape(displayCommand)}[/]");

            var result = await Cli.Wrap("dotnet")
                .WithArguments(fullArgs)
                .WithWorkingDirectory(repoRoot)
                .WithEnvironmentVariables(OwnBuildWorkers(repoRoot))
                .WithStandardOutputPipe(PipeTarget.ToDelegate(line => Console.Out.WriteLine(line)))
                .WithStandardErrorPipe(PipeTarget.ToDelegate(line => Console.Error.WriteLine(line)))
                .WithValidation(CommandResultValidation.None)
                .ExecuteAsync();

            return result.ExitCode;
        }

        public static async Task<string> ResolveRepoRootAsync()
        {
            var stdOut = new StringBuilder();
            var result = await Cli.Wrap("git")
                .WithArguments(["rev-parse", "--show-toplevel"])
                .WithStandardOutputPipe(PipeTarget.ToStringBuilder(stdOut))
                .WithValidation(CommandResultValidation.None)
                .ExecuteAsync();

            var output = stdOut.ToString().Trim();

            if (result.ExitCode != 0 || string.IsNullOrWhiteSpace(output))
            {
                throw new InvalidOperationException("Could not resolve repository root via git. Run from inside the repo.");
            }

            return output;
        }

        public static string ResolveHostRid()
        {
            string os;

            if (OperatingSystem.IsWindows())
            {
                os = "win";
            }
            else if (OperatingSystem.IsLinux())
            {
                os = "linux";
            }
            else if (OperatingSystem.IsMacOS())
            {
                os = "osx";
            }
            else
            {
                throw new PlatformNotSupportedException("Unknown OS for RID derivation.");
            }

            var arch = RuntimeInformation.OSArchitecture switch
            {
                Architecture.X64 => "x64",
                Architecture.Arm64 => "arm64",
                Architecture.X86 => "x86",
                Architecture.Arm => "arm",
                Architecture.Wasm or Architecture.S390x or Architecture.LoongArch64 or Architecture.Armv6
                    or Architecture.Ppc64le or Architecture.RiscV64 => throw UnsupportedArchitecture(RuntimeInformation.OSArchitecture),
                var other => throw UnsupportedArchitecture(other),
            };
            return $"{os}-{arch}";
        }

        private static PlatformNotSupportedException UnsupportedArchitecture(Architecture architecture) => new($"Unknown architecture '{architecture}'.");

        public static string ResolvePlatformTag()
        {
            if (OperatingSystem.IsWindows())
            {
                return "windows";
            }

            if (OperatingSystem.IsLinux())
            {
                return "linux";
            }

            if (OperatingSystem.IsMacOS())
            {
                return "macos";
            }

            return "unknown";
        }

        public static string LocalSuffix()
            => $"local.{DateTimeOffset.UtcNow.ToString("yyyyMMddTHHmmss", CultureInfo.InvariantCulture)}";

        public static string CreateLogDir(string repoRoot, string subcommandTag)
        {
            var platform = ResolvePlatformTag();
            var runId = DateTimeOffset.UtcNow.ToString("yyyyMMddTHHmmssZ", CultureInfo.InvariantCulture);
            var logDir = Path.Combine(repoRoot, ".logs", "tools", $"{platform}-{subcommandTag}-{runId}-{Guid.NewGuid().ToString("N")[..8]}");
            Directory.CreateDirectory(logDir);
            return logDir;
        }

        // ── manifest reading ──

        public sealed record PackageFamilyConfig(
            [property: JsonPropertyName("name")] string Name,
            [property: JsonPropertyName("managed_project")] string? ManagedProject,
            [property: JsonPropertyName("native_project")] string? NativeProject,
            [property: JsonPropertyName("library_ref")] string LibraryRef,
            [property: JsonIgnore] bool IsCore = false);

        public sealed record Library([property: JsonPropertyName("name")] string Name, [property: JsonPropertyName("core_lib")] bool IsCore);

        public sealed record ManifestConfig(
            [property: JsonPropertyName("package_families")] List<PackageFamilyConfig> PackageFamilies,
            [property: JsonPropertyName("library_manifests")] List<Library> Libraries);

        public static async Task<List<PackageFamilyConfig>> GetConcreteFamiliesAsync(string repoRoot)
        {
            var manifestPath = Path.Combine(repoRoot, "build", "manifest.json");

            if (!File.Exists(manifestPath))
            {
                throw new InvalidOperationException($"manifest.json not found at '{manifestPath}'.");
            }

            var json = await File.ReadAllTextAsync(manifestPath);
            var manifest = JsonSerializer.Deserialize<ManifestConfig>(json, ManifestJsonOptions)
                ?? throw new InvalidOperationException("Failed to deserialize manifest.json.");

            var core = manifest.Libraries.Single(library => library.IsCore);
            var families = manifest.PackageFamilies
                .Where(f => !string.IsNullOrWhiteSpace(f.ManagedProject) && !string.IsNullOrWhiteSpace(f.NativeProject))
                .Select(f => f with { IsCore = string.Equals(f.LibraryRef, core.Name, StringComparison.OrdinalIgnoreCase) })
                .OrderBy(f => f.Name, StringComparer.OrdinalIgnoreCase)
                .ToList();

            if (families.Count == 0)
            {
                throw new InvalidOperationException("No concrete families found in manifest.json (need both managed_project and native_project).");
            }

            return families;
        }

        // ── family naming (inline replica of FamilyIdentifierConventions) ──

        public static string ManagedPackageId(string familyIdentifier)
        {
            var (major, role) = ParseFamily(familyIdentifier);
            return $"Janset.SDL{major}.{role}";
        }

        public static string NativePackageId(string familyIdentifier)
        {
            var (major, role) = ParseFamily(familyIdentifier);
            return $"Janset.SDL{major}.{role}.Native";
        }

        public static string VersionPropertyName(string familyIdentifier)
        {
            var (major, role) = ParseFamily(familyIdentifier);
            return $"JansetSdl{major}{role}PackageVersion";
        }

        private static (string Major, string Role) ParseFamily(string familyIdentifier)
        {
            var dashIndex = familyIdentifier.IndexOf('-', StringComparison.Ordinal);

            if (dashIndex <= 0 || dashIndex >= familyIdentifier.Length - 1)
            {
                throw new ArgumentException($"Family identifier must follow 'sdl<major>-<role>' format. Got: '{familyIdentifier}'.", nameof(familyIdentifier));
            }

            var sdlPart = familyIdentifier[..dashIndex];
            var role = familyIdentifier[(dashIndex + 1)..];

            if (!sdlPart.StartsWith("sdl", StringComparison.OrdinalIgnoreCase) || sdlPart.Length <= 3)
            {
                throw new ArgumentException($"Family identifier prefix must be 'sdl<major>'. Got: '{sdlPart}'.", nameof(familyIdentifier));
            }

            var major = sdlPart[3..];

            if (!major.All(char.IsDigit))
            {
                throw new ArgumentException($"SDL major must be all digits. Got: '{major}'.", nameof(familyIdentifier));
            }

            return (major, ToPascalCase(role));
        }

        private static string ToPascalCase(string value)
        {
            if (string.IsNullOrEmpty(value))
            {
                return value;
            }

            return string.Create(value.Length, value, static (span, source) =>
            {
                source.AsSpan().CopyTo(span);
                span[0] = char.ToUpperInvariant(span[0]);

                for (var i = 1; i < span.Length; i++)
                {
                    span[i] = char.ToLowerInvariant(span[i]);
                }
            });
        }

        // ── Janset.Local.props writing ──

        public static string LocalPropsPath(string repoRoot) => Path.Combine(repoRoot, "build", "msbuild", "Janset.Local.props");

        public static Task WriteLocalPropsAsync(string repoRoot, string feedPath, IReadOnlyDictionary<string, string> versions) =>
            WritePropsFileAsync(LocalPropsPath(repoRoot), feedPath, versions);

        public static async Task WritePropsFileAsync(string targetPath, string feedPath, IReadOnlyDictionary<string, string> versions)
        {
            var propertyGroup = new XElement("PropertyGroup",
                new XElement("LocalPackageFeed", feedPath));

            foreach (var pair in versions.OrderBy(p => p.Key, StringComparer.OrdinalIgnoreCase))
            {
                var propName = VersionPropertyName(pair.Key);
                propertyGroup.Add(new XElement(propName, pair.Value));
            }

            var document = new XDocument(
                new XDeclaration("1.0", "utf-8", null),
                new XElement("Project", propertyGroup));

            var targetDir = Path.GetDirectoryName(targetPath)!;

            if (!Directory.Exists(targetDir))
            {
                Directory.CreateDirectory(targetDir);
            }

            await File.WriteAllTextAsync(targetPath, string.Concat(document.Declaration?.ToString(), "\n", document.ToString()),
                new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
        }

        // ── versions.json writing / reading ──

        public static async Task WriteVersionsJsonAsync(string targetDir, SortedDictionary<string, string> sorted)
        {
            var targetPath = Path.Combine(targetDir, "versions.json");
            var json = JsonSerializer.Serialize(sorted, VersionsJsonOptions);
            await File.WriteAllTextAsync(targetPath, json + Environment.NewLine, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
        }

        public static async Task<IReadOnlyDictionary<string, string>> ReadVersionsFromJsonAsync(string path)
        {
            var json = await File.ReadAllTextAsync(path);
            var versions = JsonSerializer.Deserialize<Dictionary<string, string>>(json)
                           ?? [with(StringComparer.Ordinal)];
            return new SortedDictionary<string, string>(versions, StringComparer.OrdinalIgnoreCase);
        }

        public static string[] ExpectedNupkgPaths(string packagesDir, string familyName, string version)
        {
            return
            [
                Path.Combine(packagesDir, $"{ManagedPackageId(familyName)}.{version}.nupkg"),
                Path.Combine(packagesDir, $"{NativePackageId(familyName)}.{version}.nupkg"),
            ];
        }

        // ── Cake process execution (CliWrap) ──

        public sealed record StepResult(string Label, int ExitCode, TimeSpan Duration, string? LogPath = null)
        {
            public bool Succeeded => ExitCode == 0;
        }

        /// <summary>Run a Cake target without per-step log persistence (used by setup).</summary>
        public static async Task<bool> RunCakeStepAsync(
            List<StepResult> results, string repoRoot, string label, IReadOnlyList<string> cakeArgs, bool verbose)
        {
            var stepNumber = results.Count + 1;
            AnsiConsole.Write(new Rule(string.Create(CultureInfo.CurrentCulture, $"[yellow]{stepNumber:00}. {Markup.Escape(label)}[/]")).RuleStyle("grey").LeftJustified());

            var fullArgs = BuildCakeArgList(repoRoot, cakeArgs);
            var displayCommand = "dotnet " + string.Join(' ', fullArgs.Select(QuoteArg));
            AnsiConsole.MarkupLine($"[grey]cmd:[/] [cyan]{Markup.Escape(displayCommand)}[/]");

            var stopwatch = Stopwatch.StartNew();
            CommandResult result;

            if (verbose)
            {
                // Per-step log under a run-specific subdir so concurrent setup invocations
                // never overwrite each other's log files.
                var runId = DateTimeOffset.UtcNow.ToString("yyyyMMddTHHmmssZ", CultureInfo.InvariantCulture);
                var logPath = Path.Combine(repoRoot, ".logs", "tools", $"setup-{runId}",
                    string.Create(CultureInfo.InvariantCulture, $"{stepNumber:00}-{SanitizeForFile(label)}.log"));
                var logDir = Path.GetDirectoryName(logPath)!;

                if (!Directory.Exists(logDir))
                {
                    Directory.CreateDirectory(logDir);
                }

                result = await Cli.Wrap("dotnet")
                    .WithArguments(fullArgs)
                    .WithWorkingDirectory(repoRoot)
                    .WithStandardOutputPipe(CreateLineLogPipe(logPath, Console.Out))
                    .WithStandardErrorPipe(CreateLineLogPipe(logPath, Console.Error))
                    .WithValidation(CommandResultValidation.None)
                    .ExecuteAsync();
            }
            else
            {
                // Explicit null-stream pipes prevent the child process from deadlocking
                // when it writes enough stdout/stderr to fill the OS pipe buffer.
                // CliWrap's default PipeTarget.Null does not open the stream at all,
                // which is functionally equivalent for most processes but risky for
                // high-output Cake targets. See https://github.com/Tyrrrz/CliWrap/issues/145.
                result = await Cli.Wrap("dotnet")
                    .WithArguments(fullArgs)
                    .WithWorkingDirectory(repoRoot)
                    .WithStandardOutputPipe(PipeTarget.ToStream(Stream.Null))
                    .WithStandardErrorPipe(PipeTarget.ToStream(Stream.Null))
                    .WithValidation(CommandResultValidation.None)
                    .ExecuteAsync();
            }

            stopwatch.Stop();
            var stepResult = new StepResult(label, result.ExitCode, stopwatch.Elapsed);
            results.Add(stepResult);

            if (stepResult.Succeeded)
            {
                AnsiConsole.MarkupLine(string.Create(CultureInfo.CurrentCulture, $"[green]OK[/]   ({stopwatch.Elapsed.TotalSeconds:F1}s)"));
            }
            else
            {
                AnsiConsole.MarkupLine(string.Create(CultureInfo.CurrentCulture, $"[red]FAIL[/] ({stopwatch.Elapsed.TotalSeconds:F1}s)"));
            }

            AnsiConsole.WriteLine();

            return stepResult.Succeeded;
        }

        /// <summary>Run a Cake target WITH per-step log. Returns true if step passed.</summary>
        public static async Task<bool> RunCakeStepWithLogAsync(
            List<StepResult> results, string repoRoot, string logDir, string label, IReadOnlyList<string> cakeArgs, bool verbose)
        {
            var stepNumber = results.Count + 1;
            var logPath = Path.Combine(logDir, string.Create(CultureInfo.InvariantCulture, $"{stepNumber:00}-{SanitizeForFile(label)}.log"));

            AnsiConsole.Write(new Rule(string.Create(CultureInfo.CurrentCulture, $"[yellow]{stepNumber:00}. {Markup.Escape(label)}[/]")).RuleStyle("grey").LeftJustified());

            var fullArgs = BuildCakeArgList(repoRoot, cakeArgs);
            var displayCommand = "dotnet " + string.Join(' ', fullArgs.Select(QuoteArg));
            AnsiConsole.MarkupLine($"[grey]cmd:[/] [cyan]{Markup.Escape(displayCommand)}[/]");

            var stopwatch = Stopwatch.StartNew();
            var result = await Cli.Wrap("dotnet")
                .WithArguments(fullArgs)
                .WithWorkingDirectory(repoRoot)
                .WithEnvironmentVariables(OwnBuildWorkers(repoRoot))
                .WithStandardOutputPipe(CreateLineLogPipe(logPath, verbose ? Console.Out : null))
                .WithStandardErrorPipe(CreateLineLogPipe(logPath, verbose ? Console.Error : null))
                .WithValidation(CommandResultValidation.None)
                .ExecuteAsync();
            stopwatch.Stop();

            var stepResult = new StepResult(label, result.ExitCode, stopwatch.Elapsed, logPath);
            results.Add(stepResult);

            if (stepResult.Succeeded)
            {
                AnsiConsole.MarkupLine(string.Create(CultureInfo.CurrentCulture,
                    $"[green]OK[/]   ({stopwatch.Elapsed.TotalSeconds:F1}s) → [grey]{Markup.Escape(logPath)}[/]"));
            }
            else
            {
                AnsiConsole.MarkupLine(string.Create(CultureInfo.CurrentCulture,
                    $"[red]FAIL[/] ({stopwatch.Elapsed.TotalSeconds:F1}s) → [cyan]{Markup.Escape(logPath)}[/]"));
            }

            AnsiConsole.WriteLine();

            return stepResult.Succeeded;
        }

        /// <summary>MSBuild connects only to workers with the same value. A worker of another checkout can end in the middle of a build and fail it without a message.</summary>
        private static Dictionary<string, string?> OwnBuildWorkers(string repoRoot) =>
            new(StringComparer.Ordinal) { ["MSBUILDNODEHANDSHAKESALT"] = Environment.GetEnvironmentVariable("MSBUILDNODEHANDSHAKESALT") ?? repoRoot };

        private static List<string> BuildCakeArgList(string repoRoot, IReadOnlyList<string> cakeArgs)
        {
            var fullArgs = new List<string>(7 + cakeArgs.Count)
            {
                "run",
                "--project", Path.Combine(repoRoot, "build", "_build", "Build.csproj"),
                "--configuration", "Release",
                "--",
            };
            fullArgs.AddRange(cakeArgs);
            return fullArgs;
        }

        // ── NuGet protocol helpers ──

        public const string GitHubPackagesFeedUrl = "https://nuget.pkg.github.com/janset2d/index.json";

        public static string? ResolveGitHubToken()
        {
            foreach (var envVar in new[] { "GH_TOKEN", "GITHUB_TOKEN" })
            {
                var value = Environment.GetEnvironmentVariable(envVar);

                if (!string.IsNullOrWhiteSpace(value))
                {
                    return value;
                }
            }

            return null;
        }

        public static SourceRepository GetPackageSource(string feedUrl, string? authToken)
        {
            var packageSource = new PackageSource(feedUrl);

            if (authToken is not null)
            {
                packageSource.Credentials = new PackageSourceCredential(
                    source: feedUrl,
                    username: "anonymous",
                    passwordText: authToken,
                    isPasswordClearText: true,
                    validAuthenticationTypesText: null);
            }

            return Repository.Factory.GetCoreV3(packageSource);
        }

        public static string DescribeNuGetFailure(Exception exception, string feed)
        {
            var exceptions = FlattenExceptions(exception).ToList();
            var message = string.Join(" | ", exceptions.Select(static ex => ex.Message));

            if (feed == GitHubPackagesFeedUrl && (message.Contains("401", StringComparison.Ordinal) ||
                message.Contains("403", StringComparison.Ordinal)))
            {
                return "GitHub Packages refused access. Use a Classic PAT with read:packages.";
            }

            return $"Setup from {feed} failed. {message}";
        }

        // ── UI helpers ──

        public static void PrintSummaryTable(List<StepResult> results, TimeSpan totalDuration)
        {
            if (results.Count == 0)
            {
                return;
            }

            var table = new Table().RoundedBorder().BorderColor(Color.Grey);
            table.AddColumn("#");
            table.AddColumn("Stage");
            table.AddColumn(new TableColumn("Status").Centered());
            table.AddColumn(new TableColumn("Duration").RightAligned());

            for (var i = 0; i < results.Count; i++)
            {
                var r = results[i];
                var status = r.Succeeded ? "[green]PASS[/]" : string.Create(CultureInfo.CurrentCulture, $"[red]FAIL (exit {r.ExitCode})[/]");
                table.AddRow(
                    (i + 1).ToString(CultureInfo.InvariantCulture),
                    Markup.Escape(r.Label),
                    status,
                    string.Create(CultureInfo.CurrentCulture, $"{r.Duration.TotalSeconds:F1}s"));
            }

            var failed = results.Count(static r => !r.Succeeded);
            var passed = results.Count - failed;
            var headerColor = failed == 0 ? "green" : "red";
            var headerText = failed == 0 ? "All stages passed" : string.Create(CultureInfo.CurrentCulture, $"{failed} stage(s) failed");

            AnsiConsole.Write(new Panel(table)
                .Header(string.Create(CultureInfo.CurrentCulture,
                    $"[{headerColor}]{headerText}[/] — [grey]{passed}/{results.Count} passed · total {totalDuration.TotalSeconds:F1}s[/]"))
                .BorderColor(failed == 0 ? Color.Green : Color.Red));
        }

        private static string SanitizeForFile(string value)
        {
            var sanitized = new StringBuilder(value.Length);

            foreach (var ch in value)
            {
                sanitized.Append(char.IsLetterOrDigit(ch) || ch is '-' or '_' ? ch : '-');
            }

            return sanitized.ToString();
        }

        private static string QuoteArg(string argument)
            => argument.Contains(' ', StringComparison.Ordinal) ? $"\"{argument}\"" : argument;

        public static string BuildStepLogPath(string logDir, int stepNumber, string label)
            => Path.Combine(logDir, string.Create(CultureInfo.InvariantCulture, $"{stepNumber:00}-{SanitizeForFile(label)}.log"));

        private static PipeTarget CreateLineLogPipe(string logPath, TextWriter? consoleWriter)
        {
            var sync = LineLogLocks.GetOrAdd(logPath, static _ => new Lock());
            return PipeTarget.ToDelegate(line =>
            {
                lock (sync)
                {
                    File.AppendAllText(logPath, line + Environment.NewLine, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
                }

                consoleWriter?.WriteLine(line);
            });
        }

        private static IEnumerable<Exception> FlattenExceptions(Exception exception)
        {
            for (var current = exception; current is not null; current = current.InnerException!)
            {
                yield return current;
            }
        }

        private static readonly System.Collections.Concurrent.ConcurrentDictionary<string, Lock> LineLogLocks = new(StringComparer.OrdinalIgnoreCase);
    }
}
