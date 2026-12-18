using System;
using System.Threading.Tasks;
using Color_Chan.Discord.Commands.Configurations;
using Color_Chan.Discord.Commands.Extensions;
using Color_Chan.Discord.Commands.Models;
using Color_Chan.Discord.Commands.Models.Contexts;
using Color_Chan.Discord.Commands.Models.Info;
using Color_Chan.Discord.Commands.Services;
using Color_Chan.Discord.Core.Common.API.DataModels.Interaction;
using Color_Chan.Discord.Core.Common.Models.Interaction;
using Color_Chan.Discord.Core.Results;
using Color_Chan.Discord.Rest.Models.Interaction;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Color_Chan.Discord.Commands.InteractionHandlers;

/// <summary>
///     This handler is used to handle <see cref="DiscordInteractionRequestType.ModalSubmit" /> interactions.
/// </summary>
public class ModalSubmitRequestHandler(
    ILogger<ModalSubmitRequestHandler> logger,
    IOptions<ModalInteractionConfiguration> config,
    IModalService modalService,
    InteractionHandlerServices services
) : InteractionHandlerBase<IModalContext, IModalInfo>(services, config.Value, logger)
{
    /// <inheritdoc />
    public override bool CanHandle(IDiscordInteraction interaction)
    {
        return interaction.RequestType == DiscordInteractionRequestType.ModalSubmit;
    }

    /// <inheritdoc />
    protected override IModalContext CreateContext(IInteractionContext context)
    {
        return new ModalContext(context);
    }

    /// <inheritdoc />
    protected override Result<IModalInfo> ResolveTarget(IModalContext context)
    {
        if (context.Data.CustomId is null)
        {
            return Result<IModalInfo>.FromError(null, new ErrorResult($"Modal submit interaction {context.InteractionId} has no custom id"));
        }

        var customId = CustomIdParser.Parse(context.Data.CustomId, config.Value.CustomIdDataSeparator, context.Args);
        var modal = modalService.SearchModal(customId);
        if (modal is null)
        {
            return Result<IModalInfo>.FromError(null, new ErrorResult($"Failed to find the requested modal {context.Data.CustomId}"));
        }

        return Result<IModalInfo>.FromSuccess(modal);
    }

    /// <summary>
    ///     A modal that was not opened from a component has no message to update, so
    ///     <see cref="InteractionDeferMode.UpdateMessage" /> is skipped for it and the interaction is not deferred.
    /// </summary>
    /// <inheritdoc />
    protected override InteractionDeferSettings GetDeferSettings(IModalInfo target, IModalContext context)
    {
        if (target.Defer.Mode == InteractionDeferMode.UpdateMessage && context.Message is null)
        {
            Logger.LogWarning(
                "Interaction: {Id} : Modal {CustomId} defers with {Mode}, but it was not opened from a message. The interaction is not deferred",
                context.InteractionId,
                target.CustomId,
                target.Defer.Mode
            );
            return default;
        }

        return target.Defer;
    }

    /// <summary>
    ///     Executes the modal handler. A modal can not be answered with another modal, and a modal that was not opened
    ///     from a component has no message to update, so those responses are handled as a failure.
    /// </summary>
    /// <inheritdoc />
    protected override async Task<Result<IDiscordInteractionResponse>> ExecuteAsync(IModalInfo target, IModalContext context, IServiceProvider serviceProvider)
    {
        var result = await modalService.ExecuteModalInteractionAsync(target, context, serviceProvider).ConfigureAwait(false);
        if (!result.IsSuccessful || result.Entity is null)
        {
            return result;
        }

        if (result.Entity.Type == DiscordInteractionCallbackType.Modal)
        {
            return Result<IDiscordInteractionResponse>.FromError(default, new ErrorResult($"Modal {target.CustomId} returned a modal, but a modal submit can not be answered with another modal."));
        }

        if (context.Message is null && result.Entity.Type is DiscordInteractionCallbackType.UpdateMessage or DiscordInteractionCallbackType.DeferredUpdateMessage)
        {
            return Result<IDiscordInteractionResponse>.FromError(default, new ErrorResult($"Modal {target.CustomId} returned an update response, but it was not opened from a message."));
        }

        return result;
    }

    /// <summary>
    ///     A modal that was opened from a component may return no response: the interaction is then acknowledged
    ///     without changing the message. A modal opened from a slash command has no message to update, so returning no
    ///     response is handled as a failure. So is a modal deferred with <see cref="InteractionDeferMode.ChannelMessage" />,
    ///     since it already shows a loading message that needs a response.
    /// </summary>
    /// <inheritdoc />
    protected override InternalInteractionResponse OnEmptyResponse(bool acknowledged, InteractionDeferSettings defer, IDiscordInteraction interaction)
    {
        if (acknowledged)
        {
            if (defer.Mode == InteractionDeferMode.ChannelMessage)
            {
                return OnFailure(new ErrorResult($"Modal submit interaction {interaction.Id} was deferred with a channel message, but returned no response."), true, interaction);
            }

            // Deferred with an update: there is nothing left to send.
            return new InternalInteractionResponse(true, null);
        }

        if (interaction.Message is null)
        {
            return base.OnEmptyResponse(acknowledged, defer, interaction);
        }

        Logger.LogDebug("Interaction {Id} : Returning empty interaction response to discord", interaction.Id);
        return new InternalInteractionResponse(false, new DiscordInteractionResponse { Type = DiscordInteractionCallbackType.DeferredUpdateMessage });
    }
}