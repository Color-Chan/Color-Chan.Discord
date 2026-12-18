using System;
using System.Collections.Generic;
using System.Linq;
using Color_Chan.Discord.Core.Common.API.DataModels;
using Color_Chan.Discord.Core.Common.Models;

namespace Color_Chan.Discord.Rest.Models;

/// <inheritdoc cref="IDiscordCollapsibleItem" />
public record DiscordCollapsibleItem : IDiscordCollapsibleItem
{
    /// <summary>
    ///     Initializes a new <see cref="DiscordCollapsibleItem" />.
    /// </summary>
    public DiscordCollapsibleItem()
    {
    }

    /// <summary>
    ///     Initializes a new <see cref="DiscordCollapsibleItem" /> from its data model.
    /// </summary>
    /// <param name="data">The data needed to create the <see cref="DiscordCollapsibleItem" />.</param>
    /// <exception cref="ArgumentException">Thrown when the data model has no label.</exception>
    public DiscordCollapsibleItem(DiscordComponentItemData data)
    {
        Label = data.Label ?? throw new ArgumentException("A collapsible item must have a label.", nameof(data));
        Description = data.Description;
        Expanded = data.Expanded;
        Components = data.Components?.Select(componentData => new DiscordComponent(componentData)).Cast<IDiscordComponent>().ToList() ?? [];
    }

    /// <inheritdoc />
    public string Label { get; init; } = string.Empty;

    /// <inheritdoc />
    public string? Description { get; init; }

    /// <inheritdoc />
    public bool? Expanded { get; init; }

    /// <inheritdoc />
    public IEnumerable<IDiscordComponent> Components { get; init; } = [];

    /// <inheritdoc />
    public DiscordComponentItemData ToDataModel()
    {
        return new DiscordComponentItemData
        {
            Label = Label,
            Description = Description,
            Expanded = Expanded,
            Components = Components.Select(component => component.ToDataModel()).ToList()
        };
    }
}