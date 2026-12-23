using Color_Chan.Discord.Controllers;

namespace Color_Chan.Discord.Configurations;

/// <summary>
///     Holds the configurations for interactions.
/// </summary>
public class InteractionsConfiguration
{
    /// <summary>
    ///     Whether or not the <see cref="DiscordInteractionController" /> should verify the incoming interactions.
    ///     This could be used to test interaction locally. It should never be turned off when the API is public.
    /// </summary>
    public bool VerifyInteractions { get; set; } = true;

    /// <summary>
    ///     The maximum size of an interaction request in bytes. Larger requests are rejected with a 413 response. Defaults
    ///     to 1 MiB.
    /// </summary>
    /// <remarks>
    ///     The body has to be read before its signature can be verified, so this limits how much memory a request that
    ///     does not come from Discord can use. A lower limit of the web server itself still applies.
    /// </remarks>
    public long MaxRequestBodySize { get; set; } = 1024 * 1024;
}