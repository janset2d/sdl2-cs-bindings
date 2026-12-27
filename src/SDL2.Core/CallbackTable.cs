using System.Collections.Concurrent;

namespace Janset.SDL2;

/// <summary>
/// Keeps the callbacks of one function that SDL may still call. SDL gets one method that never goes away and, as its user data, the number of
/// an entry here. A number that is gone finds nothing, so a late call from another thread is harmless.
/// </summary>
/// <remarks>No lock is held while SDL runs: SDL calls back with its own locks held, and the two would wait for each other.</remarks>
internal sealed class CallbackTable<T>
    where T : Delegate
{
    /// <summary>The key is an int, because looking up a nint allocates on .NET Framework.</summary>
    private readonly ConcurrentDictionary<int, Entry> _entries = new();
    private int _last;

    /// <param name="callback">What SDL is about to get.</param>
    /// <param name="key">The text beside the callback, such as the name of a hint.</param>
    public nint Add(T callback, string? key = null)
    {
        var number = Interlocked.Increment(ref _last);
        _entries[number] = new Entry(callback, key);
        return number;
    }

    public T? Find(nint number) => _entries.TryGetValue((int)number, out var entry) ? entry.Callback : null;

    public void Remove(nint number) => _entries.TryRemove((int)number, out _);

    /// <summary>Takes one entry with an equal callback out and gives its number, or zero when there is none.</summary>
    public nint Take(T callback, string? key = null)
    {
        foreach (var pair in _entries)
        {
            if (pair.Value.Callback.Equals(callback) && string.Equals(pair.Value.Key, key, StringComparison.Ordinal) && _entries.TryRemove(pair.Key, out _))
            {
                return pair.Key;
            }
        }

        return 0;
    }

    /// <summary>Notes what SDL calls the entry. Zero says that SDL did not take the callback.</summary>
    public void SetResult(nint number, int result)
    {
        if (result == 0)
        {
            Remove(number);
        }
        else if (_entries.TryGetValue((int)number, out var entry))
        {
            entry.Result = result;
        }
    }

    /// <summary>SDL counts from one again after SDL_Quit, so an older entry can have the same number, and SDL has forgotten that one.</summary>
    public void RemoveResult(int result)
    {
        // Walking the table allocates, and a program can go on with function pointers alone.
        if (_entries.IsEmpty)
        {
            return;
        }

        foreach (var pair in _entries)
        {
            if (pair.Value.Result == result)
            {
                _entries.TryRemove(pair.Key, out _);
            }
        }
    }

    private sealed class Entry(T callback, string? key)
    {
        public T Callback { get; } = callback;

        public string? Key { get; } = key;

        public int Result { get; set; }
    }
}
