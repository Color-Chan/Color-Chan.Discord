using System;
using System.Collections.Generic;
using System.Linq;
using Color_Chan.Discord.Commands.Models.Contexts;
using Color_Chan.Discord.Core.Common.API.DataModels;
using Color_Chan.Discord.Core.Common.Models;
using Color_Chan.Discord.Core.Common.Models.Interaction;
using Color_Chan.Discord.Core.Common.Models.Select;
using Color_Chan.Discord.Rest.Models;

namespace Color_Chan.Discord.Commands.MessageBuilders.Components;

/// <summary>
///     The <see cref="IComponentBuilder" /> for <see cref="DiscordComponentType.StringSelect" />s.
/// </summary>
/// <remarks>
///     A string select can be used in an <see cref="ActionRowComponentBuilder" /> in a message, or wrapped in a
///     <see cref="LabelComponentBuilder" /> in a modal.
///     In a modal the selected values are read with <see cref="IModalContext.GetStringSelectValues" />,
///     in a message component interaction they are in <see cref="IDiscordInteractionRequest.Values" /> of
///     <see cref="IInteractionContext.Data" /> on the <see cref="IComponentContext" />.
///     <see cref="WithRequired" /> is only supported in modals and <see cref="WithDisabled" /> only in messages.
/// </remarks>
public class StringSelectComponentBuilder : BaseComponentBuilder<StringSelectComponentBuilder>, IComponentBuilder
{
    internal const int MaxCustomIdLength = 100;
    internal const int MaxPlaceholderLength = 150;
    internal const int MaxOptionCount = 25;
    internal const int MaxValueCount = 25;
    private const int DefaultValueCount = 1;

    private readonly List<IDiscordSelectOption> _options = new();
    private string? _customId;
    private bool? _disabled;
    private int? _maxValues;
    private int? _minValues;
    private string? _placeholder;
    private bool? _required;

    /// <inheritdoc />
    /// <exception cref="ArgumentException">
    ///     Thrown when the custom ID is not set, when there are no options, when the minimum number of values is larger
    ///     than the maximum, when the maximum is larger than the number of options, when the minimum is 0
    ///     while the select is explicitly required, when more options are selected by default than the maximum
    ///     allows, or when option values are not unique.
    /// </exception>
    public IDiscordComponent Build()
    {
        if (string.IsNullOrEmpty(_customId))
        {
            throw new ArgumentException("Custom ID must be set.");
        }

        if (_options.Count == 0)
        {
            throw new ArgumentException("A string select must have at least 1 option.");
        }

        var effectiveMin = _minValues ?? DefaultValueCount;
        var effectiveMax = _maxValues ?? DefaultValueCount;
        if (effectiveMin > effectiveMax)
        {
            throw new ArgumentException($"The minimum number of values ({effectiveMin}) can not be larger than the maximum number of values ({effectiveMax}).");
        }

        if (effectiveMax > _options.Count)
        {
            throw new ArgumentException($"The maximum number of values ({effectiveMax}) can not be larger than the number of options ({_options.Count}).");
        }

        if (effectiveMin == 0 && _required == true)
        {
            throw new ArgumentException("The minimum number of values can not be 0 when the string select is required.");
        }

        var defaultCount = _options.Count(option => option.Default == true);
        if (defaultCount > effectiveMax)
        {
            throw new ArgumentException($"{defaultCount} options are selected by default, but the maximum number of values is {effectiveMax}.");
        }

        var duplicateValue = _options.GroupBy(option => option.Value).FirstOrDefault(group => group.Count() > 1);
        if (duplicateValue is not null)
        {
            throw new ArgumentException($"The option value '{duplicateValue.Key}' is used more than once.");
        }

        return new DiscordComponent
        {
            Id = Id,
            Type = DiscordComponentType.StringSelect,
            CustomId = _customId,
            SelectOptions = _options.ToList(),
            Placeholder = _placeholder,
            MinValues = _minValues,
            MaxValues = _maxValues,
            Required = _required,
            Disabled = _disabled
        };
    }

    /// <summary>
    ///     Sets the custom ID of the string select, used to identify the selected values.
    /// </summary>
    /// <param name="customId">The custom ID, 1-100 characters.</param>
    /// <returns>
    ///     The updated <see cref="StringSelectComponentBuilder" />.
    /// </returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the custom ID is empty or longer than 100 characters.</exception>
    public StringSelectComponentBuilder WithCustomId(string customId)
    {
        if (string.IsNullOrEmpty(customId) || customId.Length > MaxCustomIdLength)
        {
            throw new ArgumentOutOfRangeException(nameof(customId), $"{nameof(customId)} must be 1-{MaxCustomIdLength} characters.");
        }

        _customId = customId;
        return this;
    }

    /// <summary>
    ///     Sets the placeholder shown while nothing is selected.
    /// </summary>
    /// <param name="placeholder">The placeholder, max 150 characters.</param>
    /// <returns>
    ///     The updated <see cref="StringSelectComponentBuilder" />.
    /// </returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the placeholder is longer than 150 characters.</exception>
    public StringSelectComponentBuilder WithPlaceholder(string placeholder)
    {
        ArgumentNullException.ThrowIfNull(placeholder);
        if (placeholder.Length > MaxPlaceholderLength)
        {
            throw new ArgumentOutOfRangeException(nameof(placeholder), $"{nameof(placeholder)} can not be longer than {MaxPlaceholderLength} characters.");
        }

        _placeholder = placeholder;
        return this;
    }

    /// <summary>
    ///     Sets the minimum number of options that must be selected. Discord's default is 1.
    /// </summary>
    /// <param name="minValues">
    ///     The minimum number of selected options,
    ///     0-25. 0 lets the user clear their selection. In a modal, 0 also needs <c>WithRequired(false)</c>,
    ///     because Discord's default for required is true there.
    /// </param>
    /// <returns>
    ///     The updated <see cref="StringSelectComponentBuilder" />.
    /// </returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the minimum is not between 0 and 25.</exception>
    public StringSelectComponentBuilder WithMinValues(int minValues)
    {
        if (minValues is < 0 or > MaxValueCount)
        {
            throw new ArgumentOutOfRangeException(nameof(minValues), $"{nameof(minValues)} must be 0-{MaxValueCount}.");
        }

        _minValues = minValues;
        return this;
    }

    /// <summary>
    ///     Sets the maximum number of options that can be selected. Discord's default is 1.
    /// </summary>
    /// <param name="maxValues">The maximum number of selected options, 1-25.</param>
    /// <returns>
    ///     The updated <see cref="StringSelectComponentBuilder" />.
    /// </returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the maximum is not between 1 and 25.</exception>
    public StringSelectComponentBuilder WithMaxValues(int maxValues)
    {
        if (maxValues is < 1 or > MaxValueCount)
        {
            throw new ArgumentOutOfRangeException(nameof(maxValues), $"{nameof(maxValues)} must be 1-{MaxValueCount}.");
        }

        _maxValues = maxValues;
        return this;
    }

    /// <summary>
    ///     Sets whether an option must be selected before the modal can be submitted. Discord's default is true.
    /// </summary>
    /// <remarks>
    ///     Only supported when the string select is used in a modal.
    /// </remarks>
    /// <param name="required">Whether the string select is required.</param>
    /// <returns>
    ///     The updated <see cref="StringSelectComponentBuilder" />.
    /// </returns>
    public StringSelectComponentBuilder WithRequired(bool required)
    {
        _required = required;
        return this;
    }

    /// <summary>
    ///     Sets whether the string select is disabled. Discord's default is false.
    /// </summary>
    /// <remarks>
    ///     Only supported when the string select is used in a message, Discord rejects it in a modal.
    /// </remarks>
    /// <param name="disabled">Whether the string select is disabled.</param>
    /// <returns>
    ///     The updated <see cref="StringSelectComponentBuilder" />.
    /// </returns>
    public StringSelectComponentBuilder WithDisabled(bool disabled)
    {
        _disabled = disabled;
        return this;
    }

    /// <summary>
    ///     Adds an option to the string select.
    /// </summary>
    /// <param name="option">The option to add.</param>
    /// <returns>
    ///     The updated <see cref="StringSelectComponentBuilder" />.
    /// </returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the string select already has 25 options.</exception>
    /// <exception cref="ArgumentException">
    ///     Thrown when the label or value is empty or longer than 100 characters, or the description is longer than 100
    ///     characters.
    /// </exception>
    public StringSelectComponentBuilder AddOption(IDiscordSelectOption option)
    {
        ValidateOption(option, nameof(option));
        if (_options.Count >= MaxOptionCount)
        {
            throw new ArgumentOutOfRangeException(nameof(option), $"A string select can not have more than {MaxOptionCount} options.");
        }

        _options.Add(option);
        return this;
    }

    /// <summary>
    ///     Builds and adds an option to the string select.
    /// </summary>
    /// <param name="optionBuilder">The builder of the option to add.</param>
    /// <returns>
    ///     The updated <see cref="StringSelectComponentBuilder" />.
    /// </returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the string select already has 25 options.</exception>
    /// <exception cref="ArgumentException">Thrown when the option can not be built.</exception>
    public StringSelectComponentBuilder AddOption(SelectOptionBuilder optionBuilder)
    {
        ArgumentNullException.ThrowIfNull(optionBuilder);
        return AddOption(optionBuilder.Build());
    }

    /// <summary>
    ///     Replaces all options of the string select.
    /// </summary>
    /// <param name="options">The new options, max 25.</param>
    /// <returns>
    ///     The updated <see cref="StringSelectComponentBuilder" />.
    /// </returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when more than 25 options are given.</exception>
    /// <exception cref="ArgumentException">
    ///     Thrown when an option is null, has an empty label or value, or has a label, value or description longer than
    ///     100 characters.
    /// </exception>
    public StringSelectComponentBuilder WithOptions(IEnumerable<IDiscordSelectOption> options)
    {
        ArgumentNullException.ThrowIfNull(options);
        var optionList = options.ToList();
        if (optionList.Count > MaxOptionCount)
        {
            throw new ArgumentOutOfRangeException(nameof(options), $"A string select can not have more than {MaxOptionCount} options.");
        }

        foreach (var option in optionList)
        {
            ValidateOption(option, nameof(options));
        }

        _options.Clear();
        _options.AddRange(optionList);
        return this;
    }

    private static void ValidateOption(IDiscordSelectOption? option, string paramName)
    {
        if (option is null)
        {
            throw new ArgumentNullException(paramName, "An option can not be null.");
        }

        if (string.IsNullOrEmpty(option.Label) || option.Label.Length > SelectOptionBuilder.MaxLabelLength)
        {
            throw new ArgumentException($"The option label must be 1-{SelectOptionBuilder.MaxLabelLength} characters.", paramName);
        }

        if (string.IsNullOrEmpty(option.Value) || option.Value.Length > SelectOptionBuilder.MaxValueLength)
        {
            throw new ArgumentException($"The option value must be 1-{SelectOptionBuilder.MaxValueLength} characters.", paramName);
        }

        if (option.Description?.Length > SelectOptionBuilder.MaxDescriptionLength)
        {
            throw new ArgumentException($"The option description can not be longer than {SelectOptionBuilder.MaxDescriptionLength} characters.", paramName);
        }
    }
}