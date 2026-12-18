using System.Collections.Generic;
using Color_Chan.Discord.Core.Common.API.DataModels;

namespace Color_Chan.Discord.Core.Common.Models;

/// <summary>
///     Represents a discord Overflow Menu Group Structure API model. A group of
///     <see cref="DiscordComponentType.MenuActionItem" />s in a <see cref="DiscordComponentType.OverflowMenu" />.
///     Docs: https://docs.discord.com/developers/components/reference#overflow-menu-overflow-menu-group-structure
/// </summary>
public interface IDiscordOverflowMenuGroup
{
    /// <summary>
    ///     The header text shown above the group, 1 to 80 characters.
    /// </summary>
    string? Label { get; init; }

    /// <summary>
    ///     The menu action items in the group, 1 to 8.
    /// </summary>
    IEnumerable<IDiscordComponent> Components { get; init; }

    /// <summary>
    ///     Converts the model back to a discord data model so that it can be send to discord.
    /// </summary>
    /// <returns>
    ///     The converted <see cref="DiscordOverflowMenuGroupData" />.
    /// </returns>
    DiscordOverflowMenuGroupData ToDataModel();
}