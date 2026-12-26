using Janset.SDL2.AbiTests.Infrastructure.Classification;
using SDL2;
using TUnit.Assertions.Enums;

namespace Janset.SDL2.AbiTests;

[Category(AbiCategories.Pure)]
[Category(AbiCategories.Mechanical)]
public sealed class PointerAlignedFieldTests
{
    private const long First = 0x1122334455667788;
    private const long Second = 0x0123456789ABCDEF;

    /// <summary>The expected numbers are the C compiler's sizeof and offsetof; -1 stands for no second member.</summary>
    [Test]
    public async Task Members_Should_Use_The_Bytes_Of_The_C_Record()
    {
        var narrow = IntPtr.Size == 4;
        (string Record, int Size, int First, int Second)[] expected =
        [
            (nameof(SDL_ControllerSensorEvent), narrow ? 36 : 40, narrow ? 28 : 32, -1),
            (nameof(SDL_SensorEvent), narrow ? 44 : 48, narrow ? 36 : 40, -1),
            (nameof(SDL_TouchFingerEvent), 48, 8, 16),
            (nameof(SDL_MultiGestureEvent), narrow ? 36 : 40, 8, -1),
            (nameof(SDL_DollarGestureEvent), 40, 8, 16),
            (nameof(SDL_Finger), narrow ? 20 : 24, 0, -1),
        ];
        (string Record, int Size, int First, int Second)[] actual =
        [
            Locate(new SDL_ControllerSensorEvent { timestamp_us = First }),
            Locate(new SDL_SensorEvent { timestamp_us = First }),
            Locate(new SDL_TouchFingerEvent { touchId = First, fingerId = Second }),
            Locate(new SDL_MultiGestureEvent { touchId = First }),
            Locate(new SDL_DollarGestureEvent { touchId = First, gestureId = Second }),
            Locate(new SDL_Finger { id = First }),
        ];

        await Assert.That(actual).IsEquivalentTo(expected, CollectionOrdering.Matching);
    }

    [Test]
    public async Task Members_Should_Return_What_Was_Written_Through_The_Event_Union()
    {
        var finger = new SDL_Event { tfinger = new SDL_TouchFingerEvent { touchId = First, fingerId = Second } };
        var sensor = new SDL_Event { sensor = new SDL_SensorEvent { timestamp_us = ulong.MaxValue } };
        sensor.sensor.timestamp_us -= 1;

        await Assert.That((finger.tfinger.touchId, finger.tfinger.fingerId)).IsEqualTo((First, Second));
        await Assert.That(sensor.sensor.timestamp_us).IsEqualTo(ulong.MaxValue - 1);
    }

    private static unsafe (string Record, int Size, int First, int Second) Locate<T>(T record) where T : unmanaged
    {
        var bytes = new ReadOnlySpan<byte>(&record, sizeof(T));
        return (typeof(T).Name, sizeof(T), bytes.IndexOf(BitConverter.GetBytes(First)), bytes.IndexOf(BitConverter.GetBytes(Second)));
    }
}
