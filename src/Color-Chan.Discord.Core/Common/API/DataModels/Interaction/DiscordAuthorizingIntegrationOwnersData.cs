using System.Text.Json.Serialization;
using Color_Chan.Discord.Core.Common.Models.Interaction;

namespace Color_Chan.Discord.Core.Common.API.DataModels.Interaction;

/// <inheritdoc cref="IDiscordAuthorizingIntegrationOwners" />
public record DiscordAuthorizingIntegrationOwnersData
{
    /// <inheritdoc cref="IDiscordAuthorizingIntegrationOwners.GuildId" />
    [JsonPropertyName("0")]
    public ulong? GuildId { get; init; }

    /// <inheritdoc cref="IDiscordAuthorizingIntegrationOwners.UserId" />
    [JsonPropertyName("1")]
    public ulong? UserId { get; init; }
}