namespace Janset.SDL2.AbiTests.Infrastructure.Assets;

internal static class UpstreamSdlAsset
{
    public static string Path(string relativePath) => TestAssetFile.Path("sdl2-upstream", relativePath);
}
