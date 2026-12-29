using Janset.SDL2;

namespace Library;

public static class Picture
{
    public static async Task CheckAsync()
    {
        var images = await NativeProof.VerifyAsync().ConfigureAwait(false);
        Console.WriteLine(string.Join(Environment.NewLine, images));
    }
}
