using System.Reflection;
using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
using System.Text.RegularExpressions;

namespace Build.Targets.ValidateBindingPackages;

/// <summary>Requires strict validation apart from the interface inherited by enums on modern .NET.</summary>
internal static partial class PackageValidationGate
{
    public static PermittedPackageValidationDifference FrameworkInheritedEnumInterface { get; } = new(
        "CP0008", "System.ISpanFormattable", "netstandard2.0", "net10.0",
        "System.Enum implements System.ISpanFormattable on .NET 6 and later; no netstandard2.0 consumer can reach the interface");

    public static (IReadOnlyList<PackageValidationLog.Diagnostic> Permitted, IReadOnlyList<PackageValidationLog.Diagnostic> Unexpected, IReadOnlyList<string> Uncovered)
        Classify(IReadOnlyList<PackageValidationLog.Diagnostic> diagnostics, IReadOnlySet<string> publicEnums, string leftAsset)
    {
        ArgumentNullException.ThrowIfNull(diagnostics);
        ArgumentNullException.ThrowIfNull(publicEnums);
        ArgumentException.ThrowIfNullOrWhiteSpace(leftAsset);
        var rightAsset = $"lib/{FrameworkInheritedEnumInterface.Right}/{Path.GetFileName(leftAsset)}";
        var permitted = new List<PackageValidationLog.Diagnostic>();
        var unexpected = new List<PackageValidationLog.Diagnostic>();
        var covered = new HashSet<string>(StringComparer.Ordinal);

        foreach (var diagnostic in diagnostics)
        {
            var name = MatchEnum(diagnostic, leftAsset, rightAsset);

            if (name is not null && publicEnums.Contains(name) && covered.Add(name))
            {
                permitted.Add(diagnostic);
            }
            else
            {
                unexpected.Add(diagnostic);
            }
        }

        return (permitted, unexpected, [.. publicEnums.Except(covered, StringComparer.Ordinal).Order(StringComparer.Ordinal)]);
    }

    public static IReadOnlySet<string> ReadPublicEnums(Stream assembly)
    {
        ArgumentNullException.ThrowIfNull(assembly);
        using var pe = new PEReader(assembly, PEStreamOptions.LeaveOpen);
        var metadata = pe.GetMetadataReader();
        var names = new HashSet<string>(StringComparer.Ordinal);

        foreach (var handle in metadata.TypeDefinitions)
        {
            var type = metadata.GetTypeDefinition(handle);

            if (type.BaseType.Kind == HandleKind.TypeReference)
            {
                var baseType = metadata.GetTypeReference((TypeReferenceHandle)type.BaseType);

                if (metadata.StringComparer.Equals(baseType.Namespace, "System") && metadata.StringComparer.Equals(baseType.Name, "Enum")
                    && PublicName(metadata, type) is { } name)
                {
                    names.Add(name);
                }
            }
        }

        return names;
    }

    private static string? PublicName(MetadataReader metadata, TypeDefinition type)
    {
        var name = metadata.GetString(type.Name);
        var visibility = type.Attributes & TypeAttributes.VisibilityMask;

        if (visibility == TypeAttributes.Public)
        {
            return type.Namespace.IsNil ? name : $"{metadata.GetString(type.Namespace)}.{name}";
        }

        return visibility == TypeAttributes.NestedPublic && PublicName(metadata, metadata.GetTypeDefinition(type.GetDeclaringType())) is { } parent
            ? $"{parent}.{name}" : null;
    }

    private static string? MatchEnum(PackageValidationLog.Diagnostic diagnostic, string left, string right)
    {
        var rule = FrameworkInheritedEnumInterface;
        var match = InterfaceDifference().Match(diagnostic.Message);
        return match.Success && diagnostic.Id == rule.Id && match.Groups["interface"].Value == rule.Interface
            && match.Groups["left"].Value == left && match.Groups["right"].Value == right
            && diagnostic.LeftAsset == left && diagnostic.RightAsset == right
            ? match.Groups["type"].Value : null;
    }

    [GeneratedRegex(@"\AType '(?<type>[^'\r\n]+)' does not implement interface '(?<interface>[^'\r\n]+)'" +
        @" on (?<left>lib/[^/\r\n]+/(?<assembly>[^/\\\r\n]+\.dll)) but it does on (?<right>lib/[^/\r\n]+/\k<assembly>)\z",
        RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 500)]
    private static partial Regex InterfaceDifference();

    internal sealed record PermittedPackageValidationDifference(string Id, string Interface, string Left, string Right, string Reason);
}
