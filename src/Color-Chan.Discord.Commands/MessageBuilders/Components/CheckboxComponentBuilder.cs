using System;
using Color_Chan.Discord.Commands.Models.Contexts;
using Color_Chan.Discord.Core.Common.API.DataModels;
using Color_Chan.Discord.Core.Common.Models;
using Color_Chan.Discord.Rest.Models;

namespace Color_Chan.Discord.Commands.MessageBuilders.Components;

/// <summary>
///     The <see cref="IComponentBuilder" /> for <see cref="DiscordComponentType.Checkbox" />es.
/// </summary>
/// <remarks>
///     A checkbox is a single yes or no choice. It can only be used in a modal, wrap it in a
///     <see cref="LabelComponentBuilder" /> to give it a label. Read whether it was checked with
///     <see cref="IModalContext.GetCheckboxValue" />. A checkbox can not be required, use a
///     <see cref="CheckboxGroupComponentBuilder" /> with a single option instead when the user must check it.
/// </remarks>
public class CheckboxComponentBuilder : BaseComponentBuilder<CheckboxComponentBuilder>, IComponentBuilder
{
    internal const int MaxCustomIdLength = 100;

    private string? _customId;
    private DiscordComponentValue? _default;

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
            Type = DiscordComponentType.Checkbox,
            CustomId = _customId,
            Default = _default
        };
    }

    /// <summary>
    ///     Sets the custom ID of the checkbox, used to read whether it was checked.
    /// </summary>
    /// <param name="customId">The custom ID, 1-100 characters.</param>
    /// <returns>
    ///     The updated <see cref="CheckboxComponentBuilder" />.
    /// </returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the custom ID is empty or longer than 100 characters.</exception>
    public CheckboxComponentBuilder WithCustomId(string customId)
    {
        if (string.IsNullOrEmpty(customId) || customId.Length > MaxCustomIdLength)
        {
            throw new ArgumentOutOfRangeException(nameof(customId), $"{nameof(customId)} must be 1-{MaxCustomIdLength} characters.");
        }

        _customId = customId;
        return this;
    }

    /// <summary>
    ///     Sets whether the checkbox is checked by default.
    /// </summary>
    /// <param name="isDefault">Whether the checkbox is checked by default.</param>
    /// <returns>
    ///     The updated <see cref="CheckboxComponentBuilder" />.
    /// </returns>
    public CheckboxComponentBuilder WithDefault(bool isDefault)
    {
        _default = DiscordComponentValue.FromBoolean(isDefault);
        return this;
    }
}