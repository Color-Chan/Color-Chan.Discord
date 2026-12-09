using System;
using System.Threading.Tasks;
using Color_Chan.Discord.Commands.Configurations;
using Color_Chan.Discord.Commands.Models.Contexts;
using Color_Chan.Discord.Core.Common.Models.Interaction;

namespace Color_Chan.Discord.Commands.InteractionHandlers;

/// <summary>
///     Creates the <see cref="IInteractionContext" /> for an incoming interaction.
/// </summary>
public interface IInteractionContextFactory
{
    /// <summary>
    ///     Creates the <see cref="IInteractionContext" /> for <paramref name="interaction" />.
    /// </summary>
    /// <param name="interaction">The incoming interaction.</param>
    /// <param name="configuration">Says whether the guild and the channel should be loaded over REST.</param>
    /// <returns>The <see cref="IInteractionContext" /> of the interaction.</returns>
    /// <exception cref="ArgumentNullException">Thrown when the interaction has no data.</exception>
    /// <exception cref="NullReferenceException">Thrown when the interaction has no user.</exception>
    Task<IInteractionContext> CreateAsync(IDiscordInteraction interaction, InteractionHandlerConfiguration configuration);
}
