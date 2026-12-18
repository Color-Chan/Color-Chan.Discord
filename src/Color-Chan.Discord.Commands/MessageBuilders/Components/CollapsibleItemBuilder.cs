using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using Color_Chan.Discord.Core.Common.API.DataModels;
using Color_Chan.Discord.Core.Common.Models;
using Color_Chan.Discord.Rest.Models;

namespace Color_Chan.Discord.Commands.MessageBuilders.Components;

/// <summary>
///     Builds an item for a <see cref="CollapsibleComponentBuilder" />.
/// </summary>
/// <remarks>
///     An item has a label and the components that are shown when the user expands it. It can contain ActionRow,
///     Section, TextDisplay, MediaGallery, File and Separator components.
/// </remarks>
public class CollapsibleItemBuilder
{
    internal const int MaxLabelLength = 100;
    internal const int MaxDescriptionLength = 100;

    private readonly List<IComponentBuilder> _componentBuilders = [];
    private string? _description;
    private bool? _expanded;
    private string? _label;

    /// <summary>
    ///     Sets the plain text label of the item.
    /// </summary>
    /// <param name="label">The label, 1-100 characters.</param>
    /// <returns>
    ///     The updated <see cref="CollapsibleItemBuilder" />.
    /// </returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the label is empty or longer than 100 characters.</exception>
    public CollapsibleItemBuilder WithLabel(string label)
    {
        if (string.IsNullOrEmpty(label) || label.Length > MaxLabelLength)
        {
            throw new ArgumentOutOfRangeException(nameof(label), $"{nameof(label)} must be 1-{MaxLabelLength} characters.");
        }

        _label = label;
        return this;
    }

    /// <summary>
    ///     Sets the plain text description shown below the label of the item.
    /// </summary>
    /// <param name="description">The description, 1-100 characters.</param>
    /// <returns>
    ///     The updated <see cref="CollapsibleItemBuilder" />.
    /// </returns>
    /// <exception cref="ArgumentNullException">Thrown when the description is null.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the description is empty or longer than 100 characters.</exception>
    public CollapsibleItemBuilder WithDescription(string description)
    {
        ArgumentNullException.ThrowIfNull(description);
        if (description.Length == 0 || description.Length > MaxDescriptionLength)
        {
            throw new ArgumentOutOfRangeException(nameof(description), $"{nameof(description)} must be 1-{MaxDescriptionLength} characters.");
        }

        _description = description;
        return this;
    }

    /// <summary>
    ///     Sets whether the item starts expanded. Discord's default is false.
    /// </summary>
    /// <param name="expanded">Whether the item starts expanded.</param>
    /// <returns>
    ///     The updated <see cref="CollapsibleItemBuilder" />.
    /// </returns>
    public CollapsibleItemBuilder WithExpanded(bool expanded)
    {
        _expanded = expanded;
        return this;
    }

    /// <summary>
    ///     Adds a component that is shown when the item is expanded.
    /// </summary>
    /// <param name="componentBuilder">
    ///     The builder of the component. It must build an ActionRow, Section, TextDisplay, MediaGallery, File or
    ///     Separator component.
    /// </param>
    /// <returns>
    ///     The updated <see cref="CollapsibleItemBuilder" />.
    /// </returns>
    /// <exception cref="ArgumentNullException">Thrown when the component builder is null.</exception>
    public CollapsibleItemBuilder WithComponent(IComponentBuilder componentBuilder)
    {
        ArgumentNullException.ThrowIfNull(componentBuilder);
        _componentBuilders.Add(componentBuilder);
        return this;
    }

    /// <summary>
    ///     Builds the collapsible item.
    /// </summary>
    /// <returns>
    ///     The built <see cref="IDiscordCollapsibleItem" />.
    /// </returns>
    /// <exception cref="ArgumentException">Thrown when the label is not set.</exception>
    /// <exception cref="InvalidOperationException">Thrown when the item has no components.</exception>
    /// <exception cref="InvalidEnumArgumentException">Thrown when the item contains a component type that is not allowed.</exception>
    public IDiscordCollapsibleItem Build()
    {
        if (string.IsNullOrEmpty(_label))
        {
            throw new ArgumentException("Label must be set.");
        }

        if (_componentBuilders.Count == 0)
        {
            throw new InvalidOperationException("Collapsible items must have at least one component.");
        }

        var components = _componentBuilders.Select(componentBuilder => componentBuilder.Build()).ToList();
        if (components.Any(component =>
                component.Type is not (
                    DiscordComponentType.ActionRow or
                    DiscordComponentType.Section or
                    DiscordComponentType.TextDisplay or
                    DiscordComponentType.MediaGallery or
                    DiscordComponentType.File or
                    DiscordComponentType.Separator)
            ))
        {
            throw new InvalidEnumArgumentException("Collapsible items can only contain ActionRow, Section, TextDisplay, MediaGallery, File, or Separator components.");
        }

        return new DiscordCollapsibleItem
        {
            Label = _label,
            Description = _description,
            Expanded = _expanded,
            Components = components
        };
    }
}
