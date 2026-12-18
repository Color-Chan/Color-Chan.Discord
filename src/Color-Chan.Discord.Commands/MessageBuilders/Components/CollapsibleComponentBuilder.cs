using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using Color_Chan.Discord.Core.Common.API.DataModels;
using Color_Chan.Discord.Core.Common.Models;
using Color_Chan.Discord.Rest.Models;

namespace Color_Chan.Discord.Commands.MessageBuilders.Components;

/// <summary>
///     The <see cref="IComponentBuilder" /> for <see cref="DiscordComponentType.Collapsible" />s.
/// </summary>
/// <remarks>
///     A collapsible groups components into items that the user can expand and collapse. Expanding or collapsing an
///     item does not send an interaction. It can only be used in messages with the
///     <see cref="Core.Common.API.DataModels.Message.DiscordMessageFlags.IsComponentV2" /> flag, at the top level of
///     the message or inside a <see cref="ContainerComponentBuilder" />. It can not be used inside another collapsible.
/// </remarks>
public class CollapsibleComponentBuilder : BaseComponentBuilder<CollapsibleComponentBuilder>, IComponentBuilder
{
    internal const int MinItemCount = 1;
    internal const int MaxItemCount = 10;

    private readonly List<CollapsibleItemBuilder> _itemBuilders = [];

    /// <summary>
    ///     Adds an item to the collapsible.
    /// </summary>
    /// <param name="itemBuilder">The builder of the item.</param>
    /// <returns>
    ///     The updated <see cref="CollapsibleComponentBuilder" />.
    /// </returns>
    /// <exception cref="ArgumentNullException">Thrown when the item builder is null.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the collapsible already has 10 items.</exception>
    public CollapsibleComponentBuilder WithItem(CollapsibleItemBuilder itemBuilder)
    {
        ArgumentNullException.ThrowIfNull(itemBuilder);
        if (_itemBuilders.Count >= MaxItemCount)
        {
            throw new ArgumentOutOfRangeException(nameof(itemBuilder), $"A collapsible can not have more than {MaxItemCount} items.");
        }

        _itemBuilders.Add(itemBuilder);
        return this;
    }

    /// <inheritdoc />
    /// <exception cref="InvalidOperationException">Thrown when the collapsible or one of its items has no components.</exception>
    /// <exception cref="ArgumentException">Thrown when the label of one of the items is not set.</exception>
    /// <exception cref="InvalidEnumArgumentException">Thrown when an item contains a component type that is not allowed.</exception>
    public IDiscordComponent Build()
    {
        if (_itemBuilders.Count < MinItemCount)
        {
            throw new InvalidOperationException($"Collapsible components must have at least {MinItemCount} item.");
        }

        return new DiscordComponent
        {
            Id = Id,
            Type = DiscordComponentType.Collapsible,
            CollapsibleItems = _itemBuilders.Select(itemBuilder => itemBuilder.Build()).ToList()
        };
    }
}
