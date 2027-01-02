using System.Collections.Concurrent;
using System.Text;
using Janset.SDL2.Net;
using static Janset.SDL2.Net.SDL_net;

// A chat between terminals on one machine. The first program that starts is the host, and every further one is a guest.
// A guest talks only to the host, and the host passes each line on to the others.
// Start reading here: first the program finds out whether it is the host, then comes the loop that waits for lines, and below it the functions that the loop calls.

// Any free number works. When strange text appears here, another program uses this one.
const ushort Port = 4242;

// Without this a Windows console loses letters such as ş and ğ.
Console.InputEncoding = Encoding.UTF8;
Console.OutputEncoding = Encoding.UTF8;

if (SDLNet_Init() != 0)
{
    Console.Error.WriteLine($"SDL_net could not start: {SDLNet_GetError()}");
    return 1;
}

Console.WriteLine("Looking for a chat on this machine ...");

// With an address SDLNet_TCP_Open calls somebody. 127.0.0.1 always means this machine.
SDLNet_ResolveHost(out var address, "127.0.0.1", Port);
var socket = SDLNet_TCP_Open(ref address);
var isHost = socket.IsNull;

if (isHost)
{
    // Nobody answered. Without an address the same function opens a door where others can come in.
    SDLNet_ResolveHost(out address, null, Port);
    socket = SDLNet_TCP_Open(ref address);

    if (socket.IsNull)
    {
        Console.Error.WriteLine($"Another program uses port {Port}: {SDLNet_GetError()}");
        return 1;
    }

    Console.WriteLine("Nobody is here yet, so you are the host. Start the program once more in a second terminal.");
}

Console.WriteLine("Type a line and press Enter. An empty line ends the program.");

// Everybody whom this program talks to: for the host its guests, for a guest only the host.
List<Person> others = isHost ? [] : [new Person("host", socket, [])];

// A set watches many sockets at once, here the one from above and up to 15 guests.
var set = SDLNet_AllocSocketSet(16);
SDLNet_TCP_AddSocket(set, socket);

var running = true;

// Console.ReadLine waits for the keyboard, so it gets a thread of its own. Everything with sockets stays on this one.
var typed = new ConcurrentQueue<string>();
new Thread(ReadKeyboard) { IsBackground = true }.Start();

var guests = 0;

while (running)
{
    while (typed.TryDequeue(out var line))
    {
        if (line == "")
        {
            running = false;
            break;
        }

        Send(isHost ? $"host: {line}" : line);
    }

    // Waits until a socket has something to tell, but not longer than 50 milliseconds, so that a typed line goes out at once.
    if (SDLNet_CheckSockets(set, 50) <= 0)
    {
        continue;
    }

    if (isHost && SDLNet_SocketReady(socket))
    {
        Welcome(SDLNet_TCP_Accept(socket));
    }

    foreach (var person in others.Where(person => SDLNet_SocketReady(person.Socket)).ToArray())
    {
        Receive(person);
    }
}

foreach (var person in others)
{
    SDLNet_TCP_Close(person.Socket);
}

if (isHost)
{
    SDLNet_TCP_Close(socket);
}

SDLNet_FreeSocketSet(set);
SDLNet_Quit();
return 0;

void ReadKeyboard()
{
    while (running)
    {
        typed.Enqueue(Console.ReadLine() ?? "");
    }
}

void Send(string line, Person? except = null)
{
    foreach (var person in others.Where(person => person != except))
    {
        SDLNet_TCP_Send(person.Socket, Encoding.UTF8.GetBytes(line + "\n"));
    }
}

// What the host shows, its guests see as well.
void Show(string line, Person? except = null)
{
    Console.WriteLine(line);

    if (isHost)
    {
        Send(line, except);
    }
}

void Welcome(TCPsocket newcomer)
{
    // The set is full, or the guest has already gone again.
    if (newcomer.IsNull || SDLNet_TCP_AddSocket(set, newcomer) < 0)
    {
        SDLNet_TCP_Close(newcomer);
        return;
    }

    // Nobody gets the number of a guest who has left, so a name means the same person to everybody.
    guests++;
    var guest = new Person($"guest {guests}", newcomer, []);
    others.Add(guest);
    Show($"{guest.Name} is here.", except: guest);
    SDLNet_TCP_Send(newcomer, Encoding.UTF8.GetBytes($"You are {guest.Name}.\n"));
}

void Receive(Person person)
{
    var buffer = new byte[1024];
    var count = SDLNet_TCP_Recv(person.Socket, buffer);

    // Zero or less means that the other side has closed the connection.
    if (count <= 0)
    {
        // Out of the set first, because the set must not ask a socket that is closed.
        SDLNet_TCP_DelSocket(set, person.Socket);
        SDLNet_TCP_Close(person.Socket);
        others.Remove(person);
        Show($"{person.Name} has left.");
        running = running && isHost;
        return;
    }

    // TCP carries a stream of bytes and knows no lines. Two quick ones can arrive as one piece, a long one in several.
    // So every line ends with \n, and what comes after the last \n waits for the rest.
    foreach (var letter in buffer.AsSpan(0, count))
    {
        if (letter != '\n')
        {
            person.HalfLine.Add(letter);
            continue;
        }

        var line = Encoding.UTF8.GetString(person.HalfLine.ToArray());
        person.HalfLine.Clear();

        // The host adds the name of the guest. What comes from the host has its name already.
        Show(isHost ? $"{person.Name}: {line}" : line, except: person);
    }
}

// HalfLine holds the bytes of a line whose end has not arrived yet.
internal sealed record Person(string Name, TCPsocket Socket, List<byte> HalfLine);
