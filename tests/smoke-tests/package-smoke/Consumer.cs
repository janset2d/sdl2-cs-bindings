using Janset.SDL2;

try
{
    string? core = null;
    var work = false;
    var order = "satellite";
    var index = 0;
    while (index < args.Length && args[index].StartsWith("--", StringComparison.Ordinal))
    {
        switch (args[index++])
        {
            case "--order" when index < args.Length && args[index] is "core" or "satellite":
                order = args[index++];
                break;
            case "--core" when index < args.Length && Path.IsPathFullyQualified(args[index]):
                core = args[index++];
                break;
            case "--work":
                work = true;
                break;
            default:
                throw new ArgumentException($"Invalid Consumer argument {args[index - 1]}.");
        }
    }

    if (index == args.Length)
    {
        throw new ArgumentException("Consumer needs a native package file.");
    }

    if (order == "core")
    {
        SDL.SDL_GetVersion(out _);
    }

    var images = await NativeProof.VerifyAsync(args[index..], core, work ? Media.Check : null);
    Console.WriteLine(string.Join(Environment.NewLine, images));
    return 0;
}
catch (Exception error)
{
    await Console.Error.WriteLineAsync($"{error.GetType().Name}: {error.Message.ReplaceLineEndings(" ")}");
    return 1;
}
