using System.Collections.Immutable;
using System.Text.Json.Serialization;

namespace Build.Data.BindingGeneration.Models;

/// <summary>What no rule can decide about the texts of SDL. An entry that matches nothing stops the generation.</summary>
[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record DocumentationConfig
{
    /// <summary>A mistake in a comment of SDL: C name, then what stands there, then what it should be.</summary>
    [JsonPropertyName("mistakes")] public ImmutableDictionary<string, ImmutableDictionary<string, string>> Mistakes { get; init; } = [];

    /// <summary>A parameter that SDL forgets where it describes the others: function, then parameter, then our text.</summary>
    [JsonPropertyName("added_parameters")] public ImmutableDictionary<string, ImmutableDictionary<string, string>> AddedParameters { get; init; } = [];

    /// <summary>
    /// A sentence that the friendly forms of a function say in other words: function, or the signature of one form, then the sentence of SDL, then ours. An empty text drops
    /// the sentence, and null says that it is right as it stands.
    /// </summary>
    [JsonPropertyName("friendly_sentences")] public ImmutableDictionary<string, ImmutableDictionary<string, string?>> FriendlySentences { get; init; } = [];
}
