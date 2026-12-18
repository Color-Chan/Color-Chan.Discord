using System;
using System.ComponentModel;
using System.Linq;
using Color_Chan.Discord.Core.Common.API.DataModels;
using Color_Chan.Discord.Core.Common.Models;
using Color_Chan.Discord.Rest.Models;

namespace Color_Chan.Discord.Commands.MessageBuilders.Components;

/// <summary>
///     The <see cref="IComponentBuilder" /> for <see cref="DiscordComponentType.Section" />s.
/// </summary>
public class SectionComponentBuilder : BaseLayoutComponentBuilder<SectionComponentBuilder>, IComponentBuilder
{
    private IComponentBuilder? _accessory;

    /// <summary>
    ///     Builds the <see cref="IDiscordComponent" /> from the current state of the builder.
    /// </summary>
    /// <returns>
    ///     The build <see cref="IDiscordComponent" /> <see cref="DiscordComponentType.Section" /> component.
    /// </returns>
    /// <exception cref="InvalidOperationException">Thrown when the section has no sub-components.</exception>
    /// <exception cref="InvalidEnumArgumentException">
    ///     Thrown when the accessory is not a <see cref="DiscordComponentType.Button" />,
    ///     <see cref="DiscordComponentType.Thumbnail" /> or <see cref="DiscordComponentType.OverflowMenu" />.
    /// </exception>
    public override IDiscordComponent Build()
    {
        if (SubComponentBuilders.Count == 0)
        {
            throw new InvalidOperationException("Section components must have at least one sub-component.");
        }

        var accessory = _accessory?.Build();
        if (accessory is not null &&
            accessory.Type is not (DiscordComponentType.Button or DiscordComponentType.Thumbnail or DiscordComponentType.OverflowMenu))
        {
            throw new InvalidEnumArgumentException("Section accessories can only be a Button, Thumbnail, or OverflowMenu component.");
        }

        return new DiscordComponent
        {
            Id = Id,
            Type = DiscordComponentType.Section,
            Accessory = accessory,
            ChildComponents = SubComponentBuilders.Select(subComponentBuilder => subComponentBuilder.Build()).ToList()
        };
    }

    /// <inheritdoc />
    public override SectionComponentBuilder WithSubComponent(IComponentBuilder subComponentBuilder)
    {
        SubComponentBuilders.Add(subComponentBuilder);
        return this;
    }

    /// <summary>
    ///     Adds a component accessory to the section component.
    /// </summary>
    /// <param name="componentBuilder">The component builder to be added as an accessory.</param>
    /// <returns>
    ///     The updated <see cref="SectionComponentBuilder" />.
    /// </returns>
    /// <remarks>
    ///     Only valid for <see cref="DiscordComponentType.Section" />.
    /// </remarks>
    public SectionComponentBuilder WithAccessory(IComponentBuilder componentBuilder)
    {
        _accessory = componentBuilder;
        return this;
    }
}