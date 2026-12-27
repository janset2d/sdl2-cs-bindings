namespace Janset.SDL2;

/// <summary>
/// Ends the process when an exception leaves a callback. On Windows it would unwind through SDL to the code that called SDL and leave the
/// lock of SDL held, so that other threads wait for ever.
/// </summary>
internal static class CallbackFailure
{
    public static void End(string function, Exception error)
    {
        var message = $"An exception left the callback of {function}.";
#if !NET
        // .NET Framework writes this only to the event log of Windows.
        Console.Error.WriteLine(message);
        Console.Error.WriteLine(error);
#endif
        Environment.FailFast(message, error);
    }
}
