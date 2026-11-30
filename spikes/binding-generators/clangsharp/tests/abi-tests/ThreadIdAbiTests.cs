using Janset.SDL2.AbiTests.Infrastructure.Classification;
using Janset.SDL2.AbiTests.Infrastructure.Sdl;
using SDL2;

namespace Janset.SDL2.AbiTests;

/// <summary>
/// Layer 1 raw ABI smoke for the SDL_ThreadID family. Both backends expose the
/// C `unsigned long` as `ulong` over private exact-width imports:
///   - Modern .NET: a private CULong [LibraryImport].
///   - Compat TFM (.NET Framework): RuntimeInformation dispatch to a private
///     Win32 uint or Unix64 nuint [DllImport].
///
/// The operating-system comparison proves the full return width: on Unix SDL
/// returns pthread_self, a pointer above 2^32 on glibc x86-64 and macOS.
/// </summary>
public sealed class ThreadIdAbiTests
{
    [Test]
    [Category(AbiCategories.Smoke)]
    [Category(AbiCategories.Mechanical)]
    [Category(AbiCategories.SdlThread)]
    public async Task SDL_ThreadID_Returns_NonZero_On_Host_Platform()
    {
        ulong threadId = GetCurrentThreadId();

        await Assert.That(threadId).IsNotEqualTo(0UL);
    }

    [Test]
    [Category(AbiCategories.Smoke)]
    [Category(AbiCategories.Mechanical)]
    [Category(AbiCategories.SdlThread)]
    public async Task SDLGetThreadID_Should_Return_Current_Thread_Id_When_Thread_Is_Null()
    {
        ulong currentThreadId = GetCurrentThreadId();
        ulong queriedThreadId = GetThreadId(SDL_Thread.Null);

        await Assert.That(queriedThreadId).IsEqualTo(currentThreadId);
    }

    [Test]
    [Category(AbiCategories.Mechanical)]
    [Category(AbiCategories.SdlThread)]
    public async Task SDLThreadID_Should_Equal_The_Operating_System_Thread_Id()
    {
        (ulong sdlThreadId, ulong operatingSystemThreadId) = (GetCurrentThreadId(), OperatingSystemThreadId.Current);

        await Assert.That(sdlThreadId).IsEqualTo(operatingSystemThreadId);
    }

    private static ulong GetCurrentThreadId()
    {
        return SDL.SDL_ThreadID();
    }

    private static ulong GetThreadId(SDL_Thread thread)
    {
        return SDL.SDL_GetThreadID(thread);
    }
}
