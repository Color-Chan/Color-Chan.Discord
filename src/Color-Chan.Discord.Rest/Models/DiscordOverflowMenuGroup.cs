using System.Collections.Generic;
using System.Linq;
using Color_Chan.Discord.Core.Common.API.DataModels;
using Color_Chan.Discord.Core.Common.Models;

namespace Color_Chan.Discord.Rest.Models;

/// <inheritdoc cref="IDiscordOverflowMenuGroup" />
public record DiscordOverflowMenuGroup : IDiscordOverflowMenuGroup
{
    /// <summary>
    ///     Initializes a new <see cref="DiscordOverflowMenuGroup" />.
    /// </summary>
    public DiscordOverflowMenuGroup()
    {
    }

    /// <summary>
    ///     Initializes a new <see cref="DiscordOverflowMenuGroup" /> from its data model.
    /// </summary>
    /// <param name="data">The data needed to create the <see cref="DiscordOverflowMenuGroup" />.</param>
    public DiscordOverflowMenuGroup(DiscordOverflowMenuGroupData data)
    {
        Label = data.Label;
        // System.Text.Json writes an explicit null over the default, so guard against it on received data.
        Components = data.Components?.Select(componentData => new DiscordComponent(componentData)).Cast<IDiscordComponent>().ToList() ?? [];
    }

    /// <inheritdoc />
    public string? Label { get; init; }

    /// <inheritdoc />
    public IEnumerable<IDiscordComponent> Components { get; init; } = [];

    /// <inheritdoc />
    public DiscordOverflowMenuGroupData ToDataModel()
    {
        return new DiscordOverflowMenuGroupData
        {
            Label = Label,
            Components = Components.Select(component => component.ToDataModel()).ToList()
        };
    }
}