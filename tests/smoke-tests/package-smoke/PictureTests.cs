using System.Runtime.InteropServices;

namespace Consumer;

public sealed class PictureTests
{
    [Test]
    public async Task Picture_Should_Load_Image_And_Core_Through_The_Library()
    {
        var parameters = TestContext.Parameters;
        await Assert.That(RuntimeInformation.ProcessArchitecture.ToString()).IsEqualTo(parameters["expected-architecture"].Single()).IgnoringCase();
        await Assert.That(Library.Picture.LoadMissingFile()).IsNotEmpty();
        await Janset.SDL2.NativeProof.CompareAsync([parameters["core"].Single(), parameters["satellite"].Single()]);
    }
}
