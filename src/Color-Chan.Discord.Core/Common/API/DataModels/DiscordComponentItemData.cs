using System.Collections.Generic;
using System.Text.Json.Serialization;
using Color_Chan.Discord.Core.Common.Models;

namespace Color_Chan.Discord.Core.Common.API.DataModels;

/// <summary>
///     An item in the <c>items</c> field of a component. Discord uses this field for two different item shapes:
///     <see cref="IMediaGalleryItem" />s in a <see cref="DiscordComponentType.MediaGallery" /> and
///     <see cref="IDiscordCollapsibleItem" />s in a <see cref="DiscordComponentType.Collapsible" />. Only the fields of
///     the matching shape are set.
/// </summary>
/// <remarks>
///     Use <see cref="IDiscordComponent.MediaGalleryItems" /> or <see cref="IDiscordComponent.CollapsibleItems" /> to
///     read the items as the shape of the component.
/// </remarks>
public record DiscordComponentItemData
{
    /// <inheritdoc cref="IMediaGalleryItem.Media" />
    [JsonPropertyName("media")]
    public DiscordUnfurledMediaItemData? Media { get; init; }

    /// <summary>
    ///     The alt text of a media gallery item, or the description of a collapsible item.
    /// </summary>
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <inheritdoc cref="IMediaGalleryItem.Spoiler" />
    [JsonPropertyName("spoiler")]
    public bool? Spoiler { get; init; }

    /// <inheritdoc cref="IDiscordCollapsibleItem.Label" />
    [JsonPropertyName("label")]
    public string? Label { get; init; }

    /// <inheritdoc cref="IDiscordCollapsibleItem.Expanded" />
    [JsonPropertyName("expanded")]
    public bool? Expanded { get; init; }

    /// <inheritdoc cref="IDiscordCollapsibleItem.Components" />
    [JsonPropertyName("components")]
    public IEnumerable<DiscordComponentData>? Components { get; init; }
}