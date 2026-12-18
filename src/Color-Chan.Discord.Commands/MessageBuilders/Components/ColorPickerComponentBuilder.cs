using System;
using System.Drawing;
using Color_Chan.Discord.Core.Common.API.DataModels;
using Color_Chan.Discord.Core.Common.Models;
using Color_Chan.Discord.Rest.Models;

namespace Color_Chan.Discord.Commands.MessageBuilders.Components;

/// <summary>
///     The <see cref="IComponentBuilder" /> for <see cref="DiscordComponentType.ColorPicker" />s.
/// </summary>
/// <remarks>
///     A color picker can only be used in a modal. Wrap it in a <see cref="LabelComponentBuilder" /> to give it a label.
/// </remarks>
public class ColorPickerComponentBuilder : BaseComponentBuilder<ColorPickerComponentBuilder>, IComponentBuilder
{
    internal const int MaxCustomIdLength = 100;

    private string? _customId;
    private DiscordComponentValue? _default;
    private bool? _required;

    /// <inheritdoc />
    /// <exception cref="ArgumentException">Thrown when the custom ID is not set.</exception>
    public IDiscordComponent Build()
    {
        if (string.IsNullOrEmpty(_customId))
        {
            throw new ArgumentException("Custom ID must be set.");
        }

        return new DiscordComponent
        {
            Id = Id,
            Type = DiscordComponentType.ColorPicker,
            CustomId = _customId,
            Required = _required,
            Default = _default
        };
    }

    /// <summary>
    ///     Sets the custom ID of the color picker, used to read the picked color.
    /// </summary>
    /// <param name="customId">The custom ID, 1-100 characters.</param>
    /// <returns>
    ///     The updated <see cref="ColorPickerComponentBuilder" />.
    /// </returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the custom ID is empty or longer than 100 characters.</exception>
    public ColorPickerComponentBuilder WithCustomId(string customId)
    {
        if (string.IsNullOrEmpty(customId) || customId.Length > MaxCustomIdLength)
        {
            throw new ArgumentOutOfRangeException(nameof(customId), $"{nameof(customId)} must be 1-{MaxCustomIdLength} characters.");
        }

        _customId = customId;
        return this;
    }

    /// <summary>
    ///     Sets whether a color must be picked before the modal can be submitted. Discord's default is true.
    /// </summary>
    /// <param name="required">Whether the color picker is required.</param>
    /// <returns>
    ///     The updated <see cref="ColorPickerComponentBuilder" />.
    /// </returns>
    public ColorPickerComponentBuilder WithRequired(bool required)
    {
        _required = required;
        return this;
    }

    /// <summary>
    ///     Pre-selects a color, for example the current color of a role.
    /// </summary>
    /// <param name="color">The color. Its alpha channel is ignored, Discord does not support transparency.</param>
    /// <returns>
    ///     The updated <see cref="ColorPickerComponentBuilder" />.
    /// </returns>
    public ColorPickerComponentBuilder WithDefaultColor(Color color)
    {
        _default = DiscordComponentValue.FromColor(color);
        return this;
    }
}