using System.Text.Json.Serialization;

namespace Build.Data.Harvest;

public sealed record NativeFingerprint(
    [property: JsonPropertyName("triplet")] string Triplet,
    [property: JsonPropertyName("version")] string Version,
    [property: JsonPropertyName("port_version"), JsonRequired] int PortVersion,
    [property: JsonPropertyName("package_abi")] string PackageAbi,
    [property: JsonPropertyName("features")] IReadOnlyList<string> Features,
    [property: JsonPropertyName("dependencies")] IReadOnlyDictionary<string, string> Dependencies,
    [property: JsonPropertyName("compiler")] string Compiler,
    [property: JsonPropertyName("compiler_version")] string CompilerVersion,
    [property: JsonPropertyName("source_commit")] string SourceCommit,
    [property: JsonPropertyName("source_changed")] bool? SourceChanged,
    [property: JsonPropertyName("files")] IReadOnlyList<NativeFile> Files,
    [property: JsonPropertyName("links")] IReadOnlyDictionary<string, string> Links);
