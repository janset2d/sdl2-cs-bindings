using System.Text.Json.Serialization;

namespace Build.Data.BindingGeneration.Models;

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record EnumTypingSlot
{
    [JsonPropertyName("slot")] public required string Slot { get; init; }
    [JsonPropertyName("enum")] public string? Enum { get; init; }
    [JsonPropertyName("enum_header")] public required string EnumHeader { get; init; }
}
