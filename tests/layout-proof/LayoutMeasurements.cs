using System.Collections.Immutable;
using System.Globalization;
using System.Reflection;
using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using System.Reflection.PortableExecutable;
using System.Runtime.CompilerServices;
using System.Text.Json;
using Janset.SDL2.AbiTests.Infrastructure.Sdl;

namespace Janset.SDL2.LayoutProof;

internal sealed class LayoutMeasurements(Dictionary<Type, LayoutMappings.Storage> types)
{
    internal List<KeyValuePair<string, long>> Rows { get; } = [];

    internal static string Key(JsonElement row)
    {
        var root = $"{row.GetProperty("family").GetString()}/{row.GetProperty("type").GetString()}";
        return row.TryGetProperty("path", out var path) ? $"{root}.{path.GetString()}" : root;
    }

    /// <summary>A member that C has on another system only is no difference here. C alone does not decide that, because a wrong condition would hide it everywhere.</summary>
    internal void LeaveOutAbsent(IEnumerable<KeyValuePair<string, long>> native, string rid)
    {
        const string absent = ".not-declared";
        var named = native.Select(row => row.Key).ToHashSet(StringComparer.Ordinal);
        var members = LayoutMappings.MeasuredOn
            .Where(member => !rid.StartsWith(member.Value, StringComparison.Ordinal) && named.Contains(member.Key + absent))
            .Select(member => member.Key)
            .Where(member => Rows.Exists(row => IsBelow(row, member)))
            .ToList();
        Rows.RemoveAll(row => members.Exists(member => IsBelow(row, member)));
        Rows.AddRange(members.Select(member => new KeyValuePair<string, long>(member + absent, 1)));

        static bool IsBelow(KeyValuePair<string, long> row, string member) => row.Key.StartsWith(member + ".", StringComparison.Ordinal);
    }

    internal static KeyValuePair<string, long>[] Native(JsonElement rows)
    {
        List<KeyValuePair<string, long>> result = [];

        foreach (var row in rows.EnumerateArray())
        {
            var key = Key(row);
            var kind = row.GetProperty("kind").GetString();
            string[] metrics = kind switch
            {
                "record" => ["size", "alignment", "stride"],
                "enum" or "handle" or "pointer-only" => ["size", "alignment"],
                "member" or "array" => ["offset", "extent", "naturalAlignment", "effectiveAlignment"],
                "enumerator" or "constant" or "excluded" or "not-declared" or "macro" => [],
                _ => throw new InvalidDataException($"Unknown native kind {kind} for {key}.")
            };
            result.AddRange(metrics.Select(metric => new KeyValuePair<string, long>($"{key}.{metric}", row.GetProperty(metric).GetInt64())));

            switch (kind)
            {
                case "record":
                    result.Add(new($"{key}.union", row.GetProperty("recordKind").GetString() == "union" ? 1 : 0));
                    break;
                case "array":
                    var start = row.GetProperty("offset").GetInt32();
                    var stride = row.GetProperty("stride").GetInt32();
                    var extent = row.GetProperty("elementExtent").GetInt32();
                    AddElements(result, key, [.. Enumerable.Range(0, row.GetProperty("count").GetInt32()).Select(index => (start + (index * stride), extent))]);
                    break;
                case "constant":
                case "enumerator":
                    result.Add(new($"{key}.{row.GetProperty("name").GetString()}.bits", unchecked((long)row.GetProperty("unsignedBits").GetUInt64())));
                    break;
                case "macro":
                    result.Add(new(key + row.GetProperty("arguments").GetString(), row.GetProperty("value").GetInt64()));
                    break;
                case "excluded" or "not-declared":
                    result.Add(new($"{key}.{kind}", 1));
                    break;
            }
        }

        return [.. result];
    }

    internal async Task MeasureAssetsAsync(IEnumerable<(string Family, Assembly Assembly)> assets)
    {
        // These types name groups of SDL2 constants. C measures each group with the integer that its declarations use.
        LayoutMappings.Add<SDL_InitFlags>(types);
        LayoutMappings.Add<SDL_MouseButtonFlags>(types);
        LayoutMappings.Add<SDL_HapticDirectionType>(types);
        LayoutMappings.Add<Ttf.TTF_FontStyleFlags>(types);
        LayoutMappings.Add<Ttf.TTF_HintingFlags>(types);
        LayoutMappings.Add<Ttf.TTF_HorizontalAlignment>(types);

        foreach (var (family, assembly) in assets)
        {
            var mapped = types.Keys.Where(type => type.Assembly == assembly).ToDictionary(type => type.MetadataToken);
            var fieldStorage = mapped.Values
                .SelectMany(type => types[type].Fields)
                .Where(field => LayoutMappings.IsPointerAligned(field) || (field.GetCustomAttribute<FixedBufferAttribute>() is not null &&
                    field.FieldType.DeclaringType == field.DeclaringType && field.FieldType.IsDefined(typeof(CompilerGeneratedAttribute))))
                .Select(field => field.FieldType.MetadataToken)
                .ToHashSet();
            using var pe = new PEReader(ImmutableArray.Create(await File.ReadAllBytesAsync(assembly.Location)));
            var metadata = pe.GetMetadataReader();

            foreach (var shell in new[] { typeof(SDL_iconv_t), typeof(SDL_AudioCVTNative) })
            {
                foreach (var member in new ShellSignatures(shell).ByValueUses(metadata))
                {
                    Rows.Add(new($"{family}/{member}.{shell.Name}-by-value", 1));
                }
            }

            foreach (var handle in metadata.TypeDefinitions)
            {
                var type = metadata.GetTypeDefinition(handle);

                if (type.BaseType.Kind != HandleKind.TypeReference ||
                    metadata.GetString(metadata.GetTypeReference((TypeReferenceHandle)type.BaseType).Name) is not ("ValueType" or "Enum"))
                {
                    continue;
                }

                var token = MetadataTokens.GetToken(handle);

                if (mapped.TryGetValue(token, out var clrType))
                {
                    // Nested storage is measured through its enclosing field, not as a native root.
                    if (!clrType.IsNested)
                    {
                        Root($"{family}/{(LayoutMappings.Tags.TryGetValue(clrType, out var tag) ? tag : clrType.Name)}", clrType);
                    }
                }
                else if (assembly == typeof(SDL_AudioCVT).Assembly && token == typeof(SDL_AudioCVT).MetadataToken)
                {
                    MeasureAudioCvt();
                }
                else if (!fieldStorage.Contains(token) && !IsStaticData(metadata, type))
                {
                    var name = metadata.GetString(type.Name);
                    var parent = type.GetDeclaringType();

                    while (!parent.IsNil)
                    {
                        var owner = metadata.GetTypeDefinition(parent);
                        name = $"{metadata.GetString(owner.Name)}+{name}";
                        parent = owner.GetDeclaringType();
                    }

                    if (!LayoutMappings.ManagedOnly.Contains($"{family}/{name}", StringComparer.Ordinal))
                    {
                        Rows.Add(new($"{family}/{name}.unmapped", 1));
                    }
                }
            }
        }

        AddSpecialMappings();
    }

    private void MeasureAudioCvt()
    {
        const string key = "SDL2/SDL_AudioCVT";
        var size = SDL_AudioCVT.NativeSize;
        var alignment = SDL_AudioCVT.NativeAlignment;
        var owner = types[typeof(SDL_AudioCVTStorage)];

        if (types[typeof(SDL_AudioCVTNative)].Fields.Length != 0 || owner.Alignment < alignment ||
            alignment is not (1 or 4 or 8) || size % alignment != 0)
        {
            throw new InvalidDataException($"Invalid {key} marker or alignment.");
        }

        Rows.Add(new($"{key}.size", size));
        Rows.Add(new($"{key}.alignment", alignment));
        Rows.Add(new($"{key}.stride", size));
        Rows.Add(new($"{key}.union", 0));

        foreach (var group in AudioCvtProbe.Measure().GroupBy(field => field.Name, StringComparer.Ordinal))
        {
            var path = $"{key}.{group.Key}";
            var first = group.First();
            var natural = types[first.Type].Alignment;
            var address = alignment | first.Offset;
            Rows.Add(new($"{path}.offset", first.Offset));
            Rows.Add(new($"{path}.extent", group.Sum(field => field.Extent)));
            Rows.Add(new($"{path}.naturalAlignment", natural));
            Rows.Add(new($"{path}.effectiveAlignment", Math.Min(natural, address & -address)));

            if (group.Key == "filters")
            {
                AddElements(Rows, path, [.. group.Select(field => (field.Offset, field.Extent))]);
            }
        }
    }

    private static bool IsStaticData(MetadataReader metadata, TypeDefinition type)
    {
        // The compiler emits fieldless storage for constant byte sequences such as UTF-8 literals.
        var parent = type.GetDeclaringType();
        var size = type.GetLayout().Size;
        return !parent.IsNil && metadata.GetString(metadata.GetTypeDefinition(parent).Name) == "<PrivateImplementationDetails>" &&
            type.Attributes == (TypeAttributes.NestedAssembly | TypeAttributes.ExplicitLayout | TypeAttributes.Sealed) &&
            type.GetFields().Count == 0 && type.GetMethods().Count == 0 && size > 0 &&
            metadata.GetString(type.Name) == "__StaticArrayInitTypeSize=" + size.ToString(CultureInfo.InvariantCulture);
    }

    private void Root(string key, Type type)
    {
        var storage = types[type];
        var quarantined = LayoutMappings.Quarantined.Contains(type.Name, StringComparer.Ordinal);
        var handle = LayoutMappings.Handles.Contains(type.Name, StringComparer.Ordinal);

        if (type == typeof(SDL_AudioCVTNative) || type == typeof(SDL_AudioCVTStorage))
        {
            // The view probe checks the pointer marker and the owner's capacity separately.
            return;
        }

        if (quarantined || handle || LayoutMappings.Callbacks.Contains(type.Name, StringComparer.Ordinal) ||
            LayoutMappings.RecordPointers.Contains(type.Name, StringComparer.Ordinal))
        {
            CheckScalar(type, typeof(nint), quarantined || handle ? "<Value>k__BackingField" : "_value");

            if (quarantined)
            {
                Rows.Add(new($"{key}.excluded", 1));
            }
            else if (handle)
            {
                AddStorage(key, type);
            }
        }
        else if (LayoutMappings.ConditionalEnums.Contains(type.Name, StringComparer.Ordinal) && type.IsEnum)
        {
            Rows.Add(new($"{key}.not-declared", 1));
        }
        else if (type == typeof(SDL_iconv_t))
        {
            if (storage.Fields.Length != 0)
            {
                throw new InvalidDataException($"Pointer-only shell {key} acquired value storage.");
            }

            AddStorage(key, typeof(nint));
        }
        else if (type == typeof(SDL_bool))
        {
            CheckScalar(type, typeof(int));
            AddStorage(key, type);
            Rows.Add(new($"{key}.SDL_FALSE.bits", BoolBits(SDL_bool.SDL_FALSE)));
            Rows.Add(new($"{key}.SDL_TRUE.bits", BoolBits(SDL_bool.SDL_TRUE)));
        }
        else if (type.IsEnum)
        {
            AddStorage(key, type);

            foreach (var field in storage.Fields)
            {
                var value = field.GetRawConstantValue();
                var raw = value is ulong large ? unchecked((long)large) : Convert.ToInt64(value, CultureInfo.InvariantCulture);
                Rows.Add(new($"{key}.{field.Name}.bits", raw & (long)(ulong.MaxValue >> (64 - (8 * storage.Size)))));
            }
        }
        else
        {
            Record(key, type);
        }
    }

    internal void Record(string key, Type type)
    {
        AddStorage(key, type);
        Rows.Add(new($"{key}.stride", types[type].Stride));
        Rows.Add(new($"{key}.union", type.IsExplicitLayout ? 1 : 0));
        Members(key, type, 0, types[type].Alignment);
    }

    private void Members(string prefix, Type owner, int start, int rootAlignment)
    {
        var storage = types[owner];

        foreach (var field in storage.Fields)
        {
            // A 64-bit member and an enum in a smaller integer stand behind a property with the name of C.
            var property = field.IsPrivate ? storage.Properties.Single(property => "_" + property.Name == field.Name) : null;
            var key = $"{prefix}.{property?.Name ?? field.Name}";
            var (relative, extent) = PhysicalLayout.Field(field);
            var offset = start + relative;
            var buffer = field.GetCustomAttribute<FixedBufferAttribute>();
            var type = Normalize(LayoutMappings.IsPointerAligned(field) ? property!.PropertyType : buffer?.ElementType ?? field.FieldType);
            var natural = types.TryGetValue(type, out var fieldStorage) ? fieldStorage.Alignment :
                throw new InvalidDataException($"Unmapped managed storage {key}: {type}.");
            var address = rootAlignment | offset;
            Rows.Add(new($"{key}.offset", offset));
            Rows.Add(new($"{key}.extent", extent));
            Rows.Add(new($"{key}.naturalAlignment", natural));
            Rows.Add(new($"{key}.effectiveAlignment", Math.Min(natural, address & -address)));

            if (buffer is not null)
            {
                var slots = PhysicalLayout.FixedElements(field, buffer.Length, buffer.ElementType, relative, extent);
                AddElements(Rows, key, [.. slots.Select(slot => (start + slot.Offset, slot.Extent))]);
            }
            else if (LayoutMappings.WrapperElements.TryGetValue(type, out var elementType))
            {
                Wrapper(key, type, elementType, offset, rootAlignment);
            }
            else if (type == typeof(Guid) || type == typeof(SDL_iconv_t) || type == typeof(SDL_AudioCVTNative) || type == typeof(SDL_AudioCVTStorage))
            {
                throw new InvalidDataException($"Record {key} embeds {type.Name} by value.");
            }
            else if (LayoutMappings.Assets.Any(asset => asset.Assembly == type.Assembly) && !type.IsEnum &&
                !LayoutMappings.Handles.Contains(type.Name, StringComparer.Ordinal) && !LayoutMappings.Callbacks.Contains(type.Name, StringComparer.Ordinal) &&
                !LayoutMappings.Quarantined.Contains(type.Name, StringComparer.Ordinal) && type != typeof(SDL_bool))
            {
                Members(key, type, offset, rootAlignment);
            }
        }
    }

    internal void Wrapper(string key, Type type, Type elementType, int offset, int rootAlignment)
    {
        var fields = types[type].Fields
            .OrderBy(field => field.Name.Length)
            .ThenBy(field => field.Name, StringComparer.Ordinal)
            .ToArray();
        var expected = Enumerable.Range(0, fields.Length).Select(index => "e" + index.ToString(CultureInfo.InvariantCulture));

        if (fields.Length == 0 || !fields.Select(field => field.Name).SequenceEqual(expected, StringComparer.Ordinal))
        {
            throw new InvalidDataException($"Unexpected wrapper slots for {key}: {string.Join(", ", fields.Select(field => field.Name))}.");
        }

        for (var index = 0; index < fields.Length; index++)
        {
            if (fields[index].FieldType != elementType)
            {
                throw new InvalidDataException(
                    $"{key}[{index.ToString(CultureInfo.InvariantCulture)}]: expected {elementType}, found {fields[index].FieldType}.");
            }
        }

        var slots = fields.Select(PhysicalLayout.Field).ToArray();
        AddElements(Rows, key, [.. slots.Select(slot => (offset + slot.Offset, slot.Extent))]);

        if (elementType == typeof(SDL_MessageBoxColor))
        {
            Members($"{key}[0]", elementType, offset + slots[0].Offset, rootAlignment);
        }
    }

    private static void AddElements(List<KeyValuePair<string, long>> rows, string key, (int Offset, int Extent)[] slots)
    {
        rows.Add(new($"{key}.count", slots.Length));

        for (var index = 0; index < slots.Length; index++)
        {
            var (offset, extent) = slots[index];
            var slot = $"{key}[{index.ToString(CultureInfo.InvariantCulture)}]";
            rows.Add(new($"{slot}.offset", offset));
            rows.Add(new($"{slot}.extent", extent));

            if (index > 0)
            {
                rows.Add(new($"{slot}.stride", offset - slots[index - 1].Offset));
            }
        }
    }

    private void AddStorage(string key, Type type)
    {
        Rows.Add(new($"{key}.size", types[type].Size));
        Rows.Add(new($"{key}.alignment", types[type].Alignment));
    }

    private void AddSpecialMappings()
    {
        Type[] vulkanParameters = [typeof(SDL_Window), typeof(nint), typeof(ulong).MakePointerType()];

        if (typeof(SDL).GetMethod(nameof(SDL.SDL_Vulkan_CreateSurface), vulkanParameters) is null ||
            typeof(SDL_Surface).GetField(nameof(SDL_Surface.map))!.FieldType != typeof(nint))
        {
            throw new InvalidDataException("Vulkan handle or SDL_BlitMap projection changed.");
        }

        AddStorage("SDL2/VkInstance", typeof(nint));
        AddStorage("SDL2/VkSurfaceKHR", typeof(ulong));
        AddStorage("SDL2/SDL_BlitMap", typeof(nint));
        Rows.Add(new("SDL2/SDL_DUMMY_ENUM.excluded", 1));

        const string guid = "SDL2/SDL_GUID";
        AddStorage(guid, typeof(Guid));
        Rows.Add(new($"{guid}.stride", types[typeof(Guid)].Stride));
        Rows.Add(new($"{guid}.union", 0));
        Rows.AddRange([new($"{guid}.data.offset", 0), new($"{guid}.data.extent", 16),
            new($"{guid}.data.naturalAlignment", 1), new($"{guid}.data.effectiveAlignment", 1)]);
        // Guid projects the entire value as bytes; it has no managed fixed-buffer field.
        AddElements(Rows, $"{guid}.data", [.. Enumerable.Range(0, types[typeof(Guid)].Size).Select(offset => (offset, 1))]);
    }

    private void CheckScalar(Type type, Type expectedField, string fieldName = "_value")
    {
        var fields = types[type].Fields;

        if (fields.Length != 1 || fields[0].Name != fieldName || Normalize(fields[0].FieldType) != expectedField ||
            PhysicalLayout.Field(fields[0]) != (0, types[expectedField].Size) ||
            types[type].Stride != types[expectedField].Stride || types[type].Alignment != types[expectedField].Alignment)
        {
            throw new InvalidDataException($"Unexpected scalar storage in {type.Name}.");
        }
    }

    private static int BoolBits(SDL_bool value) => Unsafe.As<SDL_bool, int>(ref value);

    private static Type Normalize(Type type) => type.IsPointer ? typeof(nint) : type;
}
