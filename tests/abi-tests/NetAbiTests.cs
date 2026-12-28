using Janset.SDL2.AbiTests.Infrastructure.Classification;
using Janset.SDL2.AbiTests.Infrastructure.Sdl;
using Janset.SDL2.Net;
using TUnit.Assertions.Enums;
using static Janset.SDL2.Net.SDL_net;

namespace Janset.SDL2.AbiTests;

/// <summary>SDL_net on the loopback address. No member of this class is unsafe.</summary>
[NotInParallel(AbiParallelKeys.SdlGlobalState)]
public sealed class NetAbiTests
{
    private const int Channel = 3;

    private static readonly byte[] Payload = [.. Enumerable.Range(0, 1000).Select(value => (byte)value)];

    [Test]
    [Category(AbiCategories.Mechanical)]
    public async Task TCP_Should_Carry_Bytes_In_Both_Directions()
    {
        using var connection = new NetLoopback();
        var sent = (SDLNet_TCP_Send(connection.Client, Payload), SDLNet_TCP_Send(connection.Accepted, [7, 8, 9]));
        var there = NetLoopback.Receive(connection.Accepted, Payload.Length);
        var back = NetLoopback.Receive(connection.Client, 3);
        var peers = (SDLNet_TCP_GetPeerAddress(connection.Client)?.host, SDLNet_TCP_GetPeerAddress(connection.Server));
        _ = SDLNet_ResolveHost(out var loopback, "127.0.0.1", 0);

        await Assert.That(sent).IsEqualTo((Payload.Length, 3));
        await Assert.That(there).IsEquivalentTo(Payload, CollectionOrdering.Matching);
        await Assert.That(back).IsEquivalentTo(new byte[] { 7, 8, 9 }, CollectionOrdering.Matching);
        await Assert.That(peers.Item1).IsEqualTo(loopback.host);
        await Assert.That(peers.Item2.HasValue).IsFalse().Because("a server socket has no peer, and C gives NULL");
    }

    [Test]
    [Category(AbiCategories.Mechanical)]
    public async Task UDP_Packet_Should_Arrive_With_Its_Bytes_And_On_The_Channel_Of_Its_Sender()
    {
        _ = SDLNet_Init();
        var (sender, receiver) = (SDLNet_UDP_Open(0), SDLNet_UDP_Open(0));
        var (outgoing, incoming) = (SDLNet_AllocPacket(4), SDLNet_AllocPacket(16));
        var (from, to) = (OnLoopback(sender), OnLoopback(receiver));
        var channels = (SDLNet_UDP_Bind(receiver, Channel, from), SDLNet_UDP_GetPeerAddress(receiver, Channel)?.port, SDLNet_UDP_GetPeerAddress(receiver, 0));
        var size = SDLNet_ResizePacket(outgoing, 8);
        Payload.AsSpan(1, 5).CopyTo(outgoing.data);
        (outgoing.len, outgoing.address) = (5, to);
        var set = SDLNet_AllocSocketSet(2);
        var added = (SDLNet_UDP_AddSocket(set, sender), SDLNet_UDP_AddSocket(set, receiver));
        var sent = (SDLNet_UDP_Send(sender, -1, outgoing), outgoing.status);
        var ready = (SDLNet_CheckSockets(set, 10_000), (bool)SDLNet_SocketReady(sender), (bool)SDLNet_SocketReady(receiver));
        var received = (SDLNet_UDP_Recv(receiver, incoming), incoming.len, incoming.channel, incoming.address.port);
        var bytes = incoming.data[..incoming.len].ToArray();
        var removed = (SDLNet_UDP_DelSocket(set, sender), SDLNet_UDP_DelSocket(set, sender));
        SDLNet_FreeSocketSet(set);
        SDLNet_FreePacket(outgoing);
        SDLNet_FreePacket(incoming);
        SDLNet_UDP_Close(sender);
        SDLNet_UDP_Close(receiver);
        SDLNet_Quit();

        await Assert.That(channels).IsEqualTo((Channel, from.port, null));
        await Assert.That(size).IsEqualTo(8);
        await Assert.That(added).IsEqualTo((1, 2));
        await Assert.That(sent).IsEqualTo((1, 5));
        await Assert.That(ready).IsEqualTo((1, false, true));
        await Assert.That(received).IsEqualTo((1, 5, Channel, from.port));
        await Assert.That(bytes).IsEquivalentTo(new byte[] { 1, 2, 3, 4, 5 }, CollectionOrdering.Matching);
        await Assert.That(removed).IsEqualTo((1, -1));
    }

    [Test]
    [NotInParallel(AbiParallelKeys.Error)]
    [Category(AbiCategories.Mechanical)]
    public async Task Texts_Should_Come_Back_From_SDL_net()
    {
        _ = SDLNet_Init();
        var resolved = SDLNet_ResolveHost(out var loopback, "127.0.0.1", 0x1234);
        var name = SDLNet_ResolveIP(loopback);
        SDLNet_SetError("100%s");
        var error = SDLNet_GetError();
        SDLNet_Quit();

        await Assert.That((resolved, loopback.port)).IsEqualTo((0, (ushort)0x3412)).Because("the network has the high byte first");
        await Assert.That(name).IsNotEmpty();
        await Assert.That(error).IsEqualTo("100%s");
    }

    /// <summary>A UDP socket knows its port, and listens on every address of the machine.</summary>
    private static IPaddress OnLoopback(UDPsocket socket)
    {
        _ = SDLNet_ResolveHost(out var address, "127.0.0.1", 0);
        address.port = SDLNet_UDP_GetPeerAddress(socket, -1)!.Value.port;
        return address;
    }
}
