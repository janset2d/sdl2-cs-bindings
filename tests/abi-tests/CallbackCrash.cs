using static Janset.SDL2.SDL;

namespace Janset.SDL2.AbiTests;

/// <summary>Lets an exception leave a callback. It runs in a process of its own, because the process does not survive.</summary>
internal static class CallbackCrash
{
    internal const string Argument = "callback-crash";

    internal static void Run()
    {
        if (SDL_InitSubSystem(SDL_INIT_EVENTS) != 0)
        {
            return;
        }

        SDL_AddEventWatch((ref _) => throw new InvalidOperationException("from the callback"));

        try
        {
            SDL_Event @event = new() { type = (uint)SDL_EventType.SDL_USEREVENT };
            SDL_PushEvent(ref @event);
        }
        catch (InvalidOperationException error)
        {
            Console.WriteLine(error);
        }
    }
}
