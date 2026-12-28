using System.Runtime.InteropServices;

namespace Janset.SDL2.Net
{
    [StructLayout(LayoutKind.Sequential)]
    public partial struct IPaddress
    {
        [NativeTypeName("Uint32")]
        public uint host;

        [NativeTypeName("Uint16")]
        public ushort port;
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe partial struct UDPpacket
    {
        public int channel;

        [NativeTypeName("Uint8 *")]
        public byte* data;

        public int len;

        public int maxlen;

        public int status;

        public IPaddress address;
    }

    #nullable enable
    [StructLayout(LayoutKind.Sequential)]
    public readonly unsafe partial struct UDPpacketPtr : IEquatable<UDPpacketPtr>
    {
        private readonly nint _value;

        public UDPpacketPtr(UDPpacket* value) => _value = (nint)value;

        public static UDPpacketPtr Null => default;

        public UDPpacket* Value => (UDPpacket*)_value;

        public bool IsNull => _value == 0;

        public bool IsNotNull => _value != 0;

        public int channel
        {
            get => Value->channel;
            set => Value->channel = value;
        }

        public Span<byte> data => new Span<byte>(Value->data, checked((int)Value->maxlen));

        public int len
        {
            get => Value->len;
            set => Value->len = value;
        }

        public int maxlen => Value->maxlen;

        public int status => Value->status;

        public IPaddress address
        {
            get => Value->address;
            set => Value->address = value;
        }

        public bool Equals(UDPpacketPtr other) => _value == other._value;

        public override bool Equals(object? obj) => obj is UDPpacketPtr other && Equals(other);

        public override int GetHashCode() => _value.GetHashCode();

        public static bool operator ==(UDPpacketPtr left, UDPpacketPtr right) => left.Equals(right);

        public static bool operator !=(UDPpacketPtr left, UDPpacketPtr right) => !left.Equals(right);

        public static implicit operator UDPpacketPtr(UDPpacket* value) => new UDPpacketPtr(value);

        public static implicit operator UDPpacket*(UDPpacketPtr value) => value.Value;

        public static explicit operator UDPpacketPtr(nint value) => new UDPpacketPtr((UDPpacket*)value);

        public static explicit operator nint(UDPpacketPtr value) => value._value;
    }
    #nullable restore

    [StructLayout(LayoutKind.Sequential)]
    public partial struct SDLNet_GenericSocket
    {
        public int ready;
    }

    #nullable enable
    [StructLayout(LayoutKind.Sequential)]
    public readonly unsafe partial struct SDLNet_GenericSocketPtr : IEquatable<SDLNet_GenericSocketPtr>
    {
        private readonly nint _value;

        public SDLNet_GenericSocketPtr(SDLNet_GenericSocket* value) => _value = (nint)value;

        public static SDLNet_GenericSocketPtr Null => default;

        public SDLNet_GenericSocket* Value => (SDLNet_GenericSocket*)_value;

        public bool IsNull => _value == 0;

        public bool IsNotNull => _value != 0;

        public int ready => Value->ready;

        public bool Equals(SDLNet_GenericSocketPtr other) => _value == other._value;

        public override bool Equals(object? obj) => obj is SDLNet_GenericSocketPtr other && Equals(other);

        public override int GetHashCode() => _value.GetHashCode();

        public static bool operator ==(SDLNet_GenericSocketPtr left, SDLNet_GenericSocketPtr right) => left.Equals(right);

        public static bool operator !=(SDLNet_GenericSocketPtr left, SDLNet_GenericSocketPtr right) => !left.Equals(right);

        public static implicit operator SDLNet_GenericSocketPtr(SDLNet_GenericSocket* value) => new SDLNet_GenericSocketPtr(value);

        public static implicit operator SDLNet_GenericSocket*(SDLNet_GenericSocketPtr value) => value.Value;

        public static explicit operator SDLNet_GenericSocketPtr(nint value) => new SDLNet_GenericSocketPtr((SDLNet_GenericSocket*)value);

        public static explicit operator nint(SDLNet_GenericSocketPtr value) => value._value;
    }
    #nullable restore

    #nullable enable
    public static unsafe partial class SDL_net
    {
        /// <include file='../Documentation/SDL_net.xml' path='doc/member[@name="SDLNet_Linked_Version"]/*'/>
        [DllImport("SDL2_net", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, EntryPoint = "SDLNet_Linked_Version")]
        [return: NativeTypeName("const SDLNet_version *")]
        public static extern SDL_version* SDLNet_Linked_VersionPtr();

        /// <include file='../Documentation/SDL_net.xml' path='doc/member[@name="SDLNet_Linked_Version()"]/*'/>
        public static SDL_version SDLNet_Linked_Version()
        {
            var result = (nint)SDLNet_Linked_VersionPtr();
            return result == 0 ? default : *(SDL_version*)result;
        }

        /// <include file='../Documentation/SDL_net.xml' path='doc/member[@name="SDLNet_Init"]/*'/>
        [DllImport("SDL2_net", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDLNet_Init();

        /// <include file='../Documentation/SDL_net.xml' path='doc/member[@name="SDLNet_Quit"]/*'/>
        [DllImport("SDL2_net", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SDLNet_Quit();

        /// <include file='../Documentation/SDL_net.xml' path='doc/member[@name="SDLNet_ResolveHost"]/*'/>
        [DllImport("SDL2_net", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, EntryPoint = "SDLNet_ResolveHost")]
        public static extern int SDLNet_ResolveHostPtr(IPaddress* address, [NativeTypeName("const char *")] byte* host, [NativeTypeName("Uint16")] ushort port);

        /// <include file='../Documentation/SDL_net.xml' path='doc/member[@name="SDLNet_ResolveHost(out IPaddress, string, ushort)"]/*'/>
        public static int SDLNet_ResolveHost(out IPaddress address, string? host, ushort port)
        {
            IPaddress addressValue = default;
            using var hostText = new NativeText(host, stackalloc byte[NativeText.StackSize]);
            fixed (byte* hostPointer = hostText)
            {
                var result = SDLNet_ResolveHostPtr(&addressValue, hostPointer, port);
                address = addressValue;
                return result;
            }
        }

        /// <include file='../Documentation/SDL_net.xml' path='doc/member[@name="SDLNet_ResolveIP"]/*'/>
        [DllImport("SDL2_net", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, EntryPoint = "SDLNet_ResolveIP")]
        [return: NativeTypeName("const char *")]
        public static extern byte* SDLNet_ResolveIPPtr([NativeTypeName("const IPaddress *")] IPaddress* ip);

        /// <include file='../Documentation/SDL_net.xml' path='doc/member[@name="SDLNet_ResolveIP(in IPaddress)"]/*'/>
        public static string? SDLNet_ResolveIP(in IPaddress ip)
        {
            fixed (IPaddress* ipPointer = &ip)
            {
                var result = (nint)SDLNet_ResolveIPPtr(ipPointer);
                return result == 0 ? null : NativeText.Read(result);
            }
        }

        /// <include file='../Documentation/SDL_net.xml' path='doc/member[@name="SDLNet_GetLocalAddresses"]/*'/>
        [DllImport("SDL2_net", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDLNet_GetLocalAddresses(IPaddress* addresses, int maxcount);

        /// <include file='../Documentation/SDL_net.xml' path='doc/member[@name="SDLNet_GetLocalAddresses(Span{IPaddress})"]/*'/>
        public static int SDLNet_GetLocalAddresses(Span<IPaddress> addresses)
        {
            IPaddress addressesEmpty = default;
            fixed (IPaddress* addressesPointer = addresses)
            {
                return SDLNet_GetLocalAddresses(addressesPointer != null ? addressesPointer : &addressesEmpty, addresses.Length);
            }
        }

        /// <include file='../Documentation/SDL_net.xml' path='doc/member[@name="SDLNet_TCP_Open"]/*'/>
        [DllImport("SDL2_net", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        [return: NativeTypeName("TCPsocket")]
        public static extern TCPsocket SDLNet_TCP_Open(IPaddress* ip);

        /// <include file='../Documentation/SDL_net.xml' path='doc/member[@name="SDLNet_TCP_Open(ref IPaddress)"]/*'/>
        public static TCPsocket SDLNet_TCP_Open(ref IPaddress ip)
        {
            fixed (IPaddress* ipPointer = &ip)
            {
                return SDLNet_TCP_Open(ipPointer);
            }
        }

        /// <include file='../Documentation/SDL_net.xml' path='doc/member[@name="SDLNet_TCP_Accept"]/*'/>
        [DllImport("SDL2_net", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        [return: NativeTypeName("TCPsocket")]
        public static extern TCPsocket SDLNet_TCP_Accept([NativeTypeName("TCPsocket")] TCPsocket server);

        /// <include file='../Documentation/SDL_net.xml' path='doc/member[@name="SDLNet_TCP_GetPeerAddress"]/*'/>
        [DllImport("SDL2_net", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, EntryPoint = "SDLNet_TCP_GetPeerAddress")]
        public static extern IPaddress* SDLNet_TCP_GetPeerAddressPtr([NativeTypeName("TCPsocket")] TCPsocket sock);

        /// <include file='../Documentation/SDL_net.xml' path='doc/member[@name="SDLNet_TCP_GetPeerAddress(TCPsocket)"]/*'/>
        public static IPaddress? SDLNet_TCP_GetPeerAddress(TCPsocket sock)
        {
            var result = (nint)SDLNet_TCP_GetPeerAddressPtr(sock);
            return result == 0 ? null : *(IPaddress*)result;
        }

        /// <include file='../Documentation/SDL_net.xml' path='doc/member[@name="SDLNet_TCP_Send"]/*'/>
        [DllImport("SDL2_net", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDLNet_TCP_Send([NativeTypeName("TCPsocket")] TCPsocket sock, [NativeTypeName("const void *")] nint data, int len);

        /// <include file='../Documentation/SDL_net.xml' path='doc/member[@name="SDLNet_TCP_Send(TCPsocket, ReadOnlySpan{byte})"]/*'/>
        public static int SDLNet_TCP_Send(TCPsocket sock, ReadOnlySpan<byte> data)
        {
            byte dataEmpty = default;
            fixed (byte* dataPointer = data)
            {
                return SDLNet_TCP_Send(sock, (nint)(dataPointer != null ? dataPointer : &dataEmpty), data.Length);
            }
        }

        /// <include file='../Documentation/SDL_net.xml' path='doc/member[@name="SDLNet_TCP_Recv"]/*'/>
        [DllImport("SDL2_net", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDLNet_TCP_Recv([NativeTypeName("TCPsocket")] TCPsocket sock, [NativeTypeName("void*")] nint data, int maxlen);

        /// <include file='../Documentation/SDL_net.xml' path='doc/member[@name="SDLNet_TCP_Recv(TCPsocket, Span{byte})"]/*'/>
        public static int SDLNet_TCP_Recv(TCPsocket sock, Span<byte> data)
        {
            byte dataEmpty = default;
            fixed (byte* dataPointer = data)
            {
                return SDLNet_TCP_Recv(sock, (nint)(dataPointer != null ? dataPointer : &dataEmpty), data.Length);
            }
        }

        /// <include file='../Documentation/SDL_net.xml' path='doc/member[@name="SDLNet_TCP_Close"]/*'/>
        [DllImport("SDL2_net", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SDLNet_TCP_Close([NativeTypeName("TCPsocket")] TCPsocket sock);

        /// <include file='../Documentation/SDL_net.xml' path='doc/member[@name="SDLNet_AllocPacket"]/*'/>
        [DllImport("SDL2_net", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern UDPpacketPtr SDLNet_AllocPacket(int size);

        /// <include file='../Documentation/SDL_net.xml' path='doc/member[@name="SDLNet_ResizePacket"]/*'/>
        [DllImport("SDL2_net", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDLNet_ResizePacket(UDPpacketPtr packet, int newsize);

        /// <include file='../Documentation/SDL_net.xml' path='doc/member[@name="SDLNet_FreePacket"]/*'/>
        [DllImport("SDL2_net", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SDLNet_FreePacket(UDPpacketPtr packet);

        /// <include file='../Documentation/SDL_net.xml' path='doc/member[@name="SDLNet_AllocPacketV"]/*'/>
        [DllImport("SDL2_net", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern UDPpacketPtr* SDLNet_AllocPacketV(int howmany, int size);

        /// <include file='../Documentation/SDL_net.xml' path='doc/member[@name="SDLNet_FreePacketV"]/*'/>
        [DllImport("SDL2_net", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SDLNet_FreePacketV(UDPpacketPtr* packetV);

        /// <include file='../Documentation/SDL_net.xml' path='doc/member[@name="SDLNet_UDP_Open"]/*'/>
        [DllImport("SDL2_net", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        [return: NativeTypeName("UDPsocket")]
        public static extern UDPsocket SDLNet_UDP_Open([NativeTypeName("Uint16")] ushort port);

        /// <include file='../Documentation/SDL_net.xml' path='doc/member[@name="SDLNet_UDP_SetPacketLoss"]/*'/>
        [DllImport("SDL2_net", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SDLNet_UDP_SetPacketLoss([NativeTypeName("UDPsocket")] UDPsocket sock, int percent);

        /// <include file='../Documentation/SDL_net.xml' path='doc/member[@name="SDLNet_UDP_Bind"]/*'/>
        [DllImport("SDL2_net", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDLNet_UDP_Bind([NativeTypeName("UDPsocket")] UDPsocket sock, int channel, [NativeTypeName("const IPaddress *")] IPaddress* address);

        /// <include file='../Documentation/SDL_net.xml' path='doc/member[@name="SDLNet_UDP_Bind(UDPsocket, int, in IPaddress)"]/*'/>
        public static int SDLNet_UDP_Bind(UDPsocket sock, int channel, in IPaddress address)
        {
            fixed (IPaddress* addressPointer = &address)
            {
                return SDLNet_UDP_Bind(sock, channel, addressPointer);
            }
        }

        /// <include file='../Documentation/SDL_net.xml' path='doc/member[@name="SDLNet_UDP_Unbind"]/*'/>
        [DllImport("SDL2_net", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SDLNet_UDP_Unbind([NativeTypeName("UDPsocket")] UDPsocket sock, int channel);

        /// <include file='../Documentation/SDL_net.xml' path='doc/member[@name="SDLNet_UDP_GetPeerAddress"]/*'/>
        [DllImport("SDL2_net", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, EntryPoint = "SDLNet_UDP_GetPeerAddress")]
        public static extern IPaddress* SDLNet_UDP_GetPeerAddressPtr([NativeTypeName("UDPsocket")] UDPsocket sock, int channel);

        /// <include file='../Documentation/SDL_net.xml' path='doc/member[@name="SDLNet_UDP_GetPeerAddress(UDPsocket, int)"]/*'/>
        public static IPaddress? SDLNet_UDP_GetPeerAddress(UDPsocket sock, int channel)
        {
            var result = (nint)SDLNet_UDP_GetPeerAddressPtr(sock, channel);
            return result == 0 ? null : *(IPaddress*)result;
        }

        /// <include file='../Documentation/SDL_net.xml' path='doc/member[@name="SDLNet_UDP_SendV"]/*'/>
        [DllImport("SDL2_net", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDLNet_UDP_SendV([NativeTypeName("UDPsocket")] UDPsocket sock, UDPpacketPtr* packets, int npackets);

        /// <include file='../Documentation/SDL_net.xml' path='doc/member[@name="SDLNet_UDP_SendV(UDPsocket, Span{UDPpacketPtr})"]/*'/>
        public static int SDLNet_UDP_SendV(UDPsocket sock, Span<UDPpacketPtr> packets)
        {
            UDPpacketPtr packetsEmpty = default;
            fixed (UDPpacketPtr* packetsPointer = packets)
            {
                return SDLNet_UDP_SendV(sock, packetsPointer != null ? packetsPointer : &packetsEmpty, packets.Length);
            }
        }

        /// <include file='../Documentation/SDL_net.xml' path='doc/member[@name="SDLNet_UDP_Send"]/*'/>
        [DllImport("SDL2_net", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDLNet_UDP_Send([NativeTypeName("UDPsocket")] UDPsocket sock, int channel, UDPpacketPtr packet);

        /// <include file='../Documentation/SDL_net.xml' path='doc/member[@name="SDLNet_UDP_RecvV"]/*'/>
        [DllImport("SDL2_net", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDLNet_UDP_RecvV([NativeTypeName("UDPsocket")] UDPsocket sock, UDPpacketPtr* packets);

        /// <include file='../Documentation/SDL_net.xml' path='doc/member[@name="SDLNet_UDP_Recv"]/*'/>
        [DllImport("SDL2_net", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDLNet_UDP_Recv([NativeTypeName("UDPsocket")] UDPsocket sock, UDPpacketPtr packet);

        /// <include file='../Documentation/SDL_net.xml' path='doc/member[@name="SDLNet_UDP_Close"]/*'/>
        [DllImport("SDL2_net", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SDLNet_UDP_Close([NativeTypeName("UDPsocket")] UDPsocket sock);

        /// <include file='../Documentation/SDL_net.xml' path='doc/member[@name="SDLNet_AllocSocketSet"]/*'/>
        [DllImport("SDL2_net", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        [return: NativeTypeName("SDLNet_SocketSet")]
        public static extern SDLNet_SocketSet SDLNet_AllocSocketSet(int maxsockets);

        /// <include file='../Documentation/SDL_net.xml' path='doc/member[@name="SDLNet_AddSocket"]/*'/>
        [DllImport("SDL2_net", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDLNet_AddSocket([NativeTypeName("SDLNet_SocketSet")] SDLNet_SocketSet set, [NativeTypeName("SDLNet_GenericSocket")] SDLNet_GenericSocketPtr sock);

        /// <include file='../Documentation/SDL_net.xml' path='doc/member[@name="SDLNet_DelSocket"]/*'/>
        [DllImport("SDL2_net", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDLNet_DelSocket([NativeTypeName("SDLNet_SocketSet")] SDLNet_SocketSet set, [NativeTypeName("SDLNet_GenericSocket")] SDLNet_GenericSocketPtr sock);

        /// <include file='../Documentation/SDL_net.xml' path='doc/member[@name="SDLNet_CheckSockets"]/*'/>
        [DllImport("SDL2_net", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDLNet_CheckSockets([NativeTypeName("SDLNet_SocketSet")] SDLNet_SocketSet set, [NativeTypeName("Uint32")] uint timeout);

        /// <include file='../Documentation/SDL_net.xml' path='doc/member[@name="SDLNet_FreeSocketSet"]/*'/>
        [DllImport("SDL2_net", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SDLNet_FreeSocketSet([NativeTypeName("SDLNet_SocketSet")] SDLNet_SocketSet set);

        /// <include file='../Documentation/SDL_net.xml' path='doc/member[@name="SDLNet_SetError"]/*'/>
        public static void SDLNet_SetError(string message)
        {
            using var text = new PreformattedText(message);
            fixed (byte* fmt = text.Format)
            {
                SDLNet_SetError_FixedPrefix(fmt);
            }
        }

        [DllImport("SDL2_net", EntryPoint = "SDLNet_SetError", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        private static extern void SDLNet_SetError_FixedPrefix([NativeTypeName("const char *")] byte* fmt);

        /// <include file='../Documentation/SDL_net.xml' path='doc/member[@name="SDLNet_GetError"]/*'/>
        [DllImport("SDL2_net", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, EntryPoint = "SDLNet_GetError")]
        [return: NativeTypeName("const char *")]
        public static extern byte* SDLNet_GetErrorPtr();

        /// <include file='../Documentation/SDL_net.xml' path='doc/member[@name="SDLNet_GetError()"]/*'/>
        public static string SDLNet_GetError()
        {
            var result = (nint)SDLNet_GetErrorPtr();
            return result == 0 ? string.Empty : NativeText.Read(result);
        }

        [NativeTypeName("#define SDL_NET_MAJOR_VERSION 2")]
        public const int SDL_NET_MAJOR_VERSION = 2;

        [NativeTypeName("#define SDL_NET_MINOR_VERSION 2")]
        public const int SDL_NET_MINOR_VERSION = 2;

        [NativeTypeName("#define SDL_NET_PATCHLEVEL 0")]
        public const int SDL_NET_PATCHLEVEL = 0;

        /// <include file='../Documentation/SDL_net.xml' path='doc/member[@name="SDL_NET_COMPILEDVERSION"]/*'/>
        [NativeTypeName("#define SDL_NET_COMPILEDVERSION SDL_VERSIONNUM(SDL_NET_MAJOR_VERSION, SDL_NET_MINOR_VERSION, SDL_NET_PATCHLEVEL)")]
        public const int SDL_NET_COMPILEDVERSION = ((2) * 1000 + (2) * 100 + (0));

        [NativeTypeName("#define INADDR_ANY 0x00000000")]
        public const int INADDR_ANY = 0x00000000;

        [NativeTypeName("#define INADDR_NONE 0xFFFFFFFF")]
        public const uint INADDR_NONE = 0xFFFFFFFF;

        [NativeTypeName("#define INADDR_LOOPBACK 0x7f000001")]
        public const int INADDR_LOOPBACK = 0x7f000001;

        [NativeTypeName("#define INADDR_BROADCAST 0xFFFFFFFF")]
        public const uint INADDR_BROADCAST = 0xFFFFFFFF;

        [NativeTypeName("#define SDLNET_MAX_UDPCHANNELS 32")]
        public const int SDLNET_MAX_UDPCHANNELS = 32;

        [NativeTypeName("#define SDLNET_MAX_UDPADDRESSES 4")]
        public const int SDLNET_MAX_UDPADDRESSES = 4;
    }
    #nullable restore
}
