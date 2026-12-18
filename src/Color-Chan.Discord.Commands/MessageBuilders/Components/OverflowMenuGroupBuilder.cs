using System;
using System.Collections.Generic;
using System.Linq;
using Color_Chan.Discord.Core.Common.API.DataModels;
using Color_Chan.Discord.Core.Common.Models;
using Color_Chan.Discord.Rest.Models;

namespace Color_Chan.Discord.Commands.MessageBuilders.Components;

/// <summary>
///     Builds a group of <see cref="DiscordComponentType.MenuActionItem" />s for an
///     <see cref="OverflowMenuComponentBuilder" />.
/// </summary>
public class OverflowMenuGroupBuilder
{
    internal const int MaxLabelLength = 80;
    internal const int MaxItemCount = 8;

    private readonly List<IComponentBuilder> _itemBuilders = [];
    private string? _label;

    /// <summary>
    ///     Sets the header text shown above the group.
    /// </summary>
    /// <param name="label">The label, 1-80 characters.</param>
    /// <returns>
    ///     The updated <see cref="OverflowMenuGroupBuilder" />.
    /// </returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the label is empty or longer than 80 characters.</exception>
    public OverflowMenuGroupBuilder WithLabel(string label)
    {
        if (string.IsNullOrEmpty(label) || label.Length > MaxLabelLength)
        {
            throw new ArgumentOutOfRangeException(nameof(label), $"{nameof(label)} must be 1-{MaxLabelLength} characters.");
        }

        _label = label;
        return this;
    }

    /// <summary>
    ///     Adds a menu action item to the group.
    /// </summary>
    /// <param name="itemBuilder">
    ///     The builder of the item. It must build a <see cref="DiscordComponentType.MenuActionItem" /> component.
    /// </param>
    /// <returns>
    ///     The updated <see cref="OverflowMenuGroupBuilder" />.
    /// </returns>
    /// <exception cref="ArgumentNullException">Thrown when the item builder is null.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the group already has 8 items.</exception>
    public OverflowMenuGroupBuilder WithItem(IComponentBuilder itemBuilder)
    {
        ArgumentNullException.ThrowIfNull(itemBuilder);
        if (_itemBuilders.Count >= MaxItemCount)
        {
            throw new ArgumentOutOfRangeException(nameof(itemBuilder), $"An overflow menu group can not have more than {MaxItemCount} items.");
        }

        _itemBuilders.Add(itemBuilder);
        return this;
    }

    /// <summary>
    ///     Builds the overflow menu group.
    /// </summary>
    /// <returns>
    ///     The built <see cref="IDiscordOverflowMenuGroup" />.
    /// </returns>
    /// <exception cref="ArgumentException">
    ///     Thrown when the group has no items, or when an item is not a <see cref="DiscordComponentType.MenuActionItem" />.
    /// </exception>
    public IDiscordOverflowMenuGroup Build()
    {
        if (_itemBuilders.Count == 0)
        {
            throw new ArgumentException("An overflow menu group must have at least one item.");
        }

        var items = _itemBuilders.Select(itemBuilder => itemBuilder.Build()).ToList();
        if (items.Any(item => item.Type != DiscordComponentType.MenuActionItem))
        {
            throw new ArgumentException("An overflow menu group can only contain menu action items.");
        }

        return new DiscordOverflowMenuGroup
        {
            Label = _label,
            Components = items
        };
    }
}