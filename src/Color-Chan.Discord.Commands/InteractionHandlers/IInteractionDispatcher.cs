using System.Threading.Tasks;
using Color_Chan.Discord.Commands.Models;
using Color_Chan.Discord.Core.Common.Models.Interaction;

namespace Color_Chan.Discord.Commands.InteractionHandlers;

/// <summary>
///     Sends an incoming interaction to the <see cref="IInteractionHandler" /> that can handle it.
/// </summary>
public interface IInteractionDispatcher
{
    /// <summary>
    ///     Handles <paramref name="interaction" /> with the first <see cref="IInteractionHandler" /> that can handle it.
    /// </summary>
    /// <param name="interaction">The incoming interaction.</param>
    /// <returns>The response of the handler, or null when no handler can handle the interaction.</returns>
    Task<InternalInteractionResponse?> DispatchAsync(IDiscordInteraction interaction);
}
