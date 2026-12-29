using System.Collections.Immutable;
using System.Text.Json.Serialization;

namespace Build.Data.BindingGeneration.Models;

/// <summary>SDL3 supplies only the type name. The members and their values belong to the family's own headers.</summary>
[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record NamedGroupConfig
{
    [JsonPropertyName("base_type")] public required string BaseType { get; init; }
    [JsonPropertyName("flags")] public required bool Flags { get; init; }
    [JsonPropertyName("members")] public required ImmutableList<string> Members { get; init; }
    [JsonPropertyName("pattern")] public required string Pattern { get; init; }
    [JsonPropertyName("left_out")] public ImmutableDictionary<string, ImmutableList<string>> LeftOut { get; init; } = [];
    [JsonPropertyName("sdl3_version")] public required string Sdl3Version { get; init; }
}
