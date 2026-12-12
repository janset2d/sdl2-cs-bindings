using System.Collections.Immutable;
using System.Reflection.Metadata;

namespace Janset.SDL2.LayoutProof;

/// <summary>Reads compiled signatures, including nonpublic imports and types referenced from another family.</summary>
internal sealed class ShellSignatures(Type shell) : ISignatureTypeProvider<ShellSignatures.ShellUse, object?>
{
    internal enum ShellUse
    {
        None,
        Direct,
        Embedded
    }

    internal IEnumerable<string> ByValueUses(MetadataReader reader)
    {
        foreach (var handle in reader.TypeDefinitions)
        {
            var type = reader.GetTypeDefinition(handle);

            foreach (var methodHandle in type.GetMethods())
            {
                var method = reader.GetMethodDefinition(methodHandle);
                var signature = method.DecodeSignature(this, genericContext: null);

                if (UsesValue(signature))
                {
                    yield return $"{reader.GetString(type.Name)}.{reader.GetString(method.Name)}";
                }
            }

            foreach (var fieldHandle in type.GetFields())
            {
                var field = reader.GetFieldDefinition(fieldHandle);

                if (field.DecodeSignature(this, genericContext: null) != ShellUse.None)
                {
                    yield return $"{reader.GetString(type.Name)}.{reader.GetString(field.Name)}";
                }
            }
        }
    }

    private static bool UsesValue(MethodSignature<ShellUse> signature) =>
        signature.ReturnType != ShellUse.None || signature.ParameterTypes.Any(use => use != ShellUse.None);

    public ShellUse GetTypeFromDefinition(MetadataReader reader, TypeDefinitionHandle handle, byte rawTypeKind)
    {
        var type = reader.GetTypeDefinition(handle);
        return Matches(reader, type.Namespace, type.Name);
    }

    public ShellUse GetTypeFromReference(MetadataReader reader, TypeReferenceHandle handle, byte rawTypeKind)
    {
        var type = reader.GetTypeReference(handle);
        return Matches(reader, type.Namespace, type.Name);
    }

    private ShellUse Matches(MetadataReader reader, StringHandle ns, StringHandle name) =>
        reader.StringComparer.Equals(name, shell.Name) && reader.StringComparer.Equals(ns, shell.Namespace!) ? ShellUse.Direct : ShellUse.None;

    public ShellUse GetTypeFromSpecification(MetadataReader reader, object? genericContext, TypeSpecificationHandle handle, byte rawTypeKind) =>
        reader.GetTypeSpecification(handle).DecodeSignature(this, genericContext);

    /// <summary>A pointer to the shell is valid. A pointer to a callback cannot erase a by-value use inside it.</summary>
    public ShellUse GetPointerType(ShellUse elementType) => elementType == ShellUse.Direct ? ShellUse.None : elementType;
    public ShellUse GetByReferenceType(ShellUse elementType) => GetPointerType(elementType);
    public ShellUse GetFunctionPointerType(MethodSignature<ShellUse> signature) => UsesValue(signature) ? ShellUse.Embedded : ShellUse.None;
    public ShellUse GetGenericInstantiation(ShellUse genericType, ImmutableArray<ShellUse> typeArguments) =>
        genericType != ShellUse.None || typeArguments.Any(use => use != ShellUse.None) ? ShellUse.Embedded : ShellUse.None;

    public ShellUse GetArrayType(ShellUse elementType, ArrayShape shape) => GetSZArrayType(elementType);
    public ShellUse GetSZArrayType(ShellUse elementType) => elementType == ShellUse.None ? ShellUse.None : ShellUse.Embedded;
    public ShellUse GetPrimitiveType(PrimitiveTypeCode typeCode) => ShellUse.None;
    public ShellUse GetGenericMethodParameter(object? genericContext, int index) => ShellUse.None;
    public ShellUse GetGenericTypeParameter(object? genericContext, int index) => ShellUse.None;
    public ShellUse GetModifiedType(ShellUse modifier, ShellUse unmodifiedType, bool isRequired) => unmodifiedType;
    public ShellUse GetPinnedType(ShellUse elementType) => elementType;
}
