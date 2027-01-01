using System.Globalization;
using Janset.SDL2;

namespace LongRun;

/// <summary><c>LongRun minutes [sdl|dotnet|process]</c> ends with 1 when the memory of a part grows. The second argument plants a leak in Ttf.</summary>
internal static class Program
{
    public static async Task<int> Main(string[] args)
    {
        // Nothing is awaited before the work is done, so SDL has the main thread. The libraries stay loaded after it.
        var isLevel = Run(TimeSpan.FromMinutes(double.Parse(args[0], CultureInfo.InvariantCulture)), args.ElementAtOrDefault(1));
        var loaded = await NativeProof.VerifyAsync();
        Console.WriteLine($"{(isLevel ? "Level" : "GREW")} on .NET {Environment.Version} with {loaded.Length} libraries of the packages");
        return isLevel ? 0 : 1;
    }

    /// <summary>All parts in turn show what one does to another. Each part alone repeats more often and gives the growth its name.</summary>
    private static bool Run(TimeSpan time, string? leak)
    {
        using var work = new Work(leak);
        var isLevel = Phase.IsLevel("All", work.Parts, time * 2 / 11);
        return Array.FindAll(work.Parts, part => !Phase.IsLevel(part.Method.Name, [part], time * 1.5 / 11)) is [] && isLevel;
    }
}
