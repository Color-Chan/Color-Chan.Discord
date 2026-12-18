using System;
using Color_Chan.Discord.Core.Common.API.DataModels;
using Color_Chan.Discord.Core.Common.Models;
using Color_Chan.Discord.Rest.Models;

namespace Color_Chan.Discord.Commands.MessageBuilders.Components;

/// <summary>
///     The <see cref="IComponentBuilder" /> for <see cref="DiscordComponentType.MenuActionItem" />s.
/// </summary>
/// <remarks>
///     A menu action item can only be used inside an overflow menu group, in a message.
///     Like a button, clicking it sends a <see cref="DiscordComponentType.MenuActionItem" /> component interaction with
///     its custom ID, unless it is a <see cref="DiscordMenuActionItemStyle.Link" /> item.
///     Non-link items need a custom ID and can not have a URL, link items need a URL and can not have a custom ID.
/// </remarks>
public class MenuActionItemComponentBuilder : BaseComponentBuilder<MenuActionItemComponentBuilder>, IComponentBuilder
{
    internal const int MaxCustomIdLength = 100;
    internal const int MaxLabelLength = 80;
    internal const int MaxDescriptionLength = 100;
    internal const int MaxUrlLength = 512;

    private string? _customId;
    private string? _description;
    private bool? _disabled;
    private IDiscordEmoji? _emoji;
    private string? _label;
    private DiscordMenuActionItemStyle? _style;
    private string? _url;

    /// <summary>
    ///     Sets the custom ID of the menu action item, sent with the interaction when the item is clicked.
    /// </summary>
    /// <param name="customId">The custom ID, 1-100 characters.</param>
    /// <returns>
    ///     The updated <see cref="MenuActionItemComponentBuilder" />.
    /// </returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the custom ID is empty or longer than 100 characters.</exception>
    public MenuActionItemComponentBuilder WithCustomId(string customId)
    {
        if (string.IsNullOrEmpty(customId) || customId.Length > MaxCustomIdLength)
        {
            throw new ArgumentOutOfRangeException(nameof(customId), $"{nameof(customId)} must be 1-{MaxCustomIdLength} characters.");
        }

        _customId = customId;
        return this;
    }

    /// <summary>
    ///     Sets the label of the menu action item.
    /// </summary>
    /// <param name="label">The label, 1-80 characters.</param>
    /// <returns>
    ///     The updated <see cref="MenuActionItemComponentBuilder" />.
    /// </returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the label is empty or longer than 80 characters.</exception>
    public MenuActionItemComponentBuilder WithLabel(string label)
    {
        if (string.IsNullOrEmpty(label) || label.Length > MaxLabelLength)
        {
            throw new ArgumentOutOfRangeException(nameof(label), $"{nameof(label)} must be 1-{MaxLabelLength} characters.");
        }

        _label = label;
        return this;
    }

    /// <summary>
    ///     Sets the description of the menu action item, shown below its label.
    /// </summary>
    /// <param name="description">The description, 1-100 characters.</param>
    /// <returns>
    ///     The updated <see cref="MenuActionItemComponentBuilder" />.
    /// </returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the description is empty or longer than 100 characters.</exception>
    public MenuActionItemComponentBuilder WithDescription(string description)
    {
        if (string.IsNullOrEmpty(description) || description.Length > MaxDescriptionLength)
        {
            throw new ArgumentOutOfRangeException(nameof(description), $"{nameof(description)} must be 1-{MaxDescriptionLength} characters.");
        }

        _description = description;
        return this;
    }

    /// <summary>
    ///     Sets the style of the menu action item. Discord's default is <see cref="DiscordMenuActionItemStyle.Default" />.
    /// </summary>
    /// <param name="style">The style of the menu action item.</param>
    /// <returns>
    ///     The updated <see cref="MenuActionItemComponentBuilder" />.
    /// </returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the style is not a defined <see cref="DiscordMenuActionItemStyle" />.</exception>
    public MenuActionItemComponentBuilder WithStyle(DiscordMenuActionItemStyle style)
    {
        if (!Enum.IsDefined(style))
        {
            throw new ArgumentOutOfRangeException(nameof(style), $"{style} is not a valid {nameof(DiscordMenuActionItemStyle)}.");
        }

        _style = style;
        return this;
    }

    /// <summary>
    ///     Sets the URL a <see cref="DiscordMenuActionItemStyle.Link" /> item navigates to.
    /// </summary>
    /// <param name="url">The URL, 1-512 characters.</param>
    /// <returns>
    ///     The updated <see cref="MenuActionItemComponentBuilder" />.
    /// </returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the URL is empty or longer than 512 characters.</exception>
    public MenuActionItemComponentBuilder WithUrl(string url)
    {
        if (string.IsNullOrEmpty(url) || url.Length > MaxUrlLength)
        {
            throw new ArgumentOutOfRangeException(nameof(url), $"{nameof(url)} must be 1-{MaxUrlLength} characters.");
        }

        _url = url;
        return this;
    }

    /// <summary>
    ///     Sets the emoji shown next to the label of the menu action item.
    /// </summary>
    /// <param name="emoji">The emoji. Only its ID, name and animated state are sent to Discord.</param>
    /// <returns>
    ///     The updated <see cref="MenuActionItemComponentBuilder" />.
    /// </returns>
    public MenuActionItemComponentBuilder WithEmoji(IDiscordEmoji emoji)
    {
        _emoji = emoji;
        return this;
    }

    /// <summary>
    ///     Sets whether the menu action item is disabled. Discord's default is false.
    /// </summary>
    /// <param name="disabled">Whether the menu action item is disabled.</param>
    /// <returns>
    ///     The updated <see cref="MenuActionItemComponentBuilder" />.
    /// </returns>
    public MenuActionItemComponentBuilder WithDisabled(bool disabled)
    {
        _disabled = disabled;
        return this;
    }

    /// <inheritdoc />
    /// <exception cref="ArgumentException">
    ///     Thrown when the label is not set, when a link item has no URL or has a custom ID, or when a non-link item has
    ///     no custom ID or has a URL.
    /// </exception>
    public IDiscordComponent Build()
    {
        if (string.IsNullOrEmpty(_label))
        {
            throw new ArgumentException("Label must be set.");
        }

        if (_style == DiscordMenuActionItemStyle.Link)
        {
            if (string.IsNullOrEmpty(_url))
            {
                throw new ArgumentException("URL must be set for link menu action items.");
            }

            if (_customId is not null)
            {
                throw new ArgumentException("Link menu action items can not have a custom ID.");
            }
        }
        else
        {
            if (string.IsNullOrEmpty(_customId))
            {
                throw new ArgumentException("Custom ID must be set for non-link menu action items.");
            }

            if (_url is not null)
            {
                throw new ArgumentException("Only link menu action items can have a URL.");
            }
        }

        return new DiscordComponent
        {
            Id = Id,
            Type = DiscordComponentType.MenuActionItem,
            MenuActionItemStyle = _style,
            CustomId = _customId,
            Label = _label,
            Description = _description,
            Url = _url,
            Emoji = _emoji,
            Disabled = _disabled
        };
    }
}