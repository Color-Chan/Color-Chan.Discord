namespace Color_Chan.Discord.Core.Common.API.DataModels;

/// <summary>
///     The style of a <see cref="DiscordComponentType.MenuActionItem" />.
///     Docs: https://docs.discord.com/developers/components/reference#menu-action-item-menu-action-item-styles
/// </summary>
public enum DiscordMenuActionItemStyle
{
    /// <summary>
    ///     A standard action.
    /// </summary>
    /// <remarks>
    ///     Requires 'custom_id'.
    /// </remarks>
    Default = 1,

    /// <summary>
    ///     An action with irreversible consequences.
    /// </summary>
    /// <remarks>
    ///     Requires 'custom_id'.
    /// </remarks>
    Danger = 2,

    /// <summary>
    ///     Navigates to a URL. Link items do not send an interaction.
    /// </summary>
    /// <remarks>
    ///     Requires 'url'.
    /// </remarks>
    Link = 3
}