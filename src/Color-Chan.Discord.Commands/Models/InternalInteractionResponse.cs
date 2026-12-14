using Color_Chan.Discord.Core.Common.API.DataModels.Interaction;
using Color_Chan.Discord.Core.Common.Models.Interaction;
using Color_Chan.Discord.Rest.Models.Interaction;

namespace Color_Chan.Discord.Commands.Models;

/// <summary>
///     An internal interaction response.
/// </summary>
public class InternalInteractionResponse
{
    /// <summary>
    ///     Initializes a new instance of <see cref="InternalInteractionResponse" />.
    /// </summary>
    /// <param name="acknowledged">Whether the interaction has already been acknowledged.</param>
    /// <param name="response">
    ///     The response to send, or null when the interaction was acknowledged and nothing else has to be sent.
    /// </param>
    internal InternalInteractionResponse(bool acknowledged, IDiscordInteractionResponse? response)
    {
        Acknowledged = acknowledged;
        Response = response;
    }

    /// <summary>
    ///     Whether or not the the interaction has been acknowledged.
    /// </summary>
    public bool Acknowledged { get; set; }

    /// <summary>
    ///     The response that will be returned to discord.
    /// </summary>
    public IDiscordInteractionResponse? Response { get; set; }

    /// <summary>
    ///     How the interaction was deferred before it was executed.
    /// </summary>
    public InteractionDeferSettings Defer { get; internal set; }

    /// <summary>
    ///     Get a ping response.
    /// </summary>
    /// <returns>
    ///     A <see cref="InternalInteractionResponse" /> containing a ping response.
    /// </returns>
    public static InternalInteractionResponse PingResponse()
    {
        return new InternalInteractionResponse(
            false,
            new DiscordInteractionResponse
            {
                Type = DiscordInteractionCallbackType.Pong,
                Data = null
            }
        );
    }
}