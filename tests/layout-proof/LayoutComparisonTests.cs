using System.Collections.Immutable;
using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
using System.Runtime.InteropServices;
using TUnit.Assertions.Enums;

namespace Janset.SDL2.LayoutProof;

public sealed class LayoutComparisonTests
{
    [Test]
    public async Task MeasureAssets_Should_Report_Unmapped_Nested_Storage_Unreachable_From_Fields()
    {
        var types = LayoutMappings.MeasureTypes();
        var union = typeof(SDL_GameControllerButtonBind._value_e__Union);
        var storage = types[union];
        // Leave the compiled definition in the assembly but remove both ways the roster reaches it.
        types.Remove(typeof(SDL_GameControllerButtonBind._value_e__Union._hat_e__Struct));
        types[union] = storage with { Fields = [.. storage.Fields.Where(field => field.Name != "hat")] };
        var managed = new LayoutMeasurements(types);

        await managed.MeasureAssetsAsync(LayoutMappings.Assets);

        string[] expected = ["SDL2/SDL_GameControllerButtonBind+_value_e__Union+_hat_e__Struct.unmapped"];
        var unmapped = managed.Rows.Select(row => row.Key).Where(key => key.EndsWith(".unmapped", StringComparison.Ordinal));
        await Assert.That(unmapped).IsEquivalentTo(expected, CollectionOrdering.Matching);
    }

    [Test]
    public async Task MeasureAssets_Should_Find_By_Value_Shells_In_Private_Imports_Outside_Core()
    {
        var managed = new LayoutMeasurements(LayoutMappings.MeasureTypes());

        await managed.MeasureAssetsAsync([.. LayoutMappings.Assets, ("fixture", typeof(ShellImports).Assembly)]);

        var uses = managed.Rows
            .Select(row => row.Key)
            .Where(key => key.EndsWith("-by-value", StringComparison.Ordinal))
            .OrderBy(key => key, StringComparer.Ordinal);
        string[] expected =
        [
            "fixture/ShellImports.AudioRecord.SDL_AudioCVTNative-by-value",
            "fixture/ShellImports.DirectArgument.SDL_iconv_t-by-value",
            "fixture/ShellImports.DirectReturn.SDL_iconv_t-by-value"
        ];
        await Assert.That(uses).IsEquivalentTo(expected, CollectionOrdering.Matching);
    }

    [Test]
    public async Task ByValueUses_Should_Inspect_Callback_Returns_And_Arguments_Through_Pointer_Slots()
    {
        // The assertion callback takes SDL_AssertData* and returns SDL_AssertState. The log
        // output getter takes a pointer to a callback whose third parameter is SDL_LogPriority.
        using var pe = new PEReader(ImmutableArray.Create(await File.ReadAllBytesAsync(typeof(SDL).Assembly.Location)));
        var reader = pe.GetMetadataReader();
        var returns = new ShellSignatures(typeof(SDL_AssertState)).ByValueUses(reader);
        var arguments = new ShellSignatures(typeof(SDL_LogPriority)).ByValueUses(reader);
        var pointers = new ShellSignatures(typeof(SDL_AssertData)).ByValueUses(reader);

        await Assert.That(returns).Contains("SDL.SDL_SetAssertionHandler");
        await Assert.That(arguments).Contains("SDL.SDL_LogGetOutputFunction");
        await Assert.That(pointers).DoesNotContain("SDL.SDL_SetAssertionHandler");
    }

    [Test]
    [Arguments(typeof(int), 3, 0)]
    [Arguments(typeof(float), 2, 0)]
    [Arguments(typeof(float), 3, 1)]
    public async Task FixedElements_Should_Reject_A_Conflicting_Element_Count_Or_Start(Type element, int count, int displacement)
    {
        var storage = LayoutMappings.MeasureTypes()[typeof(SDL_ControllerSensorEvent)];
        var data = storage.Fields.Single(field => field.Name == "data");
        var (offset, extent) = PhysicalLayout.Field(data);
        await Assert.That(extent).IsEqualTo(12);

        var error = Assert.Throws<InvalidDataException>(() => PhysicalLayout.FixedElements(data, count, element, offset + displacement, extent));

        await Assert.That(error.Message).Contains("SDL_ControllerSensorEvent.data");
    }

    /// <summary>A wrong condition in C names a member absent on the system that has to measure it, or one that every system measures.</summary>
    [Test]
    [Arguments("x11", "win-x64", true)]
    [Arguments("x11", "linux-x64", false)]
    [Arguments("win", "win-x64", false)]
    [Arguments("wl", "win-x64", false)]
    public async Task LeaveOutAbsent_Should_Forgive_Only_A_Member_That_Another_System_Measures(string member, string rid, bool isForgiven)
    {
        var path = $"SDL2/SDL_SysWMinfo.info.{member}";
        var managed = new LayoutMeasurements([]);
        managed.Rows.AddRange([new($"{path}.offset", 8), new($"{path}.window.offset", 16)]);
        KeyValuePair<string, long>[] native = [new($"{path}.not-declared", 1)];

        managed.LeaveOutAbsent(native, rid);

        await Assert.That(LayoutComparison.Compare(native, managed.Rows).Length).IsEqualTo(isForgiven ? 0 : 3);
    }

    [Test]
    public async Task Compare_Should_Refuse_A_Missing_Zero_Offset_Union_Arm()
    {
        const string key = "SDL_Event";
        var types = LayoutMappings.MeasureTypes();
        LayoutMappings.Add<MissingCommonArm>(types);
        var managed = new LayoutMeasurements(types);
        managed.Record(key, typeof(MissingCommonArm));
        KeyValuePair<string, long>[] native =
        [
            new("SDL_Event.size", 56), new("SDL_Event.alignment", 4), new("SDL_Event.stride", 56), new("SDL_Event.union", 1),
            new("SDL_Event.type.offset", 0), new("SDL_Event.type.extent", 4),
            new("SDL_Event.type.naturalAlignment", 4), new("SDL_Event.type.effectiveAlignment", 4),
            new("SDL_Event.common.offset", 0), new("SDL_Event.common.extent", 8),
            new("SDL_Event.common.naturalAlignment", 4), new("SDL_Event.common.effectiveAlignment", 4),
            new("SDL_Event.common.type.offset", 0), new("SDL_Event.common.type.extent", 4),
            new("SDL_Event.common.type.naturalAlignment", 4), new("SDL_Event.common.type.effectiveAlignment", 4),
            new("SDL_Event.common.timestamp.offset", 4), new("SDL_Event.common.timestamp.extent", 4),
            new("SDL_Event.common.timestamp.naturalAlignment", 4), new("SDL_Event.common.timestamp.effectiveAlignment", 4)
        ];
        string[] expected =
        [
            "SDL_Event.common.effectiveAlignment: native 4, managed missing", "SDL_Event.common.extent: native 8, managed missing",
            "SDL_Event.common.naturalAlignment: native 4, managed missing", "SDL_Event.common.offset: native 0, managed missing",
            "SDL_Event.common.timestamp.effectiveAlignment: native 4, managed missing", "SDL_Event.common.timestamp.extent: native 4, managed missing",
            "SDL_Event.common.timestamp.naturalAlignment: native 4, managed missing", "SDL_Event.common.timestamp.offset: native 4, managed missing",
            "SDL_Event.common.type.effectiveAlignment: native 4, managed missing", "SDL_Event.common.type.extent: native 4, managed missing",
            "SDL_Event.common.type.naturalAlignment: native 4, managed missing", "SDL_Event.common.type.offset: native 0, managed missing"
        ];

        await Assert.That(LayoutComparison.Compare(native, managed.Rows)).IsEquivalentTo(expected, CollectionOrdering.Matching);
    }

    [Test]
    public async Task Compare_Should_Refuse_A_Moved_Interior_Filter_Slot()
    {
        var types = LayoutMappings.MeasureTypes();
        LayoutMappings.Add<MovedFilterSlot>(types);
        var managed = new LayoutMeasurements(types);
        managed.Wrapper("filters", typeof(MovedFilterSlot), typeof(int), 0, 4);
        KeyValuePair<string, long>[] native =
        [
            new("filters.count", 6), new("filters[0].offset", 0), new("filters[0].extent", 4),
            new("filters[1].offset", 4), new("filters[1].extent", 4), new("filters[1].stride", 4),
            new("filters[2].offset", 8), new("filters[2].extent", 4), new("filters[2].stride", 4),
            new("filters[3].offset", 12), new("filters[3].extent", 4), new("filters[3].stride", 4),
            new("filters[4].offset", 16), new("filters[4].extent", 4), new("filters[4].stride", 4),
            new("filters[5].offset", 20), new("filters[5].extent", 4), new("filters[5].stride", 4)
        ];
        string[] expected =
        [
            "filters[4].offset: native 16, managed 17",
            "filters[4].stride: native 4, managed 5",
            "filters[5].stride: native 4, managed 3"
        ];

        await Assert.That(types[typeof(MovedFilterSlot)].Size).IsEqualTo(24);
        await Assert.That(LayoutComparison.Compare(native, managed.Rows)).IsEquivalentTo(expected, CollectionOrdering.Matching);
    }

    [Test]
    public async Task Record_Should_Reject_A_Pointer_Sized_Substitute_In_An_Interior_Filter_Slot()
    {
        var types = LayoutMappings.MeasureTypes();
        LayoutMappings.Add<SubstitutedFilterSlot>(types);
        await Assert.That(types[typeof(SubstitutedFilterSlot)].Size).IsEqualTo(10 * IntPtr.Size);
        var managed = new LayoutMeasurements(types);

        var error = Assert.Throws<InvalidDataException>(() =>
            managed.Wrapper("SDL2/SDL_AudioCVT.filters", typeof(SubstitutedFilterSlot), typeof(SDL_AudioFilter), 0, IntPtr.Size));

        await Assert.That(error.Message).Contains("SDL2/SDL_AudioCVT.filters[4]");
        await Assert.That(error.Message).Contains("SDL_AudioFilter");
        await Assert.That(error.Message).Contains("IntPtr");
    }

    [Test]
    public async Task Compare_Should_Refuse_Duplicate_Extra_And_Unexpected_Rows()
    {
        KeyValuePair<string, long>[] native =
        [
            new("record.changed", 4),
            new("record.missing", 1),
            new("record.duplicate-native", 1),
            new("record.duplicate-managed", 1),
            new("record.duplicate-native", 1)
        ];
        KeyValuePair<string, long>[] managed =
        [
            new("record.extra", 1),
            new("record.duplicate-managed", 1),
            new("record.changed", 8),
            new("record.duplicate-native", 1),
            new("record.duplicate-managed", 1)
        ];
        string[] expected =
        [
            "record.changed: native 4, managed 8",
            "record.duplicate-managed: duplicate managed row",
            "record.duplicate-native: duplicate native row",
            "record.extra: native missing, managed 1",
            "record.missing: native 1, managed missing"
        ];

        await Assert.That(LayoutComparison.Compare(native, managed)).IsEquivalentTo(expected, CollectionOrdering.Matching);
    }

    [StructLayout(LayoutKind.Explicit, Size = 56)]
    private readonly struct MissingCommonArm(uint value)
    {
        [FieldOffset(0)] internal readonly uint type = value;
    }

    /// <summary>Metadata fixtures only. The methods are never invoked or resolved by the native loader.</summary>
    private static class ShellImports
    {
        [DllImport("fixture", ExactSpelling = true)]
        [DefaultDllImportSearchPaths(DllImportSearchPath.SafeDirectories)]
        private static extern void AudioRecord(SDL_AudioCVTNative value);

        [DllImport("fixture", ExactSpelling = true)]
        [DefaultDllImportSearchPaths(DllImportSearchPath.SafeDirectories)]
        private static extern void DirectArgument(SDL_iconv_t value);

        [DllImport("fixture", ExactSpelling = true)]
        [DefaultDllImportSearchPaths(DllImportSearchPath.SafeDirectories)]
        private static extern SDL_iconv_t DirectReturn();
    }

    [StructLayout(LayoutKind.Explicit, Size = 24)]
    private readonly struct MovedFilterSlot(int value)
    {
        [FieldOffset(0)] internal readonly int e0 = value;
        [FieldOffset(4)] internal readonly int e1 = value;
        [FieldOffset(8)] internal readonly int e2 = value;
        [FieldOffset(12)] internal readonly int e3 = value;
        [FieldOffset(17)] internal readonly int e4 = value;
        [FieldOffset(20)] internal readonly int e5 = value;
    }

    [StructLayout(LayoutKind.Sequential)]
    private readonly struct SubstitutedFilterSlot(SDL_AudioFilter filter)
    {
        internal readonly SDL_AudioFilter e0 = filter;
        internal readonly SDL_AudioFilter e1 = filter;
        internal readonly SDL_AudioFilter e2 = filter;
        internal readonly SDL_AudioFilter e3 = filter;
        internal readonly nint e4 = 0;
        internal readonly SDL_AudioFilter e5 = filter;
        internal readonly SDL_AudioFilter e6 = filter;
        internal readonly SDL_AudioFilter e7 = filter;
        internal readonly SDL_AudioFilter e8 = filter;
        internal readonly SDL_AudioFilter e9 = filter;
    }
}
