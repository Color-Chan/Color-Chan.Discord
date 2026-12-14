using System;
using System.Linq;
using System.Threading.Tasks;
using Color_Chan.Discord.Commands.Configurations;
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
///     This handler is used to handle <see cref="DiscordInteractionRequestType.MessageComponent"/> interactions.
/// </summary>
public class MessageComponentRequestHandler(
    ILogger<MessageComponentRequestHandler> logger,
    IOptions<ComponentInteractionConfiguration> config,
    IComponentService componentService,
    InteractionHandlerServices services
) : InteractionHandlerBase<IComponentContext, IComponentInfo>(services, config.Value, logger)
{
    /// <inheritdoc />
    public override bool CanHandle(IDiscordInteraction interaction)
    {
        return interaction.RequestType == DiscordInteractionRequestType.MessageComponent;
    }

    /// <inheritdoc />
    protected override IComponentContext CreateContext(IInteractionContext context)
    {
        return new ComponentContext(context);
    }

    /// <inheritdoc />
    protected override Result<IComponentInfo> ResolveTarget(IComponentContext context)
    {
        var customId = ParseCustomId(context);
        var component = componentService.SearchComponent(customId);
        if (component is null)
        {
            return Result<IComponentInfo>.FromError(null, new ErrorResult($"Failed to find the requested interaction component {context.Data.CustomId}"));
        }

        return Result<IComponentInfo>.FromSuccess(component);
    }

    /// <inheritdoc />
    protected override InteractionDeferSettings GetDeferSettings(IComponentInfo target)
    {
        return target.Defer;
    }

    /// <inheritdoc />
    protected override Task<Result<IDiscordInteractionResponse>> ExecuteAsync(IComponentInfo target, IComponentContext context, IServiceProvider serviceProvider)
    {
        return componentService.ExecuteComponentInteractionAsync(target, context, serviceProvider);
    }

    /// <summary>
    ///     A component may return no response: the interaction is then acknowledged without changing the message.
    ///     A component deferred with <see cref="InteractionDeferMode.ChannelMessage" /> already shows a loading message
    ///     that needs a response, so returning no response is handled as a failure.
    /// </summary>
    /// <inheritdoc />
    protected override InternalInteractionResponse OnEmptyResponse(bool acknowledged, InteractionDeferSettings defer, IDiscordInteraction interaction)
    {
        if (acknowledged)
        {
            // The loading message of a channel message defer can only be resolved by a response.
            if (defer.Mode == InteractionDeferMode.ChannelMessage)
            {
                return OnFailure(new ErrorResult($"Component interaction {interaction.Id} was deferred with a channel message, but returned no response."), true, interaction);
            }

            // Deferred with an update: there is nothing left to send.
            return new InternalInteractionResponse(true, null);
        }

        Logger.LogDebug("Interaction {Id} : Returning empty interaction response to discord", interaction.Id);
        return new InternalInteractionResponse(false, new DiscordInteractionResponse { Type = DiscordInteractionCallbackType.DeferredUpdateMessage });
    }

    /// <summary>
    ///     Splits the arguments off the custom id and adds them to <see cref="IComponentContext.Args" />.
    /// </summary>
    /// <returns>The custom id without its arguments.</returns>
    private string ParseCustomId(IComponentContext context)
    {
        var customId = context.Data.CustomId!;
        if (!customId.Contains(config.Value.CustomIdDataSeparator))
        {
            return customId;
        }

        Logger.LogDebug("Interaction: {Id} : Parsing custom id arguments", context.InteractionId);
        var customIdData = customId.Split(config.Value.CustomIdDataSeparator);
        context.Args.AddRange(customIdData.Skip(1));

        return customIdData[0];
    }
}