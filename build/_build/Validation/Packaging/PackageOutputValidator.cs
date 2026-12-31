using System.Globalization;
using System.IO.Compression;
using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
using System.Security.Cryptography;
using System.Xml.Linq;
using Build.Data.Harvest;
using Build.Data.Manifest.Models;
using Build.Data.ProjectMetadata;
using Build.Data.Versions;
using Build.Host.Paths;
using Build.Results;
using Build.Targets.Package.Models;
using Build.Validation.Conventions;
using Cake.Core.IO;
using NuGet.Frameworks;
using NuGet.Versioning;

namespace Build.Validation.Packaging;

/// <inheritdoc />
public sealed class PackageOutputValidator(
    IFileSystem fileSystem,
    IPathService pathService,
    IHarvestManifestRepository harvest,
    INativePackageMetadataValidator nativePackageMetadataValidator,
    IReadmeMappingTableValidator readmeMappingTableValidator,
    ISatelliteUpperBoundValidator satelliteUpperBoundValidator) : IPackageOutputValidator
{
    private static readonly string[] SpanPackages = ["System.Memory", "System.Runtime.CompilerServices.Unsafe"];

    private readonly IHarvestManifestRepository _harvest = harvest ?? throw new ArgumentNullException(nameof(harvest));
    private readonly IFileSystem _fileSystem = fileSystem ?? throw new ArgumentNullException(nameof(fileSystem));
    private readonly IPathService _pathService = pathService ?? throw new ArgumentNullException(nameof(pathService));
    private readonly INativePackageMetadataValidator _nativePackageMetadataValidator = nativePackageMetadataValidator
        ?? throw new ArgumentNullException(nameof(nativePackageMetadataValidator));
    private readonly IReadmeMappingTableValidator _readmeMappingTableValidator = readmeMappingTableValidator
        ?? throw new ArgumentNullException(nameof(readmeMappingTableValidator));
    private readonly ISatelliteUpperBoundValidator _satelliteUpperBoundValidator = satelliteUpperBoundValidator
        ?? throw new ArgumentNullException(nameof(satelliteUpperBoundValidator));

    /// <inheritdoc />
    public async Task<ValidationReport> ValidateAsync(
        PackageFamilyConfig family,
        PackageArtifacts artifacts,
        PackageFamilyVersionSet versions,
        string expectedCommitSha,
        EvaluatedProjectMetadata managedProjectMetadata,
        ManifestConfig manifestConfig,
        FilePath readmePath)
    {
        ArgumentNullException.ThrowIfNull(family);
        ArgumentNullException.ThrowIfNull(artifacts);
        ArgumentNullException.ThrowIfNull(versions);
        ArgumentException.ThrowIfNullOrWhiteSpace(expectedCommitSha);
        ArgumentNullException.ThrowIfNull(managedProjectMetadata);
        ArgumentNullException.ThrowIfNull(manifestConfig);
        ArgumentNullException.ThrowIfNull(readmePath);

        var expectedVersion = versions.RequireVersion(new PackageFamilyId(family.Name)).ToNormalizedString();
        var checks = new List<ValidationCheck>();

        AddProjectMetadataCompletenessChecks(checks, family, managedProjectMetadata);

        var managedNuspec = await TryLoadNuspecAsync(checks, artifacts.ManagedPackage, "managed package");
        var nativeNuspec = await TryLoadNuspecAsync(checks, artifacts.NativePackage, "native package");

        var managedMetadata = TryGetMetadataRoot(checks, artifacts.ManagedPackage, managedNuspec);
        var nativeMetadata = TryGetMetadataRoot(checks, artifacts.NativePackage, nativeNuspec);

        if (managedMetadata is not null)
        {
            EvaluateCanonicalMetadata(
                checks,
                artifacts.ManagedPackage,
                managedMetadata,
                FamilyIdentifierConventions.ManagedPackageId(family.Name),
                expectedVersion,
                expectedCommitSha,
                managedProjectMetadata, artifacts.SourceChanged);

            EvaluateDependencyGroups(
                checks,
                family,
                artifacts.ManagedPackage,
                managedMetadata,
                versions,
                managedProjectMetadata,
                manifestConfig);
        }

        if (nativeMetadata is not null)
        {
            EvaluateCanonicalMetadata(
                checks,
                artifacts.NativePackage,
                nativeMetadata,
                FamilyIdentifierConventions.NativePackageId(family.Name),
                expectedVersion,
                expectedCommitSha,
                managedProjectMetadata, artifacts.SourceChanged);
        }

        if (managedMetadata is not null && nativeMetadata is not null)
        {
            EvaluateWithinFamilyVersionCoherence(checks, managedMetadata, nativeMetadata, artifacts.ManagedPackage, artifacts.NativePackage);
        }

        await EvaluateManagedSymbolsAsync(checks, artifacts, FamilyIdentifierConventions.ManagedPackageId(family.Name), managedProjectMetadata.TargetFrameworks);
        var receipt = await _harvest.LoadManifestAsync(family.LibraryRef);
        await EvaluateNativePackageLayoutAsync(checks, family, artifacts, manifestConfig, receipt);
        AddIfPresent(checks, await _nativePackageMetadataValidator.ValidateAsync(
            family, artifacts.NativePackage, expectedVersion, expectedCommitSha, manifestConfig, receipt, artifacts.SourceChanged));
        AddIfPresent(checks, _readmeMappingTableValidator.Validate(family, readmePath, manifestConfig));

        return new ValidationReport(checks);
    }

    /// <summary>
    /// Emits a <see cref="ValidationCheck"/> only when <paramref name="isValid"/> is false.
    /// </summary>
    private static void AddCheck(
        List<ValidationCheck> checks,
        bool isValid,
        string? code,
        string name,
        string message)
    {
        if (!isValid)
        {
            checks.Add(new ValidationCheck(name, ValidationSeverity.Error, message, code));
        }
    }

    private static void AddIfPresent(List<ValidationCheck> checks, ValidationCheck? check)
    {
        if (check is not null)
        {
            checks.Add(check);
        }
    }

    private static void AddProjectMetadataCompletenessChecks(
        List<ValidationCheck> checks,
        PackageFamilyConfig family,
        EvaluatedProjectMetadata metadata)
    {
        AddCompletenessCheck(
            checks,
            metadata.TargetFrameworks.Count != 0,
            $"EvaluatedProjectMetadata for family '{family.Name}' has no target frameworks. Check that the managed csproj declares <TargetFrameworks> " +
            "(directly or via Directory.Build.props).");

        AddCompletenessCheck(
            checks,
            !string.IsNullOrWhiteSpace(metadata.Authors),
            $"EvaluatedProjectMetadata for family '{family.Name}' is missing Authors. Expected value from Directory.Build.props.");

        AddCompletenessCheck(
            checks,
            !string.IsNullOrWhiteSpace(metadata.PackageLicenseFile),
            $"EvaluatedProjectMetadata for family '{family.Name}' is missing PackageLicenseFile. Expected value from Directory.Build.props.");

        AddCompletenessCheck(
            checks,
            !string.IsNullOrWhiteSpace(metadata.PackageIcon),
            $"EvaluatedProjectMetadata for family '{family.Name}' is missing PackageIcon. Expected value from Directory.Build.props.");
    }

    private static void AddCompletenessCheck(
        List<ValidationCheck> checks,
        bool isValid,
        string message)
        => AddCheck(checks, isValid, code: null, name: "Project metadata completeness", message);

    private async Task<PackageNuspec?> TryLoadNuspecAsync(
        List<ValidationCheck> checks,
        FilePath packagePath,
        string description)
    {
        var file = _fileSystem.GetFile(packagePath);

        if (!file.Exists)
        {
            AddCheck(checks, isValid: false, code: null, name: "Nuspec load",
                message: $"Post-pack assertion failed: expected {description} '{packagePath.GetFilename().FullPath}' was not produced.");
            return null;
        }

        try
        {
            await using var stream = file.OpenRead();
            await using var archive = new ZipArchive(stream, ZipArchiveMode.Read, leaveOpen: false);

            var nuspecEntry = archive.Entries.SingleOrDefault(entry => entry.FullName.EndsWith(".nuspec", StringComparison.OrdinalIgnoreCase));

            if (nuspecEntry is null)
            {
                AddCheck(checks, isValid: false, code: null, name: "Nuspec load",
                    message: $"Post-pack assertion failed: package '{packagePath.GetFilename().FullPath}' does not contain a .nuspec entry.");
                return null;
            }

            using var reader = new StreamReader(await nuspecEntry.OpenAsync());
            var rawXml = await reader.ReadToEndAsync();
            var document = XDocument.Parse(rawXml, LoadOptions.PreserveWhitespace);

            return new PackageNuspec(document, rawXml);
        }
        catch (Exception ex) when (ex is IOException or InvalidDataException or System.Xml.XmlException)
        {
            AddCheck(checks, isValid: false, code: null, name: "Nuspec load",
                message: $"Post-pack assertion failed: could not read nuspec in '{packagePath.GetFilename().FullPath}': {ex.Message}");
            return null;
        }
    }

    private static XElement? TryGetMetadataRoot(
        List<ValidationCheck> checks,
        FilePath packagePath,
        PackageNuspec? nuspec)
    {
        if (nuspec is null)
        {
            return null;
        }

        var metadata = nuspec.Document.Root?.Elements().SingleOrDefault(element => string.Equals(element.Name.LocalName, "metadata", StringComparison.Ordinal));

        if (metadata is null)
        {
            AddCheck(checks, isValid: false, code: null, name: "Nuspec load",
                message: $"Post-pack assertion failed: package '{packagePath.GetFilename().FullPath}' is missing required element 'metadata'.");
        }

        return metadata;
    }

    private static void EvaluateCanonicalMetadata(
        List<ValidationCheck> checks,
        FilePath packagePath,
        XElement metadata,
        string expectedPackageId,
        string expectedVersion,
        string expectedCommitSha,
        EvaluatedProjectMetadata projectMetadata, bool sourceChanged)
    {
        var description = TryGetChildValue(metadata, "description", out _) ?? string.Empty;
        var first = description.IndexOf(PackageSource.Notice, StringComparison.Ordinal);
        var validNotice = sourceChanged
            ? description.EndsWith(PackageSource.Notice, StringComparison.Ordinal) && first == description.Length - PackageSource.Notice.Length
            : first < 0;
        AddCheck(checks, validNotice, "G26", "Source notice",
            $"G26: {packagePath.GetFilename()} must {(sourceChanged ? "end its description with exactly one" : "omit the")} local changes notice.");

        var packageId = TryGetChildValue(metadata, "id", out var missingId);
        AddCanonicalCheck(
            checks,
            isValid: !missingId && string.Equals(packageId, expectedPackageId, StringComparison.Ordinal),
            $"G27: package '{packagePath.GetFilename().FullPath}' emitted id '{packageId ?? "<missing>"}', expected '{expectedPackageId}'.");

        var version = TryGetChildValue(metadata, "version", out var missingVersion);
        AddCanonicalCheck(
            checks,
            isValid: !missingVersion && string.Equals(version, expectedVersion, StringComparison.Ordinal),
            $"G23/G27: package '{packagePath.GetFilename().FullPath}' emitted version '{version ?? "<missing>"}', expected '{expectedVersion}'.");

        var authors = TryGetChildValue(metadata, "authors", out var missingAuthors);
        AddCanonicalCheck(
            checks,
            isValid: !missingAuthors && string.Equals(authors, projectMetadata.Authors, StringComparison.Ordinal),
            $"G27: package '{packagePath.GetFilename().FullPath}' emitted authors '{authors ?? "<missing>"}', expected '{projectMetadata.Authors}' " +
            "(resolved from Directory.Build.props).");

        var license = metadata.Elements().SingleOrDefault(element => string.Equals(element.Name.LocalName, "license", StringComparison.Ordinal));

        if (license is null)
        {
            AddCanonicalCheck(
                checks,
                isValid: false,
                $"G27: package '{packagePath.GetFilename().FullPath}' is missing required element 'license'.");
        }
        else
        {
            var licenseType = license.Attributes().SingleOrDefault(attr => string.Equals(attr.Name.LocalName, "type", StringComparison.Ordinal))?.Value?.Trim();
            var licenseValue = license.Value.Trim();

            var licenseValid = string.Equals(licenseType, "file", StringComparison.OrdinalIgnoreCase) &&
                               string.Equals(licenseValue, projectMetadata.PackageLicenseFile, StringComparison.Ordinal);

            AddCanonicalCheck(
                checks,
                isValid: licenseValid,
                $"G27: package '{packagePath.GetFilename().FullPath}' emitted license '{licenseValue}' type '{licenseType ?? "<missing>"}', expected " +
                $"file '{projectMetadata.PackageLicenseFile}'.");
        }

        var icon = TryGetChildValue(metadata, "icon", out var missingIcon);
        AddCanonicalCheck(
            checks,
            isValid: !missingIcon && string.Equals(icon, projectMetadata.PackageIcon, StringComparison.Ordinal),
            $"G27: package '{packagePath.GetFilename().FullPath}' emitted icon '{icon ?? "<missing>"}', expected '{projectMetadata.PackageIcon}'.");

        var repository = metadata.Elements().SingleOrDefault(element => string.Equals(element.Name.LocalName, "repository", StringComparison.Ordinal));

        if (repository is null)
        {
            AddCanonicalCheck(
                checks,
                isValid: false,
                $"G26: package '{packagePath.GetFilename().FullPath}' is missing required element 'repository'.",
                code: "G26",
                name: "Repository commit");
        }
        else
        {
            var actualCommit = repository.Attributes().SingleOrDefault(attr => string.Equals(attr.Name.LocalName, "commit", StringComparison.Ordinal))?.Value?.Trim() ??
                               string.Empty;
            var commitValid = string.Equals(actualCommit, expectedCommitSha, StringComparison.OrdinalIgnoreCase);
            AddCanonicalCheck(
                checks,
                isValid: commitValid,
                $"G26: package '{packagePath.GetFilename().FullPath}' emitted repository commit '{actualCommit}', expected '{expectedCommitSha}'.",
                code: "G26",
                name: "Repository commit");
        }
    }

    private static void AddCanonicalCheck(
        List<ValidationCheck> checks,
        bool isValid,
        string message,
        string code = "G27",
        string name = "Nuspec metadata")
        => AddCheck(checks, isValid, code, name, message);

    private void EvaluateDependencyGroups(
        List<ValidationCheck> checks,
        PackageFamilyConfig family,
        FilePath managedPackagePath,
        XElement metadata,
        PackageFamilyVersionSet versions,
        EvaluatedProjectMetadata projectMetadata,
        ManifestConfig manifestConfig)
    {
        var dependencies = metadata.Elements().SingleOrDefault(element => string.Equals(element.Name.LocalName, "dependencies", StringComparison.Ordinal));

        if (dependencies is null)
        {
            AddCheck(checks, isValid: false, code: "G22", name: "TFM agreement",
                message: $"G21-G22: managed package '{managedPackagePath.GetFilename().FullPath}' is missing a <dependencies> section.");
            return;
        }

        var groups = dependencies
            .Elements()
            .Where(element => string.Equals(element.Name.LocalName, "group", StringComparison.Ordinal))
            .ToList();

        if (groups.Count == 0)
        {
            AddCheck(checks, isValid: false, code: "G22", name: "TFM agreement",
                message: $"G21-G22: managed package '{managedPackagePath.GetFilename().FullPath}' emitted no dependency groups.");
            return;
        }

        var expectedFrameworks = new HashSet<NuGetFramework>();

        foreach (var raw in projectMetadata.TargetFrameworks)
        {
            var parsed = NuGetFramework.ParseFolder(raw);

            if (parsed.IsUnsupported)
            {
                AddCheck(checks, isValid: false, code: "G22", name: "TFM agreement",
                    message:
                    $"G22: managed package '{managedPackagePath.GetFilename().FullPath}' has a non-parseable expected target framework '{raw}' resolved from the csproj.");
                return;
            }

            expectedFrameworks.Add(parsed);
        }

        var actualFrameworksByKey = new List<(XElement Group, NuGetFramework Framework)>();

        foreach (var group in groups)
        {
            var tfmAttr = group.Attributes().SingleOrDefault(attr => string.Equals(attr.Name.LocalName, "targetFramework", StringComparison.Ordinal))?.Value?.Trim();

            if (string.IsNullOrWhiteSpace(tfmAttr))
            {
                AddCheck(checks, isValid: false, code: "G22", name: "TFM agreement",
                    message:
                    $"G22: managed package '{managedPackagePath.GetFilename().FullPath}' has a dependency group missing required attribute 'group/@targetFramework'.");
                return;
            }

            var parsedFramework = NuGetFramework.Parse(tfmAttr);

            if (parsedFramework.IsUnsupported)
            {
                AddCheck(checks, isValid: false, code: "G22", name: "TFM agreement",
                    message:
                    $"G22: managed package '{managedPackagePath.GetFilename().FullPath}' emitted dependency group with non-parseable targetFramework '{tfmAttr}'.");
                return;
            }

            actualFrameworksByKey.Add((group, parsedFramework));
        }

        var actualFrameworks = actualFrameworksByKey.Select(item => item.Framework).ToHashSet();

        var frameworksMatch = actualFrameworks.SetEquals(expectedFrameworks);

        if (!frameworksMatch)
        {
            var expectedLabel = string.Join(", ", expectedFrameworks.Select(FormatFramework).OrderBy(x => x, StringComparer.OrdinalIgnoreCase));
            var actualLabel = string.Join(", ", actualFrameworks.Select(FormatFramework).OrderBy(x => x, StringComparer.OrdinalIgnoreCase));
            AddCheck(checks, isValid: false, code: "G22", name: "TFM agreement",
                message:
                $"G22: managed package '{managedPackagePath.GetFilename().FullPath}' emitted framework groups '{actualLabel}', expected '{expectedLabel}' (resolved from csproj).");
        }

        Dictionary<string, DependencyContract>? baselineContracts = null;
        var interGroupInconsistent = false;

        foreach (var (group, framework) in actualFrameworksByKey)
        {
            var rawDependencies = group
                .Elements()
                .Where(element => string.Equals(element.Name.LocalName, "dependency", StringComparison.Ordinal))
                .Select(element => new
                {
                    Id = element.Attributes().SingleOrDefault(attr => string.Equals(attr.Name.LocalName, "id", StringComparison.Ordinal))?.Value?.Trim(),
                    Version = element.Attributes().SingleOrDefault(attr => string.Equals(attr.Name.LocalName, "version", StringComparison.Ordinal))?.Value?.Trim(),
                    Include = element.Attributes().SingleOrDefault(attr => string.Equals(attr.Name.LocalName, "include", StringComparison.Ordinal))?.Value?.Trim(),
                    Exclude = element.Attributes().SingleOrDefault(attr => string.Equals(attr.Name.LocalName, "exclude", StringComparison.Ordinal))?.Value?.Trim(),
                })
                .Where(dep => !string.IsNullOrWhiteSpace(dep.Id) && !string.IsNullOrWhiteSpace(dep.Version))
                .ToList();

            // Detect duplicate dependency IDs within a single group. dotnet pack should never
            // emit them, but a malformed nuspec must surface as a guardrail finding rather
            // than an unhandled ArgumentException from ToDictionary.
            var duplicateIds = rawDependencies
                .GroupBy(dep => dep.Id!, StringComparer.OrdinalIgnoreCase)
                .Where(idGroup => idGroup.Count() > 1)
                .Select(idGroup => idGroup.Key)
                .ToList();

            if (duplicateIds.Count > 0)
            {
                AddCheck(checks, isValid: false, code: "G22", name: "TFM agreement",
                    message:
                    $"G22: managed package '{managedPackagePath.GetFilename().FullPath}' emitted duplicate dependency id(s) '{string.Join(", ", duplicateIds)}' " +
                    $"in dependency group '{FormatFramework(framework)}'.");
                return;
            }

            rawDependencies.RemoveAll(dep => IsSpanPackageOfOlderFramework(framework, dep.Id!));

            var dependencyContracts = rawDependencies.ToDictionary(
                dep => dep.Id!,
                dep => new DependencyContract(dep.Version!, NullIfEmpty(dep.Include), NullIfEmpty(dep.Exclude)),
                StringComparer.OrdinalIgnoreCase);

            EvaluateExpectedDependencies(
                checks,
                family,
                managedPackagePath,
                dependencyContracts,
                versions,
                manifestConfig);

            if (baselineContracts is null)
            {
                baselineContracts = dependencyContracts;
                continue;
            }

            if (!interGroupInconsistent && !HaveSameDependencies(baselineContracts, dependencyContracts))
            {
                interGroupInconsistent = true;
                AddCheck(checks, isValid: false, code: "G22", name: "TFM agreement",
                    message: $"G22: managed package '{managedPackagePath.GetFilename().FullPath}' emitted inconsistent dependency groups across target frameworks.");
            }
        }
    }

    /// <summary>.NET Standard and .NET Framework take <c>Span&lt;T&gt;</c> from these packages; modern .NET has it.</summary>
    private static bool IsSpanPackageOfOlderFramework(NuGetFramework framework, string packageId)
        => framework.Framework is FrameworkConstants.FrameworkIdentifiers.NetStandard or FrameworkConstants.FrameworkIdentifiers.Net
            && SpanPackages.Contains(packageId, StringComparer.OrdinalIgnoreCase);

    private void EvaluateExpectedDependencies(
        List<ValidationCheck> checks,
        PackageFamilyConfig family,
        FilePath managedPackagePath,
        Dictionary<string, DependencyContract> dependencyContracts,
        PackageFamilyVersionSet versions,
        ManifestConfig manifestConfig)
    {
        var expectedVersion = versions.RequireVersion(new PackageFamilyId(family.Name)).ToNormalizedString();

        // G21: within-family Native remains bare minimum range (`x.y.z`).
        // A cross-family dependency starts at that family's own version in this run (`>= x.y.z`),
        // while G56 separately enforces the explicit upper bound `< (UpstreamMajor + 1).0.0`.
        var expectedNativePackageId = FamilyIdentifierConventions.NativePackageId(family.Name);

        if (!dependencyContracts.TryGetValue(expectedNativePackageId, out var nativeContract))
        {
            AddFamilyDependencyCheck(checks, isValid: false,
                $"G21: managed package '{managedPackagePath.GetFilename().FullPath}' must depend on within-family '{expectedNativePackageId}' as bare " +
                $"minimum range '{expectedVersion}' (no brackets). Actual: '<missing>'.");
        }
        else
        {
            var bracketed = nativeContract.Version.Contains('[', StringComparison.Ordinal) || nativeContract.Version.Contains(']', StringComparison.Ordinal);
            var versionMatch = string.Equals(nativeContract.Version, expectedVersion, StringComparison.Ordinal);
            var nativeValid = !bracketed && versionMatch;

            AddFamilyDependencyCheck(checks, isValid: nativeValid,
                $"G21: managed package '{managedPackagePath.GetFilename().FullPath}' must depend on within-family '{expectedNativePackageId}' as bare " +
                $"minimum range '{expectedVersion}' (no brackets). Actual: '{nativeContract.Version}'.");

            if (!string.IsNullOrWhiteSpace(nativeContract.Exclude) &&
                nativeContract.Exclude.Contains("Build", StringComparison.OrdinalIgnoreCase))
            {
                AddFamilyDependencyCheck(checks, isValid: false,
                    $"G21: managed package '{managedPackagePath.GetFilename().FullPath}' must not exclude build assets on within-family native " +
                    $"dependency '{expectedNativePackageId}'. Actual exclude='{nativeContract.Exclude}'. This would suppress native buildTransitive " +
                    "targets for .NET Framework consumers.");
            }

            if (!string.IsNullOrWhiteSpace(nativeContract.Include) &&
                !string.Equals(nativeContract.Include, "All", StringComparison.OrdinalIgnoreCase))
            {
                AddFamilyDependencyCheck(checks, isValid: false,
                    $"G21: managed package '{managedPackagePath.GetFilename().FullPath}' must keep within-family native dependency " +
                    $"'{expectedNativePackageId}' build assets visible. Actual include='{nativeContract.Include}', expected 'All' or omitted.");
            }
        }

        foreach (var dependencyFamily in family.DependsOn)
        {
            var expectedManagedPackageId = FamilyIdentifierConventions.ManagedPackageId(dependencyFamily);
            var expectedLowerBound = versions.RequireVersion(new PackageFamilyId(dependencyFamily)).ToNormalizedString();

            if (!dependencyContracts.TryGetValue(expectedManagedPackageId, out var dependencyContract))
            {
                AddFamilyDependencyCheck(checks, isValid: false,
                    $"G21: managed package '{managedPackagePath.GetFilename().FullPath}' must declare cross-family '{expectedManagedPackageId}' with " +
                    $"lower bound '>={expectedLowerBound}'. Actual: '<missing>'.");

                AddIfPresent(checks, _satelliteUpperBoundValidator.Validate(
                    family,
                    managedPackagePath,
                    dependencyFamily,
                    expectedManagedPackageId,
                    dependencyVersionExpression: null,
                    manifestConfig));
                continue;
            }

            var crossLowerBoundValid = MatchesExpectedLowerBound(dependencyContract.Version, expectedLowerBound);

            AddFamilyDependencyCheck(checks, isValid: crossLowerBoundValid,
                $"G21: managed package '{managedPackagePath.GetFilename().FullPath}' must declare cross-family '{expectedManagedPackageId}' with " +
                $"lower bound '>={expectedLowerBound}'. Actual expression: '{dependencyContract.Version}'.");

            AddIfPresent(checks, _satelliteUpperBoundValidator.Validate(
                family,
                managedPackagePath,
                dependencyFamily,
                expectedManagedPackageId,
                dependencyContract.Version,
                manifestConfig));
        }

        var expectedDependencyCount = 1 + family.DependsOn.Count;

        if (dependencyContracts.Count != expectedDependencyCount)
        {
            AddCheck(checks, isValid: false, code: "G22", name: "TFM agreement",
                message:
                string.Create(
                    CultureInfo.CurrentCulture,
                    $"G22: managed package '{managedPackagePath.GetFilename().FullPath}' emitted {dependencyContracts.Count} dependencies, expected {expectedDependencyCount}."));
        }
    }

    private static void AddFamilyDependencyCheck(
        List<ValidationCheck> checks,
        bool isValid,
        string message)
        => AddCheck(checks, isValid, code: "G21", name: "Within-family minimum range", message);

    private static bool MatchesExpectedLowerBound(string dependencyExpression, string expectedVersion)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(dependencyExpression);
        ArgumentException.ThrowIfNullOrWhiteSpace(expectedVersion);

        if (string.Equals(dependencyExpression, expectedVersion, StringComparison.Ordinal))
        {
            return true;
        }

        if (!VersionRange.TryParse(dependencyExpression, out var range))
        {
            return false;
        }

        if (range.MinVersion is null || !range.IsMinInclusive)
        {
            return false;
        }

        if (!NuGetVersion.TryParse(expectedVersion, out var expectedLowerBound))
        {
            return false;
        }

        return range.MinVersion == expectedLowerBound;
    }

    private static void EvaluateWithinFamilyVersionCoherence(
        List<ValidationCheck> checks,
        XElement managedMetadata,
        XElement nativeMetadata,
        FilePath managedPackagePath,
        FilePath nativePackagePath)
    {
        var managedVersion = TryGetChildValue(managedMetadata, "version", out var missingManaged);
        var nativeVersion = TryGetChildValue(nativeMetadata, "version", out var missingNative);

        if (missingManaged || missingNative)
        {
            AddCheck(checks, isValid: false, code: "G23", name: "Managed/native version match",
                message:
                "G23: within-family version coherence cannot be verified because one of the <version> elements is missing. " +
                $"managed='{managedPackagePath.GetFilename().FullPath}' native='{nativePackagePath.GetFilename().FullPath}'.");
            return;
        }

        var match = string.Equals(managedVersion, nativeVersion, StringComparison.Ordinal);
        AddCheck(checks, isValid: match, code: "G23", name: "Managed/native version match",
            message: $"G23: managed package '{managedPackagePath.GetFilename().FullPath}' version '{managedVersion}' does not match native package " +
            $"'{nativePackagePath.GetFilename().FullPath}' version '{nativeVersion}'. Within-family version mismatch detected post-pack.");
    }

    private async Task EvaluateManagedSymbolsAsync(List<ValidationCheck> checks, PackageArtifacts artifacts, string managedPackageId, IReadOnlyList<string> frameworks)
    {
        var symbolsPackagePath = artifacts.ManagedSymbolsPackage;
        var file = _fileSystem.GetFile(symbolsPackagePath);

        if (!file.Exists)
        {
            AddCheck(checks, isValid: false, code: "G25", name: "Symbol package presence",
                message: $"G25: managed symbol package '{symbolsPackagePath.GetFilename().FullPath}' was not produced.");
            return;
        }

        var currentPackage = symbolsPackagePath;
        var expected = frameworks.Select(tfm => $"lib/{tfm}/{managedPackageId}").ToHashSet(StringComparer.Ordinal);

        try
        {
            await using var stream = file.OpenRead();
            await using var archive = new ZipArchive(stream, ZipArchiveMode.Read, leaveOpen: false);

            var hasNuspec = archive.Entries.Any(entry => entry.FullName.EndsWith(".nuspec", StringComparison.OrdinalIgnoreCase));
            var pdbs = FindAssets(archive, ".pdb", "PDB");
            AddCheck(checks, hasNuspec && pdbs.Count > 0, "G25", "Symbol package presence",
                $"G25: managed symbol package '{symbolsPackagePath.GetFilename().FullPath}' is invalid. Required entries: .nuspec and at least one .pdb.");

            currentPackage = artifacts.ManagedPackage;
            await using var managedStream = _fileSystem.GetFile(currentPackage).OpenRead();
            await using var managed = new ZipArchive(managedStream, ZipArchiveMode.Read);
            var dlls = FindAssets(managed, ".dll", "DLL");

            foreach (var name in expected)
            {
                if (!dlls.TryGetValue(name, out var dll) || !pdbs.TryGetValue(name, out var pdb))
                {
                    continue;
                }

                var reading = $"DLL '{dll.FullName}'";

                try
                {
                    var codeViewId = await ReadPortableIdAsync(dll);
                    reading = $"portable PDB '{pdb.FullName}'";
                    var pdbId = await ReadPortableIdAsync(pdb);
                    AddCheck(checks, codeViewId == pdbId, "G25", "Managed symbols", $"G25: {pdb.FullName}: portable PDB ID differs from {dll.FullName}.");
                }
                catch (Exception ex) when (ex is BadImageFormatException or InvalidDataException or IOException or ArgumentException)
                {
                    AddCheck(checks, false, "G25", "Managed symbols", $"G25: invalid {reading}: {ex.Message}");
                }
            }
        }
        catch (Exception ex) when (ex is IOException or InvalidDataException)
        {
            AddCheck(checks, isValid: false, code: "G25", name: "Symbol package presence",
                message: $"G25: package '{currentPackage.GetFilename().FullPath}' could not be read: {ex.Message}");
        }

        Dictionary<string, ZipArchiveEntry> FindAssets(ZipArchive package, string extension, string kind)
        {
            var assets = new Dictionary<string, ZipArchiveEntry>(StringComparer.Ordinal);

            foreach (var entry in package.Entries.Where(item => item.FullName.EndsWith(extension, StringComparison.OrdinalIgnoreCase)))
            {
                var name = entry.FullName[..^extension.Length];
                var matches = expected.Contains(name) && entry.FullName.EndsWith(extension, StringComparison.Ordinal);
                AddCheck(checks, matches, "G25", "Managed symbols", $"G25: unexpected {kind} '{entry.FullName}'.");
                AddCheck(checks, assets.TryAdd(name, entry), "G25", "Managed symbols", $"G25: duplicate {kind} '{entry.FullName}'.");
            }

            foreach (var name in expected)
            {
                AddCheck(checks, assets.ContainsKey(name), "G25", "Managed symbols", $"G25: missing {kind} '{name}{extension}'.");
            }

            return assets;
        }
    }

    private static async Task<BlobContentId> ReadPortableIdAsync(ZipArchiveEntry entry)
    {
        await using var source = await entry.OpenAsync();
        using var image = new MemoryStream();
        await source.CopyToAsync(image);
        image.Position = 0;

        if (entry.FullName.EndsWith(".pdb", StringComparison.OrdinalIgnoreCase))
        {
            using var provider = MetadataReaderProvider.FromPortablePdbStream(image);
            var header = provider.GetMetadataReader().DebugMetadataHeader ?? throw new InvalidDataException("Missing portable PDB header.");
            return new BlobContentId(header.Id);
        }

        using var pe = new PEReader(image);

        if (!pe.HasMetadata || pe.ReadDebugDirectory().Where(item => item.IsPortableCodeView).ToArray() is not [var codeView])
        {
            throw new InvalidDataException("Expected a managed assembly with one portable CodeView entry.");
        }

        return new BlobContentId(pe.ReadCodeViewDebugDirectoryData(codeView).Guid, codeView.Stamp);
    }

    /// <summary>
    /// G47 + G48 — native package layout checks. Opens the native .nupkg once and
    /// inspects entries for the buildTransitive contract (G47) and the per-RID payload
    /// shape (G48). Both concerns live on the native package only.
    /// </summary>
    private async Task EvaluateNativePackageLayoutAsync(
        List<ValidationCheck> checks,
        PackageFamilyConfig family,
        PackageArtifacts artifacts,
        ManifestConfig manifestConfig,
        HarvestManifest manifest)
    {
        if (artifacts.ReleaseCommit is not null)
        {
            var promised = manifestConfig.Runtimes.Select(runtime => runtime.Rid).ToHashSet(StringComparer.Ordinal);
            var successful = manifest.Rids.Where(status => status.Success).Select(status => status.Rid).ToHashSet(StringComparer.Ordinal);
            var missing = promised.Except(successful, StringComparer.Ordinal).Order(StringComparer.Ordinal);
            var extra = successful.Except(promised, StringComparer.Ordinal).Order(StringComparer.Ordinal);
            AddCheck(checks, promised.SetEquals(successful), "G48", "Release runtimes",
                $"G48: {family.LibraryRef} missing [{string.Join(", ", missing)}], extra [{string.Join(", ", extra)}].");
        }

        var nativePackagePath = artifacts.NativePackage;
        var file = _fileSystem.GetFile(nativePackagePath);

        if (!file.Exists)
        {
            // Prior NuspecLoad check already recorded this; do not double-report.
            return;
        }

        HashSet<string> entries;

        try
        {
            await using var stream = file.OpenRead();
            await using var archive = new ZipArchive(stream, ZipArchiveMode.Read, leaveOpen: false);
            await EvaluateNativePayloadShapePerRidAsync(checks, artifacts, manifest, archive);
            entries = archive.Entries
                .Select(entry => entry.FullName.Replace('\\', '/'))
                .ToHashSet(StringComparer.OrdinalIgnoreCase);
        }
        catch (Exception ex) when (ex is IOException or InvalidDataException)
        {
            AddCheck(checks, false, "G48", "Native payload", $"G48: cannot read {nativePackagePath}: {ex.Message}");
            return;
        }

        EvaluateBuildTransitiveContract(checks, family, nativePackagePath, entries);
        var library = manifestConfig.LibraryManifests.Single(item => item.Name == family.LibraryRef);
        EvaluateLicensePayload(checks, library, nativePackagePath, entries);
    }

    /// <summary>
    /// G51 — the native package must ship every license that the harvest consolidated for its library, and the harvest must
    /// have the library's own. The notices that a native project keeps in the repository are packed in any case, so they
    /// prove nothing about the harvest.
    /// Last line of defence against the H1 failure mode: a Harvest run invalidates the
    /// consolidated license tree, the operator skips ConsolidateHarvest, the pack gate
    /// somehow passes anyway (future regression or CI-side bypass), and Pack produces a
    /// nupkg with native assets but zero third-party attribution. The upstream layers
    /// (Harvest invalidation + HarvestReadinessValidator receipt gate) should catch this first;
    /// G51 catches it if they don't.
    /// </summary>
    private void EvaluateLicensePayload(
        List<ValidationCheck> checks,
        LibraryManifest library,
        FilePath nativePackagePath,
        HashSet<string> entries)
    {
        var licensesRoot = _pathService.GetHarvestLibraryConsolidatedLicensesDir(library.Name);
        var directory = _fileSystem.GetDirectory(licensesRoot);
        string[] expected = directory.Exists
            ? [.. directory.GetFiles("*", SearchScope.Recursive).Select(file => $"licenses/{licensesRoot.GetRelativePath(file.Path).FullPath}")]
            : [];

        AddCheck(checks, isValid: expected.Any(path => path.StartsWith($"licenses/{library.VcpkgName}/", StringComparison.Ordinal)), code: "G51", name: "License payload",
            message: $"G51: the harvest under '{licensesRoot.FullPath}' has no license of '{library.VcpkgName}' for '{nativePackagePath.GetFilename().FullPath}'. " +
            "Run Harvest + ConsolidateHarvest before Package.");

        var missing = expected.Where(path => !entries.Contains(path)).Order(StringComparer.Ordinal).ToArray();

        AddCheck(checks, isValid: missing.Length == 0, code: "G51", name: "License payload",
            message: $"G51: native package '{nativePackagePath.GetFilename().FullPath}' lacks harvested licenses: {string.Join(", ", missing)}.");
    }

    private static void EvaluateBuildTransitiveContract(
        List<ValidationCheck> checks,
        PackageFamilyConfig family,
        FilePath nativePackagePath,
        HashSet<string> entries)
    {
        var nativePackageId = FamilyIdentifierConventions.NativePackageId(family.Name);
        var wrapperPath = $"buildTransitive/{nativePackageId}.targets";
        var sharedPath = "buildTransitive/Janset.SDL2.Native.Common.targets";

        var hasWrapper = entries.Contains(wrapperPath);
        var hasShared = entries.Contains(sharedPath);

        var missing = new List<string>();

        if (!hasWrapper)
        {
            missing.Add(wrapperPath);
        }

        if (!hasShared)
        {
            missing.Add(sharedPath);
        }

        var valid = missing.Count == 0;
        AddCheck(checks, isValid: valid, code: "G47", name: "BuildTransitive contract",
            message: $"G47: native package '{nativePackagePath.GetFilename().FullPath}' is missing required buildTransitive entry/entries: " +
            $"{string.Join(", ", missing)}. Consumers need the version check and .NET Framework DLL selection.");
    }

    private static async Task EvaluateNativePayloadShapePerRidAsync(List<ValidationCheck> checks, PackageArtifacts artifacts, HarvestManifest manifest, ZipArchive archive)
    {
        var expected = new HashSet<string>(StringComparer.Ordinal);

        foreach (var status in manifest.Rids.Where(item => item.Success))
        {
            var prefix = $"runtimes/{status.Rid}/native/";

            if (status.Statistics is not { InstalledFiles.Count: > 0 } statistics)
            {
                AddCheck(checks, false, "G48", "Native payload shape", $"G48: no installed files recorded for {manifest.LibraryName} on {status.Rid}.");
                continue;
            }

            var names = statistics.InstalledFiles.Keys.ToHashSet(StringComparer.Ordinal);

            if (statistics.Forwarder is { } forwarder)
            {
                names.Add(forwarder);
            }

            expected.UnionWith(names.Select(name => prefix + name));
            var files = status.Fingerprint?.Files ?? [];

            if (status.Fingerprint is null)
            {
                AddCheck(checks, false, "G48", "Native file hash", $"G48: missing fingerprint for {manifest.LibraryName}/{status.Rid}.");
            }
            else if (files.Any(file => file is null))
            {
                AddCheck(checks, false, "G48", "Native file hash", $"G48: Null file for {manifest.LibraryName}/{status.Rid}.");
            }
            else
            {
                var complete = files.Count == names.Count && names.SetEquals(files.Select(file => file.PackageName));
                AddCheck(checks, complete, "G48", "Native file hash", $"G48: Incomplete file inventory for {manifest.LibraryName}/{status.Rid}.");
            }

            foreach (var file in files)
            {
                if (file is not null && archive.GetEntry(prefix + file.PackageName) is { } entry)
                {
                    await using var content = await entry.OpenAsync();
                    var hash = Convert.ToHexStringLower(await SHA512.HashDataAsync(content));
                    AddCheck(checks, hash == file.Sha512, "G48", "Native file hash", $"G48: SHA-512 mismatch for {entry.FullName}.");
                }
            }
        }

        var actual = archive.Entries.Where(entry => entry.FullName.StartsWith("runtimes/", StringComparison.OrdinalIgnoreCase)).ToList();
        var paths = actual.Select(entry => entry.FullName).ToArray();
        var valid = expected.Count > 0 && expected.Count == paths.Length && expected.SetEquals(paths);
        AddCheck(checks, valid, "G48", "Native payload shape",
            $"G48: {artifacts.NativePackage} must contain [{string.Join(", ", expected)}], found [{string.Join(", ", paths)}].");

        foreach (var entry in actual)
        {
            // NuGet writes source UTC as wall time in ZIP, with two-second resolution and no offset.
            var time = entry.LastWriteTime.Ticks;
            var current = time > artifacts.NativePackStarted.UtcTicks - (2 * TimeSpan.TicksPerSecond) && time <= artifacts.NativePackFinished.UtcTicks;
            var plain = ((entry.ExternalAttributes >> 16) & 0xF000) != 0xA000 && (entry.ExternalAttributes & (int)FileAttributes.ReparsePoint) == 0 &&
                !entry.Name.EndsWith(".tar.gz", StringComparison.OrdinalIgnoreCase);
            AddCheck(checks, current && plain, "G48", "Native payload file",
                $"G48: {entry.FullName} must be a plain file dated at pack time, got {new DateTime(time, DateTimeKind.Utc):u}.");
        }
    }

    private static string? TryGetChildValue(XElement parent, string localName, out bool missing)
    {
        var element = parent.Elements().SingleOrDefault(candidate => string.Equals(candidate.Name.LocalName, localName, StringComparison.Ordinal));

        if (element is null)
        {
            missing = true;
            return null;
        }

        missing = false;
        return element.Value.Trim();
    }

    private static bool HaveSameDependencies(
        Dictionary<string, DependencyContract> left,
        Dictionary<string, DependencyContract> right)
    {
        if (left.Count != right.Count)
        {
            return false;
        }

        foreach (var pair in left)
        {
            if (!right.TryGetValue(pair.Key, out var rightValue) ||
                !string.Equals(pair.Value.Version, rightValue.Version, StringComparison.Ordinal) ||
                !string.Equals(pair.Value.Include, rightValue.Include, StringComparison.Ordinal) ||
                !string.Equals(pair.Value.Exclude, rightValue.Exclude, StringComparison.Ordinal))
            {
                return false;
            }
        }

        return true;
    }

    private static string FormatFramework(NuGetFramework framework)
    {
        return framework.GetShortFolderName();
    }

    private static string? NullIfEmpty(string? value) => string.IsNullOrWhiteSpace(value) ? null : value;

    private sealed record DependencyContract(string Version, string? Include, string? Exclude);

    private sealed record PackageNuspec(XDocument Document, string RawXml);
}
