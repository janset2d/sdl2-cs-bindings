using Janset.SDL2.AbiTests.Infrastructure.Classification;
using SDL2;

namespace Janset.SDL2.AbiTests;

public sealed class AssertionHandlerAbiTests
{
    [Test]
    [Category(AbiCategories.Smoke)]
    [Category(AbiCategories.Mechanical)]
    public async Task SDLGetDefaultAssertionHandler_Should_Return_A_Handler()
    {
        nint handler = DefaultAssertionHandler();

        await Assert.That(handler).IsNotEqualTo(0);
    }

#if NETFRAMEWORK
    private static nint DefaultAssertionHandler() => SDL.SDL_GetDefaultAssertionHandler();
#else
    private static unsafe nint DefaultAssertionHandler() => (nint)SDL.SDL_GetDefaultAssertionHandler();
#endif
}
