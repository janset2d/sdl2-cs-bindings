using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Nodes;
using SDL2;
using TUnit.Assertions.Enums;

namespace Janset.SDL2.LayoutProof;

public sealed class LayoutProofTests
{
    [Test]
    [Arguments(1, true, "characterize", "Unsupported native layout receipt schema 1. Expected 2.")]
    [Arguments(2, false, "qualify", "Native layout qualification requires producer sources that match the receipt commit.")]
    [Arguments(2, false, "characterize", null)]
    [Arguments(2, true, "qualify", null)]
    public async Task Receipt_Should_Require_The_Current_Schema_And_A_Matching_Producer_For_Qualification(
        int schema, bool matches, string stage, string? error)
    {
        using var receipt = JsonDocument.Parse(JsonSerializer.Serialize(new
        {
            schemaVersion = schema,
            producerMatchesCommit = matches,
            rows = new[] { new { type = "SDL_Event" } },
        }));

        if (error is null)
        {
            await Assert.That(ReceiptRows(receipt.RootElement, stage)[0].GetProperty("type").GetString()).IsEqualTo("SDL_Event");
            return;
        }

        var exception = Assert.Throws<InvalidDataException>(() => ReceiptRows(receipt.RootElement, stage));
        await Assert.That(exception.Message).IsEqualTo(error);
    }

    [Test]
    public async Task Prove_Should_Reject_A_Duplicate_Arm_And_Invalidate_The_Previous_Result()
    {
        var directory = Directory.CreateDirectory(Path.Combine(Path.GetTempPath(), "layout-" + Guid.NewGuid().ToString("N")));

        try
        {
            var path = Path.Combine(directory.FullName, "native.json");
            var result = Path.Combine(directory.FullName, Framework + ".json");
            var architecture = RuntimeInformation.ProcessArchitecture.ToString();
            var arm = new
            {
                kind = "member",
                family = "SDL2",
                type = "SDL_Event",
                path = "common",
                offset = 0,
                extent = 8,
                naturalAlignment = 4,
                effectiveAlignment = 4
            };
            var receipt = new
            {
                schemaVersion = 2,
                producerMatchesCommit = true,
                rid = $"{OperatingSystemName()}-{architecture.ToLowerInvariant()}",
                rows = new[] { arm, arm }
            };
            await File.WriteAllBytesAsync(path, JsonSerializer.SerializeToUtf8Bytes(receipt));
            await File.WriteAllBytesAsync(result, """{"cases":[{"name":"SDL_Event","passed":true}]}"""u8.ToArray());

            var error = await Assert.ThrowsAsync<InvalidDataException>(() => ProveAsync(path, "qualify", architecture));

            await Assert.That(error?.Message).IsEqualTo("Duplicate native member: SDL2/SDL_Event.common.");
            await Assert.That(File.Exists(result)).IsFalse();
        }
        finally
        {
            directory.Delete(recursive: true);
        }
    }

    [Test]
    public Task Prove_Should_Match_The_Qualified_Native_Inventory() =>
        ProveAsync(Parameter("native-receipt"), Parameter("stage"), Parameter("expected-architecture"));

    private static string Framework => typeof(LayoutProofTests).Assembly
        .GetCustomAttributes<AssemblyMetadataAttribute>()
        .Single(attribute => attribute.Key == "LayoutAssetFramework").Value!;

    private static async Task ProveAsync(string path, string stage, string requested)
    {
        var architecture = RuntimeInformation.ProcessArchitecture.ToString();
        var framework = Framework;

#if NET
        if (!Path.IsPathFullyQualified(path))
#else
        if (Path.GetPathRoot(path) is not { Length: > 2 })
#endif
        {
            throw new InvalidDataException($"The native receipt path must be absolute: {path}.");
        }

        var resultPath = Path.Combine(Path.GetDirectoryName(path)!, framework + ".json");

        if (string.Equals(Path.GetFileName(path), framework + ".json", StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidDataException($"The receipt and result must have different paths: {path}.");
        }

        // Invalidate before even parsing the receipt: a malformed rerun must not retain a pass.
        File.Delete(resultPath);
        var content = await File.ReadAllBytesAsync(path);
        using var receipt = JsonDocument.Parse(content);
        var rid = receipt.RootElement.GetProperty("rid").GetString()!;

        var rows = ReceiptRows(receipt.RootElement, stage);
        await Assert.That(architecture).IsEqualTo(requested).IgnoringCase();
        await Assert.That(rid).IsEqualTo($"{OperatingSystemName()}-{architecture.ToLowerInvariant()}");

        var assetIdentity = framework switch
        {
            "net472" => ".NETFramework,Version=v4.7.2",
            "netstandard2.0" => ".NETStandard,Version=v2.0",
            "net10.0" => ".NETCoreApp,Version=v10.0",
            "net11.0" => ".NETCoreApp,Version=v11.0",
            _ => throw new InvalidDataException($"Unknown asset framework {framework}.")
        };

        foreach (var (_, assembly) in LayoutMappings.Assets)
        {
            await Assert.That(assembly.GetCustomAttribute<TargetFrameworkAttribute>()?.FrameworkName).IsEqualTo(assetIdentity);
        }

        var expected = LayoutExpectations.For(stage, rid, framework);
        var measurements = new LayoutMeasurements(LayoutMappings.MeasureTypes());
        await measurements.MeasureAssetsAsync(LayoutMappings.Assets);
        var observed = LayoutComparison.Compare(LayoutMeasurements.Native(rows), measurements.Rows);
        string[] unexpected =
        [
            .. observed.Except(expected, StringComparer.Ordinal),
            .. expected.Except(observed, StringComparer.Ordinal).Select(value => $"missing {value}")
        ];
        var cases = new Dictionary<string, string[]>(StringComparer.Ordinal)
        {
            ["NativeInventory"] = unexpected,
            [nameof(SDL_Event)] = Union<SDL_Event>(rows, "SDL2/SDL_Event"),
            [nameof(SDL_HapticEffect)] = Union<SDL_HapticEffect>(rows, "SDL2/SDL_HapticEffect"),
            [nameof(SDL_WindowShapeParams)] = Union<SDL_WindowShapeParams>(rows, "SDL2/SDL_WindowShapeParams"),
            ["SDL_GameControllerButtonBind.value"] = Union<SDL_GameControllerButtonBind._value_e__Union>(rows, "SDL2/SDL_GameControllerButtonBind.value")
        };
        await WriteResultAsync(resultPath, Hash(content), framework, rid, architecture, stage, receipt.RootElement, observed, cases);
        await TestContext.Current!.Output.StandardOutput.WriteLineAsync(string.Join(Environment.NewLine, observed));
        await Assert.That(observed).IsEquivalentTo(expected, CollectionOrdering.Matching);
        await Assert.That(cases.SelectMany(pair => pair.Value)).IsEmpty();
    }

    private static JsonElement ReceiptRows(JsonElement receipt, string stage)
    {
        var schema = receipt.GetProperty("schemaVersion").GetInt32();

        if (schema != 2)
        {
            throw new InvalidDataException($"Unsupported native layout receipt schema {schema.ToString(CultureInfo.InvariantCulture)}. Expected 2.");
        }

        if (stage == "qualify" && !receipt.GetProperty("producerMatchesCommit").GetBoolean())
        {
            throw new InvalidDataException("Native layout qualification requires producer sources that match the receipt commit.");
        }

        var rows = receipt.GetProperty("rows");
        var members = new HashSet<string>(StringComparer.Ordinal);

        foreach (var row in rows.EnumerateArray())
        {
            if (row.TryGetProperty("path", out _) && !members.Add(LayoutMeasurements.Key(row)))
            {
                throw new InvalidDataException($"Duplicate native member: {LayoutMeasurements.Key(row)}.");
            }
        }

        return rows;
    }

    private static string[] Union<[DynamicallyAccessedMembers(PhysicalLayout.InstanceFields)] T>(JsonElement rows, string key) where T : unmanaged
    {
        var (size, _, _, fields) = PhysicalLayout.Measure<T>();
        var prefix = key + ".";
        var direct = rows
            .EnumerateArray()
            .Where(row => row.TryGetProperty("path", out _) && LayoutMeasurements.Key(row).StartsWith(prefix, StringComparison.Ordinal) &&
                !LayoutMeasurements.Key(row).AsSpan(prefix.Length).Contains('.'))
            .ToDictionary(row => LayoutMeasurements.Key(row)[prefix.Length..], StringComparer.Ordinal);
        var parentOffset = rows
            .EnumerateArray()
            .Where(row => row.TryGetProperty("path", out _) && LayoutMeasurements.Key(row) == key)
            .Select(row => row.GetProperty("offset").GetInt32())
            .SingleOrDefault();
        List<string> failures = [];

        foreach (var item in direct.Keys.Except(fields.Select(field => field.Name), StringComparer.Ordinal))
        {
            failures.Add($"{key}.{item}: missing arm");
        }

        var armNumber = 0;

        foreach (var field in fields.OrderBy(field => field.Name, StringComparer.Ordinal))
        {
            if (!direct.TryGetValue(field.Name, out var row))
            {
                failures.Add($"{key}.{field.Name}: extra arm");
                continue;
            }

            var start = row.GetProperty("offset").GetInt32() - parentOffset;
            var count = row.GetProperty("extent").GetInt32();

            if (start < 0 || count <= 0 || start > size - count || count > PhysicalLayout.Field(field).Extent)
            {
                failures.Add($"{key}.{field.Name}: outside physical arm storage");
                continue;
            }

            var transfer = PhysicalLayout.ArmImage(field);

            for (var index = 0; index < count; index++)
            {
                var payload = (byte)(1 + (((37 * armNumber) + index) % 255));
                var reverse = (byte)(255 - payload);

                if (transfer(index, start + index, payload, false) != payload || transfer(index, start + index, reverse, true) != reverse)
                {
                    failures.Add($"{key}.{field.Name}: byte image differs at {index.ToString(CultureInfo.InvariantCulture)}");
                    break;
                }
            }

            armNumber++;
        }

        return [.. failures];
    }

    private static string Parameter(string name)
    {
        if (!TestContext.Parameters.TryGetValue(name, out var values) || values.Count != 1 || string.IsNullOrWhiteSpace(values[0]))
        {
            throw new InvalidOperationException($"Pass exactly one --test-parameter {name}=<value>.");
        }

        return values[0];
    }

    private static async Task WriteResultAsync(string path, string digest, string framework, string rid, string architecture, string stage,
        JsonElement receipt, string[] observed, Dictionary<string, string[]> cases)
    {
        var assets = new JsonArray();

        foreach (var (family, assembly) in LayoutMappings.Assets)
        {
            assets.Add(new JsonObject
            {
                ["family"] = family,
                ["name"] = Path.GetFileName(assembly.Location),
                ["sha256"] = Hash(await File.ReadAllBytesAsync(assembly.Location))
            });
        }

        var result = new JsonObject
        {
            ["receiptSha256"] = digest,
            ["receiptCommit"] = receipt.GetProperty("commit").GetString(),
            ["producerMatchesCommit"] = receipt.GetProperty("producerMatchesCommit").GetBoolean(),
            ["rid"] = rid,
            ["assetFramework"] = framework,
            ["processArchitecture"] = architecture,
            ["runtime"] = RuntimeInformation.FrameworkDescription,
            ["stage"] = stage,
            ["assets"] = assets,
            ["nativeEnums"] = new JsonArray([.. receipt
                .GetProperty("rows")
                .EnumerateArray()
                .Where(row => row.GetProperty("kind").GetString() is "enum" or "not-declared")
                .Select(row => JsonNode.Parse(row.GetRawText()))]),
            ["differences"] = new JsonArray([.. observed.Select(difference => new JsonObject
            {
                ["difference"] = difference,
                ["classification"] = difference == LayoutExpectations.GuidSubstitution ? "SDL_JoystickGUID to System.Guid" : "layout"
            })]),
            ["cases"] = new JsonArray([.. cases.Select(entry => new JsonObject
            {
                ["name"] = entry.Key,
                ["passed"] = entry.Value.Length == 0,
                ["failures"] = new JsonArray([.. entry.Value.Select(failure => JsonValue.Create(failure))])
            })])
        };
        using var output = new MemoryStream();
        await using var json = new Utf8JsonWriter(output, new JsonWriterOptions { Indented = true });
        result.WriteTo(json);
        await json.FlushAsync();
        var temporary = path + "." + Guid.NewGuid().ToString("N") + ".tmp";

        try
        {
            await File.WriteAllBytesAsync(temporary, output.ToArray());
            File.Move(temporary, path);
        }
        finally
        {
            File.Delete(temporary);
        }
    }

    private static string Hash(byte[] content)
    {
#if NET
        return Convert.ToHexStringLower(SHA256.HashData(content));
#else
        using var hash = SHA256.Create();
        return string.Concat(hash.ComputeHash(content).Select(value => value.ToString("x2", CultureInfo.InvariantCulture)));
#endif
    }

    private static string OperatingSystemName()
    {
#if NET
        if (OperatingSystem.IsLinux())
        {
            return "linux";
        }

        if (OperatingSystem.IsMacOS())
        {
            return "osx";
        }

        if (OperatingSystem.IsWindows())
#else
        if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
#endif
        {
            return "win";
        }

        throw new PlatformNotSupportedException(RuntimeInformation.OSDescription);
    }
}
