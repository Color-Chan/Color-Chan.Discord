using System.Collections.Generic;
using System.Text.Json.Serialization;
using Color_Chan.Discord.Core.Common.Models;

namespace Color_Chan.Discord.Core.Common.API.DataModels;

/// <inheritdoc cref="IDiscordOverflowMenuGroup" />
public record DiscordOverflowMenuGroupData
{
    /// <inheritdoc cref="IDiscordOverflowMenuGroup.Label" />
    [JsonPropertyName("label")]
    public string? Label { get; init; }

    /// <inheritdoc cref="IDiscordOverflowMenuGroup.Components" />
    [JsonPropertyName("components")]
    public IEnumerable<DiscordComponentData> Components { get; init; } = [];
}