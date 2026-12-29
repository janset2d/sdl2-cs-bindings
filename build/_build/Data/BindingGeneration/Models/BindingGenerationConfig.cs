using System.Collections.Immutable;
using System.Text.Json.Serialization;
using Cake.Core.IO;

namespace Build.Data.BindingGeneration.Models;

/// <summary>Family generation policy; resolved identity is stamped by the repository, not persisted twice.</summary>
[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record BindingGenerationConfig
{
    private static readonly ImmutableHashSet<string> DefaultExcludedFunctions = [with(StringComparer.Ordinal)];

    [JsonIgnore] public string FamilyId { get; init; } = string.Empty;
    [JsonIgnore] public string LibraryName { get; init; } = string.Empty;
    [JsonIgnore] public string LibraryVersion { get; init; } = string.Empty;
    [JsonIgnore] public bool IsCoreLib { get; init; }
    [JsonIgnore] public string GeneratedRoot => new FilePath(GenerationProject).GetDirectory().Combine("Generated").FullPath;

    [JsonPropertyName("enabled")] public required bool Enabled { get; init; }
    [JsonPropertyName("required_surface_header")] public string? RequiredSurfaceHeader { get; init; }
    [JsonPropertyName("peer_evidence")] public required PeerEvidenceConfig PeerEvidence { get; init; }
    [JsonPropertyName("managed_namespace")] public required string ManagedNamespace { get; init; }
    [JsonPropertyName("primary_class_name")] public required string PrimaryClassName { get; init; }
    [JsonPropertyName("owned_prefixes")] public required ImmutableList<string> OwnedPrefixes { get; init; }
    [JsonPropertyName("generation_project")] public string GenerationProject { get; init; } = string.Empty;
    [JsonPropertyName("rsp")] public string Rsp { get; init; } = string.Empty;
    /// <summary>Our C header that wraps the function-like macros of the family as functions.</summary>
    [JsonPropertyName("macro_header")] public string? MacroHeader { get; init; }

    [JsonPropertyName("owner_mode")] public bool OwnerMode { get; init; }
    [JsonPropertyName("platform_sensitive_headers")] public ImmutableList<string> PlatformSensitiveHeaders { get; init; } = [];
    [JsonPropertyName("opaque_handles")] public OpaqueHandlesConfig OpaqueHandles { get; init; } = new();
    [JsonPropertyName("flags_enums")] public FlagsEnumsConfig FlagsEnums { get; init; } = new();

    [JsonPropertyName("named_groups")] public ImmutableDictionary<string, NamedGroupConfig> NamedGroups { get; init; } = [];

    /// <summary>
    /// An enum, then the numbers that have it in C: the parameter or the field behind its function or record, or <c>return</c>, as in
    /// <c>SDL_Keysym.mod</c>. A <c>*</c> stands for any part of a name.
    /// </summary>
    [JsonPropertyName("enum_typing")] public ImmutableDictionary<string, ImmutableList<string>> EnumTyping { get; init; } = [];

    [JsonPropertyName("preformatted_functions")] public ImmutableList<string> PreformattedFunctions { get; init; } = [];

    /// <summary>
    /// Function, then parameter or <c>return</c>, then what stands for the pointer: <c>utf8</c>, <c>latin1</c> or <c>utf16</c> for a text;
    /// <c>in</c>, <c>ref</c> or <c>out</c> for one value; <c>Span(count)</c> or <c>ReadOnlySpan(count)</c> for many, with the parameter or the number that
    /// holds the length; <c>Pixels(format,width,height,pitch)</c> for pixels, whose length <c>PixelBuffer</c> computes; <c>pointer</c> for a slot that keeps it.
    /// A <c>?</c> as in <c>utf8?</c>, <c>in?</c> or <c>Span?(count)</c> says that NULL has a meaning in C.
    /// </summary>
    [JsonPropertyName("friendly_forms")] public ImmutableDictionary<string, ImmutableDictionary<string, string>> FriendlyForms { get; init; } = [];

    /// <summary>Functions that only have their pointer form, by the reason.</summary>
    [JsonPropertyName("raw_forms")] public ImmutableDictionary<string, ImmutableList<string>> RawForms { get; init; } = [];

    /// <summary>The delegate for a callback type of C, without its name. The user data of C has no place in it.</summary>
    [JsonPropertyName("callback_types")] public ImmutableDictionary<string, string> CallbackTypes { get; init; } = [];

    /// <summary>
    /// Function, then how long SDL keeps the callback: <c>slot</c>, <c>call</c>, or <c>until SDL_Remove</c>. <c>until zero or</c> says that the callback
    /// can end itself, and <c>once until</c> that the same callback given twice counts once.
    /// </summary>
    [JsonPropertyName("callback_forms")] public ImmutableDictionary<string, string> CallbackForms { get; init; } = [];

    /// <summary>Functions and fields whose callback stays a function pointer, by the reason.</summary>
    [JsonPropertyName("raw_callbacks")] public ImmutableDictionary<string, ImmutableList<string>> RawCallbacks { get; init; } = [];

    /// <summary>
    /// Records whose address SDL hands out, then the fields that are not simply read: <c>hidden</c> for what SDL keeps to itself, <c>set</c> for
    /// what it lets the caller write, <c>text</c> or <c>text?</c>, and a span with the field that holds its length.
    /// </summary>
    [JsonPropertyName("records")] public ImmutableDictionary<string, ImmutableDictionary<string, string>> Records { get; init; } = [];

    /// <summary>Types that a header declares and the code does not have, by the reason.</summary>
    [JsonPropertyName("left_out_types")] public ImmutableDictionary<string, ImmutableList<string>> LeftOutTypes { get; init; } = [];

    /// <summary>Function-like macros that a header defines and the code does not have, by the reason.</summary>
    [JsonPropertyName("left_out_macros")] public ImmutableDictionary<string, ImmutableList<string>> LeftOutMacros { get; init; } = [];

    [JsonPropertyName("documentation")] public DocumentationConfig Documentation { get; init; } = new();
    [JsonPropertyName("clong_methods")] public ImmutableList<string> ClongMethods { get; init; } = [];
    [JsonPropertyName("excluded_functions")] public ImmutableHashSet<string> ExcludedFunctions { get; init; } = DefaultExcludedFunctions;
    [JsonPropertyName("required_functions")] public ImmutableList<RequiredFunctionConfig> RequiredFunctions { get; init; } = [];

    /// <summary>
    /// Hand-curated declarations of public constants that survive only in headers
    /// excluded from the per-header parse loop. SDL.h is intentionally excluded
    /// because umbrella parsing collapses the SDL2 header set into one translation
    /// unit and reintroduces intrinsic-header and platform-conditioned parse failures
    /// that per-header parsing avoids.
    /// SDL2 contributes the <c>SDL_INIT_*</c> macros declared exclusively in SDL.h
    /// plus explicitly promoted string-like macros that Stage 1 treats as core
    /// API readiness probes.
    /// Optional with empty-default; satellite placeholder entries leave it absent.
    /// These declarations preserve the required surface even when a header is
    /// deliberately excluded from parsing.
    /// </summary>
    [JsonPropertyName("required_constants")] public ImmutableList<RequiredConstantConfig> RequiredConstants { get; init; } = [];

    [JsonPropertyName("validators")] public ImmutableDictionary<string, bool> Validators { get; init; } = [];

    [JsonPropertyName("header_set")] public HeaderSetConfig? HeaderSet { get; init; }
    [JsonPropertyName("dynapi")] public DynapiConfig? Dynapi { get; init; }
}
