using System.Threading.Tasks;
using Color_Chan.Discord.Core.Common.API.DataModels.Interaction;
using Color_Chan.Discord.Core.Common.API.Rest;
using Color_Chan.Discord.Core.Common.Models.Interaction;
using Microsoft.Extensions.Logging;

namespace Color_Chan.Discord.Commands.InteractionHandlers;

/// <inheritdoc />
public class InteractionAcknowledger : IInteractionAcknowledger
{
    private readonly ILogger<InteractionAcknowledger> _logger;
    private readonly IDiscordRestApplication _restApplication;

    /// <summary>
    ///     Initializes a new instance of <see cref="InteractionAcknowledger" />.
    /// </summary>
    /// <param name="restApplication">The REST class for application API calls.</param>
    /// <param name="logger">The logger.</param>
    public InteractionAcknowledger(IDiscordRestApplication restApplication, ILogger<InteractionAcknowledger> logger)
    {
        _restApplication = restApplication;
        _logger = logger;
    }

    /// <inheritdoc />
    public async Task<bool> AcknowledgeAsync(IDiscordInteraction interaction, DiscordInteractionCallbackType callbackType)
    {
        var acknowledgeResponse = new DiscordInteractionResponseData
        {
            Type = callbackType
        };

        var acknowledgeResult = await _restApplication.CreateInteractionResponseAsync(interaction.Id, interaction.Token, acknowledgeResponse).ConfigureAwait(false);
        if (!acknowledgeResult.IsSuccessful)
        {
            _logger.LogWarning("Interaction: {Id} : Failed to acknowledge interaction, reason: {Message}", interaction.Id, acknowledgeResult.ErrorResult?.ErrorMessage);
            return false;
        }

        _logger.LogDebug("Interaction: {Id} : Acknowledged interaction", interaction.Id);
        return true;
    }
}
