using Janset.SDL2.AbiTests.Infrastructure.Assets;
using Janset.SDL2.AbiTests.Infrastructure.Classification;
using static Janset.SDL2.SDL;

namespace Janset.SDL2.AbiTests;

public sealed class LargeFileAbiTests
{
    /// <summary>Nothing is written, so the file stays empty.</summary>
    [Test]
    [Category(AbiCategories.Mechanical)]
    [Category(AbiCategories.SdlRwops)]
    public async Task Seek_Should_Pass_And_Return_64_Bit_Values()
    {
        const long behindFourGigabytes = 5_000_000_000;
        using var directory = new AbiTempDirectory();
        var file = SDL_RWFromFile(directory.GetFilePath("large.bin"), "w+b");

        await Assert.That(file.IsNotNull).IsTrue();

        var position = SDL_RWseek(file, behindFourGigabytes, RW_SEEK_SET);
        var back = SDL_RWseek(file, -behindFourGigabytes, RW_SEEK_CUR);
        var closed = SDL_RWclose(file);

        await Assert.That((position, back, closed)).IsEqualTo((behindFourGigabytes, 0L, 0));
    }
}
