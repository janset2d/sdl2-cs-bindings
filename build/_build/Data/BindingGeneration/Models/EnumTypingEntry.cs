using System.Collections.Immutable;
using System.Text.Json.Serialization;

namespace Build.Data.BindingGeneration.Models;

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record EnumTypingEntry
{
    [JsonPropertyName("symbol")] public required string Symbol { get; init; }
    [JsonPropertyName("source_header")] public required string SourceHeader { get; init; }
    [JsonPropertyName("slots")] public required ImmutableList<EnumTypingSlot> Slots { get; init; }
}
