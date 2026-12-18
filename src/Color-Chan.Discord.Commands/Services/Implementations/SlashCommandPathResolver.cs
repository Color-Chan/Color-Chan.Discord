using System;
using System.Collections.Generic;
using System.Linq;
using Color_Chan.Discord.Core.Common.API.DataModels.Application;
using Color_Chan.Discord.Core.Common.Models.Interaction;

namespace Color_Chan.Discord.Commands.Services.Implementations;

/// <summary>
///     The full name of the invoked slash command and the options the user supplied to it.
/// </summary>
/// <param name="Names">The command name, then the sub command group and/or sub command names (1 to 3 names).</param>
/// <param name="Options">The options the user supplied to the invoked (sub) command.</param>
internal sealed record SlashCommandPath(IReadOnlyList<string> Names, IReadOnlyList<IDiscordInteractionOption>? Options);

/// <summary>
///     Resolves which (sub) command an application command interaction invoked.
/// </summary>
internal static class SlashCommandPathResolver
{
    /// <summary>
    ///     Resolves the <see cref="SlashCommandPath" /> of an application command interaction.
    /// </summary>
    /// <param name="data">The data of the interaction.</param>
    /// <returns>The <see cref="SlashCommandPath" /> of the invoked (sub) command.</returns>
    /// <exception cref="NullReferenceException">Thrown when a sub command group has no options.</exception>
    public static SlashCommandPath Resolve(IDiscordInteractionRequest data)
    {
        // Discord sends at most one sub command (group) option, and only as the first option.
        var first = data.Options?.FirstOrDefault();

        switch (first?.Type)
        {
            case DiscordApplicationCommandOptionType.SubCommand:
                return new SlashCommandPath([data.Name, first.Name], first.SubOptions?.ToList());

            case DiscordApplicationCommandOptionType.SubCommandGroup:
            {
                if (first.SubOptions is null)
                {
                    throw new NullReferenceException("A sub command group needs to have options");
                }

                var subCommand = first.SubOptions.FirstOrDefault(x => x.Type == DiscordApplicationCommandOptionType.SubCommand);
                return subCommand is null
                    ? new SlashCommandPath([data.Name, first.Name], null)
                    : new SlashCommandPath([data.Name, first.Name, subCommand.Name], subCommand.SubOptions?.ToList());
            }

            default:
                // A top-level command, with or without options.
                return new SlashCommandPath([data.Name], data.Options?.ToList());
        }
    }
}