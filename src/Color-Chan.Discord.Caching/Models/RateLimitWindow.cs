using System;
using System.Collections.Generic;

namespace Color_Chan.Discord.Caching.Models;

/// <summary>
///     One window of a rate limit in the <see cref="Services.Implementations.LocalRateLimitStore" />.
/// </summary>
/// <param name="expiration">When the window ends.</param>
internal sealed class RateLimitWindow(DateTimeOffset expiration)
{
    /// <summary>
    ///     When the window ends.
    /// </summary>
    public DateTimeOffset Expiration { get; } = expiration;

    /// <summary>
    ///     The amount of uses in this window.
    /// </summary>
    public int Used { get; set; }

    /// <summary>
    ///     The IDs of the uses that can still be given back.
    /// </summary>
    public HashSet<string> UseIds { get; } = [];
}