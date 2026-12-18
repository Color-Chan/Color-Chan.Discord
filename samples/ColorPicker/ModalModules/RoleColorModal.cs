using System.Drawing;
using System.Threading.Tasks;
using Color_Chan.Discord.Commands.Attributes;
using Color_Chan.Discord.Commands.Attributes.ProvidedRequirements;
using Color_Chan.Discord.Commands.MessageBuilders;
using Color_Chan.Discord.Commands.MessageBuilders.Components;
using Color_Chan.Discord.Commands.Modules;
using Color_Chan.Discord.Core.Common.API.DataModels;
using Color_Chan.Discord.Core.Common.API.DataModels.Guild;
using Color_Chan.Discord.Core.Common.API.Params.Guild;
using Color_Chan.Discord.Core.Common.API.Rest;
using Color_Chan.Discord.Core.Common.Models.Guild;
using Color_Chan.Discord.Core.Common.Models.Interaction;
using Color_Chan.Discord.Core.Results;

namespace ColorPicker.ModalModules;

/// <summary>
///     The modal module that handles the submitted role color modals.
/// </summary>
/// <remarks>
///     The requirements are checked again on submit, because a modal submit is a separate interaction.
/// </remarks>
[RequireGuild]
[RequireUserPermission(DiscordPermission.ManageRoles)]
[RequireBotPermission(DiscordPermission.ManageRoles)]
public class RoleColorModal : ModalInteractionModule
{
    /// <summary>
    ///     The custom id of the role color modal. The id of the role is added to it as an argument.
    /// </summary>
    public const string RoleColorModalId = "role_color";

    private const string ColorPickerId = "color";

    private readonly IDiscordRestGuild _restGuild;

    /// <summary>
    ///     Initializes a new instance of <see cref="RoleColorModal" />.
    /// </summary>
    /// <param name="restGuild">The <see cref="IDiscordRestGuild" /> used to update the role.</param>
    public RoleColorModal(IDiscordRestGuild restGuild)
    {
        _restGuild = restGuild;
    }

    /// <summary>
    ///     Builds the role color modal, with the current color of the role pre-selected.
    /// </summary>
    /// <param name="role">The role to recolor.</param>
    /// <returns>The response that opens the modal.</returns>
    public static IDiscordInteractionResponse Build(IDiscordGuildRole role)
    {
        var colorPicker = new ColorPickerComponentBuilder()
            .WithCustomId(ColorPickerId)
            .WithDefaultColor(role.Colors.Primary)
            .Build();

        var label = new LabelComponentBuilder()
            .WithLabel("New color")
            .WithDescription($"Current color: {ToHex(role.Colors.Primary)}")
            .WithComponent(colorPicker)
            .Build();

        return new ModalBuilder()
            .WithCustomId($"{RoleColorModalId};{role.Id}")
            .WithTitle("Change role color")
            .WithComponent(label)
            .Build();
    }

    /// <summary>
    ///     Handles the submitted modal by changing the color of the role.
    /// </summary>
    [Modal(RoleColorModalId)]
    public async Task<Result<IDiscordInteractionResponse>> RecolorAsync()
    {
        // The color picker is required, so Discord always sends a color.
        var color = Context.GetColorPickerValue(ColorPickerId);
        if (color is null || Context.Args.Count != 1 || !ulong.TryParse(Context.Args[0], out var roleId))
        {
            return FromSuccess("The submitted modal was not valid.", true);
        }

        var modifyRole = new DiscordModifyGuildRole
        {
            Colors = new DiscordGuildRoleColorsData { Primary = color.Value }
        };
        var auditLog = $"User: {Context.Member?.User?.Username} picked a new role color";
        var result = await _restGuild.ModifyGuildRoleAsync(Context.GuildId!.Value, roleId, modifyRole, auditLog).ConfigureAwait(false);
        if (!result.IsSuccessful)
        {
            return FromSuccess("Failed to change the role color. Is the role above the bot's highest role?", true);
        }

        var embed = new DiscordEmbedBuilder()
            .WithTitle("Role color changed")
            .WithDescription($"<@&{roleId}> is now {ToHex(color.Value)}.")
            .WithColor(color.Value)
            .WithTimeStamp()
            .Build();

        return FromSuccess(embed);
    }

    private static string ToHex(Color color)
    {
        return $"#{color.ToArgb() & 0xFFFFFF:X6}";
    }
}
