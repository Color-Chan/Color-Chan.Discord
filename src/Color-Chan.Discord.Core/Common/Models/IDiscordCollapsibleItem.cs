using System.Collections.Generic;
using Color_Chan.Discord.Core.Common.API.DataModels;

namespace Color_Chan.Discord.Core.Common.Models;

/// <summary>
///     Represents a discord Collapsible Item Structure API model. An item of a
///     <see cref="DiscordComponentType.Collapsible" /> that the user can expand and collapse.
///     Docs: https://docs.discord.com/developers/components/reference#collapsible-collapsible-item-structure
/// </summary>
public interface IDiscordCollapsibleItem
{
    /// <summary>
    ///     The plain text label of the item, 1 to 100 characters.
    /// </summary>
    string Label { get; init; }

    /// <summary>
    ///     The plain text description shown below the label, 1 to 100 characters.
    /// </summary>
    string? Description { get; init; }

    /// <summary>
    ///     Whether the item starts expanded. Defaults to false.
    /// </summary>
    bool? Expanded { get; init; }

    /// <summary>
    ///     The components shown when the item is expanded, at least 1.
    /// </summary>
    IEnumerable<IDiscordComponent> Components { get; init; }

    /// <summary>
    ///     Converts the model back to a discord data model so that it can be send to discord.
    /// </summary>
    /// <returns>
    ///     The converted <see cref="DiscordComponentItemData" />.
    /// </returns>
    DiscordComponentItemData ToDataModel();
}