using System.Reflection;
using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using System.Reflection.PortableExecutable;

namespace Janset.SDL2.ApiSnapshot;

/// <summary>Checks the binding-tier shape of the types in a family namespace, from metadata types only: Release metadata keeps no native annotations.</summary>
internal static class BindingPolicy
{
    private static readonly string[] CLongTypeNames = ["System.Runtime.InteropServices.CLong", "System.Runtime.InteropServices.CULong"];

    private static readonly char[] SignatureSeparators = [' ', '(', ')', ',', '<', '>', '*', '[', ']'];

    private static readonly string[] FrozenConstantNames =
        ["MIX_DEFAULT_FORMAT", "SDL_BYTEORDER", "SDL_FLOATWORDORDER", "SDL_REVISION", "SDL_REVISION_NUMBER", "WIN32", "_WIN32"];

    private static readonly string[] FrozenConstantPrefixes = ["__", "HAVE_", "WINAPI_", "SDL_WINAPI_"];

    public static IReadOnlyList<string> Violations(string assetPath, string familyNamespace, string familyClass)
    {
        using var peReader = new PEReader(File.OpenRead(assetPath));
        var reader = peReader.GetMetadataReader();
        var provider = new FunctionPointerSignatures.SignatureTextProvider(reader);
        var familyName = $"{familyNamespace}.{familyClass}";
        var violations = new List<string>();
        var familyIsPublicStatic = false;

        var familyTypes = reader.TypeDefinitions
            .Select(handle => (Name: provider.NameOf(handle), Definition: reader.GetTypeDefinition(handle)))
            .Where(type => type.Name.StartsWith($"{familyNamespace}.", StringComparison.Ordinal));

        foreach (var (typeName, type) in familyTypes)
        {
            var isFamily = string.Equals(typeName, familyName, StringComparison.Ordinal);

            violations.AddRange(ImportsOutsideFamilyClass(reader, type, typeName, isFamily));
            violations.AddRange(FunctionPointerFields(reader, provider, type, typeName));
            violations.AddRange(ExplicitLayoutWithoutUnion(reader, type, typeName));

            if (FunctionPointerSignatures.IsVisible(reader, type))
            {
                violations.AddRange(PublicCLongMembers(reader, provider, type, typeName));
            }

            if (isFamily)
            {
                familyIsPublicStatic = IsPublicStatic(type);
                violations.AddRange(FrozenConstants(peReader, reader, type));
            }
        }

        if (!familyIsPublicStatic)
        {
            violations.Add($"family-class-not-public-static {familyName}");
        }

        return [.. violations.Order(StringComparer.Ordinal)];
    }

    public static int PublicImportCount(string assetPath, string familyNamespace, string familyClass)
    {
        using var peReader = new PEReader(File.OpenRead(assetPath));
        var reader = peReader.GetMetadataReader();
        var provider = new FunctionPointerSignatures.SignatureTextProvider(reader);
        var family = reader.TypeDefinitions.Single(handle => string.Equals(provider.NameOf(handle), $"{familyNamespace}.{familyClass}", StringComparison.Ordinal));

        return reader
            .GetTypeDefinition(family)
            .GetMethods()
            .Select(reader.GetMethodDefinition)
            .Count(method => IsImport(method) && (method.Attributes & MethodAttributes.MemberAccessMask) == MethodAttributes.Public);
    }

    private static IEnumerable<string> ImportsOutsideFamilyClass(MetadataReader reader, TypeDefinition type, string typeName, bool isFamily)
    {
        return isFamily
            ? []
            : type
                .GetMethods()
                .Select(reader.GetMethodDefinition)
                .Where(IsImport)
                .Select(method => $"import-outside-family-class {typeName}.{reader.GetString(method.Name)}");
    }

    private static IEnumerable<string> PublicCLongMembers(MetadataReader reader, FunctionPointerSignatures.SignatureTextProvider provider, TypeDefinition type, string typeName)
    {
        var fields = type
            .GetFields()
            .Select(reader.GetFieldDefinition)
            .Where(field => FunctionPointerSignatures.IsVisible(field.Attributes & FieldAttributes.FieldAccessMask))
            .Select(field => $"{typeName}.{reader.GetString(field.Name)}: {field.DecodeSignature(provider, genericContext: null)}");
        var methods = type
            .GetMethods()
            .Select(reader.GetMethodDefinition)
            .Where(method => FunctionPointerSignatures.IsVisible(method.Attributes & MethodAttributes.MemberAccessMask))
            .Select(method => FunctionPointerSignatures.DescribeMethod(reader, provider, typeName, method));

        return fields.Concat(methods).Where(MentionsCLong).Select(member => $"public-c-long {member}");
    }

    private static IEnumerable<string> FrozenConstants(PEReader peReader, MetadataReader reader, TypeDefinition type)
    {
        var fields = type
            .GetFields()
            .Select(reader.GetFieldDefinition)
            .Where(field => (field.Attributes & (FieldAttributes.FieldAccessMask | FieldAttributes.Static)) == (FieldAttributes.Public | FieldAttributes.Static))
            .Select(field => reader.GetString(field.Name));
        var properties = type
            .GetProperties()
            .Select(reader.GetPropertyDefinition)
            .Where(property => property.GetAccessors().Getter is { IsNil: false } getter && IsPublicStatic(reader.GetMethodDefinition(getter)) &&
                !AsksForTheByteOrder(peReader, reader, reader.GetMethodDefinition(getter)))
            .Select(property => reader.GetString(property.Name));

        return fields.Concat(properties).Where(IsFrozenConstantName).Select(name => $"frozen-constant {name}");
    }

    /// <summary>The getter begins with <see cref="BitConverter.IsLittleEndian"/>, or with another property that this policy checks.</summary>
    private static bool AsksForTheByteOrder(PEReader peReader, MetadataReader reader, MethodDefinition getter)
    {
        var body = peReader.GetMethodBody(getter.RelativeVirtualAddress).GetILReader();

        var first = (ILOpCode)body.ReadByte();

        if (first is not (ILOpCode.Call or ILOpCode.Ldsfld))
        {
            return false;
        }

        var target = MetadataTokens.EntityHandle(body.ReadInt32());

        if (target.Kind == HandleKind.MemberReference)
        {
            var name = reader.GetString(reader.GetMemberReference((MemberReferenceHandle)target).Name);
            return first == ILOpCode.Ldsfld ? name == nameof(BitConverter.IsLittleEndian) : IsGetterOfThePolicy(name);
        }

        return target.Kind == HandleKind.MethodDefinition && reader.GetMethodDefinition((MethodDefinitionHandle)target) is var method &&
            IsPublicStatic(method) && IsGetterOfThePolicy(reader.GetString(method.Name));
    }

    private static bool IsGetterOfThePolicy(string method) => method.StartsWith("get_", StringComparison.Ordinal) && IsFrozenConstantName(method[4..]);

    private static IEnumerable<string> FunctionPointerFields(MetadataReader reader, FunctionPointerSignatures.SignatureTextProvider provider, TypeDefinition type, string typeName)
    {
        return type
            .GetFields()
            .Select(reader.GetFieldDefinition)
            .Where(field => (field.Attributes & FieldAttributes.Static) != FieldAttributes.Static)
            .Select(field => (field.Name, Signature: field.DecodeSignature(provider, genericContext: null)))
            .Where(field => field.Signature.Contains("delegate*", StringComparison.Ordinal))
            .Select(field => $"function-pointer-field {typeName}.{reader.GetString(field.Name)}: {field.Signature}");
    }

    /// <summary>Explicit layout is for unions, where at least two fields share an offset. Everything else is sequential.</summary>
    private static IEnumerable<string> ExplicitLayoutWithoutUnion(MetadataReader reader, TypeDefinition type, string typeName)
    {
        var offsets = type
            .GetFields()
            .Select(reader.GetFieldDefinition)
            .Where(field => (field.Attributes & FieldAttributes.Static) != FieldAttributes.Static)
            .Select(field => field.GetOffset())
            .ToArray();
        var isExplicit = (type.Attributes & TypeAttributes.LayoutMask) == TypeAttributes.ExplicitLayout;

        return isExplicit && offsets.Distinct().Count() == offsets.Length ? [$"explicit-layout-without-union {typeName}"] : [];
    }

    private static bool IsImport(MethodDefinition method) => (method.Attributes & MethodAttributes.PinvokeImpl) == MethodAttributes.PinvokeImpl;

    private static bool IsPublicStatic(MethodDefinition method)
    {
        const MethodAttributes publicStatic = MethodAttributes.Public | MethodAttributes.Static;

        return (method.Attributes & (MethodAttributes.MemberAccessMask | MethodAttributes.Static)) == publicStatic;
    }

    private static bool IsPublicStatic(TypeDefinition type)
    {
        const TypeAttributes publicStatic = TypeAttributes.Public | TypeAttributes.Abstract | TypeAttributes.Sealed;

        return (type.Attributes & (TypeAttributes.VisibilityMask | TypeAttributes.Abstract | TypeAttributes.Sealed)) == publicStatic;
    }

    private static bool MentionsCLong(string member) =>
        member.Split(SignatureSeparators, StringSplitOptions.RemoveEmptyEntries).Intersect(CLongTypeNames, StringComparer.Ordinal).Any();

    private static bool IsFrozenConstantName(string name)
    {
        return FrozenConstantNames.Contains(name, StringComparer.Ordinal)
            || FrozenConstantPrefixes.Any(prefix => name.StartsWith(prefix, StringComparison.Ordinal))
            || (name.StartsWith("AUDIO_", StringComparison.Ordinal) && name.EndsWith("SYS", StringComparison.Ordinal));
    }
}
