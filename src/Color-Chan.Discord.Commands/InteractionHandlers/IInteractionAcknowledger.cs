using System.Threading.Tasks;
using Color_Chan.Discord.Core.Common.API.DataModels.Interaction;
using Color_Chan.Discord.Core.Common.Models.Interaction;

namespace Color_Chan.Discord.Commands.InteractionHandlers;

/// <summary>
///     Acknowledges (defers) an interaction, so the response can be sent later.
/// </summary>
public interface IInteractionAcknowledger
{
    /// <summary>
    ///     Acknowledges <paramref name="interaction" /> with a deferred <paramref name="callbackType" />.
    /// </summary>
    /// <param name="interaction">The interaction to acknowledge.</param>
    /// <param name="callbackType">The deferred callback type to send.</param>
    /// <returns>True if the interaction was acknowledged, false otherwise.</returns>
    Task<bool> AcknowledgeAsync(IDiscordInteraction interaction, DiscordInteractionCallbackType callbackType);
}
