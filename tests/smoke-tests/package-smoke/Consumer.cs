using Janset.SDL2;

try
{
    var work = false;
    var index = 0;
    while (index < args.Length && args[index].StartsWith("--", StringComparison.Ordinal))
    {
        switch (args[index++])
        {
            case "--work": work = true; break;
            case "--order" when index < args.Length && args[index] is "core" or "satellite":
                if (args[index++] == "core") SDL.SDL_GetVersion(out _);
                break;
            default: throw new ArgumentException($"Invalid Consumer argument {args[index - 1]}.");
        }
    }

    if (index == args.Length) throw new ArgumentException("Consumer needs a native package file.");

    var images = await NativeProof.VerifyAsync(args[index..], work ? Media.Check : null);
    Console.WriteLine(string.Join(Environment.NewLine, images));
    return 0;
}
catch (Exception error)
{
    await Console.Error.WriteLineAsync($"{error.GetType().Name}: {error.Message.ReplaceLineEndings(" ")}");
    return 1;
}
