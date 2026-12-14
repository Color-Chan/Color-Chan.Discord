using System;
using System.Threading;
using System.Threading.Tasks;
using Color_Chan.Discord.Caching.Models;

namespace Color_Chan.Discord.Caching.Services;

/// <summary>
///     Counts the uses of rate limits. Every operation is atomic, also when the store is shared by several instances.
/// </summary>
public interface IRateLimitStore
{
    /// <summary>
    ///     Uses one use of a rate limit, if one is left.
    /// </summary>
    /// <remarks>
    ///     A new window starts with the first use after the previous window has ended.
    /// </remarks>
    /// <param name="key">The key of the rate limit.</param>
    /// <param name="useId">
    ///     A unique ID for this use, for example the ID of the interaction. It is needed to give the use back with
    ///     <see cref="RefundAsync" />.
    /// </param>
    /// <param name="max">The max amount of uses in one window.</param>
    /// <param name="window">How long a window lasts.</param>
    /// <param name="cancellationToken">The <see cref="CancellationToken" /> to cancel the operation.</param>
    /// <returns>
    ///     A <see cref="RateLimitResult" /> that says whether the use was allowed.
    /// </returns>
    Task<RateLimitResult> TryUseAsync(string key, string useId, int max, TimeSpan window, CancellationToken cancellationToken = default);

    /// <summary>
    ///     Gives back a use that was made with <see cref="TryUseAsync" />.
    /// </summary>
    /// <remarks>
    ///     Nothing happens when the window of the use has ended, or when the use was already given back.
    /// </remarks>
    /// <param name="key">The key of the rate limit.</param>
    /// <param name="useId">The same unique ID that was given to <see cref="TryUseAsync" />.</param>
    /// <param name="cancellationToken">The <see cref="CancellationToken" /> to cancel the operation.</param>
    /// <returns>
    ///     <see langword="true" /> if the use was given back, otherwise <see langword="false" />.
    /// </returns>
    Task<bool> RefundAsync(string key, string useId, CancellationToken cancellationToken = default);
}