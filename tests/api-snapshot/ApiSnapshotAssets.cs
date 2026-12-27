using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using PublicApiGenerator;

namespace Janset.SDL2.ApiSnapshot;

internal static class ApiSnapshotAssets
{
    private const string KeyPrefix = "ApiSnapshotAsset|";

    private static readonly ApiGeneratorOptions BaselineOptions = new()
    {
        ExcludeAttributes =
        [
            "System.Runtime.InteropServices.LibraryImportAttribute", "System.Runtime.InteropServices.UnmanagedCallConvAttribute",
            "System.Runtime.Versioning.TargetFrameworkAttribute",
        ],
    };

    /// <summary>
    /// Attributes that only modern .NET knows. The older frameworks carry the last one too, as an internal copy that the text leaves out.
    /// Every other line of the API is the same on all frameworks.
    /// </summary>
    private static readonly string[] ModernAttributes =
    [
        """[assembly: System.Reflection.AssemblyMetadata("IsAotCompatible",""",
        """[assembly: System.Reflection.AssemblyMetadata("IsTrimmable",""",
        "[assembly: System.Runtime.CompilerServices.DisableRuntimeMarshalling]",
        "[System.Runtime.Versioning.SupportedOSPlatform(",
        "[System.Runtime.CompilerServices.OverloadResolutionPriority(",
    ];

    public static IEnumerable<(string Family, string TargetFramework)> Embedded() =>
        EmbeddedAssets().Select(asset => asset.Key.Split('|')).Select(key => (key[1], key[2]));

    public static string WithoutModernAttributes(string baseline) => string.Join('\n', baseline
        .Split('\n')
        .Where(line => !ModernAttributes.Any(attribute => line.TrimStart().StartsWith(attribute, StringComparison.Ordinal))));

    public static string PathOf(string family, string targetFramework)
    {
        var key = $"{KeyPrefix}{family}|{targetFramework}";

        return EmbeddedAssets().Single(asset => string.Equals(asset.Key, key, StringComparison.Ordinal)).Value!;
    }

    /// <summary>The framework that the assembly itself names, so a wrong file under a right key is noticed.</summary>
    public static string FrameworkOf(string family, string targetFramework)
    {
        using var context = new MetadataLoadContext(new PathAssemblyResolver(Directory.GetFiles(RuntimeEnvironment.GetRuntimeDirectory(), "*.dll")));
        var attribute = context
            .LoadFromAssemblyPath(PathOf(family, targetFramework))
            .GetCustomAttributesData()
            .Single(data => data.AttributeType.Name == nameof(TargetFrameworkAttribute));

        return (string)attribute.ConstructorArguments[0].Value!;
    }

    public static string RenderBaseline(string family, string targetFramework)
    {
        var assetPath = PathOf(family, targetFramework);

        // The older frameworks know nint as IntPtr with an attribute, and the renderer writes one type under both names.
        var publicApi = RenderPublicApi(assetPath, BaselineOptions)
            .Replace("System.IntPtr", "nint", StringComparison.Ordinal)
            .Replace("System.UIntPtr", "nuint", StringComparison.Ordinal);
        return ComposeBaseline(publicApi, FunctionPointerSignatures.List(assetPath));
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
