using System.IO.Compression;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Build.Data.Harvest;
using Build.Data.Manifest.Models;
using Build.Data.NativePackageMetadata;
using Build.Data.ProjectMetadata;
using Build.Host.Cake;
using Build.Results;
using Build.Targets.Package.Models;
using Build.Tests.Fixtures;
using Build.Tests.Fixtures.Builders;
using Build.Validation.Conventions;
using Build.Validation.Packaging;
using Cake.Core.IO;
using TUnit.Assertions.Enums;

namespace Build.Tests.Unit.Validation.Packaging;

/// <summary>
/// Covers the current package guardrails: minimum-range dependency emission,
/// family coherence, and package payload/naming validation.
/// </summary>
public sealed partial class PackageOutputValidatorTests
{
    private const string ExpectedAuthors = "Janset2D, Deniz İrgin";
    private const string ExpectedLicenseFile = "LICENSE";
    private const string ExpectedIcon = "janset2d-sdl-min.png";
    private const string ExpectedCommit = "0123456789abcdef0123456789abcdef01234567";

    /// <summary>Core's version in <see cref="ManifestFixture.CreateTestVersions"/>.</summary>
    private const string CoreVersion = "2.32.0";
    private const string LinuxForwarder = "libSDL2_image-forwarder.so";
    private static readonly JsonSerializerOptions OmitNulls = new(CakeJsonExtensions.DefaultJsonOptions) { DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull };

    /// <summary>Long-form TFMs emitted by dotnet pack.</summary>
    private static readonly string[] NuspecFrameworkGroups = [".NETFramework4.6.2", ".NETStandard2.0", "net8.0", "net9.0", "net10.0"];

    /// <summary>Short-form TFMs returned by the MSBuild reader.</summary>
    private static readonly string[] CsprojTargetFrameworks = ["net10.0", "net9.0", "net8.0", "netstandard2.0", "net462"];

    private static PackageOutputValidator CreateValidator(FakeCakeWorld world)
        => new(
            world.CakeContext.FileSystem,
            world.CreateBuildContext().Paths,
            new HarvestManifestRepository(world.CakeContext, world.CreateBuildContext().Paths),
            new NativePackageMetadataValidator(new NativePackageMetadataRepository(world.CakeContext), world.CakeContext),
            new ReadmeMappingTableValidator(world.FileSystem),
            new SatelliteUpperBoundValidator());

    [Test]
    [Arguments("reordered", new string[0], "")]
    [Arguments("missing", new[] { "G48", "G55" }, "fingerprint")]
    [Arguments("omitted-files", new[] { "G48", "G55" }, "Incomplete file inventory for SDL2_image/win-x64.")]
    [Arguments("null-files", new[] { "G48", "G55" }, "Incomplete file inventory for SDL2_image/win-x64.")]
    [Arguments("empty-files", new[] { "G48", "G55" }, "Incomplete file inventory for SDL2_image/win-x64.")]
    [Arguments("unhashed-forwarder", new[] { "G48", "G55" }, "Incomplete file inventory for SDL2_image/linux-x64.")]
    [Arguments("unhashed-library", new[] { "G48", "G55" }, "Incomplete file inventory for SDL2_image/linux-x64.")]
    [Arguments("duplicate-hash", new[] { "G48", "G55" }, "Incomplete file inventory for SDL2_image/linux-x64.")]
    [Arguments("changed", new[] { "G55" }, "runtime fingerprints differ")]
    [Arguments("version", new[] { "G55" }, "Invalid compiler version for SDL2_image/win-x64.")]
    [Arguments("key", new[] { "G55" }, "Invalid dependency key for SDL2_image/win-x64.")]
    [Arguments("abi", new[] { "G55" }, "Invalid dependency ABI for SDL2_image/win-x64.")]
    [Arguments("null-file", new[] { "G48", "G55" }, "Null file for SDL2_image/win-x64.")]
    [Arguments("null-link", new[] { "G55" }, "Invalid link for win-x64/a.")]
    [Arguments("chain", new[] { "G55" }, "Invalid link for win-x64/a.")]
    public async Task Validate_Should_Require_Matching_Fingerprints_Regardless_Of_Runtime_Order(string change, string?[] expectedCodes, string reason)
    {
        var world = FakeCakeWorld.CreateWindows();
        var family = GetFamily("sdl2-image");
        var partialInventory = change is "unhashed-forwarder" or "unhashed-library" or "duplicate-hash";
        var artifacts = CreateArtifacts(world, family, "1.2.3", nativeIncludeMetadataFile: !partialInventory);
        var validator = CreateValidator(world);
        var harvest = SatelliteHarvest();
        var selected = harvest.Rids.Single(status => status.Rid == (partialInventory ? "linux-x64" : "win-x64"));
        var original = selected.Fingerprint ?? throw new InvalidDataException(selected.Rid);
        // JSON permits null entries even when the collection element type is non-nullable.
        var fingerprint = change switch
        {
            "missing" => null,
            "omitted-files" or "null-files" => original with { Files = null! },
            "empty-files" => original with { Files = [] },
            "unhashed-forwarder" => original with { Files = [original.Files[0]] },
            "unhashed-library" => original with { Files = [original.Files[1]] },
            "duplicate-hash" => original with { Files = [original.Files[0], original.Files[0]] },
            "version" => original with { CompilerVersion = "not-a-version" },
            "key" => original with { Dependencies = new Dictionary<string, string>(StringComparer.Ordinal) { ["Lib+png:x64-windows-hybrid"] = new string('d', 64) } },
            "abi" => original with { Dependencies = new Dictionary<string, string>(StringComparer.Ordinal) { ["libpng:x64-windows-hybrid"] = new string('g', 64) } },
            "null-file" => original with { Files = [null!] },
            "null-link" => original with { Links = new Dictionary<string, string>(StringComparer.Ordinal) { ["a"] = null! } },
            "chain" => original with { Links = new Dictionary<string, string>(StringComparer.Ordinal) { ["a"] = "b", ["b"] = null! } },
            "changed" => original with { PackageAbi = new string('c', 64) },
            "reordered" => original,
            _ => throw new ArgumentOutOfRangeException(nameof(change)),
        };
        var rids = change == "reordered" ? harvest.Rids.Reverse() : harvest.Rids.Select(item => item == selected ? item with { Fingerprint = fingerprint } : item);
        var path = world.CreateBuildContext().Paths.GetHarvestLibraryManifestFile(family.LibraryRef);
        world.WithTextFile(path, world.CakeContext.SerializeJson(harvest with { Rids = [.. rids] }, change == "omitted-files" ? OmitNulls : null));

        var report = await ValidateAsync(validator, world, family, artifacts, "1.2.3", DefaultMetadata());

        string ExpectedReason(ValidationCheck error) => partialInventory && error.Code == "G55" ? "does not contain root metadata file" : reason;
        await Assert.That(report.Errors.Select(error => error.Code)).IsEquivalentTo(expectedCodes, CollectionOrdering.Matching);
        await Assert.That(report.Errors.Where(error => !error.Message.Contains(ExpectedReason(error), StringComparison.Ordinal))).IsEmpty();
    }

    [Test]
    public async Task Validate_Should_Fail_When_Native_Dependency_Is_Bracketed_Post_S1()
    {
        var world = FakeCakeWorld.CreateWindows();
        var family = GetFamily("sdl2-image");
        var artifacts = CreateArtifacts(world, family, "1.2.3", nativeDependencyVersion: "[1.2.3]");
        var validator = CreateValidator(world);

        var report = await ValidateAsync(validator, world, family, artifacts, "1.2.3", DefaultMetadata());

        await Assert.That(report.IsValid).IsFalse();
        await Assert.That(string.Join('\n', report.Errors.Select(check => check.Code))).Contains("G21");
    }

    [Test]
    public async Task Validate_Should_Fail_When_CrossFamily_Dependency_Is_Bracketed()
    {
        var world = FakeCakeWorld.CreateWindows();
        var family = GetFamily("sdl2-image");
        var artifacts = CreateArtifacts(world, family, "1.2.3", coreDependencyVersion: "[1.2.3]");
        var validator = CreateValidator(world);

        var report = await ValidateAsync(validator, world, family, artifacts, "1.2.3", DefaultMetadata());

        await Assert.That(report.IsValid).IsFalse();
        await Assert.That(string.Join('\n', report.Errors.Select(check => check.Code))).Contains("G56");
    }

    [Test]
    public async Task Validate_Should_Fail_When_Core_Starts_At_The_Version_Of_The_Satellite()
    {
        var world = FakeCakeWorld.CreateWindows();
        var family = GetFamily("sdl2-image");
        var artifacts = CreateArtifacts(world, family, "1.2.3", coreDependencyVersion: BuildCrossFamilyRangeExpression(family, "1.2.3"));

        var report = await ValidateAsync(CreateValidator(world), world, family, artifacts, "1.2.3", DefaultMetadata());

        await Assert.That(report.Errors.Select(check => check.Message).First()).Contains("lower bound '>=2.32.0'");
    }

    [Test]
    public async Task Validate_Should_Fail_When_Native_Dependency_Excludes_Build_Assets()
    {
        var world = FakeCakeWorld.CreateWindows();
        var family = GetFamily("sdl2-image");

        var dependencyGroups = CreateDependencyGroups(
            NuspecFrameworkGroups
                .Select(group => (group, CreateDependencyMap(
                    family,
                    "1.2.3",
                    "1.2.3")))
                .ToList(),
            nativeDependencyMetadata: "exclude=\"Build,Analyzers\"");

        var artifacts = CreateArtifacts(
            world,
            family,
            "1.2.3",
            managedDependencyGroupsXml: dependencyGroups);

        var validator = CreateValidator(world);

        var report = await ValidateAsync(validator, world, family, artifacts, "1.2.3", DefaultMetadata());

        await Assert.That(report.IsValid).IsFalse();
        await Assert.That(string.Join('\n', report.Errors.Select(check => check.Code))).Contains("G21");
    }

    [Test]
    public async Task Validate_Should_Fail_When_Managed_And_Native_Versions_Drift()
    {
        // Detect mismatched family members that would otherwise resolve silently under
        // the minimum-range contract.
        var world = FakeCakeWorld.CreateWindows();
        var family = GetFamily("sdl2-image");
        var artifacts = CreateArtifacts(world, family, "1.2.3", nativePackageVersion: "1.2.4");
        var validator = CreateValidator(world);

        var report = await ValidateAsync(validator, world, family, artifacts, "1.2.3", DefaultMetadata());

        await Assert.That(report.IsValid).IsFalse();
        await Assert.That(string.Join('\n', report.Errors.Select(check => check.Code))).Contains("G23");
    }

    [Test]
    public async Task Validate_Should_Fail_When_TargetFramework_Groups_Are_Inconsistent()
    {
        var world = FakeCakeWorld.CreateWindows();
        var family = GetFamily("sdl2-image");

        var dependencyGroups = CreateDependencyGroups(
            NuspecFrameworkGroups
                .Select(group =>
                    group == "net10.0"
                        ? (group, CreateDependencyMap(family, "1.2.3", "9.9.9"))
                        : (group, CreateDependencyMap(family, "1.2.3", "1.2.3")))
                .ToList());

        var artifacts = CreateArtifacts(
            world,
            family,
            "1.2.3",
            managedDependencyGroupsXml: dependencyGroups);

        var validator = CreateValidator(world);

        var report = await ValidateAsync(validator, world, family, artifacts, "1.2.3", DefaultMetadata());

        await Assert.That(report.IsValid).IsFalse();
        await Assert.That(string.Join('\n', report.Errors.Select(check => check.Code))).Contains("G22");
    }

    [Test]
    [Arguments(".NETStandard2.0", "System.Memory", "")]
    [Arguments(".NETFramework4.6.2", "System.Runtime.CompilerServices.Unsafe", "")]
    [Arguments(".NETStandard2.0", "System.Text.Json", "G22")]
    [Arguments("net10.0", "System.Memory", "G22")]
    public async Task Validate_Should_Accept_The_Span_Packages_Only_On_The_Older_Frameworks(string framework, string packageId, string expectedCode)
    {
        var world = FakeCakeWorld.CreateWindows();
        var family = GetFamily("sdl2-image");
        var groups = NuspecFrameworkGroups
            .Select(group => (group, CreateDependencyMap(family, "1.2.3", BuildCrossFamilyRangeExpression(family, CoreVersion))))
            .ToList();
        groups.Single(item => item.group == framework).Item2[packageId] = "4.6.3";
        var artifacts = CreateArtifacts(world, family, "1.2.3", managedDependencyGroupsXml: CreateDependencyGroups(groups));

        var report = await ValidateAsync(CreateValidator(world), world, family, artifacts, "1.2.3", DefaultMetadata());

        await Assert.That(string.Join(' ', report.Errors.Select(check => check.Code).Distinct(StringComparer.Ordinal))).IsEqualTo(expectedCode);
    }

    [Test]
    public async Task Validate_Should_Fail_When_A_Span_Package_Is_Listed_Twice()
    {
        var world = FakeCakeWorld.CreateWindows();
        var family = GetFamily("sdl2-image");
        const string group = "<group targetFramework=\".NETStandard2.0\">";
        const string entry = "<dependency id=\"System.Memory\" version=\"4.6.3\" />";
        var groups = NuspecFrameworkGroups
            .Select(framework => (framework, CreateDependencyMap(family, "1.2.3", BuildCrossFamilyRangeExpression(family, CoreVersion))))
            .ToList();
        var twice = CreateDependencyGroups(groups).Replace(group, group + entry + entry, StringComparison.Ordinal);
        var artifacts = CreateArtifacts(world, family, "1.2.3", managedDependencyGroupsXml: twice);

        var report = await ValidateAsync(CreateValidator(world), world, family, artifacts, "1.2.3", DefaultMetadata());

        await Assert.That(report.Errors.Select(check => check.Message).Single()).Contains("duplicate dependency id(s) 'System.Memory'");
    }

    [Test]
    public async Task Validate_Should_Fail_When_Managed_Symbol_Package_Is_Missing()
    {
        var world = FakeCakeWorld.CreateWindows();
        var family = GetFamily("sdl2-image");
        var artifacts = CreateArtifacts(world, family, "1.2.3", includeSymbols: false);
        var validator = CreateValidator(world);

        var report = await ValidateAsync(validator, world, family, artifacts, "1.2.3", DefaultMetadata());

        await Assert.That(report.IsValid).IsFalse();
        await Assert.That(string.Join('\n', report.Errors.Select(check => check.Code))).Contains("G25");
    }

    [Test]
    public async Task Validate_Should_Fail_When_Repository_Commit_Drifts()
    {
        var world = FakeCakeWorld.CreateWindows();
        var family = GetFamily("sdl2-image");
        var artifacts = CreateArtifacts(world, family, "1.2.3", commit: "deadbeefdeadbeefdeadbeefdeadbeefdeadbeef");
        var validator = CreateValidator(world);

        var report = await ValidateAsync(validator, world, family, artifacts, "1.2.3", DefaultMetadata());

        await Assert.That(report.IsValid).IsFalse();
        await Assert.That(string.Join('\n', report.Errors.Select(check => check.Code))).Contains("G26");
    }

    [Test]
    public async Task Validate_Should_Fail_When_Nuspec_Authors_Differ_From_Csproj_Metadata()
    {
        var world = FakeCakeWorld.CreateWindows();
        var family = GetFamily("sdl2-image");
        var artifacts = CreateArtifacts(world, family, "1.2.3", authors: "Wrong Author");
        var validator = CreateValidator(world);

        var report = await ValidateAsync(validator, world, family, artifacts, "1.2.3", DefaultMetadata());

        await Assert.That(report.IsValid).IsFalse();
        await Assert.That(string.Join('\n', report.Errors.Select(check => check.Code))).Contains("G27");
    }

    [Test]
    public async Task Validate_Should_Read_Nuspec_Entry_Headers_Asynchronously()
    {
        var world = FakeCakeWorld.CreateWindows();
        var family = GetFamily("sdl2-image");
        var artifacts = CreateArtifacts(world, family, "1.2.3", authors: "Other authors");
        world.WithAsyncZipEntryReads(artifacts.ManagedPackage, ZipArchiveMode.Read);
        var validator = CreateValidator(world);

        var report = await ValidateAsync(validator, world, family, artifacts, "1.2.3", DefaultMetadata());

        await Assert.That(report.Errors.Select(check => check.Message)).IsEquivalentTo(
        [
            $"G27: package 'Janset.SDL2.Image.1.2.3.nupkg' emitted authors 'Other authors', expected '{ExpectedAuthors}' (resolved from Directory.Build.props).",
            $"G27: package 'Janset.SDL2.Image.Native.1.2.3.nupkg' emitted authors 'Other authors', expected '{ExpectedAuthors}' (resolved from Directory.Build.props).",
        ], CollectionOrdering.Matching);
    }

    [Test]
    public async Task Validate_Should_Fail_When_Csproj_TargetFrameworks_Diverge_From_Nuspec_Groups()
    {
        var world = FakeCakeWorld.CreateWindows();
        var family = GetFamily("sdl2-image");
        var artifacts = CreateArtifacts(world, family, "1.2.3");
        var validator = CreateValidator(world);

        var metadataMissingNet462 = DefaultMetadata(targetFrameworks: ["net10.0", "net9.0", "net8.0", "netstandard2.0"]);

        var report = await ValidateAsync(validator, world, family, artifacts, "1.2.3", metadataMissingNet462);

        await Assert.That(report.IsValid).IsFalse();
        await Assert.That(string.Join('\n', report.Errors.Select(check => check.Code))).Contains("G22");
    }

    [Test]
    public async Task Validate_Should_Fail_When_Native_Package_Missing_BuildTransitive_Wrapper()
    {
        var world = FakeCakeWorld.CreateWindows();
        var family = GetFamily("sdl2-image");
        var artifacts = CreateArtifacts(world, family, "1.2.3", nativeIncludeBuildTransitiveWrapper: false);
        var validator = CreateValidator(world);

        var report = await ValidateAsync(validator, world, family, artifacts, "1.2.3", DefaultMetadata());

        await Assert.That(report.IsValid).IsFalse();
        await Assert.That(string.Join('\n', report.Errors.Select(check => check.Code))).Contains("G47");
    }

    [Test]
    public async Task Validate_Should_Fail_When_Native_Package_Missing_Shared_Common_Targets()
    {
        var world = FakeCakeWorld.CreateWindows();
        var family = GetFamily("sdl2-image");
        var artifacts = CreateArtifacts(world, family, "1.2.3", nativeIncludeSharedCommonTargets: false);
        var validator = CreateValidator(world);

        var report = await ValidateAsync(validator, world, family, artifacts, "1.2.3", DefaultMetadata());

        await Assert.That(report.IsValid).IsFalse();
        await Assert.That(string.Join('\n', report.Errors.Select(check => check.Code))).Contains("G47");
    }

    [Test]
    public async Task Validate_Should_Name_The_Harvested_License_That_The_Native_Package_Lacks()
    {
        var world = FakeCakeWorld.CreateWindows();
        var family = GetFamily("sdl2-image");
        var artifacts = CreateArtifacts(world, family, "1.2.3");
        world.WithTextFile("artifacts/harvest_output/SDL2_image/licenses/_consolidated/zlib/copyright", "a license that was not packed");
        var validator = CreateValidator(world);

        var report = await ValidateAsync(validator, world, family, artifacts, "1.2.3", DefaultMetadata());

        await Assert.That(report.Errors.Single().Message).IsEqualTo(
            "G51: native package 'Janset.SDL2.Image.Native.1.2.3.nupkg' lacks harvested licenses: licenses/zlib/copyright.");
    }

    [Test]
    [Arguments(false)]
    [Arguments(true)]
    public async Task Validate_Should_Fail_When_The_Harvest_Lacks_The_License_Of_Its_Own_Library(bool hasLicenseOfADependency)
    {
        // G51: last line of defence against the H1 failure mode — if upstream invalidation + gate are
        // bypassed, this post-pack check catches a nupkg shipped without the harvested licenses.
        var world = FakeCakeWorld.CreateWindows();
        var family = GetFamily("sdl2-image");
        var artifacts = CreateArtifacts(world, family, "1.2.3", harvestHasLicenses: false);

        if (hasLicenseOfADependency)
        {
            world.WithTextFile("artifacts/harvest_output/SDL2_image/licenses/_consolidated/timidity/copyright", "a license that the package has");
        }

        var validator = CreateValidator(world);

        var report = await ValidateAsync(validator, world, family, artifacts, "1.2.3", DefaultMetadata());

        await Assert.That(report.Errors.Single().Message).StartsWith("G51: the harvest under");
    }

    [Test]
    public async Task Validate_Should_Fail_When_Native_Package_Contains_An_Archive()
    {
        var world = FakeCakeWorld.CreateWindows();
        var family = GetFamily("sdl2-image");
        var artifacts = CreateArtifacts(world, family, "1.2.3", nativeLinuxFileName: "native.tar.gz");

        var report = await ValidateAsync(CreateValidator(world), world, family, artifacts, "1.2.3", DefaultMetadata());

        await Assert.That(report.IsValid).IsFalse();
        await Assert.That(report.Errors).Contains(error => error.Code == "G48" && error.Message.Contains("native.tar.gz", StringComparison.Ordinal));
    }

    [Test]
    [Arguments("bytes")]
    [Arguments("time")]
    [Arguments("link")]
    [Arguments("extra")]
    [Arguments("missing")]
    public async Task Validate_Should_Reject_Changes_To_The_Packed_Native_Files(string change)
    {
        var world = FakeCakeWorld.CreateWindows();
        var family = GetFamily("sdl2-image");
        var artifacts = CreateArtifacts(world, family, "1.2.3", nativeLinuxContent: change == "bytes" ? "Linux-library" : null);

        var package = world.FileSystem.GetFile(artifacts.NativePackage);
        await using var bytes = new MemoryStream();

        await using (var input = package.OpenRead())
        {
            await input.CopyToAsync(bytes);
        }

        await using (var archive = new ZipArchive(bytes, ZipArchiveMode.Update, leaveOpen: true))
        {
            var file = archive.GetEntry("runtimes/linux-x64/native/libSDL2_image.so")!;

            switch (change)
            {
                case "time":
                    file.LastWriteTime = ClockData.Timestamp.AddDays(-1);
                    break;
                case "link":
                    file.ExternalAttributes = unchecked((int)0xA1FF0000);
                    break;
                case "extra":
                    archive.CreateEntry("runtimes/linux-x64/native/libother.so").LastWriteTime = ClockData.Timestamp;
                    break;
                case "missing":
                    file.Delete();
                    break;
            }
        }

        await using (var output = package.Open(FileMode.Create, FileAccess.Write, FileShare.None))
        {
            bytes.Position = 0;
            await bytes.CopyToAsync(output);
        }

        var report = await ValidateAsync(CreateValidator(world), world, family, artifacts, "1.2.3", DefaultMetadata());

        var message = report.Errors.Single(error => error.Code == "G48").Message;
        await Assert.That(message).Contains(change == "bytes" ? "SHA-512 mismatch for runtimes/linux-x64/native/libSDL2_image.so." : "libSDL2_image.so");
    }

    [Test]
    public async Task Validate_Should_Fail_When_Project_Metadata_License_Is_Empty()
    {
        var world = FakeCakeWorld.CreateWindows();
        var family = GetFamily("sdl2-image");
        var artifacts = CreateArtifacts(world, family, "1.2.3");
        var validator = CreateValidator(world);

        var metadata = new EvaluatedProjectMetadata(
            TargetFrameworks: CsprojTargetFrameworks,
            DefaultTargetFramework: CsprojTargetFrameworks[0],
            LatestTargetFramework: CsprojTargetFrameworks[0],
            Authors: ExpectedAuthors,
            PackageLicenseFile: string.Empty,
            PackageIcon: ExpectedIcon);

        var report = await ValidateAsync(validator, world, family, artifacts, "1.2.3", metadata);

        await Assert.That(report.IsValid).IsFalse();
        await Assert.That(string.Join('\n', report.Errors.Select(check => check.Name))).Contains("Project metadata completeness");
    }

    private static EvaluatedProjectMetadata DefaultMetadata(
        IReadOnlyList<string>? targetFrameworks = null,
        string? authors = null,
        string? licenseFile = null,
        string? icon = null)
    {
        return new EvaluatedProjectMetadata(
            TargetFrameworks: targetFrameworks ?? CsprojTargetFrameworks,
            DefaultTargetFramework: CsprojTargetFrameworks[0],
            LatestTargetFramework: CsprojTargetFrameworks[0],
            Authors: authors ?? ExpectedAuthors,
            PackageLicenseFile: licenseFile ?? ExpectedLicenseFile,
            PackageIcon: icon ?? ExpectedIcon);
    }

    private static PackageFamilyConfig GetFamily(string familyName)
    {
        return ManifestFixture.CreateTestManifestConfig().PackageFamilies.Single(family => string.Equals(family.Name, familyName, StringComparison.OrdinalIgnoreCase));
    }

    private static async Task<ValidationReport> ValidateAsync(
        PackageOutputValidator validator,
        FakeCakeWorld world,
        PackageFamilyConfig family,
        PackageArtifacts artifacts,
        string expectedVersion,
        EvaluatedProjectMetadata metadata,
        string? symbolChange = null,
        string[]? promised = null)
    {
        var runtimes = promised?.Select(rid => ManifestFixture.RealManifest.Runtimes.Single(runtime => runtime.Rid == rid)) ?? ManifestFixture.RealManifest.Runtimes;
        var manifest = ManifestFixture.CreateTestManifestConfig() with { Runtimes = [.. runtimes] };
        var readmePath = EnsureReadme(world, manifest);
        await AddManagedAssetsAsync(world.FileSystem.GetFile(artifacts.ManagedPackage), family.Name, "dll", symbolChange);

        if (world.FileSystem.GetFile(artifacts.ManagedSymbolsPackage) is { Exists: true } symbols)
        {
            await AddManagedAssetsAsync(symbols, family.Name, "pdb", symbolChange);
        }

        return await validator.ValidateAsync(
            family,
            artifacts,
            ManifestFixture.CreateTestVersions(expectedVersion),
            ExpectedCommit,
            metadata,
            manifest,
            readmePath);
    }

    private static FilePath EnsureReadme(FakeCakeWorld world, ManifestConfig manifest)
    {
        var readmePath = world.RepoRoot.CombineWithFilePath("README.md");
        world.WithTextFile(readmePath, ReadmeMappingTableBlock.BuildBlock(manifest));
        return readmePath;
    }

    private static PackageArtifacts CreateArtifacts(
        FakeCakeWorld world,
        PackageFamilyConfig family,
        string version,
        string? nativeDependencyVersion = null,
        string? coreDependencyVersion = null,
        string? managedDependencyGroupsXml = null,
        string? nativePackageVersion = null,
        string? commit = null,
        string? authors = null,
        bool includeSymbols = true,
        bool nativeIncludeBuildTransitiveWrapper = true,
        bool nativeIncludeSharedCommonTargets = true,
        bool harvestHasLicenses = true,
        bool nativeIncludeMetadataFile = true,
        string? nativeLinuxContent = null,
        string? nativeLinuxFileName = null)
    {
        var managedPackageId = FamilyIdentifierConventions.ManagedPackageId(family.Name);
        var nativePackageId = FamilyIdentifierConventions.NativePackageId(family.Name);

        var managedPackagePath = world.RepoRoot.CombineWithFilePath($"artifacts/packages/{managedPackageId}.{version}.nupkg");
        var nativePackagePath = world.RepoRoot.CombineWithFilePath($"artifacts/packages/{nativePackageId}.{version}.nupkg");
        var symbolsPackagePath = world.RepoRoot.CombineWithFilePath($"artifacts/packages/{managedPackageId}.{version}.snupkg");

        var dependencyGroups = managedDependencyGroupsXml ?? CreateDependencyGroups(
            NuspecFrameworkGroups
                .Select(group => (group, CreateDependencyMap(
                    family,
                    nativeDependencyVersion ?? version,
                    coreDependencyVersion ?? BuildCrossFamilyRangeExpression(family, CoreVersion))))
                .ToList());

        NuspecBuilder.SeedEntries(
            world,
            managedPackagePath,
            [("package.nuspec", CreateManagedNuspec(
                family,
                version,
                dependencyGroups,
                commit ?? ExpectedCommit,
                authors ?? ExpectedAuthors))]);

        var nativeEntries = new List<(string EntryName, string Content)>
        {
            ("package.nuspec", CreateNativeNuspec(
                family,
                nativePackageVersion ?? version,
                commit ?? ExpectedCommit,
                authors ?? ExpectedAuthors)),
            ($"runtimes/linux-x64/native/{nativeLinuxFileName ?? $"lib{family.LibraryRef}.so"}", nativeLinuxContent ?? "linux-library"),
            ($"runtimes/linux-x64/native/{LinuxForwarder}", "forwarder"),
            ($"runtimes/osx-x64/native/lib{family.LibraryRef}.dylib", "osx-library"),
        };

        if (nativeIncludeBuildTransitiveWrapper)
        {
            nativeEntries.Add(($"buildTransitive/{nativePackageId}.targets", "<Project />"));
        }

        if (nativeIncludeSharedCommonTargets)
        {
            nativeEntries.Add(("buildTransitive/Janset.SDL2.Native.Common.targets", "<Project />"));
        }

        nativeEntries.Add(("licenses/timidity/copyright", "a notice that the native project keeps in the repository"));

        if (harvestHasLicenses)
        {
            var port = ManifestFixture.CreateTestManifestConfig().LibraryManifests.Single(library => library.Name == family.LibraryRef).VcpkgName;
            world.WithTextFile($"artifacts/harvest_output/{family.LibraryRef}/licenses/_consolidated/{port}/copyright", "zlib license text");
            nativeEntries.Add(($"licenses/{port}/copyright", "zlib license text"));
        }

        var harvest = SatelliteHarvest();
        world.WithTextFile($"artifacts/harvest_output/{family.LibraryRef}/harvest-manifest.json", world.CakeContext.SerializeJson(harvest));

        if (nativeIncludeMetadataFile)
        {
            nativeEntries.Add(("janset-native-metadata.json", CreateNativeMetadataJson(family, version, commit ?? ExpectedCommit, harvest)));
        }

        nativeEntries.Add(($"runtimes/win-x64/native/{family.LibraryRef}.dll", "win-x64-dll"));

        NuspecBuilder.SeedEntries(world, nativePackagePath, nativeEntries);

        if (includeSymbols)
        {
            NuspecBuilder.SeedEntries(
                world,
                symbolsPackagePath,
                [("symbols.nuspec", "<package><metadata><id>symbols</id></metadata></package>")]);
        }

        return new PackageArtifacts(managedPackagePath, symbolsPackagePath, nativePackagePath, ClockData.Timestamp, ClockData.Timestamp);
    }

    private static HarvestManifest SatelliteHarvest()
    {
        var manifest = ManifestFixture.ReadyHarvest;
        var library = ManifestFixture.CreateTestSatelliteLibrary();
        var fingerprint = ManifestFixture.CoreHarvest.Rids.Single().Fingerprint! with { Version = library.VcpkgVersion, PortVersion = library.VcpkgPortVersion };
        var rids = manifest.Rids.Select(status =>
        {
            var (name, bytes) = status.Rid switch
            {
                "win-x64" => ($"{library.Name}.dll", "win-x64-dll"),
                "linux-x64" => ($"lib{library.Name}.so", "linux-library"),
                _ => ($"lib{library.Name}.dylib", "osx-library"),
            };
            var files = new Dictionary<string, string>(StringComparer.Ordinal) { [name] = name };
            var digest = Convert.ToHexStringLower(SHA512.HashData(Encoding.UTF8.GetBytes(bytes)));
            var installed = new NativeFile(name, name, "library", digest);
            var forwarder = status.Rid == "linux-x64"
                ? new NativeFile(null, LinuxForwarder, "forwarder", Convert.ToHexStringLower(SHA512.HashData("forwarder"u8)))
                : null;
            return status with
            {
                LibraryName = library.Name,
                Statistics = status.Statistics! with { InstalledFiles = files, RuntimeFilesCount = 0, Forwarder = forwarder?.PackageName },
                Fingerprint = fingerprint with { Triplet = status.Triplet, Files = forwarder is null ? [installed] : [installed, forwarder] },
            };
        });
        return manifest with { LibraryName = library.Name, Rids = [.. rids] };
    }

    private static Dictionary<string, string> CreateDependencyMap(PackageFamilyConfig family, string nativeVersion, string? coreVersion)
    {
        var dependencyMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            [FamilyIdentifierConventions.NativePackageId(family.Name)] = nativeVersion,
        };

        foreach (var dependencyFamily in family.DependsOn)
        {
            dependencyMap[FamilyIdentifierConventions.ManagedPackageId(dependencyFamily)] = coreVersion
                ?? throw new InvalidOperationException("Expected a cross-family dependency version.");
        }

        return dependencyMap;
    }

    private static string BuildCrossFamilyRangeExpression(PackageFamilyConfig family, string lowerBoundVersion)
    {
        ArgumentNullException.ThrowIfNull(family);
        ArgumentException.ThrowIfNullOrWhiteSpace(lowerBoundVersion);

        var manifest = ManifestFixture.CreateTestManifestConfig();
        var coreFamily = manifest.PackageFamilies.Single(config => string.Equals(config.Name, family.DependsOn[0], StringComparison.OrdinalIgnoreCase));
        var coreLibrary = manifest.LibraryManifests.Single(library => string.Equals(library.Name, coreFamily.LibraryRef, StringComparison.OrdinalIgnoreCase));

        if (!NuGet.Versioning.NuGetVersion.TryParse(coreLibrary.VcpkgVersion, out var coreUpstreamVersion))
        {
            throw new InvalidOperationException($"Invalid test fixture core vcpkg version '{coreLibrary.VcpkgVersion}'.");
        }

        var upperBound = new NuGet.Versioning.NuGetVersion(coreUpstreamVersion.Major + 1, 0, 0);
        return $"[{lowerBoundVersion}, {upperBound})";
    }

    private static string CreateDependencyGroups(
        IReadOnlyList<(string Framework, Dictionary<string, string> Versions)> groups,
        string nativeDependencyMetadata = "include=\"All\"",
        string crossFamilyDependencyMetadata = "exclude=\"Build,Analyzers\"")
    {
        var groupXml = string.Join(
            Environment.NewLine,
            groups.Select(group =>
                $"      <group targetFramework=\"{group.Framework}\">{Environment.NewLine}" +
                string.Join(
                    Environment.NewLine,
                    group.Versions.Select(pair =>
                    {
                        var metadata = pair.Key.EndsWith(".Native", StringComparison.OrdinalIgnoreCase)
                            ? nativeDependencyMetadata
                            : crossFamilyDependencyMetadata;

                        return $"        <dependency id=\"{pair.Key}\" version=\"{pair.Value}\" {metadata} />";
                    })) +
                $"{Environment.NewLine}      </group>"));

        return groupXml;
    }

    private static string CreateNativeMetadataJson(PackageFamilyConfig family, string familyVersion, string commit, HarvestManifest harvest)
    {
        ArgumentNullException.ThrowIfNull(family);
        ArgumentException.ThrowIfNullOrWhiteSpace(familyVersion);
        ArgumentException.ThrowIfNullOrWhiteSpace(commit);

        var manifest = ManifestFixture.CreateTestManifestConfig();
        var library = manifest.LibraryManifests.Single(l => string.Equals(l.Name, family.LibraryRef, StringComparison.OrdinalIgnoreCase));

        var metadata = new NativePackageMetadataDocument
        {
            JansetFamilyVersion = familyVersion,
            FamilyIdentifier = family.Name,
            UpstreamLibrary = library.VcpkgName,
            UpstreamVersion = library.VcpkgVersion,
            VcpkgPortVersion = library.VcpkgPortVersion,
            Runtimes = harvest.Rids.ToDictionary(item => item.Rid, item => item.Fingerprint!, StringComparer.Ordinal),
            TripletSet = [.. harvest.Rids.Select(runtime => runtime.Triplet)],
            BuildCommit = commit,
        };

        return JsonSerializer.Serialize(metadata, CakeJsonExtensions.DefaultJsonOptions);
    }

    private static string CreateManagedNuspec(
        PackageFamilyConfig family,
        string version,
        string dependencyGroupsXml,
        string commit,
        string authors)
    {
        return $"""
            <?xml version="1.0" encoding="utf-8"?>
            <package xmlns="http://schemas.microsoft.com/packaging/2013/05/nuspec.xsd">
              <metadata>
                <id>{FamilyIdentifierConventions.ManagedPackageId(family.Name)}</id>
                <version>{version}</version>
                <authors>{authors}</authors>
                <license type="file">LICENSE</license>
                <icon>janset2d-sdl-min.png</icon>
                <repository type="git" url="https://github.com/janset2d/sdl2-cs-bindings" commit="{commit}" />
                <dependencies>
            {dependencyGroupsXml}
                </dependencies>
              </metadata>
            </package>
            """;
    }

    private static string CreateNativeNuspec(
        PackageFamilyConfig family,
        string version,
        string commit,
        string authors)
    {
        return $"""
            <?xml version="1.0" encoding="utf-8"?>
            <package xmlns="http://schemas.microsoft.com/packaging/2013/05/nuspec.xsd">
              <metadata>
                <id>{FamilyIdentifierConventions.NativePackageId(family.Name)}</id>
                <version>{version}</version>
                <authors>{authors}</authors>
                <license type="file">LICENSE</license>
                <icon>janset2d-sdl-min.png</icon>
                <repository type="git" url="https://github.com/janset2d/sdl2-cs-bindings" commit="{commit}" />
              </metadata>
            </package>
            """;
    }
}
