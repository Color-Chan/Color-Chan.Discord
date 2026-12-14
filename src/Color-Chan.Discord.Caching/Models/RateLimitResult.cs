using System;

namespace Color_Chan.Discord.Caching.Models;

/// <summary>
///     The result of trying to use a rate limit.
/// </summary>
/// <param name="IsAllowed">Whether a use was left, and has now been used.</param>
/// <param name="Remaining">The amount of uses that are left in the current window.</param>
/// <param name="Expiration">When the current window ends and the uses reset.</param>
public record RateLimitResult(bool IsAllowed, int Remaining, DateTimeOffset Expiration);