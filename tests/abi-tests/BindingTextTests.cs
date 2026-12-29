using Janset.SDL2.AbiTests.Infrastructure.Classification;
using Janset.SDL2.Ttf;

namespace Janset.SDL2.AbiTests;

[Category(AbiCategories.Mechanical)]
[Category(AbiCategories.Pure)]
public sealed class BindingTextTests
{
    [Test]
    public async Task ToString_Should_Show_The_Unsigned_Address_At_The_Process_Width()
    {
        var high = IntPtr.Size == 4 ? new IntPtr(int.MinValue) : new IntPtr(long.MinValue);

        await Assert.That(SDL_Window.Null.ToString()).IsEqualTo("0x0");
        await Assert.That(new TTF_Font(0x1ab).ToString()).IsEqualTo("0x1AB");
        await Assert.That(new SDL_Window(high).ToString()).IsEqualTo(IntPtr.Size == 4 ? "0x80000000" : "0x8000000000000000");
    }

    [Test]
    [Arguments(0, "SDL_FALSE")]
    [Arguments(1, "SDL_TRUE")]
    [Arguments(-73, "SDL_TRUE")]
    public async Task ToString_Should_Show_The_Truth_Value_Of_The_Native_Integer(int value, string expected)
    {
        await Assert.That(new SDL_bool(value).ToString()).IsEqualTo(expected);
    }
}
