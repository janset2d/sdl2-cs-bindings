using Janset.SDL2;

try
{
    var images = await NativeProof.VerifyAsync(args);
    Console.WriteLine(string.Join(Environment.NewLine, images));
    return 0;
}
catch (InvalidOperationException error)
{
    await Console.Error.WriteLineAsync(error.Message);
    return 1;
}
