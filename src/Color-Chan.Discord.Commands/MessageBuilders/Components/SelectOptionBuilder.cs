using System;
using Color_Chan.Discord.Core.Common.Models;
using Color_Chan.Discord.Core.Common.Models.Select;
using Color_Chan.Discord.Rest.Models.Select;

namespace Color_Chan.Discord.Commands.MessageBuilders.Components;

/// <summary>
///     A builder for the <see cref="IDiscordSelectOption" />s of a <see cref="StringSelectComponentBuilder" />.
/// </summary>
public class SelectOptionBuilder
{
    internal const int MaxLabelLength = 100;
    internal const int MaxValueLength = 100;
    internal const int MaxDescriptionLength = 100;

    private bool? _default;
    private string? _description;
    private IDiscordEmoji? _emoji;
    private string? _label;
    private string? _value;

    /// <summary>
    ///     Sets the user-facing label of the option.
    /// </summary>
    /// <param name="label">The label, 1-100 characters.</param>
    /// <returns>
    ///     The updated <see cref="SelectOptionBuilder" />.
    /// </returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the label is empty or longer than 100 characters.</exception>
    public SelectOptionBuilder WithLabel(string label)
    {
        if (string.IsNullOrEmpty(label) || label.Length > MaxLabelLength)
        {
            throw new ArgumentOutOfRangeException(nameof(label), $"{nameof(label)} must be 1-{MaxLabelLength} characters.");
        }

        _label = label;
        return this;
    }

    /// <summary>
    ///     Sets the developer-defined value of the option, returned when the option is selected.
    /// </summary>
    /// <param name="value">The value, 1-100 characters.</param>
    /// <returns>
    ///     The updated <see cref="SelectOptionBuilder" />.
    /// </returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the value is empty or longer than 100 characters.</exception>
    public SelectOptionBuilder WithValue(string value)
    {
        if (string.IsNullOrEmpty(value) || value.Length > MaxValueLength)
        {
            throw new ArgumentOutOfRangeException(nameof(value), $"{nameof(value)} must be 1-{MaxValueLength} characters.");
        }

        _value = value;
        return this;
    }

    /// <summary>
    ///     Sets the additional description shown below the label of the option.
    /// </summary>
    /// <param name="description">The description, max 100 characters.</param>
    /// <returns>
    ///     The updated <see cref="SelectOptionBuilder" />.
    /// </returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the description is longer than 100 characters.</exception>
    public SelectOptionBuilder WithDescription(string description)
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
    ///     Sets the emoji shown next to the label of the option.
    /// </summary>
    /// <param name="emoji">The emoji. Only its ID, name and animated state are sent to Discord.</param>
    /// <returns>
    ///     The updated <see cref="SelectOptionBuilder" />.
    /// </returns>
    public SelectOptionBuilder WithEmoji(IDiscordEmoji emoji)
    {
        ArgumentNullException.ThrowIfNull(emoji);
        _emoji = emoji;
        return this;
    }

    /// <summary>
    ///     Sets whether the option is selected by default.
    /// </summary>
    /// <param name="isDefault">Whether the option is selected by default.</param>
    /// <returns>
    ///     The updated <see cref="SelectOptionBuilder" />.
    /// </returns>
    public SelectOptionBuilder WithDefault(bool isDefault)
    {
        _default = isDefault;
        return this;
    }

    /// <summary>
    ///     Builds the <see cref="IDiscordSelectOption" /> from the current state of the builder.
    /// </summary>
    /// <returns>
    ///     The new <see cref="IDiscordSelectOption" />.
    /// </returns>
    /// <exception cref="ArgumentException">Thrown when the label or value is not set.</exception>
    public IDiscordSelectOption Build()
    {
        if (string.IsNullOrEmpty(_label))
        {
            throw new ArgumentException("Label must be set.");
        }

        if (string.IsNullOrEmpty(_value))
        {
            throw new ArgumentException("Value must be set.");
        }

        return new DiscordSelectOption(_label, _value)
        {
            Description = _description,
            Emoji = _emoji,
            Default = _default
        };
    }
}