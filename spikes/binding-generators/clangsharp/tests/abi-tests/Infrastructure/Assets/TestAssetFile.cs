namespace Janset.SDL2.AbiTests.Infrastructure.Assets;

internal static class TestAssetFile
{
    public static string Path(string folder, string relativePath)
    {
        string path = System.IO.Path.Combine(AppContext.BaseDirectory, "TestAssets", folder, relativePath);

        if (!File.Exists(path))
        {
            throw new FileNotFoundException($"Test asset was not copied to output: {path}", path);
        }

        return path;
    }
}
