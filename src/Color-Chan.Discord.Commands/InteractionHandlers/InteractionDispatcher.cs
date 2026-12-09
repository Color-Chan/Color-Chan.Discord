using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Color_Chan.Discord.Commands.Models;
using Color_Chan.Discord.Core.Common.Models.Interaction;
using Microsoft.Extensions.Logging;

namespace Color_Chan.Discord.Commands.InteractionHandlers;

/// <inheritdoc />
public class InteractionDispatcher : IInteractionDispatcher
{
    private readonly IEnumerable<IInteractionHandler> _handlers;
    private readonly ILogger<InteractionDispatcher> _logger;

    /// <summary>
    ///     Initializes a new instance of <see cref="InteractionDispatcher" />.
    /// </summary>
    /// <param name="handlers">The registered interaction handlers.</param>
    /// <param name="logger">The logger.</param>
    public InteractionDispatcher(IEnumerable<IInteractionHandler> handlers, ILogger<InteractionDispatcher> logger)
    {
        _handlers = handlers;
        _logger = logger;
    }

    /// <inheritdoc />
    public async Task<InternalInteractionResponse?> DispatchAsync(IDiscordInteraction interaction)
    {
        var handler = _handlers.FirstOrDefault(handler => handler.CanHandle(interaction));
        if (handler is null)
        {
            _logger.LogWarning("Interaction {Id} : No handler found for interaction type {Type}", interaction.Id, interaction.RequestType);
            return null;
        }

        return await handler.HandleInteractionAsync(interaction).ConfigureAwait(false);
    }
}
