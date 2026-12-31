using System.Text.Json.Serialization;

namespace Build.Data.Harvest;

public sealed record NativeFile(
    [property: JsonPropertyName("installed_name")] string? InstalledName,
    [property: JsonPropertyName("package_name")] string PackageName,
    [property: JsonPropertyName("role")] string Role,
    [property: JsonPropertyName("sha512")] string Sha512);
