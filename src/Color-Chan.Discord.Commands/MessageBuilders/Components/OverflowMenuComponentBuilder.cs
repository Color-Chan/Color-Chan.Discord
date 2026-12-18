using System;
using System.Collections.Generic;
using System.Linq;
using Color_Chan.Discord.Core.Common.API.DataModels;
using Color_Chan.Discord.Core.Common.Models;
using Color_Chan.Discord.Rest.Models;

namespace Color_Chan.Discord.Commands.MessageBuilders.Components;

/// <summary>
///     The <see cref="IComponentBuilder" /> for <see cref="DiscordComponentType.OverflowMenu" />s.
/// </summary>
/// <remarks>
///     An overflow menu is shown as a button that opens a menu of menu action items, which can be grouped. It can only
///     be used in messages with the components v2 flag, inside an <see cref="ActionRowComponentBuilder" /> (together
///     with buttons and other overflow menus) or as the accessory of a <see cref="SectionComponentBuilder" />.
/// </remarks>
public class OverflowMenuComponentBuilder : BaseComponentBuilder<OverflowMenuComponentBuilder>, IComponentBuilder
{
    internal const int MaxGroupCount = 8;
    internal const int MaxTotalItemCount = 8;

    private readonly List<OverflowMenuGroupBuilder> _groupBuilders = [];

    /// <summary>
    ///     Adds a group of menu action items to the overflow menu.
    /// </summary>
    /// <param name="groupBuilder">The builder of the group.</param>
    /// <returns>
    ///     The updated <see cref="OverflowMenuComponentBuilder" />.
    /// </returns>
    /// <exception cref="ArgumentNullException">Thrown when the group builder is null.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the overflow menu already has 8 groups.</exception>
    public OverflowMenuComponentBuilder WithGroup(OverflowMenuGroupBuilder groupBuilder)
    {
        ArgumentNullException.ThrowIfNull(groupBuilder);
        if (_groupBuilders.Count >= MaxGroupCount)
        {
            throw new ArgumentOutOfRangeException(nameof(groupBuilder), $"An overflow menu can not have more than {MaxGroupCount} groups.");
        }

        _groupBuilders.Add(groupBuilder);
        return this;
    }

    /// <inheritdoc />
    /// <exception cref="ArgumentException">
    ///     Thrown when the overflow menu has no groups, when a group is invalid, or when the groups have more than 8 items
    ///     combined.
    /// </exception>
    public IDiscordComponent Build()
    {
        if (_groupBuilders.Count == 0)
        {
            throw new ArgumentException("An overflow menu must have at least one group.");
        }

        var groups = _groupBuilders.Select(groupBuilder => groupBuilder.Build()).ToList();
        if (groups.Sum(group => group.Components.Count()) > MaxTotalItemCount)
        {
            throw new ArgumentException($"An overflow menu can not have more than {MaxTotalItemCount} items across all groups.");
        }

        return new DiscordComponent
        {
            Id = Id,
            Type = DiscordComponentType.OverflowMenu,
            Groups = groups
        };
    }
}