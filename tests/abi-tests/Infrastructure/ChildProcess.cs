using System.Diagnostics;
using System.Text;

namespace Janset.SDL2.AbiTests.Infrastructure;

/// <summary>Runs a case of this suite in a process of its own: for a first thread without a test platform, or because it may end the process.</summary>
internal static class ChildProcess
{
    public static async Task<(string Output, string Error, int ExitCode)> RunAsync(string argument)
    {
        using var parent = Process.GetCurrentProcess();
        var executable = parent.MainModule?.FileName ?? throw new InvalidOperationException("Cannot determine the test executable.");
        var assembly = string.Equals(Path.GetFileNameWithoutExtension(executable), "dotnet", StringComparison.OrdinalIgnoreCase)
            ? $"\"{typeof(ChildProcess).Assembly.Location}\" "
            : string.Empty;
        var startInfo = new ProcessStartInfo(executable, assembly + argument)
        {
            UseShellExecute = false,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
        };
        using var deadline = new CancellationTokenSource(TimeSpan.FromSeconds(30));
        return await ReadAsync(startInfo, argument, deadline.Token);
    }

    private static async Task<(string Output, string Error, int ExitCode)> ReadAsync(ProcessStartInfo startInfo, string name, CancellationToken deadline)
    {
        using var child = Process.Start(startInfo) ?? throw new InvalidOperationException($"Could not start {name}.");
        using var output = child.StandardOutput;
        using var error = child.StandardError;
        var stdout = new StringBuilder();
        var stderr = new StringBuilder();

        try
        {
            await Task.WhenAll(child.WaitForExitAsync(deadline), CopyAsync(output, stdout, deadline), CopyAsync(error, stderr, deadline));
        }
        catch (OperationCanceledException ex) when (deadline.IsCancellationRequested)
        {
            Exception failure = ex;

            try
            {
                child.Kill();
                // The deadline has passed, and the test still owns the process until it is gone.
                await child.WaitForExitAsync(CancellationToken.None);
            }
            catch (Exception killError) when (killError is InvalidOperationException or System.ComponentModel.Win32Exception)
            {
                failure = new AggregateException(ex, killError);
            }

            throw new InvalidOperationException($"{name} timed out. Standard error: {stderr}", failure);
        }

        return (stdout.ToString(), stderr.ToString(), child.ExitCode);

        static async Task CopyAsync(TextReader reader, StringBuilder buffer, CancellationToken cancellationToken)
        {
            var chunk = new char[1024];
            int count;

            while ((count = await reader.ReadAsync(chunk.AsMemory(), cancellationToken)) != 0)
            {
                buffer.Append(chunk, 0, count);
            }
        }
    }
}
