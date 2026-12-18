using System.Collections.Generic;
using System.Drawing;
using Color_Chan.Discord.Core.Common.API.DataModels;
using Color_Chan.Discord.Core.Common.Models.Select;

namespace Color_Chan.Discord.Core.Common.Models;

/// <summary>
///     Represents a discord components API model.
///     Docs: https://docs.discord.com/developers/components/reference#component-object
/// </summary>
public interface IDiscordComponent
{
    /// <summary>
    ///     32-bit integer used as an optional identifier for component.
    /// </summary>
    /// <remarks>
    ///     The id field is optional and is used to identify components in the response from an interaction that aren't interactive components.
    /// </remarks>
    /// <remarks>
    ///     The id must be unique within the message and is generated sequentially if left empty. Generation of ids won't use another id that exists in the message if you have one defined for another component.
    /// </remarks>
    int? Id { get; init; }

    /// <summary>
    ///     The component type.
    /// </summary>
    DiscordComponentType Type { get; init; }

    /// <summary>
    ///     The style the button.
    /// </summary>
    DiscordButtonStyle? ButtonStyle { get; init; }

    /// <summary>
    ///     The style of a menu action item. Defaults to <see cref="DiscordMenuActionItemStyle.Default" />.
    /// </summary>
    DiscordMenuActionItemStyle? MenuActionItemStyle { get; init; }

    /// <summary>
    ///     Text that appears on the button, max 80 characters.
    /// </summary>
    string? Label { get; init; }

    /// <summary>
    ///     Partial emoji data. Name, id, and animated.
    /// </summary>
    IDiscordEmoji? Emoji { get; init; }

    /// <summary>
    ///     A developer-defined identifier for the button, max 100 characters.
    /// </summary>
    string? CustomId { get; init; }

    /// <summary>
    ///     Url for link-style buttons.
    /// </summary>
    string? Url { get; init; }

    /// <summary>
    ///     Whether the button is disabled, default false
    /// </summary>
    bool? Disabled { get; init; }

    /// <summary>
    ///     The choices in the select, max 25.
    /// </summary>
    public List<IDiscordSelectOption>? SelectOptions { get; init; }

    /// <summary>
    ///     The users, roles or channels pre-selected in a user, role, mentionable or channel select. The number of
    ///     default values must be within <see cref="MinValues" /> and <see cref="MaxValues" />.
    /// </summary>
    List<IDiscordSelectDefaultValue>? DefaultValues { get; init; }

    /// <summary>
    ///     Custom placeholder text if nothing is selected, max 100 characters.
    /// </summary>
    public string? Placeholder { get; init; }

    /// <summary>
    ///     The minimum number of items that must be chosen; default 1, min 0, max 25.
    /// </summary>
    public int? MinValues { get; init; }

    /// <summary>
    ///     The maximum number of items that can be chosen; default 1, max 25.
    /// </summary>
    public int? MaxValues { get; init; }

    /// <summary>
    ///     Identifier for a purchasable SKU, only available when using premium-style buttons.
    /// </summary>
    ulong? SkuId { get; init; }

    /// <summary>
    ///     Text that will be displayed similar to a message.
    /// </summary>
    string? Content { get; init; }

    /// <summary>
    ///     The accessory of a section: a button, a thumbnail or an overflow menu.
    /// </summary>
    IDiscordComponent? Accessory { get; init; }

    /// <summary>
    ///     A description of the component.
    /// </summary>
    string? Description { get; init; }

    /// <summary>
    ///     Whether the component should be treated as a spoiler.
    /// </summary>
    bool? Spoiler { get; init; }

    /// <summary>
    ///     The items in a media gallery, such as images or videos. Only set for
    ///     <see cref="DiscordComponentType.MediaGallery" /> components.
    /// </summary>
    IEnumerable<IMediaGalleryItem>? MediaGalleryItems { get; init; }

    /// <summary>
    ///     The items of a collapsible that the user can expand and collapse, 1 to 10. Only set for
    ///     <see cref="DiscordComponentType.Collapsible" /> components.
    /// </summary>
    IEnumerable<IDiscordCollapsibleItem>? CollapsibleItems { get; init; }

    /// <summary>
    ///     The groups of menu action items in an overflow menu, 1 to 8 groups with at most 8 items in total. Only set
    ///     for <see cref="DiscordComponentType.OverflowMenu" /> components.
    /// </summary>
    IEnumerable<IDiscordOverflowMenuGroup>? Groups { get; init; }

    /// <summary>
    ///     A list of child components.
    /// </summary>
    IEnumerable<IDiscordComponent>? ChildComponents { get; init; }

    /// <summary>
    ///     A url or attachment for the component, such as a thumbnail or image.
    /// </summary>
    IDiscordUnfurledMediaItem? Media { get; init; }

    /// <summary>
    ///     Color for the accent on container components.
    /// </summary>
    Color? AccentColor { get; init; }

    /// <summary>
    ///     For separator components, size of separator padding—1 for small padding, 2 for large padding. Defaults to 1.
    /// </summary>
    int? Spacing { get; init; }

    /// <summary>
    ///     For separator components, whether  a visual divider should be displayed in the component. Defaults to true.
    /// </summary>
    bool? Divider { get; init; }

    /// <summary>
    ///     The style of a text input.
    /// </summary>
    DiscordTextInputStyle? TextInputStyle { get; init; }

    /// <summary>
    ///     The single child component of a label, such as a text input.
    /// </summary>
    IDiscordComponent? Component { get; init; }

    /// <summary>
    ///     The minimum input length of a text input, min 0, max 4000.
    /// </summary>
    int? MinLength { get; init; }

    /// <summary>
    ///     The maximum input length of a text input, min 1, max 4000.
    /// </summary>
    int? MaxLength { get; init; }

    /// <summary>
    ///     Whether the component must be filled in before a modal can be submitted. Defaults to true.
    /// </summary>
    bool? Required { get; init; }

    /// <summary>
    ///     The value of the component. When sending a modal this pre-fills a text input, max 4000 characters.
    ///     In a modal submit interaction this is what the user entered.
    /// </summary>
    /// <remarks>
    ///     Discord sends the value in the shape of the component: a string for text inputs, a boolean for checkboxes
    ///     or an integer for color pickers. Read it with <see cref="DiscordComponentValue.AsString" />,
    ///     <see cref="DiscordComponentValue.AsBoolean" /> or <see cref="DiscordComponentValue.AsInt32" />.
    /// </remarks>
    DiscordComponentValue? Value { get; init; }

    /// <summary>
    ///     The values the user selected, in a modal submit interaction: the option values of a string select or
    ///     checkbox group, or the snowflake ids picked in a user or role select.
    /// </summary>
    IReadOnlyList<string>? Values { get; init; }

    /// <summary>
    ///     The value pre-selected when the modal opens: an RGB integer for color pickers or a boolean for checkboxes.
    /// </summary>
    /// <remarks>
    ///     Create it with <see cref="DiscordComponentValue.FromColor" /> or
    ///     <see cref="DiscordComponentValue.FromBoolean" /> and read it with <see cref="DiscordComponentValue.AsColor" />
    ///     or <see cref="DiscordComponentValue.AsBoolean" />.
    /// </remarks>
    DiscordComponentValue? Default { get; init; }

    /// <summary>
    ///     Converts the model back to a discord data model so that it can be send to discord.
    /// </summary>
    /// <returns>
    ///     The converted <see cref="DiscordComponentData" />.
    /// </returns>
    DiscordComponentData ToDataModel();
}