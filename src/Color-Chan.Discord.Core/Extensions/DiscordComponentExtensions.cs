using System;
using System.Collections.Generic;
using Color_Chan.Discord.Core.Common.Models;

namespace Color_Chan.Discord.Core.Extensions;

/// <summary>
///     Contains all the extensions methods for <see cref="IDiscordComponent" />.
/// </summary>
public static class DiscordComponentExtensions
{
    /// <summary>
    ///     Searches a component tree for the component with the given custom id.
    /// </summary>
    /// <remarks>
    ///     The search goes through the child of a label (<see cref="IDiscordComponent.Component" />) and the children of
    ///     layout components such as action rows (<see cref="IDiscordComponent.ChildComponents" />). This makes it usable
    ///     on the submitted components of a modal, including modals that still use the deprecated action rows.
    /// </remarks>
    /// <param name="components">The components to search through.</param>
    /// <param name="customId">The custom id of the component.</param>
    /// <returns>
    ///     The first component with the given <paramref name="customId" />, or null when no component has it.
    /// </returns>
    public static IDiscordComponent? FindByCustomId(this IEnumerable<IDiscordComponent>? components, string customId)
    {
        ArgumentNullException.ThrowIfNull(customId);
        if (components is null)
        {
            return null;
        }

        foreach (var component in components)
        {
            var match = FindByCustomId(component, customId);
            if (match is not null)
            {
                return match;
            }
        }

        return null;
    }

    private static IDiscordComponent? FindByCustomId(IDiscordComponent component, string customId)
    {
        if (component.CustomId == customId)
        {
            return component;
        }

        if (component.Component is not null)
        {
            var match = FindByCustomId(component.Component, customId);
            if (match is not null)
            {
                return match;
            }
        }

        return component.ChildComponents.FindByCustomId(customId);
    }
}