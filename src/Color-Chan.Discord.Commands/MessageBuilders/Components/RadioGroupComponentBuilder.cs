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
///     The <see cref="IComponentBuilder" /> for <see cref="DiscordComponentType.RadioGroup" />s.
/// </summary>
/// <remarks>
///     A radio group lets the user pick exactly one of its options. It can only be used in a modal, wrap it in a
///     <see cref="LabelComponentBuilder" /> to give it a label. Read the picked value with
///     <see cref="IModalContext.GetRadioGroupValue" />.
/// </remarks>
public class RadioGroupComponentBuilder : BaseComponentBuilder<RadioGroupComponentBuilder>, IComponentBuilder
{
    internal const int MaxCustomIdLength = 100;
    internal const int MinOptionCount = 2;
    internal const int MaxOptionCount = 10;

    private readonly List<IDiscordSelectOption> _options = [];
    private string? _customId;
    private bool? _required;

    /// <inheritdoc />
    /// <exception cref="ArgumentException">
    ///     Thrown when the custom ID is not set, when there are fewer than 2 options, when more than one option is picked
    ///     by default, or when two options have the same value.
    /// </exception>
    public IDiscordComponent Build()
    {
        if (string.IsNullOrEmpty(_customId))
        {
            throw new ArgumentException("Custom ID must be set.");
        }

        if (_options.Count < MinOptionCount)
        {
            throw new ArgumentException($"A radio group must have at least {MinOptionCount} options.");
        }

        if (_options.Count(option => option.Default == true) > 1)
        {
            throw new ArgumentException("A radio group can not have more than one option picked by default.");
        }

        GroupOptionValidator.EnsureUniqueValues(_options);

        return new DiscordComponent
        {
            Id = Id,
            Type = DiscordComponentType.RadioGroup,
            CustomId = _customId,
            SelectOptions = [.. _options],
            Required = _required
        };
    }

    /// <summary>
    ///     Sets the custom ID of the radio group, used to read the picked value.
    /// </summary>
    /// <param name="customId">The custom ID, 1-100 characters.</param>
    /// <returns>
    ///     The updated <see cref="RadioGroupComponentBuilder" />.
    /// </returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the custom ID is empty or longer than 100 characters.</exception>
    public RadioGroupComponentBuilder WithCustomId(string customId)
    {
        if (string.IsNullOrEmpty(customId) || customId.Length > MaxCustomIdLength)
        {
            throw new ArgumentOutOfRangeException(nameof(customId), $"{nameof(customId)} must be 1-{MaxCustomIdLength} characters.");
        }

        _customId = customId;
        return this;
    }

    /// <summary>
    ///     Adds an option to the radio group.
    /// </summary>
    /// <param name="option">The option. It can not have an emoji.</param>
    /// <returns>
    ///     The updated <see cref="RadioGroupComponentBuilder" />.
    /// </returns>
    /// <exception cref="ArgumentNullException">Thrown when the option is null.</exception>
    /// <exception cref="ArgumentException">Thrown when the option is invalid, for example when it has an emoji.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the radio group already has 10 options.</exception>
    public RadioGroupComponentBuilder AddOption(IDiscordSelectOption option)
    {
        GroupOptionValidator.ValidateOption(option, nameof(option));
        if (_options.Count >= MaxOptionCount)
        {
            throw new ArgumentOutOfRangeException(nameof(option), $"A radio group can not have more than {MaxOptionCount} options.");
        }

        _options.Add(option);
        return this;
    }

    /// <summary>
    ///     Builds and adds an option to the radio group.
    /// </summary>
    /// <param name="optionBuilder">The builder of the option.</param>
    /// <returns>
    ///     The updated <see cref="RadioGroupComponentBuilder" />.
    /// </returns>
    /// <exception cref="ArgumentNullException">Thrown when the option builder is null.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the radio group already has 10 options.</exception>
    public RadioGroupComponentBuilder AddOption(GroupOptionBuilder optionBuilder)
    {
        ArgumentNullException.ThrowIfNull(optionBuilder);
        return AddOption(optionBuilder.Build());
    }

    /// <summary>
    ///     Replaces the options of the radio group.
    /// </summary>
    /// <param name="options">The options, at most 10. They can not have an emoji.</param>
    /// <returns>
    ///     The updated <see cref="RadioGroupComponentBuilder" />.
    /// </returns>
    /// <exception cref="ArgumentNullException">Thrown when the options or one of the options is null.</exception>
    /// <exception cref="ArgumentException">Thrown when one of the options is invalid, for example when it has an emoji.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when there are more than 10 options.</exception>
    public RadioGroupComponentBuilder WithOptions(IEnumerable<IDiscordSelectOption> options)
    {
        ArgumentNullException.ThrowIfNull(options);
        var optionList = options.ToList();
        if (optionList.Count > MaxOptionCount)
        {
            throw new ArgumentOutOfRangeException(nameof(options), $"A radio group can not have more than {MaxOptionCount} options.");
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
    ///     Sets whether an option must be picked before the modal can be submitted. Discord's default is true.
    /// </summary>
    /// <param name="required">Whether the radio group is required.</param>
    /// <returns>
    ///     The updated <see cref="RadioGroupComponentBuilder" />.
    /// </returns>
    public RadioGroupComponentBuilder WithRequired(bool required)
    {
        _required = required;
        return this;
    }
}