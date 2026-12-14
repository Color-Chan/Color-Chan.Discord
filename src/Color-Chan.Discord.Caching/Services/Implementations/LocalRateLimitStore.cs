using System;
using System.Threading;
using System.Threading.Tasks;
using Color_Chan.Discord.Caching.Models;
using Microsoft.Extensions.Caching.Memory;

namespace Color_Chan.Discord.Caching.Services.Implementations;

/// <summary>
///     A <see cref="IRateLimitStore" /> that keeps the rate limits in memory. Use it when the bot runs as a single
///     instance.
/// </summary>
public class LocalRateLimitStore : IRateLimitStore
{
    private readonly Lock _lock = new();
    private readonly IMemoryCache _memoryCache;
    private readonly TimeProvider _timeProvider;

    /// <summary>
    ///     Initializes a new instance of <see cref="LocalRateLimitStore" />.
    /// </summary>
    /// <param name="memoryCache">The <see cref="IMemoryCache" /> that will contain the rate limits.</param>
    /// <param name="timeProvider">The <see cref="TimeProvider" /> used to start and end the windows.</param>
    public LocalRateLimitStore(IMemoryCache memoryCache, TimeProvider timeProvider)
    {
        _memoryCache = memoryCache;
        _timeProvider = timeProvider;
    }

    /// <inheritdoc />
    public Task<RateLimitResult> TryUseAsync(string key, string useId, int max, TimeSpan window, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var now = _timeProvider.GetUtcNow();

        lock (_lock)
        {
            var rateLimitWindow = GetWindow(key, now);
            if (rateLimitWindow is null)
            {
                rateLimitWindow = new RateLimitWindow(now.Add(window));
                _memoryCache.Set(key, rateLimitWindow, rateLimitWindow.Expiration);
            }

            if (rateLimitWindow.Used >= max)
            {
                return Task.FromResult(new RateLimitResult(false, 0, rateLimitWindow.Expiration));
            }

            rateLimitWindow.Used++;
            rateLimitWindow.UseIds.Add(useId);
            return Task.FromResult(new RateLimitResult(true, max - rateLimitWindow.Used, rateLimitWindow.Expiration));
        }
    }

    /// <inheritdoc />
    public Task<bool> RefundAsync(string key, string useId, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var now = _timeProvider.GetUtcNow();

        lock (_lock)
        {
            var rateLimitWindow = GetWindow(key, now);
            if (rateLimitWindow is null || !rateLimitWindow.UseIds.Remove(useId))
            {
                return Task.FromResult(false);
            }

            rateLimitWindow.Used--;
            return Task.FromResult(true);
        }
    }

    private RateLimitWindow? GetWindow(string key, DateTimeOffset now)
    {
        if (_memoryCache.TryGetValue(key, out RateLimitWindow? rateLimitWindow) && rateLimitWindow is not null && rateLimitWindow.Expiration > now)
        {
            return rateLimitWindow;
        }

        return null;
    }
}