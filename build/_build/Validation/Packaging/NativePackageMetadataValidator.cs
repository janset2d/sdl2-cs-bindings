using System.Globalization;
using System.Text.Json;
using Build.Data.Harvest;
using Build.Data.Manifest.Models;
using Build.Data.NativePackageMetadata;
using Build.Host.Cake;
using Build.Results;
using Cake.Core;
using Cake.Core.IO;

namespace Build.Validation.Packaging;

/// <inheritdoc />
public sealed class NativePackageMetadataValidator(INativePackageMetadataRepository nativePackageMetadataRepository, ICakeContext context) : INativePackageMetadataValidator
{
    private readonly INativePackageMetadataRepository _nativePackageMetadataRepository = nativePackageMetadataRepository
        ?? throw new ArgumentNullException(nameof(nativePackageMetadataRepository));

    public async Task<ValidationCheck?> ValidateAsync(
        PackageFamilyConfig family,
        FilePath nativePackagePath,
        string expectedFamilyVersion,
        string expectedCommitSha,
        ManifestConfig manifestConfig,
        HarvestManifest harvest, bool expectedSourceChanged)
    {
        ArgumentNullException.ThrowIfNull(family);
        ArgumentNullException.ThrowIfNull(nativePackagePath);
        ArgumentException.ThrowIfNullOrWhiteSpace(expectedFamilyVersion);
        ArgumentException.ThrowIfNullOrWhiteSpace(expectedCommitSha);
        ArgumentNullException.ThrowIfNull(manifestConfig);
        ArgumentNullException.ThrowIfNull(harvest);

        var metadataResult = await _nativePackageMetadataRepository.ReadFromPackageAsync(nativePackagePath);

        if (metadataResult.IsFailure)
        {
            return Failure($"G55: {metadataResult.Error.Message}");
        }

        var metadata = metadataResult.Value;

        var library = manifestConfig.LibraryManifests.SingleOrDefault(
            candidate => string.Equals(candidate.Name, family.LibraryRef, StringComparison.OrdinalIgnoreCase));

        if (library is null)
        {
            return Failure(
                $"G55: cannot validate metadata for family '{family.Name}' because library_ref '{family.LibraryRef}' is missing in manifest library_manifests[].");
        }

        IReadOnlyDictionary<string, NativeFingerprint> expectedRuntimes;

        try
        {
            expectedRuntimes = NativeFingerprintPolicy.ForPackage(harvest, library, manifestConfig);
        }
        catch (CakeException error)
        {
            return Failure($"G55: {error.Message}");
        }

        var expectedTripletSet = expectedRuntimes.Values
            .Select(runtime => runtime.Triplet)
            .Where(triplet => !string.IsNullOrWhiteSpace(triplet))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(triplet => triplet, StringComparer.OrdinalIgnoreCase)
            .ToList();

        var actualTripletSet = (metadata.TripletSet ?? []).Order(StringComparer.OrdinalIgnoreCase);

        var mismatches = new List<string>();

        if (!string.Equals(metadata.JansetFamilyVersion, expectedFamilyVersion, StringComparison.Ordinal))
        {
            mismatches.Add($"janset_family_version expected '{expectedFamilyVersion}' actual '{metadata.JansetFamilyVersion}'");
        }

        if (!string.Equals(metadata.FamilyIdentifier, family.Name, StringComparison.OrdinalIgnoreCase))
        {
            mismatches.Add($"family_identifier expected '{family.Name}' actual '{metadata.FamilyIdentifier}'");
        }

        if (!string.Equals(metadata.UpstreamLibrary, library.VcpkgName, StringComparison.OrdinalIgnoreCase))
        {
            mismatches.Add($"upstream_library expected '{library.VcpkgName}' actual '{metadata.UpstreamLibrary}'");
        }

        if (!string.Equals(metadata.UpstreamVersion, library.VcpkgVersion, StringComparison.Ordinal))
        {
            mismatches.Add($"upstream_version expected '{library.VcpkgVersion}' actual '{metadata.UpstreamVersion}'");
        }

        if (metadata.VcpkgPortVersion != library.VcpkgPortVersion)
        {
            mismatches.Add(string.Create(CultureInfo.CurrentCulture, $"vcpkg_port_version expected '{library.VcpkgPortVersion}' actual '{metadata.VcpkgPortVersion}'"));
        }

        if (!string.Equals(metadata.BuildCommit, expectedCommitSha, StringComparison.OrdinalIgnoreCase))
        {
            mismatches.Add($"build_commit expected '{expectedCommitSha}' actual '{metadata.BuildCommit}'");
        }

        if (metadata.SourceChanged != expectedSourceChanged)
        {
            mismatches.Add($"source_changed expected '{expectedSourceChanged}' actual '{metadata.SourceChanged}'");
        }

        if (metadata.Runtimes is null || !Matches(metadata.Runtimes, expectedRuntimes))
        {
            mismatches.Add("runtime fingerprints differ from the consolidated harvest");

            foreach (var rid in expectedRuntimes.Keys)
            {
                if (metadata.Runtimes?.GetValueOrDefault(rid) is not { } packed)
                {
                    continue;
                }

                if (packed.Files is null || packed.Files.Any(file => file is null))
                {
                    mismatches.Add(packed.Files is null ? $"Null files for {rid}" : $"Null file for {rid}");
                }

                if (packed.Links is null || packed.Links.Values.Any(target => target is null))
                {
                    mismatches.Add(packed.Links is null ? $"Null links for {rid}" : $"Null link target for {rid}");
                }
            }
        }

        if (!actualTripletSet.SequenceEqual(expectedTripletSet, StringComparer.OrdinalIgnoreCase))
        {
            mismatches.Add($"triplet_set expected '[{string.Join(", ", expectedTripletSet)}]'");
        }

        if (mismatches.Count == 0)
        {
            return null;
        }

        return Failure(
            $"G55: native metadata validation failed for '{nativePackagePath.GetFilename().FullPath}'. {string.Join("; ", mismatches)}");
    }

    private bool Matches(IReadOnlyDictionary<string, NativeFingerprint> actual, IReadOnlyDictionary<string, NativeFingerprint> expected) =>
        JsonElement.DeepEquals(CakeJsonExtensions.DeserializeJson<JsonElement>(context.SerializeJson(actual)),
            CakeJsonExtensions.DeserializeJson<JsonElement>(context.SerializeJson(expected)));

    private static ValidationCheck Failure(string message) => new("Native metadata", ValidationSeverity.Error, message, Code: "G55");
}
