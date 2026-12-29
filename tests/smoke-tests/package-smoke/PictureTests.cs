using Library;

public sealed class PictureTests
{
    [Test]
    public Task Picture_Should_Load_Image_And_Core_Through_The_Library() => Picture.CheckAsync();
}
