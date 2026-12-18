using System;
using System.Collections.Generic;
using Color_Chan.Discord.Core.Common.API.DataModels;
using Color_Chan.Discord.Core.Common.API.DataModels.Select;
using Color_Chan.Discord.Core.Common.Models;
using Color_Chan.Discord.Core.Common.Models.Select;
using Color_Chan.Discord.Rest.Models;
using Color_Chan.Discord.Rest.Models.Select;

namespace Color_Chan.Discord.Commands.MessageBuilders.Components;

/// <summary>
///     Base class for the builders of select menus whose options are filled in by Discord, like user and role selects.
///     Holds the fields and validation these select menus share.
/// </summary>
/// <typeparam name="T">The type of the derived builder.</typeparam>
public abstract class BaseSelectMenuComponentBuilder<T> : BaseComponentBuilder<T> where T : BaseSelectMenuComponentBuilder<T>
{
    internal const int MaxCustomIdLength = 100;
    internal const int MaxPlaceholderLength = 150;
    internal const int MaxSelectableValues = 25;
    internal const int MaxDefaultValues = 25;
    private const int DiscordDefaultValueCount = 1;

    private readonly List<IDiscordSelectDefaultValue> _defaultValues = [];
    private string? _customId;
    private bool? _disabled;
    private int? _maxValues;
    private int? _minValues;
    private string? _placeholder;
    private bool? _required;

    /// <summary>
    ///     The values that are selected by default.
    /// </summary>
    protected IReadOnlyList<IDiscordSelectDefaultValue> DefaultValues => _defaultValues;

    /// <summary>
    ///     Sets the custom ID of the select menu, used to read the selected values.
    /// </summary>
    /// <param name="customId">The custom ID, 1-100 characters.</param>
    /// <returns>
    ///     The updated builder.
    /// </returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the custom ID is empty or longer than 100 characters.</exception>
    public T WithCustomId(string customId)
    {
        if (string.IsNullOrEmpty(customId) || customId.Length > MaxCustomIdLength)
        {
            throw new ArgumentOutOfRangeException(nameof(customId), $"{nameof(customId)} must be 1-{MaxCustomIdLength} characters.");
        }

        _customId = customId;
        return (T)this;
    }

    /// <summary>
    ///     Sets the placeholder shown while nothing is selected.
    /// </summary>
    /// <param name="placeholder">The placeholder, max 150 characters.</param>
    /// <returns>
    ///     The updated builder.
    /// </returns>
    /// <exception cref="ArgumentNullException">Thrown when the placeholder is null.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the placeholder is longer than 150 characters.</exception>
    public T WithPlaceholder(string placeholder)
    {
        ArgumentNullException.ThrowIfNull(placeholder);
        if (placeholder.Length > MaxPlaceholderLength)
        {
            throw new ArgumentOutOfRangeException(nameof(placeholder), $"{nameof(placeholder)} can not be longer than {MaxPlaceholderLength} characters.");
        }

        _placeholder = placeholder;
        return (T)this;
    }

    /// <summary>
    ///     Sets the minimum number of values that must be selected. Discord's default is 1.
    /// </summary>
    /// <remarks>
    ///     0 is not allowed when the select menu is explicitly required with <see cref="WithRequired" />.
    ///     In a message 0 is always allowed, there <c>required</c> is not used. In a modal, 0 also needs
    ///     <c>WithRequired(false)</c>, because Discord's default for required is true there. The builder can not tell
    ///     whether it is used in a message or a modal, so it does not check this.
    /// </remarks>
    /// <param name="minValues">The minimum number of values, 0-25.</param>
    /// <returns>
    ///     The updated builder.
    /// </returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the number is not between 0 and 25.</exception>
    public T WithMinValues(int minValues)
    {
        if (minValues is < 0 or > MaxSelectableValues)
        {
            throw new ArgumentOutOfRangeException(nameof(minValues), $"{nameof(minValues)} must be 0-{MaxSelectableValues}.");
        }

        _minValues = minValues;
        return (T)this;
    }

    /// <summary>
    ///     Sets the maximum number of values that can be selected. Discord's default is 1.
    /// </summary>
    /// <param name="maxValues">The maximum number of values, 1-25.</param>
    /// <returns>
    ///     The updated builder.
    /// </returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the number is not between 1 and 25.</exception>
    public T WithMaxValues(int maxValues)
    {
        if (maxValues is < 1 or > MaxSelectableValues)
        {
            throw new ArgumentOutOfRangeException(nameof(maxValues), $"{nameof(maxValues)} must be 1-{MaxSelectableValues}.");
        }

        _maxValues = maxValues;
        return (T)this;
    }

    /// <summary>
    ///     Sets whether a value must be selected before the modal can be submitted. Discord's default is true.
    /// </summary>
    /// <remarks>
    ///     Only used when the select menu is in a modal.
    /// </remarks>
    /// <param name="required">Whether the select menu is required.</param>
    /// <returns>
    ///     The updated builder.
    /// </returns>
    public T WithRequired(bool required)
    {
        _required = required;
        return (T)this;
    }

    /// <summary>
    ///     Sets whether the select menu is disabled. Discord's default is false.
    /// </summary>
    /// <remarks>
    ///     Only used when the select menu is in a message.
    /// </remarks>
    /// <param name="disabled">Whether the select menu is disabled.</param>
    /// <returns>
    ///     The updated builder.
    /// </returns>
    public T WithDisabled(bool disabled)
    {
        _disabled = disabled;
        return (T)this;
    }

    /// <summary>
    ///     Adds a value that is selected by default.
    /// </summary>
    /// <param name="id">The ID of the user, role or channel.</param>
    /// <param name="type">The type of the entity <paramref name="id" /> points to.</param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when there already are 25 default values.</exception>
    /// <exception cref="ArgumentException">Thrown when the same ID and type already is a default value.</exception>
    protected void AddDefaultValue(ulong id, DiscordSelectDefaultValueType type)
    {
        if (_defaultValues.Count >= MaxDefaultValues)
        {
            throw new ArgumentOutOfRangeException(nameof(id), $"A select menu can not have more than {MaxDefaultValues} default values.");
        }

        if (_defaultValues.Exists(value => value.Id == id && value.Type == type))
        {
            throw new ArgumentException($"The {type} with ID {id} already is a default value.", nameof(id));
        }

        _defaultValues.Add(new DiscordSelectDefaultValue(id, type));
    }

    /// <summary>
    ///     Validates the shared fields and builds the select menu.
    /// </summary>
    /// <param name="type">The <see cref="DiscordComponentType" /> of the select menu.</param>
    /// <returns>
    ///     The built select menu.
    /// </returns>
    /// <exception cref="ArgumentException">
    ///     Thrown when the custom ID is not set, when the minimum number of values is larger than the maximum,
    ///     when the minimum is 0 while the select menu is explicitly required,
    ///     or when the number of default values is outside the minimum and maximum number of values.
    /// </exception>
    protected IDiscordComponent BuildSelectMenu(DiscordComponentType type)
    {
        if (string.IsNullOrEmpty(_customId))
        {
            throw new ArgumentException("Custom ID must be set.");
        }

        var effectiveMinValues = _minValues ?? DiscordDefaultValueCount;
        var effectiveMaxValues = _maxValues ?? DiscordDefaultValueCount;
        if (effectiveMinValues > effectiveMaxValues)
        {
            throw new ArgumentException($"The minimum number of values ({effectiveMinValues}) can not be larger than the maximum number of values ({effectiveMaxValues}).");
        }

        if (_minValues == 0 && _required == true)
        {
            throw new ArgumentException("The minimum number of values can not be 0 when the select menu is required.");
        }

        if (_defaultValues.Count > 0 && _defaultValues.Count < effectiveMinValues)
        {
            throw new ArgumentException($"There are {_defaultValues.Count} default values, which is less than the minimum number of values of {effectiveMinValues}.");
        }

        if (_defaultValues.Count > effectiveMaxValues)
        {
            throw new ArgumentException($"There are {_defaultValues.Count} default values, which is more than the maximum number of values of {effectiveMaxValues}.");
        }

        return new DiscordComponent
        {
            Id = Id,
            Type = type,
            CustomId = _customId,
            Placeholder = _placeholder,
            MinValues = _minValues,
            MaxValues = _maxValues,
            Required = _required,
            Disabled = _disabled,
            DefaultValues = _defaultValues.Count > 0 ? [.. _defaultValues] : null
        };
    }
}