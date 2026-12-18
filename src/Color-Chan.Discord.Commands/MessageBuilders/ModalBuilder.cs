using System;
using System.Collections.Generic;
using Color_Chan.Discord.Commands.MessageBuilders.Components;
using Color_Chan.Discord.Core.Common.API.DataModels.Interaction;
using Color_Chan.Discord.Core.Common.Models;
using Color_Chan.Discord.Core.Common.Models.Interaction;
using Color_Chan.Discord.Rest.Models.Interaction;

namespace Color_Chan.Discord.Commands.MessageBuilders;

/// <summary>
///     Represents a builder class for creating <see cref="DiscordInteractionCallbackType.Modal" /> responses.
/// </summary>
/// <remarks>
///     A modal can only be sent as the first response to a slash command or a component interaction, so the interaction
///     can not be deferred. Handle the submitted modal with a <see cref="Attributes.ModalAttribute" /> method that uses the same
///     custom ID.
/// </remarks>
public class ModalBuilder
{
    internal const int MaxCustomIdLength = 100;
    internal const int MaxTitleLength = 45;
    internal const int MaxComponents = 5;

    private readonly List<IDiscordComponent> _components = new();
    private string? _customId;
    private string? _title;

    /// <summary>
    ///     Sets the custom ID of the modal, used to find the method that handles the submitted modal.
    /// </summary>
    /// <param name="customId">The custom ID, 1-100 characters.</param>
    /// <returns>
    ///     The updated <see cref="ModalBuilder" />.
    /// </returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the custom ID is empty or longer than 100 characters.</exception>
    public ModalBuilder WithCustomId(string customId)
    {
        if (string.IsNullOrEmpty(customId) || customId.Length > MaxCustomIdLength)
        {
            throw new ArgumentOutOfRangeException(nameof(customId), $"{nameof(customId)} must be 1-{MaxCustomIdLength} characters.");
        }

        _customId = customId;
        return this;
    }

    /// <summary>
    ///     Sets the title of the modal.
    /// </summary>
    /// <param name="title">The title, 1-45 characters.</param>
    /// <returns>
    ///     The updated <see cref="ModalBuilder" />.
    /// </returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the title is empty or longer than 45 characters.</exception>
    public ModalBuilder WithTitle(string title)
    {
        if (string.IsNullOrEmpty(title) || title.Length > MaxTitleLength)
        {
            throw new ArgumentOutOfRangeException(nameof(title), $"{nameof(title)} must be 1-{MaxTitleLength} characters.");
        }

        _title = title;
        return this;
    }

    /// <summary>
    ///     Adds a top-level component to the modal, such as a label made with <see cref="LabelComponentBuilder" /> or a
    ///     text display made with <see cref="TextDisplayComponentBuilder" />.
    /// </summary>
    /// <param name="component">The component to add.</param>
    /// <returns>
    ///     The updated <see cref="ModalBuilder" />.
    /// </returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the modal already has 5 components.</exception>
    public ModalBuilder WithComponent(IDiscordComponent component)
    {
        ArgumentNullException.ThrowIfNull(component);
        if (_components.Count >= MaxComponents)
        {
            throw new ArgumentOutOfRangeException(nameof(component), $"A modal can not have more than {MaxComponents} components.");
        }

        _components.Add(component);
        return this;
    }

    /// <summary>
    ///     Builds the modal response.
    /// </summary>
    /// <returns>
    ///     The <see cref="IDiscordInteractionResponse" /> that opens the modal.
    /// </returns>
    /// <exception cref="ArgumentException">Thrown when the custom ID or title is not set, or the modal has no components.</exception>
    public IDiscordInteractionResponse Build()
    {
        if (string.IsNullOrEmpty(_customId))
        {
            throw new ArgumentException("Custom ID must be set.");
        }

        if (string.IsNullOrEmpty(_title))
        {
            throw new ArgumentException("Title must be set.");
        }

        if (_components.Count == 0)
        {
            throw new ArgumentException("A modal needs at least one component.");
        }

        return new DiscordInteractionResponse
        {
            Type = DiscordInteractionCallbackType.Modal,
            Data = new DiscordInteractionCallback
            {
                CustomId = _customId,
                Title = _title,
                Components = _components.ToArray()
            }
        };
    }
}