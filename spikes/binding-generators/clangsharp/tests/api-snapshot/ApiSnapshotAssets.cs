using System.Reflection;
using System.Runtime.InteropServices;
using PublicApiGenerator;

namespace Janset.SDL2.ApiSnapshot;

internal static class ApiSnapshotAssets
{
    private const string KeyPrefix = "ApiSnapshotAsset|";

    private static readonly ApiGeneratorOptions BaselineOptions = new()
    {
        ExcludeAttributes = ["System.Runtime.InteropServices.LibraryImportAttribute", "System.Runtime.InteropServices.UnmanagedCallConvAttribute"],
    };

    public static IReadOnlyList<string> Keys()
    {
        return [.. EmbeddedAssets().Select(asset => asset.Key).Order(StringComparer.Ordinal)];
    }

    public static string PathOf(string family, string targetFramework)
    {
        var key = $"{KeyPrefix}{family}|{targetFramework}";

        return EmbeddedAssets().Single(asset => string.Equals(asset.Key, key, StringComparison.Ordinal)).Value!;
    }

    public static string RenderBaseline(string family, string targetFramework)
    {
        var assetPath = PathOf(family, targetFramework);

        return ComposeBaseline(RenderPublicApi(assetPath, BaselineOptions), FunctionPointerSignatures.List(assetPath));
    }

    /// <summary>Opens the asset as metadata only, so an asset of any framework renders without being loaded for execution.</summary>
    public static string RenderPublicApi(string assetPath, ApiGeneratorOptions? options = null)
    {
        var resolverPaths = Directory.GetFiles(Path.GetDirectoryName(assetPath)!, "*.dll")
            .Concat(Directory.GetFiles(RuntimeEnvironment.GetRuntimeDirectory(), "*.dll"))
            .DistinctBy(Path.GetFileName, StringComparer.OrdinalIgnoreCase);
        using var context = new MetadataLoadContext(new PathAssemblyResolver(resolverPaths));

        return context.LoadFromAssemblyPath(assetPath).GeneratePublicApi(options).ReplaceLineEndings("\n");
    }

    private static string ComposeBaseline(string publicApi, IReadOnlyList<string> signatures)
    {
        return signatures.Count == 0
            ? $"{publicApi}\n\n// Function-pointer signatures: none"
            : $"{publicApi}\n\n// Function-pointer signatures\n{string.Join('\n', signatures)}";
    }

    private static IEnumerable<AssemblyMetadataAttribute> EmbeddedAssets()
    {
        return typeof(ApiSnapshotAssets).Assembly
            .GetCustomAttributes<AssemblyMetadataAttribute>()
            .Where(attribute => attribute.Key.StartsWith(KeyPrefix, StringComparison.Ordinal));
    }
}
