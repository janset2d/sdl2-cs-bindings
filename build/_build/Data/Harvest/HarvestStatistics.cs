using System.Text.Json.Serialization;

namespace Build.Data.Harvest;

/// <summary>
/// Summary statistics from a harvest operation.
/// </summary>
public sealed record HarvestStatistics
{
    [JsonPropertyName("primary_files_count")]
    public required int PrimaryFilesCount { get; init; }

    [JsonPropertyName("runtime_files_count")]
    public required int RuntimeFilesCount { get; init; }

    [JsonPropertyName("installed_files")]
    public IReadOnlyDictionary<string, string> InstalledFiles { get; init; } = new Dictionary<string, string>(StringComparer.Ordinal);

    [JsonPropertyName("forwarder")]
    public string? Forwarder { get; init; }
}
