using System.IO.Compression;
using System.Text.Json;
using System.Text.Json.Serialization;
using Build.Host.Cake;
using Build.Results;
using Cake.Core;
using Cake.Core.IO;

namespace Build.Data.NativePackageMetadata;

public sealed class NativePackageMetadataRepository(ICakeContext cakeContext) : INativePackageMetadataRepository
{
    private const string MetadataEntryName = "janset-native-metadata.json";
    private static readonly JsonSerializerOptions PackageJsonOptions = new(CakeJsonExtensions.DefaultJsonOptions)
    {
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
        AllowDuplicateProperties = false,
    };

    private readonly ICakeContext _cakeContext = cakeContext ?? throw new ArgumentNullException(nameof(cakeContext));

    public async Task WriteAsync(FilePath path, NativePackageMetadataDocument metadata, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(path);
        ArgumentNullException.ThrowIfNull(metadata);
        ct.ThrowIfCancellationRequested();

        await _cakeContext.WriteJsonAsync(path, metadata);
        ct.ThrowIfCancellationRequested();
    }

    public async Task<Result<NativePackageMetadataDocument, NativePackageMetadataError>> ReadFromPackageAsync(
        FilePath nativePackagePath,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(nativePackagePath);
        ct.ThrowIfCancellationRequested();

        var file = _cakeContext.FileSystem.GetFile(nativePackagePath);

        if (!file.Exists)
        {
            return Failure(
                $"Native package '{nativePackagePath.GetFilename().FullPath}' is missing, metadata file cannot be validated.");
        }

        try
        {
            await using var stream = file.OpenRead();
            await using var archive = new ZipArchive(stream, ZipArchiveMode.Read, leaveOpen: false);
            var entries = archive.Entries.Where(entry => string.Equals(entry.FullName, MetadataEntryName, StringComparison.OrdinalIgnoreCase)).Take(2).ToArray();

            if (entries.Length == 0)
            {
                return Failure(
                    $"Native package '{nativePackagePath.GetFilename().FullPath}' does not contain root metadata file '{MetadataEntryName}'.");
            }

            if (entries.Length > 1)
            {
                return Failure($"Native package '{nativePackagePath.GetFilename().FullPath}' contains duplicate root metadata entries for '{MetadataEntryName}'.");
            }

            ct.ThrowIfCancellationRequested();

            var metadataContent = await ReadEntryContentAsync(entries[0], ct);
            var metadata = CakeJsonExtensions.DeserializeJson<NativePackageMetadataDocument>(metadataContent, PackageJsonOptions);

            if (metadata is null)
            {
                return Failure(
                    $"Metadata file in '{nativePackagePath.GetFilename().FullPath}' deserialized to null.");
            }

            return Result<NativePackageMetadataDocument, NativePackageMetadataError>.Success(metadata);
        }
        catch (JsonException)
        {
            // A parser diagnostic can include private paths even in property names.
            return Failure($"'{MetadataEntryName}' in '{nativePackagePath.GetFilename().FullPath}' is not valid JSON for the native metadata schema.");
        }
        catch (Exception ex) when (ex is IOException or InvalidDataException)
        {
            return Failure(
                $"Native package '{nativePackagePath.GetFilename().FullPath}' could not be read while validating metadata: {ex.Message}",
                ex);
        }
    }

    private static async Task<string> ReadEntryContentAsync(ZipArchiveEntry entry, CancellationToken ct)
    {
        await using var stream = await entry.OpenAsync(ct);
        using var reader = new StreamReader(stream);
        return await reader.ReadToEndAsync(ct);
    }

    private static Result<NativePackageMetadataDocument, NativePackageMetadataError> Failure(string message, Exception? exception = null)
    {
        return Result<NativePackageMetadataDocument, NativePackageMetadataError>.Failure(new NativePackageMetadataError(message, exception));
    }
}
