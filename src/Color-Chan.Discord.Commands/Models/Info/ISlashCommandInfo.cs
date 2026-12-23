using System.Collections.Generic;
using System.Reflection;
using Color_Chan.Discord.Commands.Attributes;
using Color_Chan.Discord.Core.Common.API.DataModels;
using Color_Chan.Discord.Core.Common.API.DataModels.Application;
using Color_Chan.Discord.Core.Common.API.DataModels.Interaction;

namespace Color_Chan.Discord.Commands.Models.Info;

/// <summary>
///     Contains all the information about a slash command.
/// </summary>
public interface ISlashCommandInfo
{
    /// <summary>
    ///     The name of the command.
    /// </summary>
    string CommandName { get; set; }

    /// <summary>
    ///     The description of the command.
    /// </summary>
    string Description { get; set; }

    /// <summary>
    ///     The permissions a member needs to use the command, unless a guild configured something else.
    ///     Null when everyone can use it, <see cref="DiscordPermission.None" /> when only administrators can.
    /// </summary>
    /// <remarks>
    ///     Discord doesn't check this in DMs, set the <see cref="Contexts" /> to only allow the command in guilds.
    /// </remarks>
    DiscordPermission? DefaultMemberPermissions { get; set; }

    /// <summary>
    ///     Where the command can be used, or null to let discord decide. Ignored for guild commands.
    /// </summary>
    IReadOnlyList<DiscordInteractionContextType>? Contexts { get; set; }

    /// <summary>
    ///     The installation types the command is available for, or null to use the ones of the application.
    ///     Ignored for guild commands.
    /// </summary>
    IReadOnlyList<DiscordApplicationIntegrationType>? IntegrationTypes { get; set; }

    /// <summary>
    ///     Whether the command is age-restricted.
    /// </summary>
    bool IsNsfw { get; set; }

    /// <summary>
    ///     The <see cref="MethodInfo" /> containing the method of the command.
    /// </summary>
    /// <remarks>
    ///     null when the command is a command group.
    /// </remarks>
    MethodInfo? CommandMethod { get; set; }

    /// <summary>
    ///     The command module containing the <see cref="CommandMethod" />.
    /// </summary>
    TypeInfo ParentModule { get; set; }

    /// <summary>
    ///     How the command is deferred before it is executed.
    /// </summary>
    InteractionDeferSettings Defer { get; }

    /// <summary>
    ///     A <see cref="IEnumerable{T}" /> of <see cref="SlashCommandGuildAttribute" /> containing the IDs of the guilds that
    ///     will get access to this slash command.
    /// </summary>
    IEnumerable<SlashCommandGuildAttribute>? Guilds { get; set; }

    /// <summary>
    ///     A <see cref="IEnumerable{T}" /> of <see cref="InteractionRequirementAttribute" />s containing all the requirements
    ///     to execute the command.
    /// </summary>
    IEnumerable<InteractionRequirementAttribute>? Requirements { get; set; }

    /// <summary>
    ///     The options for the slash command.
    /// </summary>
    List<ISlashCommandOptionInfo>? CommandOptions { get; set; }
}