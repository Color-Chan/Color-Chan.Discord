using System;
using System.Threading;
using System.Threading.Tasks;
using Color_Chan.Discord.Caching.Services;
using Color_Chan.Discord.Commands.Models;
using Color_Chan.Discord.Commands.Models.Contexts;
using Color_Chan.Discord.Commands.Models.Results;
using Color_Chan.Discord.Core.Results;
using Microsoft.Extensions.DependencyInjection;

namespace Color_Chan.Discord.Commands.Attributes;

/// <summary>
///     A base for all the rate limit attributes.
/// </summary>
public abstract class BaseRateLimitAttribute : InteractionRequirementAttribute
{
    private readonly int _max;
    private readonly int _resetAfterSeconds;

    /// <summary>
    ///     Initializes a new instance of <see cref="BaseRateLimitAttribute" />.
    /// </summary>
    /// <param name="max">The max amount of time the command could be used during the time period.</param>
    /// <param name="resetAfterSeconds">The timeframe in which the command can be used a certain amount of times.</param>
    protected BaseRateLimitAttribute(int max, int resetAfterSeconds)
    {
        _max = max;
        _resetAfterSeconds = resetAfterSeconds;
    }

    /// <summary>
    ///     Whether a use of the rate limit is given back when the interaction request fails.
    /// </summary>
    /// <remarks>
    ///     <para>
    ///         Defaults to <see langword="false" />: failed interaction requests count toward the rate limit, which
    ///         keeps long-running or expensive interactions limited even when they fail.
    ///     </para>
    ///     <para>
    ///         An interaction request fails when the interaction method returns an unsuccessful result, throws an
    ///         exception, or when another requirement that runs after this one is not met or throws an exception.
    ///     </para>
    /// </remarks>
    public bool RefundOnFailure { get; set; }

    /// <summary>
    ///     Check whether or not a rate limit has been hit.
    /// </summary>
    /// <param name="context">The <see cref="IInteractionContext" /> of the current request.</param>
    /// <param name="services">The service.</param>
    /// <param name="uniqueId">A unique ID that will be used to store the rate limit objects.</param>
    /// <param name="cancellationToken">The <see cref="CancellationToken" /> to cancel the check.</param>
    /// <returns>
    ///     A <see cref="Result" /> containing if the rate limit was successfully passed or not.
    /// </returns>
    /// <exception cref="NullReferenceException">When the <see cref="RateLimitInfo" /> is not found after creating it.</exception>
    protected async Task<Result> CheckRateLimitAsync(IInteractionContext context, IServiceProvider services, ulong uniqueId, CancellationToken cancellationToken = default)
    {
        var cacheService = services.GetRequiredService<ICacheService>();

        var key = GetCacheKey(context, uniqueId);
        var rateLimitResult = await cacheService.GetValueAsync<RateLimitInfo>(key).ConfigureAwait(false);

        if (!rateLimitResult.IsSuccessful)
        {
            var absoluteExpiration = DateTimeOffset.UtcNow.AddSeconds(_resetAfterSeconds);

            await cacheService.CacheValueAsync(
                    key,
                    new RateLimitInfo
                    {
                        Expiration = absoluteExpiration,
                        Remaining = _max - 1
                    },
                    null,
                    absoluteExpiration
                )
                .ConfigureAwait(false);
            return Result.FromSuccess();
        }

        var rateLimit = rateLimitResult.Entity;
        if (rateLimit is null)
        {
            throw new NullReferenceException();
        }

        if (rateLimit.Remaining > 0)
        {
            rateLimit.Remaining--;

            await cacheService.CacheValueAsync(key, rateLimit, null, rateLimit.Expiration).ConfigureAwait(false);
            return Result.FromSuccess();
        }

        return Result.FromError(new BaseRateLimitErrorResult($"User {context.User.Id.ToString()} has hit an interaction rate limit!", _max, rateLimit.Expiration));
    }

    /// <summary>
    ///     Gives back a use of the rate limit when <see cref="RefundOnFailure" /> is enabled.
    /// </summary>
    /// <remarks>
    ///     The expiration of the rate limit is not changed, and the remaining uses never go above the max.
    /// </remarks>
    /// <param name="context">The <see cref="IInteractionContext" /> of the current request.</param>
    /// <param name="services">The service.</param>
    /// <param name="uniqueId">The same unique ID that was given to <see cref="CheckRateLimitAsync" />.</param>
    /// <param name="cancellationToken">The <see cref="CancellationToken" /> to cancel the refund.</param>
    /// <returns>
    ///     A <see cref="Task" /> that completes when the use has been given back.
    /// </returns>
    protected async Task RefundRateLimitAsync(IInteractionContext context, IServiceProvider services, ulong uniqueId, CancellationToken cancellationToken = default)
    {
        if (!RefundOnFailure)
        {
            return;
        }

        var cacheService = services.GetRequiredService<ICacheService>();

        var key = GetCacheKey(context, uniqueId);
        var rateLimitResult = await cacheService.GetValueAsync<RateLimitInfo>(key).ConfigureAwait(false);
        if (!rateLimitResult.IsSuccessful || rateLimitResult.Entity is null)
        {
            // The rate limit has already expired.
            return;
        }

        var rateLimit = rateLimitResult.Entity;
        rateLimit.Remaining = Math.Min(rateLimit.Remaining + 1, _max);

        await cacheService.CacheValueAsync(key, rateLimit, null, rateLimit.Expiration).ConfigureAwait(false);
    }

    private string GetCacheKey(IInteractionContext context, ulong uniqueId)
    {
        return $"ratelimit:{_max.ToString()}:{_resetAfterSeconds.ToString()}:{context.Data.Id.ToString()}:{context.MethodName}:{uniqueId.ToString()}";
    }
}