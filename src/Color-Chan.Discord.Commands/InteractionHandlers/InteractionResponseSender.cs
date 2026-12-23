using System.Text.Json;
using System.Threading.Tasks;
using Color_Chan.Discord.Commands.Models;
using Color_Chan.Discord.Core;
using Color_Chan.Discord.Core.Common.API.DataModels.Interaction;
using Color_Chan.Discord.Core.Common.API.DataModels.Message;
using Color_Chan.Discord.Core.Common.API.Params.Webhook;
using Color_Chan.Discord.Core.Common.API.Rest;
using Color_Chan.Discord.Core.Common.Models.Interaction;
using Color_Chan.Discord.Core.Results;
using Color_Chan.Discord.Rest.Results;
using Microsoft.Extensions.Logging;

namespace Color_Chan.Discord.Commands.InteractionHandlers;

/// <inheritdoc />
public class InteractionResponseSender : IInteractionResponseSender
{
    private readonly DiscordTokens _discordTokens;
    private readonly ILogger<InteractionResponseSender> _logger;
    private readonly IDiscordRestApplication _restApplication;

    /// <summary>
    ///     Initializes a new instance of <see cref="InteractionResponseSender" />.
    /// </summary>
    /// <param name="restApplication">The REST class for application API calls.</param>
    /// <param name="discordTokens">The bot tokens and IDs.</param>
    /// <param name="logger">The logger.</param>
    public InteractionResponseSender(IDiscordRestApplication restApplication, DiscordTokens discordTokens, ILogger<InteractionResponseSender> logger)
    {
        _restApplication = restApplication;
        _discordTokens = discordTokens;
        _logger = logger;
    }

    /// <inheritdoc />
    public async Task<Result<DiscordInteractionResponseData?>> SendAsync(IDiscordInteraction interaction, InternalInteractionResponse response)
    {
        if (response.Response is null)
        {
            if (response.Acknowledged)
            {
                _logger.LogDebug("Interaction {Id} : Acknowledged without a response, nothing left to send", interaction.Id);
                return Result<DiscordInteractionResponseData?>.FromSuccess(null);
            }

            return Error($"Interaction {interaction.Id} was not acknowledged and has no response.");
        }

        if (!response.Acknowledged)
        {
            _logger.LogDebug("Interaction {Id} : Returning interaction response to discord", interaction.Id);
            return Result<DiscordInteractionResponseData?>.FromSuccess(response.Response.ToDataModel());
        }

        // Modals and autocomplete results are only valid as the first response, they can not be sent by editing.
        if (response.Response.Type is DiscordInteractionCallbackType.Modal or DiscordInteractionCallbackType.ApplicationCommandAutocompleteResult)
        {
            return Error($"A {response.Response.Type} response can not be sent for interaction {interaction.Id}, since it was already acknowledged.");
        }

        // Without data there is nothing to edit the original response with, an empty edit would be rejected by Discord.
        if (response.Response.Data is null)
        {
            _logger.LogDebug("Interaction {Id} : Acknowledged response has no data, nothing left to send", interaction.Id);
            return Result<DiscordInteractionResponseData?>.FromSuccess(null);
        }

        WarnWhenEphemeralFlagIsIgnored(interaction, response);

        return await EditOriginalResponseAsync(interaction, response.Response).ConfigureAwait(false);
    }

    /// <summary>
    ///     Logs a warning when the response asks to be ephemeral, while the interaction was deferred publicly.
    ///     Discord decides whether a message is ephemeral when it is deferred, so the response will be public.
    /// </summary>
    /// <param name="interaction">The interaction.</param>
    /// <param name="response">The response that edits the deferred message.</param>
    private void WarnWhenEphemeralFlagIsIgnored(IDiscordInteraction interaction, InternalInteractionResponse response)
    {
        var flags = response.Response?.Data?.Flags;
        if (response.Defer.Mode != InteractionDeferMode.ChannelMessage || response.Defer.Ephemeral)
        {
            return;
        }

        if (flags is null || !flags.Value.HasFlag(DiscordMessageFlags.Ephemeral))
        {
            return;
        }

        _logger.LogWarning(
            "Interaction {Id} : The response is ephemeral, but the interaction was deferred publicly so the response will be public. Set Ephemeral on the attribute to defer it ephemerally",
            interaction.Id
        );
    }

    private async Task<Result<DiscordInteractionResponseData?>> EditOriginalResponseAsync(IDiscordInteraction interaction, IDiscordInteractionResponse response)
    {
        var responseData = response.Data?.ToDataModel();
        var editResponse = new DiscordEditWebhookMessage
        {
            Components = responseData?.Components,
            AllowedMentions = responseData?.AllowedMentions,
            Flags = responseData?.Flags
        };

        // Null would clear the content and embeds of the original response.
        if (responseData?.Content is not null)
        {
            editResponse.Content = responseData.Content;
        }

        if (responseData?.Embeds is not null)
        {
            editResponse.Embeds = new(responseData.Embeds);
        }

        _logger.LogDebug("Interaction {Id} : Editing original interaction response", interaction.Id);
        var editResult = await _restApplication.EditOriginalInteractionResponseAsync(_discordTokens.ApplicationId, interaction.Token, editResponse).ConfigureAwait(false);
        if (editResult.IsSuccessful)
        {
            return Result<DiscordInteractionResponseData?>.FromSuccess(null);
        }

        if (editResult.ErrorResult is DiscordHttpErrorResult httpErrorResult)
        {
            _logger.LogWarning(
                "Interaction {Id} : Failed to edit interaction response, reason: {Message}, details: {Details}",
                interaction.Id,
                httpErrorResult.ErrorMessage,
                JsonSerializer.Serialize(httpErrorResult.ErrorData)
            );
        }
        else
        {
            _logger.LogWarning("Interaction {Id} : Failed to edit interaction response, reason: {Message}", interaction.Id, editResult.ErrorResult?.ErrorMessage);
        }

        return Result<DiscordInteractionResponseData?>.FromError(null, editResult.ErrorResult);
    }

    private Result<DiscordInteractionResponseData?> Error(string message)
    {
        _logger.LogWarning("{Message}", message);
        return Result<DiscordInteractionResponseData?>.FromError(null, new ErrorResult(message));
    }
}