using System;
using System.Collections.Generic;
using System.Reflection;
using System.Threading.Tasks;
using Color_Chan.Discord.Commands.Attributes;
using Color_Chan.Discord.Commands.Models.Contexts;
using Color_Chan.Discord.Commands.Models.Info;
using Color_Chan.Discord.Core.Common.Models.Interaction;
using Color_Chan.Discord.Core.Results;

namespace Color_Chan.Discord.Commands.Services;

/// <summary>
///     Holds all methods to setup, find and execute slash commands.
/// </summary>
public interface ISlashCommandService
{
    /// <summary>
    ///     Add all interaction commands in <see cref="Assembly" />s to the <see cref="ISlashCommandService" />.
    /// </summary>
    /// <param name="assemblies">The <see cref="Assembly" />s where the commands are located.</param>
    /// <seealso cref="Result" />
    /// <seealso cref="SlashCommandAttribute" />
    Task AddInteractionCommandsAsync(params Assembly[] assemblies);

    /// <summary>
    ///     Finds an executable slash command by its full name.
    /// </summary>
    /// <param name="names">
    ///     The command name, followed by the sub command name, or by the sub command group and sub command names.
    /// </param>
    /// <returns>
    ///     The <see cref="SlashCommandTarget" /> to execute, or null when no executable command has that name.
    ///     Command groups and sub command groups are not executable.
    /// </returns>
    SlashCommandTarget? FindCommand(IReadOnlyList<string> names);

    /// <summary>
    ///     Executes a slash command with its dependencies.
    /// </summary>
    /// <param name="target">The command that will be executed.</param>
    /// <param name="context">The current <see cref="ISlashCommandContext" /> that will be passed to the command module.</param>
    /// <param name="suppliedOptions">The options supplied by the user.</param>
    /// <param name="serviceProvider">
    ///     The <see cref="IServiceProvider" /> containing the necessary dependencies for the module of the command.
    /// </param>
    /// <returns>
    ///     The <see cref="Result" /> containing the result of the command execution.
    /// </returns>
    Task<Result<IDiscordInteractionResponse>> ExecuteSlashCommandAsync(
        SlashCommandTarget target,
        ISlashCommandContext context,
        IReadOnlyList<IDiscordInteractionOption>? suppliedOptions = null,
        IServiceProvider? serviceProvider = null
    );
}
