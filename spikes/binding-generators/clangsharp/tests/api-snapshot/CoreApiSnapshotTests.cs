using System.Text.RegularExpressions;

namespace Janset.SDL2.ApiSnapshot;

public sealed partial class CoreApiSnapshotTests
{
    private static readonly string[] RawAbiMarkers =
    [
        "SDLNative",
        "LibraryImport",
        "DllImport",
        "UnmanagedCallConv",
        "NativeTypeName",
        "CLong",
        "CULong",
    ];

    [Test]
    [Arguments("netstandard2.0")]
    [Arguments("net472")]
    [Arguments("net10.0")]
    [Arguments("net11.0")]
    public async Task CorePublicApi_Should_Not_Leak_Raw_Abi(string targetFramework)
    {
        var publicApi = ApiSnapshotAssets.RenderPublicApi(ApiSnapshotAssets.PathOf("Core", targetFramework));

        await AssertPublicApiDoesNotLeakRawAbi(publicApi);
        await AssertDeferredEndianAliasesAreNotPublicConstants(publicApi);
    }

    private static async Task AssertPublicApiDoesNotLeakRawAbi(string publicApi)
    {
        foreach (var marker in RawAbiMarkers)
        {
            await Assert.That(publicApi).DoesNotContain(marker);
        }
    }

    private static async Task AssertDeferredEndianAliasesAreNotPublicConstants(string publicApi)
    {
        await Assert.That(PublicConstPattern("SDL_BYTEORDER").IsMatch(publicApi)).IsFalse();
        await Assert.That(PublicConstPattern("SDL_FLOATWORDORDER").IsMatch(publicApi)).IsFalse();
        await Assert.That(PublicAudioSysConstPattern().IsMatch(publicApi)).IsFalse();
        await Assert.That(PublicConstPattern("MIX_DEFAULT_FORMAT").IsMatch(publicApi)).IsFalse();
    }

    [GeneratedRegex(@"\bpublic\s+const\s+[^;=]+\s+AUDIO_[A-Z0-9]+SYS\s*=", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex PublicAudioSysConstPattern();

    private static Regex PublicConstPattern(string name)
    {
        return new Regex(@"\bpublic\s+const\s+[^;=]+\s+" + Regex.Escape(name) + @"\s*=", RegexOptions.CultureInvariant, TimeSpan.FromSeconds(1));
    }
}
