using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Color_Chan.Discord.Caching.Services.Implementations;

/// <summary>
///     Gives every key its own lock, and removes the lock when nobody uses the key anymore.
/// </summary>
internal sealed class KeyedLock
{
    private readonly Dictionary<string, Entry> _entries = new();

    /// <summary>
    ///     The number of keys that are locked or waited for.
    /// </summary>
    internal int Count
    {
        get
        {
            lock (_entries)
            {
                return _entries.Count;
            }
        }
    }

    /// <summary>
    ///     Waits until the <paramref name="key" /> is available and locks it.
    /// </summary>
    /// <param name="key">The key that will be locked.</param>
    /// <returns>
    ///     An <see cref="IDisposable" /> that releases the lock. It must be disposed exactly once.
    /// </returns>
    internal async Task<IDisposable> LockAsync(string key)
    {
        Entry? entry;
        lock (_entries)
        {
            if (!_entries.TryGetValue(key, out entry))
            {
                entry = new Entry(this, key);
                _entries.Add(key, entry);
            }

            entry.Users++;
        }

        await entry.Semaphore.WaitAsync().ConfigureAwait(false);
        return entry;
    }

    private void Release(Entry entry)
    {
        lock (_entries)
        {
            entry.Users--;
            if (entry.Users == 0)
            {
                _entries.Remove(entry.Key);
            }
        }

        entry.Semaphore.Release();
    }

    private sealed class Entry(KeyedLock owner, string key) : IDisposable
    {
        internal string Key { get; } = key;

        internal SemaphoreSlim Semaphore { get; } = new(1, 1);

        internal int Users { get; set; }

        public void Dispose()
        {
            owner.Release(this);
        }
    }
}