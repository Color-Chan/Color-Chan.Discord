using System.Text.Json.Serialization;
using Color_Chan.Discord.Core.Common.Models.Select;

namespace Color_Chan.Discord.Core.Common.API.DataModels.Select;

/// <inheritdoc cref="IDiscordSelectDefaultValue" />
public record DiscordSelectDefaultValueData
{
    /// <inheritdoc cref="IDiscordSelectDefaultValue.Id" />
    [JsonPropertyName("id")]
    public ulong Id { get; init; }

    /// <inheritdoc cref="IDiscordSelectDefaultValue.Type" />
    [JsonPropertyName("type")]
    public DiscordSelectDefaultValueType Type { get; init; }
}