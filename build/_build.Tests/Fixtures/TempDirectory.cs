using System.Collections.Concurrent;
using System.Globalization;

namespace Build.Tests.Fixtures;

/// <summary>
/// Ephemeral real-disk temp directory rooted under <see cref="Path.GetTempPath"/>.
/// Used by integration tests where the system under test bypasses
/// <c>ICakeContext.FileSystem</c> (e.g. NuGet.Protocol's local folder feed scanner)
/// and needs real files on disk. One that is still in use when its test disposes it goes at the end of the session,
/// and one that cannot go then fails the run.
/// </summary>
public sealed class TempDirectory : IDisposable
{
    private static readonly ConcurrentBag<string> InUse = [];

    public TempDirectory(string prefix = "janset-temp-")
    {
        Path = System.IO.Path.Combine(
            System.IO.Path.GetTempPath(),
            prefix + Guid.NewGuid().ToString("N", CultureInfo.InvariantCulture));
        Directory.CreateDirectory(Path);
    }

    public string Path { get; }

    public void Dispose()
    {
        try
        {
            Delete(Path);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            InUse.Add(Path);
        }
    }

    [After(TestSession)]
    public static void DeleteThoseStillInUse()
    {
        foreach (var path in InUse)
        {
            Delete(path);
        }
    }

    private static void Delete(string path)
    {
        if (Directory.Exists(path))
        {
            Directory.Delete(path, recursive: true);
        }
    }
}
