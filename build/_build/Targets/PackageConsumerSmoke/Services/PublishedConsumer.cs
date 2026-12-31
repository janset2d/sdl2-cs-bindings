using Build.Data.ProjectMetadata;
using Build.Data.Versions;
using Build.Host.Cake;
using Build.Host.Paths;
using Build.Host.Runtime;
using Build.Validation.Conventions;
using Cake.Common.IO;
using Cake.Core;
using Cake.Core.IO;
using NuGet.Frameworks;
using NuGet.Versioning;

namespace Build.Targets.PackageConsumerSmoke.Services;

internal sealed class PublishedConsumer(
    ICakeContext context, IPathService paths, IRuntimeProfile runtime, DotNetSmokeRunner runner, IVersionFileRepository versionFiles) : IPublishedConsumer
{
    private string RuntimeFolder => $"runtimes/{runtime.Rid}/native";
    private string ForeignName => runtime.Family switch
    {
        RuntimeFamily.Windows => "unrelated.dll",
        RuntimeFamily.OSX => "libunrelated.dylib",
        RuntimeFamily.Linux => "libunrelated.so",
        _ => throw new PlatformNotSupportedException(runtime.Rid),
    };

    internal static string[] PublishFrameworks(EvaluatedProjectMetadata metadata) =>
        [.. metadata.TargetFrameworks.Where(tfm => NuGetFramework.ParseFolder(tfm).Framework == FrameworkConstants.FrameworkIdentifiers.NetCoreApp)];

    internal static string RequireFramework(IReadOnlyList<string> frameworks, string property, string value) =>
        frameworks.SingleOrDefault(tfm => tfm == value)
            ?? throw new CakeException($"{property} '{value}' is missing from the published frameworks: {string.Join(", ", frameworks)}.");

    public async Task RunAsync(
        DirectoryPath root, EvaluatedProjectMetadata metadata, PackageFamilyVersionSet versions, string core,
        IReadOnlyDictionary<string, string> environment, string configuration)
    {
        var source = paths.SmokeTestsRoot.Combine("package-smoke");
        var project = root.Combine("consumer");
        context.EnsureDirectoryExists(project);

        context.CopyFile(source.CombineWithFilePath("Consumer.csproj.in"), project.CombineWithFilePath("Consumer.csproj"));

        foreach (var file in new[] { "Directory.Build.props", "Directory.Build.targets", "Directory.Packages.props" })
        {
            await context.WriteAllTextAsync(project.CombineWithFilePath(file), "<Project />");
        }

        var current = versions.Families.ToDictionary(family => family.Value, family => versions.RequireVersion(family).ToNormalizedString(), StringComparer.Ordinal);
        var archive = versionFiles.Load(source.CombineWithFilePath("preview1-versions.json"));
        var previous = root.Combine("previous");
        await new PreviousWave(context, runtime).CreateAsync(paths, previous, current);
        var priorVersion = NuGetVersion.Parse(PreviousWave.Version);
        var older = versions.Select(item => item with { Version = priorVersion }).ToArray();
        var prior = runner.RestoreArguments(previous, older).Render();
        var wave = runner.RestoreArguments(paths.PackagesOutput, versions).Render();
        var priorFiles = Packages(older, previous);
        var currentFiles = Packages(versions, paths.PackagesOutput);
        var wrongCore = new Dictionary<string, string>(priorFiles, StringComparer.Ordinal) { [core] = currentFiles[core] };

        var frameworks = PublishFrameworks(metadata);
        var primary = RequireFramework(frameworks, nameof(metadata.DefaultTargetFramework), metadata.DefaultTargetFramework);

        foreach (var tfm in frameworks)
        {
            var options = $"-p:ConsumerSource=\"{source}\" -p:ConsumerFramework={tfm} -p:Configuration={configuration} -p:UseSharedCompilation=false";
            var build = project.Combine($"bin/{configuration}/{tfm}");
            var publish = root.Combine($"publish/{tfm}");

            await CheckOutputAsync(project, publish, $"publish {options} {prior} -o \"{publish}\"", RuntimeFolder);
            Run(build, environment, priorFiles);
            Run(publish, environment, priorFiles);
            Run(publish, environment, wrongCore, ["Wrong native bytes", FamilyIdentifierConventions.NativePackageId(core)]);

            await CheckOutputAsync(project, build, $"build {options} {wave}", RuntimeFolder);
            Run(build, environment, currentFiles);
            await PublishCurrentAsync(publish, $"{options} {wave}", RuntimeFolder);
            await CheckMixAsync(project, build, publish, versions, archive, new PackageFamilyId(core), options);

            var target = $"-r {runtime.Rid} --self-contained false";
            var specific = $"{options} {wave} {target}";
            var flat = publish.Combine(runtime.Rid);
            var output = build.Combine(runtime.Rid);

            if (tfm == primary)
            {
                await CheckOutputAsync(project, flat, $"publish {options} {prior} {target} -o \"{flat}\"", string.Empty);
                Run(output, environment, priorFiles);
                Run(flat, environment, priorFiles);
                await CheckLibraryAsync(source, project, $"{options} {wave}", currentFiles, currentFiles[core], environment);
            }

            await CheckOutputAsync(project, output, $"build {specific}", string.Empty);
            Run(output, environment, currentFiles);
            await PublishCurrentAsync(flat, specific, string.Empty);

            var single = root.Combine($"single/{tfm}");
            var bundle = "-p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true --self-contained true";
            Execute(project, $"publish {options} {wave} -r {runtime.Rid} {bundle} -o \"{single}\"");
            var program = context.GetFiles($"{single}/*").Single();
            runner.Execute(program.FullPath, "single file", PackageArguments(currentFiles), single, true, environment);

            async Task PublishCurrentAsync(DirectoryPath folder, string arguments, string nativeFolder)
            {
                for (var pass = 0; pass < (tfm == primary ? 2 : 1); pass++)
                {
                    await CheckOutputAsync(project, folder, $"publish {arguments} -o \"{folder}\"", nativeFolder);
                    Run(folder, environment, currentFiles);
                }
            }
        }
    }

    private async Task CheckLibraryAsync(DirectoryPath source, DirectoryPath project, string options,
        Dictionary<string, string> files, string coreFile, IReadOnlyDictionary<string, string> environment)
    {
        var cases = project.Combine("Cases");
        context.CopyDirectory(source.Combine("Cases"), cases);
        context.CopyFile(source.CombineWithFilePath("PictureTests.csproj.in"), cases.CombineWithFilePath("PictureTests.csproj"));
        context.CopyFileToDirectory(paths.RepoRoot.CombineWithFilePath("Directory.Packages.props"), cases);
        var library = await context.ReadAllTextAsync(cases.CombineWithFilePath("Library/Library.csproj"));
        var package = SmokeScopeComparator.ParseJansetPackageReferences(library).Single();
        var satellite = files.Keys.Single(key => string.Equals(FamilyIdentifierConventions.ManagedPackageId(key), package, StringComparison.OrdinalIgnoreCase));
        var test = new ProcessArgumentBuilder()
            .Append($"test --project PictureTests.csproj {options} -r {runtime.Rid}")
            .Append("-p:ImplicitUsings=enable -p:Nullable=enable -p:ManagePackageVersionsCentrally=true")
            .AppendQuoted($"-p:RestoreAdditionalProjectSources={paths.PackagesOutput}")
            .Append($"--zero-tests-policy strict --test-parameter expected-architecture={runtime.Rid.Split('-')[^1]}")
            .AppendSwitchQuoted("--test-parameter", $"core={coreFile}")
            .AppendSwitchQuoted("--test-parameter", $"satellite={files[satellite]}");
        runner.RunSmokeForTfm($"transitive {package} through a class library", test, cases, environment);
    }

    private async Task CheckMixAsync(DirectoryPath project, DirectoryPath build, DirectoryPath publish,
        PackageFamilyVersionSet current, PackageFamilyVersionSet archive, PackageFamilyId core, string options)
    {
        foreach (var oldCore in new[] { true, false })
        {
            PackageFamilyId[] old = oldCore ? [core] : [.. archive.Families.Where(key => key != core)];
            var mixed = current
                .Where(item => !old.Contains(item.Family))
                .Concat(old.Select(id => new PackageFamilyVersion(id, archive.RequireVersion(id))));

            // Local and CI versions sort below preview.1, release versions above it. Only a direct Core pin below the satellite's minimum triggers NU1605.
            var (direct, satellites) = oldCore ? (archive, current) : (current, archive);
            var downgrade = direct.RequireVersion(core) < satellites.RequireVersion(core);
            var restore = runner.RestoreArguments(paths.PackagesOutput, mixed);
            var args = $"{options} {restore.Render()}" + (downgrade ? " -p:NoWarn=NU1605" : string.Empty);
            string[] guard = ["JANSET_SDL_NATIVE_MIX", .. old.Select(id => FamilyIdentifierConventions.NativePackageId(id))];
            Execute(project, $"restore {args}");
            await CheckOutputAsync(project, publish, $"publish --no-build {args} -o \"{publish}\"", RuntimeFolder, guard);
            await CheckOutputAsync(project, build, $"build --no-restore {args}", RuntimeFolder, guard);
            await CheckOutputAsync(project, publish, $"publish --no-restore {args} -o \"{publish}\"", RuntimeFolder, guard);
        }
    }

    private async Task CheckOutputAsync(DirectoryPath project, DirectoryPath folder, string command, string subfolder, string[]? guard = null)
    {
        var foreign = folder.CombineWithFilePath(string.IsNullOrEmpty(subfolder) ? ForeignName : $"{subfolder}/{ForeignName}");
        const string content = "another package owns this file";
        await context.WriteAllTextAsync(foreign, content);
        Execute(project, command, guard);

        await using var file = context.FileSystem.GetFile(foreign).OpenRead();
        using var bytes = new MemoryStream();
        await file.CopyToAsync(bytes);

        if (!bytes.ToArray().AsSpan().SequenceEqual(System.Text.Encoding.UTF8.GetBytes(content)))
        {
            throw new CakeException($"{command} changed {foreign}.");
        }
    }

    private void Execute(DirectoryPath project, string command, string[]? guard = null) =>
        runner.Execute("dotnet", command, new ProcessArgumentBuilder().Append(command), project, true, null, guard);

    private void Run(DirectoryPath folder, IReadOnlyDictionary<string, string> environment, Dictionary<string, string> files, string[]? error = null)
    {
        var host = environment.TryGetValue("DOTNET_ROOT_X86", out var x86) ? $"{x86}/dotnet.exe" : "dotnet";
        var args = PackageArguments(files, new ProcessArgumentBuilder().Append("Consumer.dll"));
        runner.Execute(host, $"Consumer.dll in {folder}", args, folder, true, environment, error);
    }

    private Dictionary<string, string> Packages(IEnumerable<PackageFamilyVersion> versions, DirectoryPath feed) =>
        versions.ToDictionary(
            item => item.Family.Value,
            item => $"{feed}/{paths.GetPackageOutputFile(FamilyIdentifierConventions.NativePackageId(item.Family.Value), item.Version.ToNormalizedString()).GetFilename()}",
            StringComparer.Ordinal);

    private static ProcessArgumentBuilder PackageArguments(Dictionary<string, string> files, ProcessArgumentBuilder? args = null)
    {
        args ??= new ProcessArgumentBuilder();

        foreach (var path in files.Values)
        {
            args.AppendQuoted(path);
        }

        return args;
    }
}
