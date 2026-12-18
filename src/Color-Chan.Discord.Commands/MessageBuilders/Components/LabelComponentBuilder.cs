using System;
using Color_Chan.Discord.Core.Common.API.DataModels;
using Color_Chan.Discord.Core.Common.Models;
using Color_Chan.Discord.Rest.Models;

namespace Color_Chan.Discord.Commands.MessageBuilders.Components;

/// <summary>
///     The <see cref="IComponentBuilder" /> for <see cref="DiscordComponentType.Label" />s.
/// </summary>
/// <remarks>
///     A label can only be used in a modal. It gives a single component, such as a text input, a label and an optional
///     description.
/// </remarks>
public class LabelComponentBuilder : BaseComponentBuilder<LabelComponentBuilder>, IComponentBuilder
{
    internal const int MaxLabelLength = 45;
    internal const int MaxDescriptionLength = 100;

    private IDiscordComponent? _component;
    private string? _description;
    private string? _label;

    /// <inheritdoc />
    /// <exception cref="ArgumentException">Thrown when the label or the component is not set.</exception>
    public IDiscordComponent Build()
    {
        if (string.IsNullOrEmpty(_label))
        {
            throw new ArgumentException("Label must be set.");
        }

        if (_component is null)
        {
            throw new ArgumentException("Component must be set.");
        }

        return new DiscordComponent
        {
            Id = Id,
            Type = DiscordComponentType.Label,
            Label = _label,
            Description = _description,
            Component = _component
        };
    }

    /// <summary>
    ///     Sets the label text.
    /// </summary>
    /// <param name="label">The label, 1-45 characters.</param>
    /// <returns>
    ///     The updated <see cref="LabelComponentBuilder" />.
    /// </returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the label is empty or longer than 45 characters.</exception>
    public LabelComponentBuilder WithLabel(string label)
    {
        if (string.IsNullOrEmpty(label) || label.Length > MaxLabelLength)
        {
            throw new ArgumentOutOfRangeException(nameof(label), $"{nameof(label)} must be 1-{MaxLabelLength} characters.");
        }

        _label = label;
        return this;
    }

    /// <summary>
    ///     Sets the description shown below the label.
    /// </summary>
    /// <param name="description">The description, max 100 characters.</param>
    /// <returns>
    ///     The updated <see cref="LabelComponentBuilder" />.
    /// </returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the description is longer than 100 characters.</exception>
    public LabelComponentBuilder WithDescription(string description)
    {
        ArgumentNullException.ThrowIfNull(description);
        if (description.Length > MaxDescriptionLength)
        {
            throw new ArgumentOutOfRangeException(nameof(description), $"{nameof(description)} can not be longer than {MaxDescriptionLength} characters.");
        }

        _description = description;
        return this;
    }

    /// <summary>
    ///     Sets the component the label is for, such as a text input.
    /// </summary>
    /// <param name="component">The labeled component.</param>
    /// <returns>
    ///     The updated <see cref="LabelComponentBuilder" />.
    /// </returns>
    public LabelComponentBuilder WithComponent(IDiscordComponent component)
    {
        ArgumentNullException.ThrowIfNull(component);
        _component = component;
        return this;
    }
}