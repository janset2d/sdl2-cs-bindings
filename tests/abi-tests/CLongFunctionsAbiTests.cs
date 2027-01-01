using System.Globalization;
using System.Text;
using Janset.SDL2.AbiTests.Infrastructure.Classification;
using static Janset.SDL2.SDL;

namespace Janset.SDL2.AbiTests;

public sealed class CLongFunctionsAbiTests
{
    /// <summary>A C long has 32 bits on Windows and 64 elsewhere, and these numbers do not fit the narrower one.</summary>
    [Test]
    [Category(AbiCategories.Mechanical)]
    public async Task CLong_Functions_Should_Carry_The_Whole_Width_In_And_Out()
    {
        var (low, high) = Environment.OSVersion.Platform == PlatformID.Win32NT ? (int.MinValue, uint.MaxValue) : (-1L << 62, ulong.MaxValue);

        await Assert.That((SDL_lroundf(2.5f), SDL_lround(low))).IsEqualTo((3L, low));
        await Assert.That(WriteAndRead(low, high)).IsEqualTo((low, high));
    }

    private static unsafe (long Signed, ulong Unsigned) WriteAndRead(long low, ulong high)
    {
        var text = stackalloc byte[32];
        byte* end;
        var signed = SDL_strtol(SDL_ltoa(low, text, radix: 10), &end, @base: 10);
        var written = Encoding.UTF8.GetString(text, (int)(end - text));
        var unsigned = SDL_strtoul(SDL_ultoa(high, text, radix: 36), &end, @base: 36);

        return written == low.ToString(CultureInfo.InvariantCulture) ? (signed, unsigned) : default;
    }
}
