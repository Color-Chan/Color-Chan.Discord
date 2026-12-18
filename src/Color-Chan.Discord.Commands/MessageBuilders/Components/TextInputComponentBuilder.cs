using System;
using Color_Chan.Discord.Core.Common.API.DataModels;
using Color_Chan.Discord.Core.Common.Models;
using Color_Chan.Discord.Rest.Models;

namespace Color_Chan.Discord.Commands.MessageBuilders.Components;

/// <summary>
///     The <see cref="IComponentBuilder" /> for <see cref="DiscordComponentType.TextInput" />s.
/// </summary>
/// <remarks>
///     A text input can only be used in a modal. Wrap it in a <see cref="LabelComponentBuilder" /> to give it a label.
/// </remarks>
public class TextInputComponentBuilder : BaseComponentBuilder<TextInputComponentBuilder>, IComponentBuilder
{
    internal const int MaxCustomIdLength = 100;
    internal const int MaxInputLength = 4000;
    internal const int MaxPlaceholderLength = 100;

    private string? _customId;
    private int? _maxLength;
    private int? _minLength;
    private string? _placeholder;
    private bool? _required;
    private DiscordTextInputStyle? _style;
    private DiscordComponentValue? _value;

    /// <inheritdoc />
    /// <exception cref="ArgumentException">
    ///     Thrown when the custom ID or style is not set, when the minimum length is larger than the maximum length,
    ///     or when the pre-filled value is shorter than the minimum length or longer than the maximum length.
    /// </exception>
    public IDiscordComponent Build()
    {
        if (string.IsNullOrEmpty(_customId))
        {
            throw new ArgumentException("Custom ID must be set.");
        }

        if (_style is null)
        {
            throw new ArgumentException("Style must be set.");
        }

        if (_minLength > _maxLength)
        {
            throw new ArgumentException("The minimum length can not be larger than the maximum length.");
        }

        var valueLength = _value?.AsString()?.Length;
        if (valueLength > _maxLength)
        {
            throw new ArgumentException($"The pre-filled value is {valueLength} characters, which is longer than the maximum length of {_maxLength}.");
        }

        if (valueLength < _minLength)
        {
            throw new ArgumentException($"The pre-filled value is {valueLength} characters, which is shorter than the minimum length of {_minLength}.");
        }

        return new DiscordComponent
        {
            Id = Id,
            Type = DiscordComponentType.TextInput,
            CustomId = _customId,
            TextInputStyle = _style,
            MinLength = _minLength,
            MaxLength = _maxLength,
            Required = _required,
            Value = _value,
            Placeholder = _placeholder
        };
    }

    /// <summary>
    ///     Sets the custom ID of the text input, used to read the submitted value.
    /// </summary>
    /// <param name="customId">The custom ID, 1-100 characters.</param>
    /// <returns>
    ///     The updated <see cref="TextInputComponentBuilder" />.
    /// </returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the custom ID is empty or longer than 100 characters.</exception>
    public TextInputComponentBuilder WithCustomId(string customId)
    {
        if (string.IsNullOrEmpty(customId) || customId.Length > MaxCustomIdLength)
        {
            throw new ArgumentOutOfRangeException(nameof(customId), $"{nameof(customId)} must be 1-{MaxCustomIdLength} characters.");
        }

        _customId = customId;
        return this;
    }

    /// <summary>
    ///     Sets the style of the text input.
    /// </summary>
    /// <param name="style">The style of the text input.</param>
    /// <returns>
    ///     The updated <see cref="TextInputComponentBuilder" />.
    /// </returns>
    public TextInputComponentBuilder WithStyle(DiscordTextInputStyle style)
    {
        _style = style;
        return this;
    }

    /// <summary>
    ///     Sets the minimum input length.
    /// </summary>
    /// <param name="minLength">The minimum input length, 0-4000.</param>
    /// <returns>
    ///     The updated <see cref="TextInputComponentBuilder" />.
    /// </returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the length is not between 0 and 4000.</exception>
    public TextInputComponentBuilder WithMinLength(int minLength)
    {
        if (minLength is < 0 or > MaxInputLength)
        {
            throw new ArgumentOutOfRangeException(nameof(minLength), $"{nameof(minLength)} must be 0-{MaxInputLength}.");
        }

        _minLength = minLength;
        return this;
    }

    /// <summary>
    ///     Sets the maximum input length.
    /// </summary>
    /// <param name="maxLength">The maximum input length, 1-4000.</param>
    /// <returns>
    ///     The updated <see cref="TextInputComponentBuilder" />.
    /// </returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the length is not between 1 and 4000.</exception>
    public TextInputComponentBuilder WithMaxLength(int maxLength)
    {
        if (maxLength is < 1 or > MaxInputLength)
        {
            throw new ArgumentOutOfRangeException(nameof(maxLength), $"{nameof(maxLength)} must be 1-{MaxInputLength}.");
        }

        _maxLength = maxLength;
        return this;
    }

    /// <summary>
    ///     Sets whether the text input must be filled in before the modal can be submitted. Discord's default is true.
    /// </summary>
    /// <param name="required">Whether the text input is required.</param>
    /// <returns>
    ///     The updated <see cref="TextInputComponentBuilder" />.
    /// </returns>
    public TextInputComponentBuilder WithRequired(bool required)
    {
        _required = required;
        return this;
    }

    /// <summary>
    ///     Pre-fills the text input.
    /// </summary>
    /// <param name="value">The pre-filled value, max 4000 characters.</param>
    /// <returns>
    ///     The updated <see cref="TextInputComponentBuilder" />.
    /// </returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the value is longer than 4000 characters.</exception>
    public TextInputComponentBuilder WithValue(string value)
    {
        ArgumentNullException.ThrowIfNull(value);
        if (value.Length > MaxInputLength)
        {
            throw new ArgumentOutOfRangeException(nameof(value), $"{nameof(value)} can not be longer than {MaxInputLength} characters.");
        }

        _value = DiscordComponentValue.FromString(value);
        return this;
    }

    /// <summary>
    ///     Sets the placeholder shown while the text input is empty.
    /// </summary>
    /// <param name="placeholder">The placeholder, max 100 characters.</param>
    /// <returns>
    ///     The updated <see cref="TextInputComponentBuilder" />.
    /// </returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the placeholder is longer than 100 characters.</exception>
    public TextInputComponentBuilder WithPlaceholder(string placeholder)
    {
        ArgumentNullException.ThrowIfNull(placeholder);
        if (placeholder.Length > MaxPlaceholderLength)
        {
            throw new ArgumentOutOfRangeException(nameof(placeholder), $"{nameof(placeholder)} can not be longer than {MaxPlaceholderLength} characters.");
        }

        _placeholder = placeholder;
        return this;
    }
}