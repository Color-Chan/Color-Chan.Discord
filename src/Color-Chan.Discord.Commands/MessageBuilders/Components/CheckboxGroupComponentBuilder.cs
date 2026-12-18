using System;
using System.Collections.Generic;
using System.Linq;
using Color_Chan.Discord.Commands.Models.Contexts;
using Color_Chan.Discord.Core.Common.API.DataModels;
using Color_Chan.Discord.Core.Common.Models;
using Color_Chan.Discord.Core.Common.Models.Select;
using Color_Chan.Discord.Rest.Models;

namespace Color_Chan.Discord.Commands.MessageBuilders.Components;

/// <summary>
///     The <see cref="IComponentBuilder" /> for <see cref="DiscordComponentType.CheckboxGroup" />s.
/// </summary>
/// <remarks>
///     A checkbox group lets the user pick any number of its options, within the minimum and maximum values. It can only
///     be used in a modal, wrap it in a <see cref="LabelComponentBuilder" /> to give it a label. Read the picked values
///     with <see cref="IModalContext.GetCheckboxGroupValues" />.
/// </remarks>
public class CheckboxGroupComponentBuilder : BaseComponentBuilder<CheckboxGroupComponentBuilder>, IComponentBuilder
{
    internal const int MaxCustomIdLength = 100;
    internal const int MinOptionCount = 1;
    internal const int MaxOptionCount = 10;
    internal const int MaxValuesLimit = 10;

    private readonly List<IDiscordSelectOption> _options = [];
    private string? _customId;
    private int? _maxValues;
    private int? _minValues;
    private bool? _required;

    /// <inheritdoc />
    /// <exception cref="ArgumentException">
    ///     Thrown when the custom ID is not set, when there are no options, when the minimum or maximum values are larger
    ///     than the number of options, when the minimum values is larger than the maximum values, when the minimum values
    ///     is 0 while the checkbox group is required, when more options are picked by default than the maximum values, or
    ///     when two options have the same value.
    /// </exception>
    public IDiscordComponent Build()
    {
        if (string.IsNullOrEmpty(_customId))
        {
            throw new ArgumentException("Custom ID must be set.");
        }

        if (_options.Count < MinOptionCount)
        {
            throw new ArgumentException($"A checkbox group must have at least {MinOptionCount} option.");
        }

        if (_minValues > _maxValues)
        {
            throw new ArgumentException("The minimum values can not be larger than the maximum values.");
        }

        if (_maxValues > _options.Count)
        {
            throw new ArgumentException($"The maximum values ({_maxValues}) can not be larger than the number of options ({_options.Count}).");
        }

        if (_minValues > _options.Count)
        {
            throw new ArgumentException($"The minimum values ({_minValues}) can not be larger than the number of options ({_options.Count}).");
        }

        if (_minValues == 0 && _required != false)
        {
            throw new ArgumentException("The minimum values can only be 0 when the checkbox group is not required.");
        }

        var maxValues = _maxValues ?? _options.Count;
        var defaultCount = _options.Count(option => option.Default == true);
        if (defaultCount > maxValues)
        {
            throw new ArgumentException($"{defaultCount} options are picked by default, which is more than the maximum values of {maxValues}.");
        }

        GroupOptionValidator.EnsureUniqueValues(_options);

        return new DiscordComponent
        {
            Id = Id,
            Type = DiscordComponentType.CheckboxGroup,
            CustomId = _customId,
            SelectOptions = [.. _options],
            MinValues = _minValues,
            MaxValues = _maxValues,
            Required = _required
        };
    }

    /// <summary>
    ///     Sets the custom ID of the checkbox group, used to read the picked values.
    /// </summary>
    /// <param name="customId">The custom ID, 1-100 characters.</param>
    /// <returns>
    ///     The updated <see cref="CheckboxGroupComponentBuilder" />.
    /// </returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the custom ID is empty or longer than 100 characters.</exception>
    public CheckboxGroupComponentBuilder WithCustomId(string customId)
    {
        if (string.IsNullOrEmpty(customId) || customId.Length > MaxCustomIdLength)
        {
            throw new ArgumentOutOfRangeException(nameof(customId), $"{nameof(customId)} must be 1-{MaxCustomIdLength} characters.");
        }

        _customId = customId;
        return this;
    }

    /// <summary>
    ///     Adds an option to the checkbox group.
    /// </summary>
    /// <param name="option">The option. It can not have an emoji.</param>
    /// <returns>
    ///     The updated <see cref="CheckboxGroupComponentBuilder" />.
    /// </returns>
    /// <exception cref="ArgumentNullException">Thrown when the option is null.</exception>
    /// <exception cref="ArgumentException">Thrown when the option is invalid, for example when it has an emoji.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the checkbox group already has 10 options.</exception>
    public CheckboxGroupComponentBuilder AddOption(IDiscordSelectOption option)
    {
        GroupOptionValidator.ValidateOption(option, nameof(option));
        if (_options.Count >= MaxOptionCount)
        {
            throw new ArgumentOutOfRangeException(nameof(option), $"A checkbox group can not have more than {MaxOptionCount} options.");
        }

        _options.Add(option);
        return this;
    }

    /// <summary>
    ///     Builds and adds an option to the checkbox group.
    /// </summary>
    /// <param name="optionBuilder">The builder of the option.</param>
    /// <returns>
    ///     The updated <see cref="CheckboxGroupComponentBuilder" />.
    /// </returns>
    /// <exception cref="ArgumentNullException">Thrown when the option builder is null.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the checkbox group already has 10 options.</exception>
    public CheckboxGroupComponentBuilder AddOption(GroupOptionBuilder optionBuilder)
    {
        ArgumentNullException.ThrowIfNull(optionBuilder);
        return AddOption(optionBuilder.Build());
    }

    /// <summary>
    ///     Replaces the options of the checkbox group.
    /// </summary>
    /// <param name="options">The options, at most 10. They can not have an emoji.</param>
    /// <returns>
    ///     The updated <see cref="CheckboxGroupComponentBuilder" />.
    /// </returns>
    /// <exception cref="ArgumentNullException">Thrown when the options or one of the options is null.</exception>
    /// <exception cref="ArgumentException">Thrown when one of the options is invalid, for example when it has an emoji.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when there are more than 10 options.</exception>
    public CheckboxGroupComponentBuilder WithOptions(IEnumerable<IDiscordSelectOption> options)
    {
        ArgumentNullException.ThrowIfNull(options);
        var optionList = options.ToList();
        if (optionList.Count > MaxOptionCount)
        {
            throw new ArgumentOutOfRangeException(nameof(options), $"A checkbox group can not have more than {MaxOptionCount} options.");
        }

        foreach (var option in optionList)
        {
            GroupOptionValidator.ValidateOption(option, nameof(options));
        }

        _options.Clear();
        _options.AddRange(optionList);
        return this;
    }

    /// <summary>
    ///     Sets the minimum number of options that must be picked. Discord's default is 1.
    /// </summary>
    /// <param name="minValues">
    ///     The minimum number of picked options, 0-10. 0 is only allowed when the checkbox group is not required, see
    ///     <see cref="WithRequired" />.
    /// </param>
    /// <returns>
    ///     The updated <see cref="CheckboxGroupComponentBuilder" />.
    /// </returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the value is not between 0 and 10.</exception>
    public CheckboxGroupComponentBuilder WithMinValues(int minValues)
    {
        if (minValues is < 0 or > MaxValuesLimit)
        {
            throw new ArgumentOutOfRangeException(nameof(minValues), $"{nameof(minValues)} must be 0-{MaxValuesLimit}.");
        }

        _minValues = minValues;
        return this;
    }

    /// <summary>
    ///     Sets the maximum number of options that can be picked. Discord's default is the number of options.
    /// </summary>
    /// <param name="maxValues">The maximum number of picked options, 1-10.</param>
    /// <returns>
    ///     The updated <see cref="CheckboxGroupComponentBuilder" />.
    /// </returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the value is not between 1 and 10.</exception>
    public CheckboxGroupComponentBuilder WithMaxValues(int maxValues)
    {
        if (maxValues is < 1 or > MaxValuesLimit)
        {
            throw new ArgumentOutOfRangeException(nameof(maxValues), $"{nameof(maxValues)} must be 1-{MaxValuesLimit}.");
        }

        _maxValues = maxValues;
        return this;
    }

    /// <summary>
    ///     Sets whether options must be picked before the modal can be submitted. Discord's default is true.
    /// </summary>
    /// <param name="required">Whether the checkbox group is required.</param>
    /// <returns>
    ///     The updated <see cref="CheckboxGroupComponentBuilder" />.
    /// </returns>
    public CheckboxGroupComponentBuilder WithRequired(bool required)
    {
        _required = required;
        return this;
    }
}