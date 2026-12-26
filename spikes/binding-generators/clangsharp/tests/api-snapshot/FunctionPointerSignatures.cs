using System.Collections.Immutable;
using System.Globalization;
using System.Reflection;
using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;

namespace Janset.SDL2.ApiSnapshot;

/// <summary>The public API renderer prints every function pointer as "method"; metadata keeps the convention and the signature.</summary>
internal static class FunctionPointerSignatures
{
    private const string FunctionPointerToken = "delegate*";

    public static IReadOnlyList<string> List(string assetPath)
    {
        using var peReader = new PEReader(File.OpenRead(assetPath));
        var reader = peReader.GetMetadataReader();
        var provider = new SignatureTextProvider(reader);
        var lines = new List<string>();

        foreach (var typeHandle in reader.TypeDefinitions)
        {
            var type = reader.GetTypeDefinition(typeHandle);

            if (!IsVisible(reader, type))
            {
                continue;
            }

            var typeName = provider.NameOf(typeHandle);
            lines.AddRange(type
                .GetFields()
                .Select(reader.GetFieldDefinition)
                .Where(field => IsVisible(field.Attributes & FieldAttributes.FieldAccessMask))
                .Select(field => $"field {typeName}.{reader.GetString(field.Name)}: {field.DecodeSignature(provider, genericContext: null)}"));
            lines.AddRange(type
                .GetMethods()
                .Select(reader.GetMethodDefinition)
                .Where(method => IsVisible(method.Attributes & MethodAttributes.MemberAccessMask))
                .Select(method => $"method {DescribeMethod(reader, provider, typeName, method)}"));
        }

        return [.. lines.Where(line => line.Contains(FunctionPointerToken, StringComparison.Ordinal)).Order(StringComparer.Ordinal)];
    }

    internal static string DescribeMethod(MetadataReader reader, SignatureTextProvider provider, string typeName, MethodDefinition method)
    {
        var signature = method.DecodeSignature(provider, genericContext: null);
        var names = method
            .GetParameters()
            .Select(reader.GetParameter)
            .Where(parameter => parameter.SequenceNumber > 0)
            .OrderBy(parameter => parameter.SequenceNumber)
            .Select(parameter => reader.GetString(parameter.Name))
            .ToArray();
        var parameters = signature.ParameterTypes.Select((parameterType, index) => index < names.Length ? $"{parameterType} {names[index]}" : parameterType);

        return $"{typeName}.{reader.GetString(method.Name)}({string.Join(", ", parameters)}): {signature.ReturnType}";
    }

    internal static bool IsVisible(FieldAttributes access)
    {
        return access is FieldAttributes.Public or FieldAttributes.Family or FieldAttributes.FamORAssem;
    }

    internal static bool IsVisible(MethodAttributes access)
    {
        return access is MethodAttributes.Public or MethodAttributes.Family or MethodAttributes.FamORAssem;
    }

    internal static bool IsVisible(MetadataReader reader, TypeDefinition type)
    {
        var visibility = type.Attributes & TypeAttributes.VisibilityMask;

        return visibility == TypeAttributes.Public
            || (visibility is TypeAttributes.NestedPublic or TypeAttributes.NestedFamily or TypeAttributes.NestedFamORAssem
                && IsVisible(reader, reader.GetTypeDefinition(type.GetDeclaringType())));
    }

    internal sealed class SignatureTextProvider(MetadataReader metadata) : ISignatureTypeProvider<string, object?>
    {
        public string NameOf(TypeDefinitionHandle handle)
        {
            var type = metadata.GetTypeDefinition(handle);
            var name = metadata.GetString(type.Name);

            if (!type.GetDeclaringType().IsNil)
            {
                return $"{NameOf(type.GetDeclaringType())}.{name}";
            }

            var typeNamespace = metadata.GetString(type.Namespace);

            return typeNamespace.Length > 0 ? $"{typeNamespace}.{name}" : name;
        }

        public string GetFunctionPointerType(MethodSignature<string> signature)
        {
            var convention = signature.Header.CallingConvention switch
            {
                SignatureCallingConvention.Default => "managed",
                SignatureCallingConvention.CDecl => "unmanaged[Cdecl]",
                SignatureCallingConvention.StdCall => "unmanaged[Stdcall]",
                SignatureCallingConvention.ThisCall => "unmanaged[Thiscall]",
                SignatureCallingConvention.FastCall => "unmanaged[Fastcall]",
                SignatureCallingConvention.Unmanaged => "unmanaged",
                SignatureCallingConvention.VarArgs => "managed varargs",
                var other => other.ToString(),
            };

            return $"{FunctionPointerToken} {convention}<{string.Join(", ", signature.ParameterTypes.Append(signature.ReturnType))}>";
        }

        public string GetPrimitiveType(PrimitiveTypeCode typeCode) => typeCode switch
        {
            PrimitiveTypeCode.Void => "void",
            PrimitiveTypeCode.Boolean => "bool",
            PrimitiveTypeCode.Char => "char",
            PrimitiveTypeCode.SByte => "sbyte",
            PrimitiveTypeCode.Byte => "byte",
            PrimitiveTypeCode.Int16 => "short",
            PrimitiveTypeCode.UInt16 => "ushort",
            PrimitiveTypeCode.Int32 => "int",
            PrimitiveTypeCode.UInt32 => "uint",
            PrimitiveTypeCode.Int64 => "long",
            PrimitiveTypeCode.UInt64 => "ulong",
            PrimitiveTypeCode.Single => "float",
            PrimitiveTypeCode.Double => "double",
            PrimitiveTypeCode.IntPtr => "nint",
            PrimitiveTypeCode.UIntPtr => "nuint",
            PrimitiveTypeCode.String => "string",
            PrimitiveTypeCode.Object => "object",
            PrimitiveTypeCode.TypedReference => "TypedReference",
            _ => typeCode.ToString(),
        };

        public string GetTypeFromReference(MetadataReader reader, TypeReferenceHandle handle, byte rawTypeKind)
        {
            var type = reader.GetTypeReference(handle);
            var name = reader.GetString(type.Name);

            if (type.ResolutionScope.Kind == HandleKind.TypeReference)
            {
                return $"{GetTypeFromReference(reader, (TypeReferenceHandle)type.ResolutionScope, rawTypeKind)}.{name}";
            }

            var typeNamespace = reader.GetString(type.Namespace);

            return typeNamespace.Length > 0 ? $"{typeNamespace}.{name}" : name;
        }

        public string GetTypeFromDefinition(MetadataReader reader, TypeDefinitionHandle handle, byte rawTypeKind) => NameOf(handle);

        public string GetTypeFromSpecification(MetadataReader reader, object? genericContext, TypeSpecificationHandle handle, byte rawTypeKind)
            => reader.GetTypeSpecification(handle).DecodeSignature(this, genericContext);

        public string GetArrayType(string elementType, ArrayShape shape) => $"{elementType}[{new string(',', shape.Rank - 1)}]";

        public string GetByReferenceType(string elementType) => $"ref {elementType}";

        public string GetGenericInstantiation(string genericType, ImmutableArray<string> typeArguments) => $"{genericType}<{string.Join(", ", typeArguments)}>";

        public string GetGenericMethodParameter(object? genericContext, int index) => "!!" + index.ToString(CultureInfo.InvariantCulture);

        public string GetGenericTypeParameter(object? genericContext, int index) => "!" + index.ToString(CultureInfo.InvariantCulture);

        public string GetModifiedType(string modifier, string unmodifiedType, bool isRequired) => $"{unmodifiedType} {(isRequired ? "modreq" : "modopt")}({modifier})";

        public string GetPinnedType(string elementType) => elementType;

        public string GetPointerType(string elementType) => $"{elementType}*";

        public string GetSZArrayType(string elementType) => $"{elementType}[]";
    }
}
