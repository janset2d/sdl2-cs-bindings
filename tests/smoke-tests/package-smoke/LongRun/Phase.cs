using System.Diagnostics;
using System.Globalization;
using System.Runtime.InteropServices;
using Janset.SDL2.AbiTests.Infrastructure.Sdl;
using static Janset.SDL2.SDL;

namespace LongRun;

/// <summary>
/// Repeats work for two blocks of warm-up and twelve measured ones. An allocator takes or returns some megabytes at once without a leak, so the
/// median of the rises from block to block counts: a leak rises in most of them. A leak in steps shows over two blocks or from the first to the last.
/// </summary>
internal static class Phase
{
    private const int WarmUp = 2;
    private const int Blocks = WarmUp + 12;
    private const int Samples = 10;

    public static bool IsLevel(string name, Action[] parts, TimeSpan time)
    {
        // The room is taken before the start, because the samples are memory too.
        var samples = Enumerable.Range(0, 3 * Blocks).Select(_ => new List<double>(Samples + 1)).ToArray();
        var (start, block, next, repetitions) = (SDL_GetTicks64(), time.TotalMilliseconds / Blocks, 0.0, 0);

        for (var elapsed = 0.0; elapsed < time.TotalMilliseconds; elapsed = SDL_GetTicks64() - start, repetitions++)
        {
            Array.ForEach(parts, part => part());

            while (SDL_PollEvent(out _) == 1)
            {
                // They only have to leave the queue.
            }

            if (elapsed >= next)
            {
                var at = (int)(elapsed / block);
                samples[at].Add(SDL_GetNumAllocations());
                samples[Blocks + at].Add(LiveBytes() / 1024.0);
                samples[(2 * Blocks) + at].Add(ProcessMemory() / 1024.0);
                next = elapsed + (block / Samples);
            }
        }

        // The limits come from healthy runs of 1 and 11 minutes on each system: the process rose by 4 KB at most from block to block, by 248 KB over two
        // and by 6,000 KB over all. In 11 minutes Mixer, which repeats least, shows 1 KB lost in each repetition on Windows and macOS, and 2 KB on Linux.
        Console.WriteLine(string.Create(CultureInfo.InvariantCulture, $"{name}: {repetitions} repetitions"));
        bool[] levels = [Report("SDL allocations", samples[..Blocks], 0), Report(".NET KB", samples[Blocks..^Blocks], 1), Report("process KB", samples[^Blocks..], 64)];
        return Array.TrueForAll(levels, isLevel => isLevel);
    }

    private static bool Report(string name, List<double>[] samples, double limit)
    {
        var blocks = samples.Skip(WarmUp).Select(Median).ToArray();
        double[] rises = [.. new[] { 1, 2, blocks.Length - 1 }.Select(distance => Median(blocks.Zip(blocks.Skip(distance), (before, after) => after - before)))];
        var isLevel = rises[0] <= limit && rises[1] <= 8 * limit && rises[2] <= 128 * limit;
        var (rise, values) = (string.Join('/', rises.Select(value => (long)value)), string.Join(' ', blocks.Select(value => (long)value)));
        Console.WriteLine(string.Create(CultureInfo.InvariantCulture, $"  {(isLevel ? "level" : "GREW ")} {rise} {name}, limit {limit}/{8 * limit}/{128 * limit}: {values}"));
        return isLevel;
    }

    private static double Median(IEnumerable<double> values)
    {
        var sorted = values.Order().ToList();
        return sorted[sorted.Count / 2];
    }

    /// <summary>Allocates until the runtime has collected all generations by itself, as it does in a game, and gives the bytes that survived.</summary>
    private static long LiveBytes()
    {
        for (var before = GC.CollectionCount(GC.MaxGeneration); GC.CollectionCount(GC.MaxGeneration) == before;)
        {
            GC.KeepAlive(new byte[1_000_000]);
        }

        return GC.GetGCMemoryInfo(GCKind.FullBlocking).PromotedBytes;
    }

    /// <summary>Private bytes on Windows, anonymous and swapped pages on Linux, the physical footprint on macOS. The working set falls when others need memory.</summary>
    private static long ProcessMemory()
    {
        if (OperatingSystem.IsLinux())
        {
            return File.ReadLines("/proc/self/status").Where(x => x.Split(':')[0] is "RssAnon" or "VmSwap").Sum(x => long.Parse(x[8..^3], CultureInfo.InvariantCulture)) * 1024;
        }

        if (OperatingSystem.IsMacOS())
        {
            // The first version of the record has 96 bytes, and ri_phys_footprint is its tenth number of 64 bits.
            var usage = new long[12];
            NetLoopback.Check(GetUsage(Environment.ProcessId, 0, usage) == 0);
            return usage[9];
        }

        using var process = Process.GetCurrentProcess();
        return process.PrivateMemorySize64;
    }

    [DllImport("/usr/lib/libSystem.B.dylib", EntryPoint = "proc_pid_rusage", ExactSpelling = true)]
    [DefaultDllImportSearchPaths(DllImportSearchPath.SafeDirectories)]
    private static extern int GetUsage(int process, int version, [Out] long[] usage);
}
