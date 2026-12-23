using System.Collections.Generic;
using Color_Chan.Discord.Commands.Configurations;
using Color_Chan.Discord.Core.Common.API.DataModels;
using Color_Chan.Discord.Core.Common.API.DataModels.Interaction;
using Color_Chan.Discord.Core.Common.Models;
using Color_Chan.Discord.Core.Common.Models.Entitlement;
using Color_Chan.Discord.Core.Common.Models.Guild;
using Color_Chan.Discord.Core.Common.Models.Interaction;
using Color_Chan.Discord.Core.Common.Models.Message;

namespace Color_Chan.Discord.Commands.Models.Contexts;

/// <summary>
///     The context for an interaction command.
/// </summary>
public interface IInteractionContext
{
    /// <summary>
    ///     The guild user that has made the interaction request.
    /// </summary>
    /// <remarks>
    ///     Null when the interaction was used in DMs.
    /// </remarks>
    IDiscordGuildMember? Member { get; init; }

    /// <summary>
    ///     The user that has made the interaction request.
    /// </summary>
    IDiscordUser User { get; init; }

    /// <summary>
    ///     The interaction command that the user has requested. Including the request data.
    /// </summary>
    IDiscordInteractionRequest Data { get; init; }

    /// <summary>
    ///     The message of the interaction request.
    /// </summary>
    IDiscordMessage? Message { get; init; }

    /// <summary>
    ///     The Guild id of the current guild.
    /// </summary>
    /// <remarks>
    ///     Null when the interaction was used in DMs.
    /// </remarks>
    ulong? GuildId { get; set; }

    /// <summary>
    ///     The Channel id of the current Channel.
    /// </summary>
    /// <remarks>
    ///     This will be the user the id when the interaction was used in DMs.
    /// </remarks>
    ulong ChannelId { get; set; }

    /// <summary>
    ///     Id of the application this interaction is for.
    /// </summary>
    ulong ApplicationId { get; init; }

    /// <summary>
    ///     The token of the interaction.
    /// </summary>
    string Token { get; init; }

    /// <summary>
    ///     The interaction id.
    /// </summary>
    ulong InteractionId { get; init; }

    /// <summary>
    ///     The method name of the method that will handle the interaction request.
    /// </summary>
    /// <remarks>
    ///     Used to create a unique string for rate limiting.
    /// </remarks>
    string? MethodName { get; set; }

    /// <summary>
    ///     The guild the interaction was used in.
    /// </summary>
    /// <remarks>
    ///     Always null when <see cref="InteractionHandlerConfiguration.EnableAutoGetGuild" /> is disabled.
    /// </remarks>
    IDiscordGuild? Guild { get; init; }

    /// <summary>
    ///     The channel interaction was used in.
    /// </summary>
    /// <remarks>
    ///     Always null when <see cref="InteractionHandlerConfiguration.EnableAutoGetChannel" /> is disabled.
    /// </remarks>
    IDiscordChannel? Channel { get; init; }

    /// <summary>
    ///     Permissions the app or bot has within the channel the interaction was sent from.
    /// </summary>
    DiscordPermission? Permissions { get; init; }

    /// <summary>
    ///     The entitlements attached to the interaction.
    /// </summary>
    IEnumerable<IDiscordEntitlement> Entitlements { get; init; }

    /// <summary>
    ///     Where the interaction was triggered from. Null when discord didn't send it.
    /// </summary>
    DiscordInteractionContextType? ContextType { get; init; }

    /// <summary>
    ///     The guild and/or user that installed the application for this interaction. Null when discord didn't send it.
    /// </summary>
    IDiscordAuthorizingIntegrationOwners? AuthorizingIntegrationOwners { get; init; }

    /// <summary>
    ///     The language of the user that triggered the interaction, for example "en-US".
    ///     Docs: https://docs.discord.com/developers/reference#locales
    /// </summary>
    string? Locale { get; init; }

    /// <summary>
    ///     The preferred language of the guild the interaction was used in. Null when the interaction was used in DMs.
    /// </summary>
    string? GuildLocale { get; init; }
}