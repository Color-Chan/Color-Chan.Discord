using System;
using System.Linq;
using Color_Chan.Discord.Core.Common.API.DataModels;
using Color_Chan.Discord.Core.Common.Models;
using Color_Chan.Discord.Rest.Models;

namespace Color_Chan.Discord.Commands.MessageBuilders.Components;

/// <summary>
///     The <see cref="IComponentBuilder" /> for <see cref="DiscordComponentType.ActionRow" />s.
/// </summary>
public class ActionRowComponentBuilder : BaseLayoutComponentBuilder<ActionRowComponentBuilder>, IComponentBuilder
{
    private const int MaxSelectComponentCount = 1;
    private const int MaxButtonComponents = 5;

    /// <summary>
    ///     Builds the <see cref="IDiscordComponent" /> from the current state of the builder.
    /// </summary>
    /// <returns>
    ///     The build <see cref="IDiscordComponent" /> <see cref="DiscordComponentType.ActionRow" /> component.
    /// </returns>
    /// <remarks>
    ///     An action row holds up to 5 buttons and overflow menus combined, or a single select menu.
    /// </remarks>
    /// <exception cref="ArgumentOutOfRangeException">
    ///     Thrown when a select menu is combined with other components, or when there are more than 5 buttons and
    ///     overflow menus.
    /// </exception>
    /// <exception cref="ArgumentException">
    ///     Thrown when a component that can not be placed in an action row is added, such as a menu action item or a
    ///     text display, or when components that can not be mixed are combined.
    /// </exception>
    public override IDiscordComponent Build()
    {
        var subComponents = SubComponentBuilders.Select(subComponentBuilder => subComponentBuilder.Build()).ToList();
        var invalidComponent = subComponents.FirstOrDefault(subComponent => !IsAllowedInActionRow(subComponent.Type));
        if (invalidComponent is not null)
        {
            throw new ArgumentException(
                $"An action row can only contain buttons, overflow menus, select menus or text inputs, not a {invalidComponent.Type} component",
                nameof(SubComponentBuilders)
            );
        }

        if (subComponents.Count > MaxSelectComponentCount && subComponents.Any(subComponent => IsSelect(subComponent.Type)))
        {
            throw new ArgumentOutOfRangeException(nameof(SubComponentBuilders), $"An action row can not have more than {MaxSelectComponentCount} select components");
        }

        if (subComponents.Count > MaxButtonComponents && subComponents.Any(subComponent => IsButtonLike(subComponent.Type)))
        {
            throw new ArgumentOutOfRangeException(nameof(SubComponentBuilders), $"An action row can not have more than {MaxButtonComponents} buttons and overflow menus combined");
        }

        // Buttons and overflow menus can be mixed, every other component type has to be alone in the action row.
        var types = subComponents
            .Select(subComponent => IsButtonLike(subComponent.Type) ? DiscordComponentType.Button : subComponent.Type)
            .Distinct()
            .Count();
        if (types > 1)
        {
            throw new ArgumentException("An action row can only mix buttons and overflow menus, other components can not be combined with a different type of component", nameof(SubComponentBuilders));
        }

        return new DiscordComponent
        {
            Id = Id,
            Type = DiscordComponentType.ActionRow,
            ChildComponents = subComponents
        };
    }

    /// <inheritdoc />
    public override ActionRowComponentBuilder WithSubComponent(IComponentBuilder subComponentBuilder)
    {
        SubComponentBuilders.Add(subComponentBuilder);
        return this;
    }

    private static bool IsAllowedInActionRow(DiscordComponentType type)
    {
        // Text inputs in action rows are deprecated in favour of labels, but Discord still accepts them in modals.
        return IsButtonLike(type) || IsSelect(type) || type is DiscordComponentType.TextInput;
    }

    private static bool IsSelect(DiscordComponentType type)
    {
        return type is DiscordComponentType.StringSelect
            or DiscordComponentType.UserSelect
            or DiscordComponentType.RoleSelect
            or DiscordComponentType.MentionableSelect
            or DiscordComponentType.ChannelSelect;
    }

    private static bool IsButtonLike(DiscordComponentType type)
    {
        return type is DiscordComponentType.Button or DiscordComponentType.OverflowMenu;
    }
}