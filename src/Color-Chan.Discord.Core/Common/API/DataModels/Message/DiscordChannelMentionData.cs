using System.Text.Json.Serialization;
using Color_Chan.Discord.Core.Common.Models.Message;

namespace Color_Chan.Discord.Core.Common.API.DataModels.Message;

/// <inheritdoc cref="IDiscordChannelMention" />
public record DiscordChannelMentionData
{
    /// <inheritdoc cref="IDiscordChannelMention.Id" />
    [JsonPropertyName("id")]
    public ulong Id { get; init; }

    /// <inheritdoc cref="IDiscordChannelMention.GuildId" />
    [JsonPropertyName("guild_id")]
    public ulong GuildId { get; init; }

    /// <inheritdoc cref="IDiscordChannelMention.Type" />
    [JsonPropertyName("type")]
    public DiscordChannelType Type { get; init; }

    /// <inheritdoc cref="IDiscordChannelMention.Name" />
    [JsonPropertyName("name")]
    public string Name { get; init; } = null!;
}