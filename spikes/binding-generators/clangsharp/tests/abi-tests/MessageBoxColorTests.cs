using Janset.SDL2.AbiTests.Infrastructure.Classification;
using SDL2;

namespace Janset.SDL2.AbiTests;

[Category(AbiCategories.Pure)]
[Category(AbiCategories.Mechanical)]
public sealed class MessageBoxColorTests
{
    [Test]
    [Arguments(-1)]
    [Arguments((int)SDL_MessageBoxColorType.SDL_MESSAGEBOX_COLOR_MAX)]
    public void Colors_Should_Reject_An_Index_Outside_The_Record(int index)
    {
        var schemes = new SDL_MessageBoxColorScheme[3];

        Assert.Throws<ArgumentOutOfRangeException>(() => _ = schemes[1].colors[index]);
        Assert.Throws<ArgumentOutOfRangeException>(() => schemes[1].colors[index] = new SDL_MessageBoxColor { r = 1 });
    }

    [Test]
    public async Task Colors_Should_Keep_Each_Color_In_Its_Own_Slot()
    {
        SDL_MessageBoxColorScheme scheme = default;

        for (var i = 0; i < 5; i++)
        {
            scheme.colors[i] = new SDL_MessageBoxColor { r = (byte)(10 + i), g = (byte)(20 + i), b = (byte)(30 + i) };
        }

        await Assert.That((scheme.colors.e0.r, scheme.colors.e4.b)).IsEqualTo(((byte)10, (byte)34));
        await Assert.That(scheme.colors[3].g).IsEqualTo((byte)23);
    }
}
