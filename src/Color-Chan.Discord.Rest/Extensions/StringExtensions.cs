using System.Linq;

namespace Color_Chan.Discord.Rest.Extensions;

internal static class StringExtensions
{
    internal static string? GetMayorParameter(this string endpoint)
    {
        var splitEndpoint = endpoint.ToLowerInvariant().Split('/');
        if (splitEndpoint.FirstOrDefault() is not ("channels" or "guilds" or "webhooks"))
        {
            return null;
        }

        var mayorParam = splitEndpoint.GetValue(1) as string;

        // todo: Check if the the webhook_token  mayor param exist.

        // We can assume that the mayor param at pos 1 is always a ulong, since the webhook_token mayor param never occurs there. 
        return ulong.TryParse(mayorParam, out _) ? mayorParam : null;
    }

    /// <summary>
    ///     Replaces the interaction or webhook token in an endpoint, so the endpoint can be logged.
    /// </summary>
    /// <param name="endpoint">The endpoint or path that can contain a token.</param>
    /// <returns>
    ///     The endpoint without the token.
    /// </returns>
    internal static string RedactInteractionToken(this string endpoint)
    {
        // The token always comes after the ID: webhooks/{id}/{token} and interactions/{id}/{token}.
        var segments = endpoint.Split('/');
        for (var i = 0; i < segments.Length - 2; i++)
        {
            if (segments[i] is "webhooks" or "interactions" && ulong.TryParse(segments[i + 1], out _))
            {
                segments[i + 2] = "REDACTED";
            }
        }

        return string.Join('/', segments);
    }
}