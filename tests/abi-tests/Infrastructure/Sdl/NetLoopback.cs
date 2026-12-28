using Janset.SDL2.Net;
using static Janset.SDL2.Net.SDL_net;

namespace Janset.SDL2.AbiTests.Infrastructure.Sdl;

/// <summary>A TCP connection from this process to itself. Nothing here is unsafe, because the package smoke compiles the same file.</summary>
internal sealed class NetLoopback : IDisposable
{
    public NetLoopback()
    {
        Check(SDLNet_Init() == 0);

        try
        {
            var port = Enumerable.Range(49152, 16383).FirstOrDefault(IsOpened);
            Check(Server.IsNotNull);
            Check(SDLNet_ResolveHost(out var address, "127.0.0.1", (ushort)port) == 0);
            Client = SDLNet_TCP_Open(ref address);
            Check(Client.IsNotNull && HasData(Server));
            Accepted = SDLNet_TCP_Accept(Server);
            Check(Accepted.IsNotNull);
        }
        catch
        {
            Dispose();
            throw;
        }
    }

    public TCPsocket Server { get; private set; }
    public TCPsocket Client { get; }
    public TCPsocket Accepted { get; }

    /// <summary>Waits until the socket has something to read or to accept.</summary>
    public static bool HasData(TCPsocket socket)
    {
        var set = SDLNet_AllocSocketSet(1);
        Check(set.IsNotNull);
        var isReady = SDLNet_TCP_AddSocket(set, socket) == 1 && SDLNet_CheckSockets(set, 10_000) == 1 && SDLNet_SocketReady(socket);
        SDLNet_FreeSocketSet(set);
        return isReady;
    }

    /// <summary>Reads until all bytes have come, because TCP may bring them in parts.</summary>
    public static byte[] Receive(TCPsocket socket, int count)
    {
        var bytes = new byte[count];

        for (var received = 0; received < count;)
        {
            Check(HasData(socket));
            var part = SDLNet_TCP_Recv(socket, bytes.AsSpan(received));
            Check(part > 0);
            received += part;
        }

        return bytes;
    }

    public void Dispose()
    {
        SDLNet_TCP_Close(Accepted);
        SDLNet_TCP_Close(Client);
        SDLNet_TCP_Close(Server);
        SDLNet_Quit();
    }

    /// <summary>A UDP socket knows its port, and listens on every address of the machine.</summary>
    public static IPaddress AddressOf(UDPsocket socket)
    {
        Check(SDLNet_ResolveHost(out var address, "127.0.0.1", 0) == 0);
        address.port = SDLNet_UDP_GetPeerAddress(socket, -1)!.Value.port;
        return address;
    }

    /// <summary>SDL_net reads through a handle without a look, so a failure has to end here.</summary>
    public static void Check(bool isRight)
    {
        if (!isRight)
        {
            throw new InvalidOperationException(SDLNet_GetError());
        }
    }

    /// <summary>SDL_net does not say which port it chose for a server, so this asks for one after the other.</summary>
    private bool IsOpened(int port)
    {
        Check(SDLNet_ResolveHost(out var any, null, (ushort)port) == 0);
        Server = SDLNet_TCP_Open(ref any);
        return Server.IsNotNull;
    }
}
