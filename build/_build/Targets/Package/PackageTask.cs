using Build.Data.BindingGeneration;
using Build.Data.Manifest;
using Build.Data.Versions;
using Build.Host;
using Build.Targets.Package.Models;
using Build.Targets.Package.Reporting;
using Build.Targets.Package.Services;
using Build.Tools.Git;
using Build.Validation.BindingGeneration;
using Build.Validation.Packaging;
using Build.Validation.Versioning;
using Cake.Common.Diagnostics;
using Cake.Common.IO;
using Cake.Core;
using Cake.Core.IO;
using Cake.Frosting;
using Cake.Git;

namespace Build.Targets.Package;

/// <summary>
/// Cake target for packing managed + native NuGet packages per family. Owns top-level
/// orchestration directly: validates inputs, re-runs the G58 cross-family resolvability
/// check at pack time, resolves selected families in topological order, generates the
/// README mapping table, and delegates the per-family 3-phase flow (EnsureHarvestReady →
/// PrepareMetadata → PackAndValidate) to <see cref="PackageFamilyPacker"/>.
/// </summary>
[TaskName("Package")]
[TaskDescription("Packs managed/native families with explicit version propagation and post-pack nuspec assertions")]
public sealed class PackageTask : AsyncFrostingTask<BuildContext>
{
    private readonly IVersionFileRepository _versionFileRepository;
    private readonly IManifestRepository _manifestRepository;
    private readonly IReadmeMappingTableGenerator _readmeMappingTableGenerator;
    private readonly ICrossFamilyDependencyResolvabilityValidator _crossFamilyDependencyResolvabilityValidator;
    private readonly PackageFamilyPacker _packer;
    private readonly PackageReporter _reporter;
    private readonly Func<ICakeContext, DirectoryPath, string> _resolveHeadCommitSha;
    private readonly Func<bool>? _readStatus;

    public PackageTask(
        IVersionFileRepository versionFileRepository,
        IManifestRepository manifestRepository,
        IReadmeMappingTableGenerator readmeMappingTableGenerator,
        ICrossFamilyDependencyResolvabilityValidator crossFamilyDependencyResolvabilityValidator,
        PackageFamilyPacker packer,
        PackageReporter reporter,
        Func<ICakeContext, DirectoryPath, string>? resolveHeadCommitSha = null,
        Func<bool>? readStatus = null)
    {
        _versionFileRepository = versionFileRepository ?? throw new ArgumentNullException(nameof(versionFileRepository));
        _manifestRepository = manifestRepository ?? throw new ArgumentNullException(nameof(manifestRepository));
        _readmeMappingTableGenerator = readmeMappingTableGenerator ?? throw new ArgumentNullException(nameof(readmeMappingTableGenerator));
        _crossFamilyDependencyResolvabilityValidator = crossFamilyDependencyResolvabilityValidator
            ?? throw new ArgumentNullException(nameof(crossFamilyDependencyResolvabilityValidator));
        _packer = packer ?? throw new ArgumentNullException(nameof(packer));
        _reporter = reporter ?? throw new ArgumentNullException(nameof(reporter));

        // Cake.Git bypasses ICakeContext.FileSystem and hits System.IO directly via LibGit2Sharp's
        // native binary, which means unit tests against FakeFileSystem can't be served by the
        // default resolver. The optional ctor hook lets scenario tests inject a stub lambda;
        // production uses the default GitLogTip-backed resolver. End-to-end runs against a real
        // repo (release.yml + tools.cs ci-sim) exercise the default, so default behavior stays
        // covered without a dedicated integration test.
        _resolveHeadCommitSha = resolveHeadCommitSha ?? DefaultResolveHeadCommitSha;
        _readStatus = readStatus;
    }

    public override async Task RunAsync(BuildContext context)
    {
        ArgumentNullException.ThrowIfNull(context);

        if (context.VersionsFilePath is null)
        {
            throw new CakeException(
                "PackageTask requires --versions-file <path>. " +
                "Run --target ResolveVersions first to produce a versions.json " +
                "(e.g. --target ResolveVersions --version-source=manifest --suffix=local.<timestamp>), " +
                "then re-run with --versions-file artifacts/resolve-versions/versions.json.");
        }

        var versions = _versionFileRepository.Load(context.VersionsFilePath);
        var manifest = _manifestRepository.Load();

        if (versions.Count == 0)
        {
            throw new CakeException(
                "PackageTask requires a non-empty version mapping. " +
                "Re-run --target ResolveVersionsFromManifest or --target ResolveVersionsFromExplicit.");
        }

        // [G58] runs again here as a pack-stage guard, even if the caller skipped PreFlight.
        var crossFamilyValidation = _crossFamilyDependencyResolvabilityValidator.Validate(versions, manifest);

        if (crossFamilyValidation.HasErrors)
        {
            _reporter.ReportCrossFamilyResolvabilityErrors(crossFamilyValidation);
            throw new CakeException(
                "Package task refused to proceed: cross-family dependency resolvability [G58] detected " +
                $"{crossFamilyValidation.Checks.Count(check => check.IsError)} unresolved dependency/dependencies. " +
                "Resolve versions with the missing families included, then pass the updated mapping to Package with --versions-file.");
        }

        var selection = FamilyTopologyHelpers.ResolveFamilies(manifest, versions);
        var families = selection.IsSuccess ? selection.Value : throw new CakeException($"Package: {selection.Error}");
        var configurations = new BindingGenerationConfigRepository(_manifestRepository);
        var generatedFamilies = families
            .Where(family => configurations.EnumerateEnabledFamilies().Contains(family.Name, StringComparer.Ordinal))
            .Select(family => configurations.Load(family.Name).Value)
            .ToArray();
        var stampReport = await GeneratedStampValidator.ValidateAsync(context, generatedFamilies);

        if (!stampReport.IsValid)
        {
            throw new CakeException(string.Join('\n', stampReport.Errors.Select(check => check.Message)));
        }

        context.Information("Generation stamp guard passed for {0} enabled families.", generatedFamilies.Length);

        var headSha = _resolveHeadCommitSha(context, context.Paths.RepoRoot);
        var changed = GitCheckout.HasChanges(context, context.Paths.RepoRoot, _readStatus);
        var source = new PackageSource(headSha, changed, context.Environment.GetEnvironmentVariable("JANSET_RELEASE_COMMIT"));

        if (source.ReleaseCommit is { } release && (release != headSha || changed))
        {
            throw new CakeException($"Release requires a clean checkout at {release}. Found {headSha}, changed={changed}.");
        }

        var ct = context.CancellationToken;

        // G57 generator: keep README mapping block aligned with manifest before pack validation.
        await _readmeMappingTableGenerator.UpdateAsync(manifest, ct);

        context.EnsureDirectoryExists(context.Paths.PackagesOutput);

        foreach (var family in families)
        {
            await _packer.PackAsync(manifest, family, versions, source, context.BuildConfiguration, ct);
        }
    }

    private static string DefaultResolveHeadCommitSha(ICakeContext context, DirectoryPath repoRoot)
    {
        var tip = context.GitLogTip(repoRoot);

        if (tip is null || string.IsNullOrWhiteSpace(tip.Sha))
        {
            throw new CakeException(
                $"Package task could not resolve git HEAD commit SHA via Cake.Frosting.Git GitLogTip at '{repoRoot.FullPath}'. " +
                "Ensure the repo root is a valid git checkout.");
        }

        return tip.Sha;
    }
}
