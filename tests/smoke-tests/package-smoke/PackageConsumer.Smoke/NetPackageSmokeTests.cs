using Janset.SDL2.AbiTests.Infrastructure.Sdl;
using Janset.SDL2.Net;
using TUnit.Assertions.Enums;

namespace PackageConsumer.Smoke;

[NotInParallel]
public sealed class NetPackageSmokeTests
{
    /// <summary>Through the packaged assembly into the packaged library, and without unsafe code.</summary>
    [Test]
    [Category("PackageSmoke")]
    public async Task Net_Carries_Bytes_Over_A_Loopback_Connection()
    {
        byte[] message = [.. "Grüße, 世界"u8];
        using var connection = new NetLoopback();

        await Assert.That(SDL_net.SDLNet_TCP_Send(connection.Client, message)).IsEqualTo(message.Length);
        await Assert.That(NetLoopback.Receive(connection.Accepted, message.Length)).IsEquivalentTo(message, CollectionOrdering.Matching);
    }
}
