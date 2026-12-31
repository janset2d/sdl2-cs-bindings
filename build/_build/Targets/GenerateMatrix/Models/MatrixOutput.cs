using System.Collections.Immutable;
using System.Text.Json.Serialization;
using Build.Host.Runtime;

namespace Build.Targets.GenerateMatrix.Models;

/// <summary>
/// GitHub-Actions-shape matrix payload emitted by <c>GenerateMatrixTask</c> into
/// <c>artifacts/matrix/runtimes.json</c>. The <c>include</c> list is consumed by
/// <c>release.yml</c>'s <c>harvest</c> and <c>native-smoke</c> jobs via
/// <c>${{ fromJson(needs.generate-matrix.outputs.matrix) }}</c>.
/// </summary>
public sealed record MatrixOutput
{
    internal static bool IsDestination(string rid) => RuntimeProfile.FamilyOf(rid) != RuntimeFamily.Windows;
    internal MatrixOutput Destinations => this with { Include = Include.RemoveAll(entry => !IsDestination(entry.Rid)) };

    [JsonPropertyName("include")]
    public required IImmutableList<MatrixEntry> Include { get; init; }
}
