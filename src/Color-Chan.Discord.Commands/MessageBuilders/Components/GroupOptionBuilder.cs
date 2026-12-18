using System;
using Color_Chan.Discord.Core.Common.Models.Select;
using Color_Chan.Discord.Rest.Models.Select;

namespace Color_Chan.Discord.Commands.MessageBuilders.Components;

/// <summary>
///     Builds an option for a <see cref="RadioGroupComponentBuilder" /> or a <see cref="CheckboxGroupComponentBuilder" />.
/// </summary>
/// <remarks>
///     Radio group and checkbox group options do not support emojis.
/// </remarks>
public class GroupOptionBuilder
{
    internal const int MaxValueLength = 100;
    internal const int MaxLabelLength = 100;
    internal const int MaxDescriptionLength = 100;

    private bool? _default;
    private string? _description;
    private string? _label;
    private string? _value;

    /// <summary>
    ///     Sets the value of the option, returned when the option is picked.
    /// </summary>
    /// <param name="value">The value, 1-100 characters.</param>
    /// <returns>
    ///     The updated <see cref="GroupOptionBuilder" />.
    /// </returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the value is empty or longer than 100 characters.</exception>
    public GroupOptionBuilder WithValue(string value)
    {
        if (string.IsNullOrEmpty(value) || value.Length > MaxValueLength)
        {
            throw new ArgumentOutOfRangeException(nameof(value), $"{nameof(value)} must be 1-{MaxValueLength} characters.");
        }

        _value = value;
        return this;
    }

    /// <summary>
    ///     Sets the user-facing label of the option.
    /// </summary>
    /// <param name="label">The label, 1-100 characters.</param>
    /// <returns>
    ///     The updated <see cref="GroupOptionBuilder" />.
    /// </returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the label is empty or longer than 100 characters.</exception>
    public GroupOptionBuilder WithLabel(string label)
    {
        if (string.IsNullOrEmpty(label) || label.Length > MaxLabelLength)
        {
            throw new ArgumentOutOfRangeException(nameof(label), $"{nameof(label)} must be 1-{MaxLabelLength} characters.");
        }

        _label = label;
        return this;
    }

    /// <summary>
    ///     Sets the description shown below the label of the option.
    /// </summary>
    /// <param name="description">The description, max 100 characters.</param>
    /// <returns>
    ///     The updated <see cref="GroupOptionBuilder" />.
    /// </returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the description is longer than 100 characters.</exception>
    public GroupOptionBuilder WithDescription(string description)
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
    ///     Sets whether the option is picked by default.
    /// </summary>
    /// <param name="isDefault">Whether the option is picked by default.</param>
    /// <returns>
    ///     The updated <see cref="GroupOptionBuilder" />.
    /// </returns>
    public GroupOptionBuilder WithDefault(bool isDefault)
    {
        _default = isDefault;
        return this;
    }

    /// <summary>
    ///     Builds the option.
    /// </summary>
    /// <returns>
    ///     The built <see cref="IDiscordSelectOption" />.
    /// </returns>
    /// <exception cref="ArgumentException">Thrown when the value or the label is not set.</exception>
    public IDiscordSelectOption Build()
    {
        if (string.IsNullOrEmpty(_value))
        {
            throw new ArgumentException("Value must be set.");
        }

        if (string.IsNullOrEmpty(_label))
        {
            throw new ArgumentException("Label must be set.");
        }

        return new DiscordSelectOption(_label, _value)
        {
            Description = _description,
            Default = _default
        };
    }
}