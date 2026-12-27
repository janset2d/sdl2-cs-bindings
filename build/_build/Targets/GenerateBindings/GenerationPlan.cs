using Build.Data.BindingGeneration.Models;
using Build.Host;
using Build.Tools.ClangSharp;
using Cake.Common.IO;
using Cake.Core;
using Cake.Core.IO;

namespace Build.Targets.GenerateBindings;

internal sealed class GenerationPlan(BuildContext context, BindingGenerationSettings settings, IReadOnlyList<BindingGenerationConfig> families)
{
    private DirectoryPath? _stagedHeaders;

    public static IReadOnlyList<string> Codegens { get; } = ["Compat", "Modern"];
    public IReadOnlyList<BindingGenerationConfig> Families { get; } = families;
    public BindingGenerationSettings Settings { get; } = settings;
    public DirectoryPath ShimRoot { get; } = context.Paths.RepoRoot.Combine(settings.PlatformHeaderShimsDir);

    public static DirectoryPath StagedRoot(DirectoryPath staging, BindingGenerationConfig family)
        => staging.Combine(new FilePath(family.GenerationProject).GetDirectory().GetDirectoryName()).Combine("Generated");

    public static string[] Headers(BindingGenerationConfig family)
        => [.. (family.HeaderSet ?? throw new CakeException($"Family '{family.FamilyId}' has no header_set.")).Headers
            .OrderBy(header => header.Order)
            .Select(header => header.Name)
            .Concat(family.MacroHeader is { } macros ? [new FilePath(macros).GetFilename().FullPath] : [])];

    public DirectoryPath IncludeDirectory(BindingGenerationConfig family)
        => (_stagedHeaders ?? context.Paths.GetVcpkgInstalledTripletDir(context.Runtime.Triplet)).Combine(family.HeaderSet!.IncludeDir);

    /// <summary>The header of a family's macros is ours and stays in the repository. All others are SDL's.</summary>
    public FilePath HeaderFile(BindingGenerationConfig family, string header) =>
        family.MacroHeader is { } macros && new FilePath(macros).GetFilename().FullPath == header
            ? context.Paths.RepoRoot.CombineWithFilePath(macros)
            : IncludeDirectory(family).CombineWithFilePath(header);

    /// <summary>
    /// vcpkg writes SDL_config.h for each system, and SDL includes it from its own folder, before any include path. So the
    /// parse reads a copy of the installed headers that has ours.
    /// </summary>
    public void StageHeaders(DirectoryPath staging)
    {
        foreach (var family in Families.DistinctBy(family => family.HeaderSet!.IncludeDir, StringComparer.Ordinal))
        {
            var target = staging.Combine(family.HeaderSet!.IncludeDir);
            context.CopyDirectory(IncludeDirectory(family), target);
            context.CopyFile(ShimRoot.CombineWithFilePath("SDL_config.h"), target.CombineWithFilePath("SDL_config.h"));
        }

        _stagedHeaders = staging;
    }

    public ClangSharpSettings Invocation(BindingGenerationConfig family, string codegen, string header, DirectoryPath generatedRoot,
        PlatformViewConfig? view = null, IReadOnlyList<string>? neutralSymbols = null)
    {
        var sensitive = family.PlatformSensitiveHeaders.Contains(header, StringComparer.Ordinal);
        var defined = (view?.Defines ?? []).Select(value => value.Split('=', 2)[0]).ToHashSet(StringComparer.Ordinal);
        IReadOnlyList<string> undefines = sensitive ? Settings.AllPlatformMacros : [];

        if (view is not null)
        {
            undefines = [.. Settings.AllPlatformMacros.Where(macro => !defined.Contains(macro))];
        }

        var output = generatedRoot.Combine(codegen);

        if (view is not null)
        {
            output = output.Combine("Platforms").Combine(view.Name);
        }

        return new ClangSharpSettings
        {
            WorkingDirectory = context.Paths.RepoRoot,
            Config = [codegen == "Compat" ? "codegen=compatible" : "codegen=latest", "types=windows"],
            Generate = ["macro-bindings"],
            ResponseFiles = ResponseFiles(family, header),
            MethodClassName = family.PrimaryClassName,
            LibraryPath = family.LibraryName,
            Namespace = family.ManagedNamespace,
            AccessSpecifier = family.PrimaryClassName + "=Public",
            IncludeDirectories = [ShimRoot, IncludeDirectory(family)],
            File = HeaderFile(family, header),
            Output = output.CombineWithFilePath(new FilePath(header).GetFilenameWithoutExtension().FullPath + ".g.cs"),
            Defines = view?.Defines ?? [],
            Undefines = undefines,
            Exclusions = [.. family.ExcludedFunctions.Order(StringComparer.Ordinal).Concat(neutralSymbols ?? []).Distinct(StringComparer.Ordinal)],
        };
    }

    public IReadOnlyList<FilePath> ResponseFiles(BindingGenerationConfig family, string header)
    {
        if (header.Contains('/', StringComparison.Ordinal) || header.Contains('\\', StringComparison.Ordinal))
        {
            throw new CakeException($"Header must be a bare basename: '{header}'.");
        }

        var responseFiles = new List<FilePath>
        {
            context.Paths.RepoRoot.CombineWithFilePath(Settings.BaseRsp),
            context.Paths.RepoRoot.CombineWithFilePath(family.Rsp),
        };
        var perHeader = context.Paths.RepoRoot
            .Combine(Settings.PerHeaderRspDir)
            .CombineWithFilePath(new FilePath(header).GetFilenameWithoutExtension().FullPath + ".rsp");

        if (context.FileExists(perHeader))
        {
            responseFiles.Add(perHeader);
        }

        return responseFiles;
    }

    public IEnumerable<string> Describe()
    {
        yield return $"Generation plan: RID {context.RuntimeIdentifier}; triplet {context.Runtime.Triplet}";

        foreach (var family in Families)
        {
            yield return $"Plan family: {family.FamilyId}; headers: {string.Join(", ", Headers(family))}";
            yield return $"Include directory: {IncludeDirectory(family).FullPath}; output: {family.GeneratedRoot}";

            if (family.PlatformSensitiveHeaders.Count > 0)
            {
                yield return $"Views: {string.Join(", ", Settings.PlatformViews.Select(view => view.Name))}; exclusions await raw neutral output";
            }
        }

        foreach (var codegen in Codegens)
        {
            foreach (var family in Families)
            {
                foreach (var header in Headers(family))
                {
                    yield return "dotnet " + ClangSharpTool.RenderArguments(Invocation(family, codegen, header, context.Paths.RepoRoot.Combine(family.GeneratedRoot))).Render();
                }
            }
        }
    }
}
