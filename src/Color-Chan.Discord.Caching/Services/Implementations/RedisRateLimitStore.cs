using System;
using System.Threading;
using System.Threading.Tasks;
using Color_Chan.Discord.Caching.Models;
using Microsoft.Extensions.Caching.StackExchangeRedis;
using Microsoft.Extensions.Options;
using StackExchange.Redis;

namespace Color_Chan.Discord.Caching.Services.Implementations;

/// <summary>
///     A <see cref="IRateLimitStore" /> that keeps the rate limits in Redis, using Lua scripts so every operation is
///     atomic across all instances.
/// </summary>
public sealed class RedisRateLimitStore : IRateLimitStore, IAsyncDisposable
{
    private const string UseScript = """
                                     local max = tonumber(ARGV[2])
                                     local used = tonumber(redis.call('HGET', KEYS[1], 'used') or '0')
                                     if used >= max then
                                         return {0, 0, redis.call('PTTL', KEYS[1])}
                                     end
                                     used = redis.call('HINCRBY', KEYS[1], 'used', 1)
                                     redis.call('HSET', KEYS[1], 'use:' .. ARGV[1], 1)
                                     if redis.call('PTTL', KEYS[1]) < 0 then
                                         redis.call('PEXPIRE', KEYS[1], ARGV[3])
                                     end
                                     return {1, max - used, redis.call('PTTL', KEYS[1])}
                                     """;

    private const string RefundScript = """
                                        if redis.call('HDEL', KEYS[1], 'use:' .. ARGV[1]) == 1 then
                                            redis.call('HINCRBY', KEYS[1], 'used', -1)
                                            return 1
                                        end
                                        return 0
                                        """;

    private readonly SemaphoreSlim _connectLock = new(1, 1);
    private readonly RedisCacheOptions _options;
    private IConnectionMultiplexer? _connection;
    private bool _ownsConnection;

    /// <summary>
    ///     Initializes a new instance of <see cref="RedisRateLimitStore" />.
    /// </summary>
    /// <param name="options">The <see cref="RedisCacheOptions" /> that are also used by the Redis cache.</param>
    public RedisRateLimitStore(IOptions<RedisCacheOptions> options)
    {
        _options = options.Value;
    }

    /// <inheritdoc />
    public async ValueTask DisposeAsync()
    {
        if (_ownsConnection && _connection is not null)
        {
            await _connection.DisposeAsync().ConfigureAwait(false);
        }

        _connectLock.Dispose();
    }

    /// <inheritdoc />
    public async Task<RateLimitUse> TryUseAsync(string key, string useId, int max, TimeSpan window, CancellationToken cancellationToken = default)
    {
        var database = await GetDatabaseAsync(cancellationToken).ConfigureAwait(false);
        var result = await database.ScriptEvaluateAsync(
                UseScript,
                [GetRedisKey(key)],
                [useId, max, (long)window.TotalMilliseconds]
            )
            .WaitAsync(cancellationToken)
            .ConfigureAwait(false);

        var values = (RedisResult[])result!;
        var timeToLive = Math.Max((long)values[2], 0);
        return new RateLimitUse((long)values[0] == 1, (int)values[1], DateTimeOffset.UtcNow.AddMilliseconds(timeToLive));
    }

    /// <inheritdoc />
    public async Task<bool> RefundAsync(string key, string useId, CancellationToken cancellationToken = default)
    {
        var database = await GetDatabaseAsync(cancellationToken).ConfigureAwait(false);
        var result = await database.ScriptEvaluateAsync(RefundScript, [GetRedisKey(key)], [useId])
            .WaitAsync(cancellationToken)
            .ConfigureAwait(false);

        return (long)result == 1;
    }

    private RedisKey GetRedisKey(string key)
    {
        return $"{_options.InstanceName}{key}";
    }

    private async Task<IDatabase> GetDatabaseAsync(CancellationToken cancellationToken)
    {
        if (_connection is not null)
        {
            return _connection.GetDatabase();
        }

        await _connectLock.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            if (_connection is null)
            {
                _connection = await ConnectAsync().ConfigureAwait(false);
            }

            return _connection.GetDatabase();
        }
        finally
        {
            _connectLock.Release();
        }
    }

    private async Task<IConnectionMultiplexer> ConnectAsync()
    {
        if (_options.ConnectionMultiplexerFactory is not null)
        {
            return await _options.ConnectionMultiplexerFactory().ConfigureAwait(false);
        }

        var configuration = _options.ConfigurationOptions ?? ConfigurationOptions.Parse(_options.Configuration ?? throw new InvalidOperationException("No Redis configuration was given."));

        _ownsConnection = true;
        return await ConnectionMultiplexer.ConnectAsync(configuration).ConfigureAwait(false);
    }
}