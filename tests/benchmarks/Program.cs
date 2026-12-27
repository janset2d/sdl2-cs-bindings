using BenchmarkDotNet.Configs;
using BenchmarkDotNet.Diagnosers;
using BenchmarkDotNet.Jobs;
using BenchmarkDotNet.Reports;
using BenchmarkDotNet.Running;
using BenchmarkDotNet.Toolchains.InProcess.Emit;
using Perfolizer.Metrology;

namespace Janset.SDL2.Benchmarks;

internal static class Program
{
    /// <summary>Fails when nothing ran or a case has no result. BenchmarkDotNet itself reports success then.</summary>
    private static int Main(string[] args)
    {
        // BenchmarkDotNet 0.15.8 cannot start a process for .NET 11, so the cases run in this one, on the framework of `dotnet run -f`.
        var config = DefaultConfig.Instance
            .AddJob(Job.Default.WithToolchain(InProcessEmitToolchain.Instance).AsMutator())
            .AddDiagnoser(MemoryDiagnoser.Default)
            .WithSummaryStyle(SummaryStyle.Default.WithSizeUnit(SizeUnit.B));
        var summaries = BenchmarkSwitcher.FromAssembly(typeof(Program).Assembly).Run(args, config).ToArray();

        return summaries.Length > 0 && Array.TrueForAll(summaries, IsComplete) ? 0 : 1;
    }

    private static bool IsComplete(Summary summary) =>
        summary.BenchmarksCases.Length > 0
        && summary.Reports.Length == summary.BenchmarksCases.Length
        && summary.Reports.All(report => report.Success && report.ResultStatistics is not null);
}
