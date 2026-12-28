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
        var (peer, none) = (SDLNet_TCP_GetPeerAddress(connection.Client), SDLNet_TCP_GetPeerAddress(connection.Server));
        NetLoopback.Check(SDLNet_ResolveHost(out var loopback, "127.0.0.1", 0) == 0);

        await Assert.That(sent).IsEqualTo((Payload.Length, 3));
        await Assert.That(there).IsEquivalentTo(Payload, CollectionOrdering.Matching);
        await Assert.That(back).IsEquivalentTo(new byte[] { 7, 8, 9 }, CollectionOrdering.Matching);
        await Assert.That(peer?.host).IsEqualTo(loopback.host);
        await Assert.That(none.HasValue).IsFalse().Because("a server socket has no peer, and C gives NULL");
    }

    [Test]
    [Category(AbiCategories.Mechanical)]
    public async Task UDP_Packet_Should_Arrive_With_Its_Bytes_And_On_The_Channel_Of_Its_Sender()
    {
        using var pair = new UdpPair();
        var (outgoing, incoming) = (pair.Outgoing, pair.Incoming);
        await Assert.That(SDLNet_UDP_Bind(pair.Receiver, Channel, pair.From)).IsEqualTo(Channel);
        await Assert.That(SDLNet_UDP_GetPeerAddress(pair.Receiver, Channel)?.port).IsEqualTo(pair.From.port);
        await Assert.That(SDLNet_UDP_GetPeerAddress(pair.Receiver, 0).HasValue).IsFalse();
        await Assert.That(SDLNet_ResizePacket(outgoing, 8)).IsEqualTo(8);
        Payload.AsSpan(1, 5).CopyTo(outgoing.data);
        (outgoing.len, outgoing.address) = (5, pair.To);

        await Assert.That((SDLNet_UDP_AddSocket(pair.Set, pair.Sender), SDLNet_UDP_AddSocket(pair.Set, pair.Receiver))).IsEqualTo((1, 2));
        await Assert.That((SDLNet_UDP_Send(pair.Sender, -1, outgoing), outgoing.status)).IsEqualTo((1, 5));
        await Assert.That(SDLNet_CheckSockets(pair.Set, 10_000)).IsEqualTo(1);
        await Assert.That(((bool)SDLNet_SocketReady(pair.Sender), (bool)SDLNet_SocketReady(pair.Receiver))).IsEqualTo((false, true));
        await Assert.That(SDLNet_UDP_Recv(pair.Receiver, incoming)).IsEqualTo(1);
        await Assert.That((incoming.channel, incoming.address.port)).IsEqualTo((Channel, pair.From.port));
        await Assert.That(incoming.data[..incoming.len].ToArray()).IsEquivalentTo(new byte[] { 1, 2, 3, 4, 5 }, CollectionOrdering.Matching);
        await Assert.That((SDLNet_UDP_DelSocket(pair.Set, pair.Sender), SDLNet_UDP_DelSocket(pair.Set, pair.Sender))).IsEqualTo((1, -1));
    }

    [Test]
    [Category(AbiCategories.Mechanical)]
    public async Task UDP_SendV_Should_Send_Each_Packet_To_Every_Address_Of_Its_Channel()
    {
        using var pair = new UdpPair();
        await Assert.That((SDLNet_UDP_Bind(pair.Sender, Channel, pair.To), SDLNet_UDP_Bind(pair.Sender, Channel, pair.From))).IsEqualTo((Channel, Channel));
        var (first, second) = (pair.Outgoing, pair.Incoming);
        (first.channel, first.len, first.data[0]) = (Channel, 3, 7);
        (second.channel, second.len, second.address) = (-1, 2, pair.To);

        await Assert.That(SDLNet_UDP_SendV(pair.Sender, [first, second])).IsEqualTo(3).Because("the channel has two addresses");
        await Assert.That((first.status, second.status)).IsEqualTo((3, 2));
        await Assert.That(SDLNet_UDP_SendV(pair.Sender, [])).IsEqualTo(0);
        await Assert.That(SDLNet_UDP_AddSocket(pair.Set, pair.Receiver)).IsEqualTo(1);
        await Assert.That(SDLNet_CheckSockets(pair.Set, 10_000)).IsEqualTo(1);
        second.data[0] = 0;
        await Assert.That(SDLNet_UDP_Recv(pair.Receiver, second)).IsEqualTo(1);
        await Assert.That((second.len, second.data[0])).IsEqualTo((3, (byte)7));
    }

    [Test]
    [NotInParallel(AbiParallelKeys.Error)]
    [Category(AbiCategories.Mechanical)]
    public async Task Texts_Should_Come_Back_From_SDL_net()
    {
        await Assert.That(SDLNet_Init()).IsEqualTo(0);

        try
        {
            await Assert.That(SDLNet_ResolveHost(out var loopback, "127.0.0.1", 0x1234)).IsEqualTo(0);
            await Assert.That(loopback.port).IsEqualTo((ushort)0x3412).Because("the network has the high byte first");
            await Assert.That(SDLNet_ResolveIP(loopback)).IsNotEmpty();
            await Assert.That(SetAndGetError("100%s")).IsEqualTo("100%s");
        }
        finally
        {
            SDLNet_Quit();
        }
    }

    /// <summary>SDL keeps the error text for each thread, so nothing may wait between the two calls.</summary>
    private static string SetAndGetError(string message)
    {
        SDLNet_SetError(message);
        return SDLNet_GetError();
    }

    /// <summary>Two sockets with their addresses, two packets and a set, all of them there or none.</summary>
    private sealed class UdpPair : IDisposable
    {
        public UdpPair()
        {
            NetLoopback.Check(SDLNet_Init() == 0);

            try
            {
                (Sender, Receiver, Set) = (SDLNet_UDP_Open(0), SDLNet_UDP_Open(0), SDLNet_AllocSocketSet(2));
                (Outgoing, Incoming) = (SDLNet_AllocPacket(4), SDLNet_AllocPacket(16));
                NetLoopback.Check(Sender.IsNotNull && Receiver.IsNotNull && Set.IsNotNull && Outgoing.IsNotNull && Incoming.IsNotNull);
                (From, To) = (NetLoopback.AddressOf(Sender), NetLoopback.AddressOf(Receiver));
            }
            catch
            {
                Dispose();
                throw;
            }
        }

        public UDPsocket Sender { get; }
        public UDPsocket Receiver { get; }
        public UDPpacketPtr Outgoing { get; }
        public UDPpacketPtr Incoming { get; }
        public SDLNet_SocketSet Set { get; }
        public IPaddress From { get; }
        public IPaddress To { get; }

        public void Dispose()
        {
            SDLNet_FreeSocketSet(Set);
            SDLNet_FreePacket(Outgoing);
            SDLNet_FreePacket(Incoming);
            SDLNet_UDP_Close(Sender);
            SDLNet_UDP_Close(Receiver);
            SDLNet_Quit();
        }
    }
}
