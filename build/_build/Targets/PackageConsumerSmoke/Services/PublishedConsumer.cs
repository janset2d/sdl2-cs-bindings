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

internal sealed class PublishedConsumer(ICakeContext context, IPathService paths, IRuntimeProfile runtime, DotNetSmokeRunner runner) : IPublishedConsumer
{
    private const string Core = "sdl2-core";
    private static readonly Dictionary<string, string> Preview = new(StringComparer.Ordinal)
    {
        [Core] = "2.32.0-preview.1",
        ["sdl2-image"] = "2.8.0-preview.1",
        ["sdl2-mixer"] = "2.8.0-preview.1",
        ["sdl2-ttf"] = "2.24.0-preview.1",
        ["sdl2-gfx"] = "1.1.0-preview.1",
        ["sdl2-net"] = "2.2.0-preview.1",
    };

    private string RuntimeFolder => $"runtimes/{runtime.Rid}/native";
    private string ForeignName => runtime.Family switch
    {
        RuntimeFamily.Windows => "unrelated.dll",
        RuntimeFamily.OSX => "libunrelated.dylib",
        RuntimeFamily.Linux => "libunrelated.so",
        _ => throw new PlatformNotSupportedException(runtime.Rid),
    };

    public async Task RunAsync(
        DirectoryPath root, EvaluatedProjectMetadata metadata, PackageFamilyVersionSet versions, IReadOnlyDictionary<string, string> environment, string configuration)
    {
        var frameworks = metadata.TargetFrameworks.Where(tfm => NuGetFramework.ParseFolder(tfm).Framework == FrameworkConstants.FrameworkIdentifiers.NetCoreApp).ToArray();

        if (!frameworks.Contains(metadata.DefaultTargetFramework, StringComparer.Ordinal))
        {
            throw new CakeException($"DefaultTargetFramework '{metadata.DefaultTargetFramework}' is missing from the published frameworks [{string.Join(", ", frameworks)}].");
        }

        var source = paths.SmokeTestsRoot.Combine("package-smoke");
        var project = root.Combine("consumer");
        context.EnsureDirectoryExists(project);

        context.CopyFile(source.CombineWithFilePath("Consumer.csproj.in"), project.CombineWithFilePath("Consumer.csproj"));

        foreach (var file in new[] { "Directory.Build.props", "Directory.Build.targets", "Directory.Packages.props" })
        {
            await context.WriteAllTextAsync(project.CombineWithFilePath(file), "<Project />");
        }

        var current = versions.Families.ToDictionary(family => family.Value, family => versions.RequireVersion(family).ToNormalizedString(), StringComparer.Ordinal);
        var previous = root.Combine("previous");
        await new PreviousWave(context, runtime).CreateAsync(paths.PackagesOutput, previous, current);
        var older = current.ToDictionary(item => item.Key, _ => PreviousWave.Version, StringComparer.Ordinal);
        var prior = Arguments(older, previous);
        var wave = Arguments(current, paths.PackagesOutput);
        var priorFiles = Packages(older, previous);
        var currentFiles = Packages(current, paths.PackagesOutput);
        var wrongCore = new Dictionary<string, string>(priorFiles, StringComparer.Ordinal) { [Core] = currentFiles[Core] };
        var assets = paths.AbiTestsProject.GetDirectory().Combine("TestAssets");

        foreach (var tfm in frameworks)
        {
            var extended = tfm == metadata.DefaultTargetFramework;
            var options = $"-p:ConsumerSource=\"{source}\" -p:ConsumerFramework={tfm} -p:RestorePackagesPath=\"{root}/packages-cache\" " +
                $"-p:Configuration={configuration} -p:UseSharedCompilation=false -p:ConsumerAssets=\"{assets}\"";
            var build = project.Combine($"bin/{configuration}/{tfm}");
            var publish = root.Combine($"publish/{tfm}");

            if (extended)
            {
                CheckLibrary(source, project, $"{options} {wave}", current);
            }

            foreach (var portable in new[] { true, false })
            {
                var target = portable ? string.Empty : $"-r {runtime.Rid} --self-contained false";
                var native = portable ? RuntimeFolder : string.Empty;
                var output = portable ? build : build.Combine(runtime.Rid);
                var folder = portable ? publish : publish.Combine(runtime.Rid);

                if (portable || extended)
                {
                    await CheckOutputAsync(project, folder, $"publish {options} {prior} {target} -o \"{folder}\"", native);
                    Run(output, environment, priorFiles);
                    Run(folder, environment, priorFiles);
                    Run(folder, environment, wrongCore, ["Wrong native bytes", FamilyIdentifierConventions.NativePackageId(Core)]);
                }

                await CheckOutputAsync(project, output, $"build {options} {wave} {target}", native);
                Run(output, environment, currentFiles);

                for (var pass = 0; pass < (extended ? 2 : 1); pass++)
                {
                    await CheckOutputAsync(project, folder, $"publish {options} {wave} {target} -o \"{folder}\"", native);
                    Run(folder, environment, currentFiles);
                }
            }

            await CheckMixAsync(project, build, publish, current, options);
            var single = root.Combine($"single/{tfm}");
            var bundle = "-p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true --self-contained true";
            Execute(project, $"publish {options} {wave} -r {runtime.Rid} {bundle} -o \"{single}\"");
            var program = context.GetFiles($"{single}/*").Single();
            runner.Execute(program.FullPath, "single file", PackageArguments(currentFiles), single, true, environment);
        }
    }

    private void CheckLibrary(DirectoryPath source, DirectoryPath project, string options, IReadOnlyDictionary<string, string> current)
    {
        var cases = project.Combine("Cases");
        context.CopyDirectory(source.Combine("Cases"), cases);
        context.CopyFileToDirectory(source.CombineWithFilePath("NativeProof.targets"), project);
        var smoke = paths.PackageConsumerSmokeProject;
        context.CopyFiles([smoke, paths.RepoRoot.CombineWithFilePath("Directory.Packages.props")], cases);
        var image = current.Keys.Single(key => FamilyIdentifierConventions.Parse(key).Role == "Image");
        var picture = $"--project {smoke.GetFilename()} {options} -p:ImplicitUsings=enable -p:Nullable=enable -p:ManagePackageVersionsCentrally=true " +
            $"-p:ImagePackage={FamilyIdentifierConventions.ManagedPackageId(image)} -p:ImageVersion={current[image]} -p:RestoreAdditionalProjectSources=\"{paths.PackagesOutput}\"";
        Execute(cases, $"run {picture} -p:PictureTest=false");
        Execute(cases, $"test {picture} -p:PictureTest=true --zero-tests-policy strict");
    }

    private async Task CheckMixAsync(DirectoryPath project, DirectoryPath build, DirectoryPath publish, Dictionary<string, string> current, string options)
    {
        foreach (var oldCore in new[] { true, false })
        {
            string[] old = oldCore ? [Core] : [.. Preview.Keys.Where(key => key != Core)];
            var mixed = new Dictionary<string, string>(current, StringComparer.Ordinal);

            foreach (var key in old)
            {
                mixed[key] = Preview[key];
            }

            // Local and CI versions sort below preview.1 and releases above. Only the downgrade needs the exception in this throwaway project.
            var downgrade = NuGetVersion.Parse(mixed[Core]) < NuGetVersion.Parse(oldCore ? current[Core] : Preview[Core]);
            var args = $"{options} {Arguments(mixed, paths.PackagesOutput)}" + (downgrade ? " -p:NoWarn=NU1605" : string.Empty);
            string[] guard = ["JANSET_SDL_NATIVE_MIX", .. old.Select(FamilyIdentifierConventions.NativePackageId)];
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

    private static Dictionary<string, string> Packages(Dictionary<string, string> versions, DirectoryPath feed) =>
        versions.ToDictionary(item => item.Key, item => $"{feed}/{FamilyIdentifierConventions.NativePackageId(item.Key)}.{item.Value}.nupkg", StringComparer.Ordinal);

    private static ProcessArgumentBuilder PackageArguments(Dictionary<string, string> files, ProcessArgumentBuilder? args = null)
    {
        args ??= new ProcessArgumentBuilder();

        foreach (var path in files.Values)
        {
            args.AppendQuoted(path);
        }

        return args;
    }

    private static string Arguments(Dictionary<string, string> versions, DirectoryPath feed) =>
        $"-p:ConsumerFeed=\"{feed}\" " + string.Join(' ', versions.Select(item => $"-p:{FamilyIdentifierConventions.VersionPropertyName(item.Key)}={item.Value}"));
}
