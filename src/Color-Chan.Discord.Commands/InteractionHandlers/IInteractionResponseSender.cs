using System.Threading.Tasks;
using Color_Chan.Discord.Commands.Models;
using Color_Chan.Discord.Core.Common.API.DataModels.Interaction;
using Color_Chan.Discord.Core.Common.Models.Interaction;
using Color_Chan.Discord.Core.Results;

namespace Color_Chan.Discord.Commands.InteractionHandlers;

/// <summary>
///     Delivers the response of an interaction handler to Discord.
/// </summary>
public interface IInteractionResponseSender
{
    /// <summary>
    ///     Delivers <paramref name="response" /> for <paramref name="interaction" />.
    ///     A response to an interaction that was not acknowledged is returned, to be sent as the HTTP response body.
    ///     A response to an acknowledged interaction is sent by editing the original response.
    /// </summary>
    /// <param name="interaction">The interaction.</param>
    /// <param name="response">The response of the interaction handler.</param>
    /// <returns>
    ///     The body to return to Discord, null when the response was already delivered, or an error result.
    /// </returns>
    Task<Result<DiscordInteractionResponseData?>> SendAsync(IDiscordInteraction interaction, InternalInteractionResponse response);
}
