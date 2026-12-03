using System.Globalization;
using ClangSharp.Interop;
using static ClangSharp.Interop.CXCursorKind;
using static ClangSharp.Interop.CXTypeKind;

namespace Build.Tools.ClangSharp;

internal static class ClangSharpNativeSignature
{
    public static IEnumerable<(string, string)> Describe(CXType type) => Signature(type, "", topParameter: false, pointer: false);

    private static IEnumerable<(string, string)> Signature(CXType input, string path, bool topParameter, bool pointer)
    {
        var type = input.CanonicalType;
        var kind = type.kind;

        if (kind == CXType_FunctionProto)
        {
            foreach (var part in Function(type, path))
            {
                yield return part;
            }

            yield break;
        }

        if (!topParameter)
        {
            yield return (path + "qualifiers", $"{type.IsConstQualified}/{type.IsVolatileQualified}/{type.IsRestrictQualified}");
        }

        if (kind == CXType_Pointer || (topParameter && kind is CXType_ConstantArray or CXType_IncompleteArray))
        {
            var pointee = kind == CXType_Pointer ? type.PointeeType : type.ArrayElementType;
            var depth = 1;

            for (var next = pointee.CanonicalType; next.kind == CXType_Pointer; next = next.PointeeType.CanonicalType)
            {
                depth++;
            }

            yield return (path + "pointer depth", depth.ToString(CultureInfo.InvariantCulture));

            foreach (var part in Signature(pointee, path + (pointee.CanonicalType.kind == CXType_FunctionProto ? "callback " : "pointee "), false, true))
            {
                yield return part;
            }

            yield break;
        }

        yield return (path + "type", kind.ToString()["CXType_".Length..]);

        if (kind is CXType_Record or CXType_Enum)
        {
            using var identity = clang.getCursorUSR(type.Declaration);
            yield return (path + "tag", identity.ToString());

            if (pointer)
            {
                yield break;
            }
        }

        if (kind != CXType_Void && (type.SizeOf < 0 || type.AlignOf < 0
            || kind is not ((>= CXType_Bool and <= CXType_LongDouble) or CXType_Record or CXType_Enum or CXType_ConstantArray)))
        {
            throw new InvalidDataException($"Unsupported native type {kind} at {path.TrimEnd()}.");
        }

        yield return (path + "size/alignment", string.Create(CultureInfo.InvariantCulture, $"{type.SizeOf}/{type.AlignOf}"));

        foreach (var part in Layout(type, path))
        {
            yield return part;
        }
    }

    private static IEnumerable<(string, string)> Layout(CXType type, string path)
    {
        switch (type.kind)
        {
            case CXType_Record:
                var fields = ClangSharpNativeReader.Children(clang.getCursorDefinition(type.Declaration))
                    .Where(field => field.Kind == CXCursor_FieldDecl)
                    .ToArray();
                yield return (path + "record kind", type.Declaration.Kind.ToString());
                yield return (path + "field count", fields.Length.ToString(CultureInfo.InvariantCulture));

                for (var i = 0; i < fields.Length; i++)
                {
                    var field = fields[i];
                    var fieldPath = string.Create(CultureInfo.InvariantCulture, $"{path}field {i + 1} ");
                    using var name = field.Spelling;
                    yield return (fieldPath + "name", name.ToString());
                    yield return (fieldPath + "offset/width", string.Create(CultureInfo.InvariantCulture, $"{field.OffsetOfField}/{field.FieldDeclBitWidth}"));

                    foreach (var part in Signature(field.Type, fieldPath, false, false))
                    {
                        yield return part;
                    }
                }

                break;
            case CXType_Enum:
                foreach (var part in Signature(clang.getEnumDeclIntegerType(type.Declaration), path + "integer ", false, false))
                {
                    yield return part;
                }

                break;
            case CXType_ConstantArray:
                yield return (path + "array length", type.ArraySize.ToString(CultureInfo.InvariantCulture));

                foreach (var part in Signature(type.ArrayElementType, path + "element ", false, false))
                {
                    yield return part;
                }

                break;
        }
    }

    private static IEnumerable<(string, string)> Function(CXType type, string path)
    {
        yield return (path + "convention", clang.getFunctionTypeCallingConv(type).ToString()["CXCallingConv_".Length..]);
        yield return (path + "variadic", type.IsFunctionTypeVariadic.ToString(CultureInfo.InvariantCulture));
        yield return (path + "parameter count", type.NumArgTypes.ToString(CultureInfo.InvariantCulture));

        foreach (var part in Signature(type.ResultType, path + "return ", false, false))
        {
            yield return part;
        }

        for (var i = 0; i < type.NumArgTypes; i++)
        {
            foreach (var part in Signature(type.GetArgType((uint)i), string.Create(CultureInfo.InvariantCulture, $"{path}parameter {i + 1} "), true, false))
            {
                yield return part;
            }
        }
    }
}
