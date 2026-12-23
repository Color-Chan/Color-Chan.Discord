using System.Collections.Generic;
using Color_Chan.Discord.Core.Common.API.DataModels;
using Color_Chan.Discord.Core.Common.API.DataModels.Application;
using Color_Chan.Discord.Core.Common.API.DataModels.Interaction;

namespace Color_Chan.Discord.Core.Common.Models.Application;

/// <summary>
///     Represents a discord Application Command Structure API model.
///     Docs:
///     https://docs.discord.com/developers/interactions/application-commands#application-command-object-application-command-structure
/// </summary>
public interface IDiscordApplicationCommand
{
    /// <summary>
    ///     Unique id of the command.
    /// </summary>
    ulong Id { get; init; }

    /// <summary>
    ///     Unique id of the parent application.
    /// </summary>
    ulong ApplicationId { get; init; }

    /// <summary>
    ///     Guild id of the command, if not global.
    /// </summary>
    ulong? GuildId { get; init; }

    /// <summary>
    ///     1-32 lowercase character name matching ^[\w-]{1,32}$.
    /// </summary>
    string Name { get; init; }

    /// <summary>
    ///     1-100 character description.
    /// </summary>
    string Description { get; init; }

    /// <summary>
    ///     the parameters for the command.
    /// </summary>
    IEnumerable<IDiscordApplicationCommandOption>? Options { get; init; }

    /// <summary>
    ///     The permissions a member needs to use the command, unless a guild configured something else.
    ///     Null when everyone can use it, <see cref="DiscordPermission.None" /> when only administrators can.
    /// </summary>
    /// <remarks>
    ///     Discord doesn't check this in DMs, set the <see cref="Contexts" /> to only allow the command in guilds.
    /// </remarks>
    DiscordPermission? DefaultMemberPermissions { get; init; }

    /// <summary>
    ///     Where the command can be used. Only for global commands.
    /// </summary>
    IReadOnlyList<DiscordInteractionContextType>? Contexts { get; init; }

    /// <summary>
    ///     The installation types the command is available for. Only for global commands.
    /// </summary>
    IReadOnlyList<DiscordApplicationIntegrationType>? IntegrationTypes { get; init; }

    /// <summary>
    ///     Whether the command is age-restricted.
    /// </summary>
    bool? IsNsfw { get; init; }
}