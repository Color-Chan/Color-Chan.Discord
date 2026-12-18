#pragma warning disable 1998
using System.Collections.Generic;
using System.Threading.Tasks;
using Color_Chan.Discord.Commands.Attributes;
using Color_Chan.Discord.Commands.Attributes.ProvidedRequirements;
using Color_Chan.Discord.Commands.Modules;
using Color_Chan.Discord.Core.Common.API.DataModels;
using Color_Chan.Discord.Core.Common.API.DataModels.Application;
using Color_Chan.Discord.Core.Common.Models.Interaction;
using Color_Chan.Discord.Core.Results;
using ColorPicker.ModalModules;

namespace ColorPicker.Commands;

/// <summary>
///     The command module for all the 'color' sub commands.
/// </summary>
[RequireGuild]
[RequireUserPermission(DiscordPermission.ManageRoles)]
[RequireBotPermission(DiscordPermission.ManageRoles)]
[SlashCommandGroup("color", "A command group that contains all the 'color' sub commands.")]
public class ColorCommand : SlashCommandModule
{
    /// <summary>
    ///     Opens a modal with a color picker that changes the color of a role.
    /// </summary>
    /// <param name="roleId">The id of the role to recolor.</param>
    /// <example>
    ///     /color role @Red
    /// </example>
    [SlashCommand("role", "Pick a new color for a role.")]
    public async Task<Result<IDiscordInteractionResponse>> RecolorRoleAsync
    (
        [SlashCommandOption("role", "The role to recolor.", true, DiscordApplicationCommandOptionType.Role)]
        ulong roleId
    )
    {
        // The role option is resolved by Discord, so its current color is available without a REST call.
        var role = Context.Data.Resolved?.Roles?.GetValueOrDefault(roleId);
        if (role is null)
        {
            return FromSuccess("That role could not be found.", true);
        }

        return FromSuccess(RoleColorModal.Build(role));
    }
}
