namespace Janset.SDL2.Net;

/// <summary>
/// The inline functions and the macro of the header that take a socket of one kind as the generic one. C casts the pointer, and C# has no
/// cast between two handles.
/// </summary>
public static partial class SDL_net
{
    /// <summary>Adds a TCP socket to a set. Returns how many sockets the set has then, or -1 when it is full.</summary>
    public static int SDLNet_TCP_AddSocket(SDLNet_SocketSet set, TCPsocket sock) => SDLNet_AddSocket(set, (SDLNet_GenericSocketPtr)(nint)sock);

    /// <summary>Adds a UDP socket to a set. Returns how many sockets the set has then, or -1 when it is full.</summary>
    public static int SDLNet_UDP_AddSocket(SDLNet_SocketSet set, UDPsocket sock) => SDLNet_AddSocket(set, (SDLNet_GenericSocketPtr)(nint)sock);

    /// <summary>Removes a TCP socket from a set. Returns how many sockets the set has then, or -1 when the socket was not in it.</summary>
    public static int SDLNet_TCP_DelSocket(SDLNet_SocketSet set, TCPsocket sock) => SDLNet_DelSocket(set, (SDLNet_GenericSocketPtr)(nint)sock);

    /// <summary>Removes a UDP socket from a set. Returns how many sockets the set has then, or -1 when the socket was not in it.</summary>
    public static int SDLNet_UDP_DelSocket(SDLNet_SocketSet set, UDPsocket sock) => SDLNet_DelSocket(set, (SDLNet_GenericSocketPtr)(nint)sock);

    /// <summary>Says whether the last <see cref="SDLNet_CheckSockets"/> over a set with this socket found data to read, or a connection to accept.</summary>
    public static SDL_bool SDLNet_SocketReady(TCPsocket sock) => SDLNet_SocketReady((SDLNet_GenericSocketPtr)(nint)sock);

    /// <inheritdoc cref="SDLNet_SocketReady(TCPsocket)"/>
    public static SDL_bool SDLNet_SocketReady(UDPsocket sock) => SDLNet_SocketReady((SDLNet_GenericSocketPtr)(nint)sock);

    /// <inheritdoc cref="SDLNet_SocketReady(TCPsocket)"/>
    public static SDL_bool SDLNet_SocketReady(SDLNet_GenericSocketPtr sock) => sock.IsNotNull && sock.ready != 0;
}
