using System.Collections.Generic;
using System.Drawing;
using System.Text.Json.Serialization;
using Color_Chan.Discord.Core.Common.API.DataModels.Select;
using Color_Chan.Discord.Core.Common.Models;

namespace Color_Chan.Discord.Core.Common.API.DataModels;

/// <inheritdoc cref="IDiscordComponent" />
public record DiscordComponentData
{
    /// <inheritdoc cref="IDiscordComponent.Id" />
    [JsonPropertyName("id")]
    public int? Id { get; init; }

    /// <inheritdoc cref="IDiscordComponent.Type" />
    [JsonPropertyName("type")]
    public DiscordComponentType Type { get; init; }

    /// <inheritdoc cref="IDiscordComponent.CustomId" />
    [JsonPropertyName("custom_id")]
    public string? CustomId { get; init; }

    /// <inheritdoc cref="IDiscordComponent.Disabled" />
    [JsonPropertyName("disabled")]
    public bool? Disabled { get; init; }

    /// <summary>
    ///     The raw style of the component. Buttons, text inputs and menu action items all send their style in this
    ///     field, use <see cref="ButtonStyle" />, <see cref="TextInputStyle" /> or <see cref="MenuActionItemStyle" /> to
    ///     read it as the matching enum.
    /// </summary>
    [JsonPropertyName("style")]
    public int? Style { get; init; }

    /// <inheritdoc cref="IDiscordComponent.ButtonStyle" />
    [JsonIgnore]
    public DiscordButtonStyle? ButtonStyle
    {
        get => (DiscordButtonStyle?)Style;
        init => Style = (int?)value;
    }

    /// <inheritdoc cref="IDiscordComponent.TextInputStyle" />
    [JsonIgnore]
    public DiscordTextInputStyle? TextInputStyle
    {
        get => (DiscordTextInputStyle?)Style;
        init => Style = (int?)value;
    }

    /// <inheritdoc cref="IDiscordComponent.MenuActionItemStyle" />
    [JsonIgnore]
    public DiscordMenuActionItemStyle? MenuActionItemStyle
    {
        get => (DiscordMenuActionItemStyle?)Style;
        init => Style = (int?)value;
    }

    /// <inheritdoc cref="IDiscordComponent.Label" />
    [JsonPropertyName("label")]
    public string? Label { get; init; }

    /// <inheritdoc cref="IDiscordComponent.Emoji" />
    [JsonPropertyName("emoji")]
    public DiscordEmojiData? Emoji { get; init; }

    /// <inheritdoc cref="IDiscordComponent.Url" />
    [JsonPropertyName("url")]
    public string? Url { get; init; }

    /// <inheritdoc cref="IDiscordComponent.SelectOptions" />
    [JsonPropertyName("options")]
    public IEnumerable<DiscordSelectOptionData>? SelectOptions { get; init; }

    /// <inheritdoc cref="IDiscordComponent.DefaultValues" />
    [JsonPropertyName("default_values")]
    public IEnumerable<DiscordSelectDefaultValueData>? DefaultValues { get; init; }

    /// <inheritdoc cref="IDiscordComponent.Placeholder" />
    [JsonPropertyName("placeholder")]
    public string? Placeholder { get; init; }

    /// <inheritdoc cref="IDiscordComponent.MinValues" />
    [JsonPropertyName("min_values")]
    public int? MinValues { get; init; }

    /// <inheritdoc cref="IDiscordComponent.MaxValues" />
    [JsonPropertyName("max_values")]
    public int? MaxValues { get; init; }

    /// <inheritdoc cref="IDiscordComponent.SkuId" />
    [JsonPropertyName("sku_id")]
    public ulong? SkuId { get; init; }

    /// <inheritdoc cref="IDiscordComponent.Content" />
    [JsonPropertyName("content")]
    public string? Content { get; init; }

    /// <inheritdoc cref="IDiscordComponent.Description" />
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <inheritdoc cref="IDiscordComponent.Spoiler" />
    [JsonPropertyName("spoiler")]
    public bool? Spoiler { get; init; }

    /// <summary>
    ///     The raw items of the component. Media galleries and collapsibles both send their items in this field, use
    ///     <see cref="IDiscordComponent.MediaGalleryItems" /> or <see cref="IDiscordComponent.CollapsibleItems" /> to
    ///     read them as the matching item type.
    /// </summary>
    [JsonPropertyName("items")]
    public IEnumerable<DiscordComponentItemData>? Items { get; init; }

    /// <inheritdoc cref="IDiscordComponent.Groups" />
    [JsonPropertyName("groups")]
    public IEnumerable<DiscordOverflowMenuGroupData>? Groups { get; init; }

    /// <inheritdoc cref="IDiscordComponent.Media" />
    [JsonPropertyName("media")]
    public DiscordUnfurledMediaItemData? Media { get; init; }

    /// <inheritdoc cref="IDiscordComponent.Accessory" />
    [JsonPropertyName("accessory")]
    public DiscordComponentData? Accessory { get; init; }

    /// <inheritdoc cref="IDiscordComponent.ChildComponents" />
    [JsonPropertyName("components")]
    public IEnumerable<DiscordComponentData>? ChildComponents { get; init; }

    /// <inheritdoc cref="IDiscordComponent.AccentColor" />
    [JsonPropertyName("accent_color")]
    public Color? AccentColor { get; init; }

    /// <inheritdoc cref="IDiscordComponent.Spacing" />
    [JsonPropertyName("spacing")]
    public int? Spacing { get; init; }

    /// <inheritdoc cref="IDiscordComponent.Divider" />
    [JsonPropertyName("divider")]
    public bool? Divider { get; init; }

    /// <inheritdoc cref="IDiscordComponent.Component" />
    [JsonPropertyName("component")]
    public DiscordComponentData? Component { get; init; }

    /// <inheritdoc cref="IDiscordComponent.MinLength" />
    [JsonPropertyName("min_length")]
    public int? MinLength { get; init; }

    /// <inheritdoc cref="IDiscordComponent.MaxLength" />
    [JsonPropertyName("max_length")]
    public int? MaxLength { get; init; }

    /// <inheritdoc cref="IDiscordComponent.Required" />
    [JsonPropertyName("required")]
    public bool? Required { get; init; }

    /// <inheritdoc cref="IDiscordComponent.Value" />
    [JsonPropertyName("value")]
    public DiscordComponentValue? Value { get; init; }

    /// <inheritdoc cref="IDiscordComponent.Values" />
    [JsonPropertyName("values")]
    public IReadOnlyList<string>? Values { get; init; }

    /// <inheritdoc cref="IDiscordComponent.Default" />
    [JsonPropertyName("default")]
    public DiscordComponentValue? Default { get; init; }
}