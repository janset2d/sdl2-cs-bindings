using Cake.Core;

namespace Build.Results;

/// <summary>Runs checks that do not depend on each other, so one run names every failure.</summary>
internal sealed class CheckRun(CancellationToken ct)
{
    private readonly List<string> _failures = [];

    public Task CheckAsync(string name, Action check) => CheckAsync(name, () =>
    {
        check();
        return Task.CompletedTask;
    });

    public async Task CheckAsync(string name, Func<Task> check)
    {
        ct.ThrowIfCancellationRequested();

        try
        {
            await check();
        }
        catch (Exception ex) when (ex is CakeException or InvalidDataException or IOException)
        {
            _failures.Add($"{name}: {ex.Message}");
        }
    }

    public void ThrowOnFailure()
    {
        if (_failures.Count > 0)
        {
            throw new CakeException(string.Join('\n', _failures));
        }
    }
}
