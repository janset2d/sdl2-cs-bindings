using System.Runtime.InteropServices;
using TUnit.Assertions.Enums;

namespace Janset.SDL2.LayoutProof;

public sealed class LayoutComparisonTests
{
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
        managed.Wrapper("filters", typeof(MovedFilterSlot), 0, 4);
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
}
