using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Color_Chan.Discord.Commands.Configurations;
using Color_Chan.Discord.Commands.Extensions;
using Color_Chan.Discord.Commands.Models.Contexts;
using Color_Chan.Discord.Commands.Models.Info;
using Color_Chan.Discord.Commands.Services;
using Color_Chan.Discord.Commands.Services.Implementations;
using Color_Chan.Discord.Core.Common.API.DataModels.Interaction;
using Color_Chan.Discord.Core.Common.Models.Interaction;
using Color_Chan.Discord.Core.Results;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Color_Chan.Discord.Commands.InteractionHandlers;

/// <summary>
///     This handler is used to handle <see cref="DiscordInteractionRequestType.ApplicationCommand"/> interactions.
/// </summary>
public class ApplicationCommandRequestHandler(
    ILogger<ApplicationCommandRequestHandler> logger,
    IOptions<SlashCommandConfiguration> config,
    ISlashCommandService slashCommandService,
    InteractionHandlerServices services
) : InteractionHandlerBase<ISlashCommandContext, ApplicationCommandRequestHandler.Invocation>(services, config.Value, logger)
{
    /// <inheritdoc />
    public override bool CanHandle(IDiscordInteraction interaction)
    {
        return interaction.RequestType == DiscordInteractionRequestType.ApplicationCommand;
    }

    /// <inheritdoc />
    protected override ISlashCommandContext CreateContext(IInteractionContext context)
    {
        return new SlashCommandContext(context);
    }

    /// <inheritdoc />
    protected override Result<Invocation> ResolveTarget(ISlashCommandContext context)
    {
        var path = SlashCommandPathResolver.Resolve(context.Data);
        context.SlashCommandName = path.Names;

        var command = slashCommandService.FindCommand(path.Names);
        if (command is null)
        {
            return Result<Invocation>.FromError(null, new ErrorResult($"Failed to find the requested interaction command {string.Join(" ", path.Names)}"));
        }

        return Result<Invocation>.FromSuccess(new Invocation(command, path.Options));
    }

    /// <inheritdoc />
    protected override DiscordInteractionCallbackType? GetDeferCallbackType(Invocation target)
    {
        return target.Command.Defer.ToDeferCallbackType();
    }

    /// <inheritdoc />
    protected override Task<Result<IDiscordInteractionResponse>> ExecuteAsync(Invocation target, ISlashCommandContext context, IServiceProvider serviceProvider)
    {
        return slashCommandService.ExecuteSlashCommandAsync(target.Command, context, target.Options, serviceProvider);
    }

    /// <summary>
    ///     The slash command to execute and the options the user supplied to it.
    /// </summary>
    /// <param name="Command">The slash command to execute.</param>
    /// <param name="Options">The options the user supplied.</param>
    public sealed record Invocation(SlashCommandTarget Command, IReadOnlyList<IDiscordInteractionOption>? Options);
}